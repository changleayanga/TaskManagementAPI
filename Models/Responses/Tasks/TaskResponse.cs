using System.Text.Json.Serialization;

namespace TaskManagementAPI.Models.Responses.Tasks
{
    /// <summary>
    /// 单个任务响应数据
    /// </summary>
    public class TaskResponse
    {
        /// <summary>
        /// 任务ID
        /// </summary>
        /// <example>1</example>
        [JsonPropertyName("id")]
        public int Id { get; set; }

        /// <summary>
        /// 任务标题
        /// </summary>
        /// <example>完成项目报告</example>
        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 任务详细描述
        /// </summary>
        /// <example>需要包含市场分析和竞品对比</example>
        [JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// 是否已完成
        /// </summary>
        /// <example>false</example>
        [JsonPropertyName("isCompleted")]
        public bool IsCompleted { get; set; }

        /// <summary>
        /// 创建时间（UTC）
        /// </summary>
        /// <example>2024-03-15T08:00:00Z</example>
        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// 截止时间（UTC，可选）
        /// </summary>
        /// <example>2024-03-20T18:00:00Z</example>
        [JsonPropertyName("dueDate")]
        public DateTime? DueDate { get; set; }

        /// <summary>
        /// 所属用户ID
        /// </summary>
        /// <example>1</example>
        [JsonPropertyName("userId")]
        public int UserId { get; set; }

        /// <summary>
        /// 任务状态（中文显示）
        /// </summary>
        /// <example>进行中</example>
        [JsonPropertyName("status")]
        public string Status => IsCompleted ? "已完成" : "进行中";

        /// <summary>
        /// 是否已过期（截止时间已过且未完成）
        /// </summary>
        /// <example>false</example>
        [JsonPropertyName("isOverdue")]
        public bool IsOverdue => DueDate.HasValue && DueDate < DateTime.UtcNow && !IsCompleted;

        /// <summary>
        /// 剩余天数（截止时间前）
        /// </summary>
        /// <example>5</example>
        [JsonPropertyName("daysRemaining")]
        public int? DaysRemaining
        {
            get
            {
                if (!DueDate.HasValue || IsCompleted) return null;
                var remaining = DueDate.Value - DateTime.UtcNow;
                return remaining.Days > 0 ? remaining.Days : 0;
            }
        }
    }
}