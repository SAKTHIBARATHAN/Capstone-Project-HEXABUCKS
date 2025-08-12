namespace backend.Interface
{
    public interface ITokenService
    {
        string GenerateJwtToken(string username, string role);
        Task SaveRefreshToken(string username, string token);
        Task<string> RetrieveUsernameByRefreshToken(string refreshToken);
        Task<bool> RevokeRefreshToken(string refreshToken);
    }
}
