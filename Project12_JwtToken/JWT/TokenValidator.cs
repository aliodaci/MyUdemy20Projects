using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Project12_JwtToken.JWT
{
    public class TokenValidator
    {
        public ClaimsPrincipal ValidateJwtToken(string token)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("20Derste20ProjeToken+-*/1234tokenJWT"));
            var tokenHandler = new JwtSecurityTokenHandler();
            try
            {
                var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = securityKey,
                    ValidateIssuer = true,
                    ValidIssuer = "http://localhost:5000", // Token'ı üreten sunucu
                    ValidateAudience = true,
                    ValidAudience = "http://localhost:5000", // Token'ın hedef kitlesi
                    ClockSkew = TimeSpan.Zero // Token'ın süresi dolmadan hemen önce kontrol et
                }, out SecurityToken validatedToken);
                return principal;
            }
            catch (Exception ex)
            {
                // Token geçersiz veya süresi dolmuş
                Console.WriteLine($"Token doğrulama hatası: {ex.Message}");
                return null;
            }
        }
    }
}
