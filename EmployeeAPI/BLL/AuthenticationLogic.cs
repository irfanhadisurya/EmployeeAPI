using EmployeeAPI.Interfaces;
using EmployeeAPI.LogException;
using EmployeeAPI.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EmployeeAPI.BLL
{
    public class AuthenticationLogic:IAuthenticationLogic
    {

        public TokenResponse GenerateJwtToken()
        {
            try
            {
                TokenResponse objTokenResponse = new TokenResponse();

                DateTime expireTime = DateTime.Now.AddMinutes(15);

                var claims = new[]
                {
                new Claim(System.Security.Claims.ClaimTypes.Name, "admin")
            };
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(ConstantVariables.Secret_key));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
                var token = new JwtSecurityToken(
                    issuer: ConstantVariables.Username,
                    audience: ConstantVariables.Username,
                    claims: claims,
                    expires: expireTime,
                    signingCredentials: creds);

                objTokenResponse.Token = new JwtSecurityTokenHandler().WriteToken(token);
                objTokenResponse.ExpireTime = expireTime;

                return objTokenResponse;
            }
            catch (Exception ex)
            {
                Logger.SaveLog($"Exception in GenerateJwtToken: {ex.Message}");
                throw;
            }
            
        }
       


    }
}
