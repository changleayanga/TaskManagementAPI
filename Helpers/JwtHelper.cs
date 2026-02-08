using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace TaskManagementAPI.Helpers
{
    /// <summary>
    /// JWT帮助类 - 生成和验证JWT令牌
    /// </summary>
    public class JwtHelper
    {
        /// <summary>
        /// 生成JWT令牌
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="username">用户名</param>
        /// <param name="secretKey">密钥（从配置读取）</param>
        /// <returns>JWT令牌字符串</returns>
        public static string GenerateToken(int userId, string username, string secretKey)
        {
            // 1. 创建令牌的声明（Claim）
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),  // 用户ID
                new Claim(ClaimTypes.Name, username),                     // 用户名
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())  // 令牌唯一标识
            };

            // 2. 创建密钥
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature);

            // 3. 创建令牌描述
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),                    // 声明
                Expires = DateTime.UtcNow.AddDays(7),                    // 过期时间：7天后
                SigningCredentials = credentials                         // 签名凭证
            };

            // 4. 生成令牌
            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            // 5. 返回令牌字符串
            return tokenHandler.WriteToken(token);
        }

        /// <summary>
        /// 从HTTP上下文中获取当前用户ID
        /// </summary>
        public static int? GetUserIdFromContext(HttpContext context)
        {
            // 从声明中获取用户ID
            var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
            {
                return userId;
            }
            return null;
        }
    }
}