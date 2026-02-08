using System.Text.Json.Serialization;

namespace TaskManagementAPI.Models.Responses.Tasks
{
    /// <summary>
    /// 创建任务响应数据
    /// </summary>
    public class TaskCreateResponse
    {
        /// <summary>
        /// 新创建的任务ID
        /// </summary>
        /// <example>5</example>
        [JsonPropertyName("taskId")]
        public int TaskId { get; set; }

        /// <summary>
        /// 任务标题
        /// </summary>
        /// <example>学习.NET Core</example>
        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 所属用户ID
        /// </summary>
        /// <example>1</example>
        [JsonPropertyName("userId")]
        public int UserId { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        /// <example>2024-03-15T08:00:00Z</example>
        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; }
    }
}