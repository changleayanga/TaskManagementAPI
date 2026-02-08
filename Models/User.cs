namespace TaskManagementAPI.Models
{
    /// <summary>
    /// 用户表 - 存注册用户的信息
    /// </summary>
    public class User
    {
        /// <summary>
        /// 用户ID - 数据库自动生成的主键，每个用户唯一
        /// 就像身份证号，用来区分不同用户
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 用户名 - 用户登录时用的名字
        /// 例如："张三"、"admin"
        /// 初始化为空字符串，避免出现null（空指针）
        /// </summary>
        public string Username { get; set; } = string.Empty;

        /// <summary>
        /// 邮箱 - 用户的电子邮件地址
        /// 例如："zhangsan@example.com"
        /// 用于找回密码、发送通知等
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// 密码哈希值 - 用户密码加密后的"指纹"
        /// 长度64字节（512位），存的是密码经过计算后的乱码
        /// 重要：这里存的是密码的"指纹"，不是原始密码！
        /// 就算数据库泄露，黑客也看不到真实密码
        /// </summary>
        public byte[] PasswordHash { get; set; } = new byte[64];

        /// <summary>
        /// 密码盐 - 给密码"加料"的随机数
        /// 长度128字节，每个用户都不一样
        /// 作用：防止两个相同密码的用户得到相同的哈希值
        /// 就像做菜时每人加的盐不一样，菜的味道就不一样
        /// </summary>
        public byte[] PasswordSalt { get; set; } = new byte[128];

        /// <summary>
        /// 创建时间 - 用户注册账号的时间
        /// 使用UTC世界标准时间，不受时区影响
        /// 自动设置为当前时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// 用户的任务列表 - 这个用户创建的所有任务
        /// 这是"导航属性"，用于关联查询
        /// 例如：user.Tasks 就能拿到这个用户的所有任务
        /// </summary>
        public List<TaskItem> Tasks { get; set; } = new();
    }
}