using backend_rozetka.Models;

namespace backend_rozetka.Interfaces;

public interface IAuthService
{
    string CreateToken(Customer customer);
}
