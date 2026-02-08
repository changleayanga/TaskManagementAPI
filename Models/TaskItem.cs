namespace TaskManagementAPI.Models
{
    /// <summary>
    /// 任务表 - 存用户创建的任务
    /// </summary>
    public class TaskItem
    {
        /// <summary>
        /// 任务ID - 数据库自动生成的主键，每个任务唯一
        /// 就像任务编号：001、002、003...
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 任务标题 - 任务的名字/标题
        /// 例如："完成项目报告"、"买菜"
        /// 必填项，不能为空
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 任务描述 - 任务的详细说明（可选）
        /// string? 表示这个字段可以为空（null）
        /// 例如："需要包含市场分析、竞品对比..."
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// 是否完成 - 任务是否已经完成
        /// true：已完成
        /// false：未完成（默认值）
        /// </summary>
        public bool IsCompleted { get; set; } = false;

        /// <summary>
        /// 创建时间 - 任务创建的时间
        /// 使用UTC世界标准时间
        /// 自动设置为当前时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// 截止时间 - 任务需要完成的时间（可选）
        /// DateTime? 表示这个字段可以为空
        /// 例如：2024-04-01 18:00:00
        /// 为空表示没有截止时间
        /// </summary>
        public DateTime? DueDate { get; set; }

        /// <summary>
        /// 用户ID - 这个任务属于哪个用户
        /// 这是"外键"，对应User表的Id
        /// 例如：值为1表示这个任务是ID为1的用户创建的
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// 所属用户 - 这个任务的创建者
        /// 这是"导航属性"，用于关联查询
        /// 例如：task.User 就能拿到创建这个任务的用户信息
        /// </summary>
        public User User { get; set; } = null!;
    }
}