using System.Text.Json.Serialization;

namespace TaskManagementAPI.Models.Responses.Auth
{
    /// <summary>
    /// 用户注册成功响应数据
    /// </summary>
    public class RegisterResponse
    {
        /// <summary>
        /// 用户ID（数据库自动生成）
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
        /// 注册时间（UTC时间）
        /// </summary>
        /// <example>2024-03-15T08:00:00Z</example>
        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; }
    }
}