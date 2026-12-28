using Application.Common;

namespace Application.Contracts
{
    public interface ITokenService
    {
        string GenerateJwtToken(string id, string displayName, string email, string userName, IReadOnlyList<string>? roles = default);
    }
}
