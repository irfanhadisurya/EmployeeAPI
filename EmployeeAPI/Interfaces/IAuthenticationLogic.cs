using EmployeeAPI.Models;

namespace EmployeeAPI.Interfaces
{
    public interface IAuthenticationLogic
    {
        public TokenResponse GenerateJwtToken();

    }
}
