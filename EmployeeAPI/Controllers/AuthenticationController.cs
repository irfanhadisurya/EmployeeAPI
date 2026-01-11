using EmployeeAPI.Interfaces;
using EmployeeAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {

        private readonly IAuthenticationLogic _auth;

        public AuthenticationController(IAuthenticationLogic auth)
        {
            _auth = auth;
        }

        [HttpPost]
        public TokenResponse GetToken([FromBody] LoginModel login) 
        { 
            TokenResponse objTokenResponse = new TokenResponse();
            if((login.Username == ConstantVariables.Username && login.Password == ConstantVariables.Password) || !ConstantVariables.IsProduction)
            {
                objTokenResponse = _auth.GenerateJwtToken();
                return objTokenResponse;
            }
            objTokenResponse.Token="Invalid Credentials";
            return objTokenResponse;
        }


    }
}
