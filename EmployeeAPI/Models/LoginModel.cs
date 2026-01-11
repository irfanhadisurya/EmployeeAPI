namespace EmployeeAPI.Models
{
    public class LoginModel
    {

        public string Username { get; set; }= string.Empty;
        public string Password { get; set; } = string.Empty;

    }

    public class TokenResponse
    {
        public string Token { get; set; } = string.Empty;
        public DateTime ExpireTime { get; set; }
    }
}
