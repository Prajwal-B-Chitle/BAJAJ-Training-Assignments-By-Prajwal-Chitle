using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Contract;

public interface ITokenGenerator
{

    string GenerateToken(User user);

}
