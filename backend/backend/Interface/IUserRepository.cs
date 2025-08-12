using backend.DTO;
using backend.Models;

namespace backend.Interface
{
    public interface IUserRepository
    {
        Task<int> RegisterUser(UserRegistrationDto dto);
        Task<User> LoginUser(LoginDto dto);
    }
}
