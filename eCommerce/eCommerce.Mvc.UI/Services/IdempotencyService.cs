using System.Collections.Concurrent;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace eCommerce.Mvc.UI.Services;

public enum IdempotencyOutcome
{
    Proceed,
    Replay,
    Conflict
}

public record IdempotencyBeginResult(IdempotencyOutcome Outcome, IActionResult? SavedResult = null);

public class IdempotencyService(IMemoryCache cache)
{
    private static readonly TimeSpan RetentionTime = TimeSpan.FromMinutes(30);
    private static readonly TimeSpan MaxWaitTime = TimeSpan.FromSeconds(30);

    private readonly ConcurrentDictionary<string, InFlightRequest> _inFlight = new();

    public async Task<IdempotencyBeginResult> BeginAsync(string key, string fingerprint)
    {
        while (true)
        {
            if (cache.TryGetValue(CacheKey(key), out CompletedRequest? completed) && completed != null)
            {
                return ReplayOrConflict(completed, fingerprint);
            }

            var mine = new InFlightRequest(fingerprint);
            var existing = _inFlight.GetOrAdd(key, mine);

            if (ReferenceEquals(existing, mine))
            {
                if (cache.TryGetValue(CacheKey(key), out CompletedRequest? justFinished) && justFinished != null)
                {
                    _inFlight.TryRemove(key, out _);
                    mine.Done.TrySetResult(null);
                    return ReplayOrConflict(justFinished, fingerprint);
                }

                return new IdempotencyBeginResult(IdempotencyOutcome.Proceed);
            }

            if (existing.Fingerprint != fingerprint)
            {
                return new IdempotencyBeginResult(IdempotencyOutcome.Conflict);
            }

            try
            {
                var result = await existing.Done.Task.WaitAsync(MaxWaitTime);
                if (result != null)
                {
                    return new IdempotencyBeginResult(IdempotencyOutcome.Replay, result);
                }
            }
            catch (TimeoutException)
            {
                return new IdempotencyBeginResult(IdempotencyOutcome.Conflict);
            }
        }
    }

    public void Complete(string key, IActionResult result)
    {
        if (!_inFlight.TryGetValue(key, out var inFlight))
        {
            return;
        }

        cache.Set(CacheKey(key), new CompletedRequest(inFlight.Fingerprint, result), RetentionTime);
        _inFlight.TryRemove(key, out _);
        inFlight.Done.TrySetResult(result);
    }

    public void Fail(string key)
    {
        if (_inFlight.TryRemove(key, out var inFlight))
        {
            inFlight.Done.TrySetResult(null);
        }
    }

    private static string CacheKey(string key) => $"idempotency:{key}";

    private static IdempotencyBeginResult ReplayOrConflict(CompletedRequest completed, string fingerprint)
    {
        return completed.Fingerprint == fingerprint
            ? new IdempotencyBeginResult(IdempotencyOutcome.Replay, completed.Result)
            : new IdempotencyBeginResult(IdempotencyOutcome.Conflict);
    }

    private class InFlightRequest(string fingerprint)
    {
        public string Fingerprint { get; } = fingerprint;
        public TaskCompletionSource<IActionResult?> Done { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);
    }

    private record CompletedRequest(string Fingerprint, IActionResult Result);
}