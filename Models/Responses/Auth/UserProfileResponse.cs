using System.Text.Json.Serialization;

namespace TaskManagementAPI.Models.Responses.Auth
{
    /// <summary>
    /// 用户个人资料响应数据
    /// </summary>
    public class UserProfileResponse
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        /// <example>1</example>
        [JsonPropertyName("id")]
        public int Id { get; set; }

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
        /// 注册时间
        /// </summary>
        /// <example>2024-03-15T08:00:00Z</example>
        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// 用户创建的任务总数
        /// </summary>
        /// <example>5</example>
        [JsonPropertyName("taskCount")]
        public int TaskCount { get; set; }

        /// <summary>
        /// 已完成的任务数
        /// </summary>
        /// <example>2</example>
        [JsonPropertyName("completedTaskCount")]
        public int CompletedTaskCount { get; set; }

        /// <summary>
        /// 未完成的任务数
        /// </summary>
        /// <example>3</example>
        [JsonPropertyName("pendingTaskCount")]
        public int PendingTaskCount { get; set; }
    }
}