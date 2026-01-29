using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace iTeam.Helpers
{
    public class JwtHelper
    {
        public static string? GetUserIdFromJwt(string jwt)
        {
            var handler = new JwtSecurityTokenHandler();
            var token = handler.ReadJwtToken(jwt);
            var userId = token.Claims.FirstOrDefault(c =>
                c.Type == ClaimTypes.NameIdentifier || c.Type == "sub")?.Value;
            return userId;
        }

        public static ClaimsPrincipal? DecodeJwtToken(string token)
        {
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);

            var identity = new ClaimsIdentity(jwtToken.Claims, "jwt");
            return new ClaimsPrincipal(identity);
        }
    }
}
