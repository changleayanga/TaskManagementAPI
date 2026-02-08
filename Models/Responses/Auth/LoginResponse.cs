using System.Text.Json.Serialization;

namespace TaskManagementAPI.Models.Responses.Auth
{
    /// <summary>
    /// 用户登录成功响应数据
    /// </summary>
    public class LoginResponse
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        /// <example>1</example>
        [JsonPropertyName("userId")]
        public int UserId { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        /// <example>zhangsan</example>
        [JsonPropertyName("username")]
        public string Username { get; set; } = string.Empty;

        /// <summary>
        /// 邮箱地址
        /// </summary>
        /// <example>zhangsan@example.com</example>
        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// JWT访问令牌（用于后续API调用）
        /// </summary>
        /// <example>eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...</example>
        [JsonPropertyName("token")]
        public string Token { get; set; } = string.Empty;

        /// <summary>
        /// 令牌类型（固定为Bearer）
        /// </summary>
        /// <example>Bearer</example>
        [JsonPropertyName("tokenType")]
        public string TokenType { get; set; } = "Bearer";

        /// <summary>
        /// 令牌过期时间（秒）
        /// </summary>
        /// <example>604800</example>
        [JsonPropertyName("expiresIn")]
        public int ExpiresIn { get; set; } = 7 * 24 * 60 * 60; // 7天

        /// <summary>
        /// 用户注册时间
        /// </summary>
        /// <example>2024-03-15T08:00:00Z</example>
        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; }
    }
}