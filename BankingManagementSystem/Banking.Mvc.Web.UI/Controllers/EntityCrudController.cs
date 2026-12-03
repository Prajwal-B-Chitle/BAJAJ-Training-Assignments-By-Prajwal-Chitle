using Banking.DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Banking.Mvc.Web.UI.Controllers;

public abstract class EntityCrudController<TEntity> : Controller where TEntity : class
{
    private readonly BankingDbContext _context;

    protected EntityCrudController(BankingDbContext context)
    {
        _context = context;
    }

    private DbSet<TEntity> Entities => _context.Set<TEntity>();

    public async Task<IActionResult> Index()
    {
        SetPageMetadata();
        return View(await Entities.AsNoTracking().ToListAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromForm] TEntity entity)
    {
        if (!ModelState.IsValid)
        {
            return await ReturnIndexWithErrors();
        }

        Entities.Add(entity);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            TempData["CrudError"] = "The record could not be saved. Check required fields, unique values, and related records.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [FromForm] TEntity updatedEntity)
    {
        var entity = await Entities.FindAsync(id);
        if (entity is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return await ReturnIndexWithErrors();
        }

        var entityType = _context.Model.FindEntityType(typeof(TEntity))
            ?? throw new InvalidOperationException($"{typeof(TEntity).Name} is not part of the EF Core model.");
        var keyProperties = entityType.FindPrimaryKey()?.Properties
            ?? throw new InvalidOperationException($"{typeof(TEntity).Name} has no primary key.");

        foreach (var property in entityType.GetProperties().Where(property =>
                     !property.IsShadowProperty() && property.PropertyInfo is not null &&
                     !keyProperties.Contains(property)))
        {
            property.PropertyInfo!.SetValue(entity, property.PropertyInfo.GetValue(updatedEntity));
        }

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            TempData["CrudError"] = "The record could not be updated. Check required fields, unique values, and related records.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await Entities.FindAsync(id);
        if (entity is null)
        {
            return NotFound();
        }

        Entities.Remove(entity);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            TempData["CrudError"] = "The record could not be deleted because it may be referenced by other records.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> ReturnIndexWithErrors()
    {
        SetPageMetadata();
        return View("Index", await Entities.AsNoTracking().ToListAsync());
    }

    private void SetPageMetadata()
    {
        var entityType = _context.Model.FindEntityType(typeof(TEntity))
            ?? throw new InvalidOperationException($"{typeof(TEntity).Name} is not part of the EF Core model.");
        var keyProperties = entityType.FindPrimaryKey()?.Properties
            ?? throw new InvalidOperationException($"{typeof(TEntity).Name} has no primary key.");

        ViewData["EntityName"] = typeof(TEntity).Name;
        ViewData["KeyName"] = keyProperties.Single().Name;
        ViewData["Fields"] = entityType.GetProperties()
            .Where(property => !property.IsShadowProperty() && property.PropertyInfo is not null &&
                               !keyProperties.Contains(property))
            .ToArray();
    }
}
