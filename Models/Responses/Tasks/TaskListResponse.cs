using System.Text.Json.Serialization;

namespace TaskManagementAPI.Models.Responses.Tasks
{
    /// <summary>
    /// 任务列表响应数据
    /// </summary>
    public class TaskListResponse
    {
        /// <summary>
        /// 总任务数
        /// </summary>
        /// <example>10</example>
        [JsonPropertyName("total")]
        public int Total { get; set; }

        /// <summary>
        /// 已完成任务数
        /// </summary>
        /// <example>4</example>
        [JsonPropertyName("completed")]
        public int Completed { get; set; }

        /// <summary>
        /// 未完成任务数
        /// </summary>
        /// <example>6</example>
        [JsonPropertyName("pending")]
        public int Pending { get; set; }

        /// <summary>
        /// 已过期任务数
        /// </summary>
        /// <example>1</example>
        [JsonPropertyName("overdue")]
        public int Overdue { get; set; }

        /// <summary>
        /// 任务列表
        /// </summary>
        [JsonPropertyName("tasks")]
        public List<TaskResponse> Tasks { get; set; } = new();
    }
}