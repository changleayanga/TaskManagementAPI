using Microsoft.EntityFrameworkCore;
using TaskManagementAPI.Models;

namespace TaskManagementAPI.Data
{
    /// <summary>
    /// 数据库上下文类 - 程序与数据库之间的"桥梁"
    /// 继承自DbContext，表示这是一个数据库上下文
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        /// <summary>
        /// 构造函数 - 创建ApplicationDbContext对象时自动调用的方法
        /// </summary>
        /// <param name="options">数据库配置选项，比如连接字符串</param>
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)  // : base(options) 表示调用父类(DbContext)的构造函数
        {
            // 构造函数体，这里为空，因为不需要额外初始化
        }

        /// <summary>
        /// 用户表 - 在数据库中代表Users表
        /// DbSet<User> 表示这是一个数据库表的映射
        /// Users 属性名对应数据库中的表名
        /// </summary>
        public DbSet<User> Users { get; set; }

        /// <summary>
        /// 任务表 - 在数据库中代表TaskItems表
        /// DbSet<TaskItem> 表示这是一个数据库表的映射
        /// TaskItems 属性名对应数据库中的表名
        /// </summary>
        public DbSet<TaskItem> TaskItems { get; set; }

        /// <summary>
        /// 配置数据模型 - 这个方法在创建数据库表结构时自动调用
        /// 用于设置表之间的关系、约束、索引等
        /// </summary>
        /// <param name="modelBuilder">模型构建器，用来配置数据库表的结构</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // base.OnModelCreating(modelBuilder); 
            // 这行代码被注释掉了，因为我们要完全自定义配置，不需要调用父类的配置

            // 配置用户(User)和任务(TaskItem)之间的关系
            // 开始配置User实体（对应数据库中的Users表）
            modelBuilder.Entity<User>()
                // .HasMany(u => u.Tasks) 表示：一个用户拥有多个任务
                // u => u.Tasks 是Lambda表达式：u代表User对象，u.Tasks就是User.Tasks属性
                .HasMany(u => u.Tasks)

                // .WithOne(t => t.User) 表示：每个任务都属于一个用户
                // t => t.User 表示：TaskItem对象通过User属性关联到User对象
                .WithOne(t => t.User)

                // .HasForeignKey(t => t.UserId) 表示：使用UserId字段作为外键
                // 外键：在TaskItems表中，UserId字段指向Users表的Id字段
                .HasForeignKey(t => t.UserId)

                // .OnDelete(DeleteBehavior.Cascade) 表示：删除用户时级联删除其所有任务
                // Cascade：级联，就像删除文件夹时，里面的文件也一起删除
                // 如果用户被删除，这个用户创建的所有任务也会被自动删除
                .OnDelete(DeleteBehavior.Cascade);

            // 为用户表的Username字段创建唯一索引
            // 唯一索引：保证用户名不能重复，就像身份证号不能重复一样
            modelBuilder.Entity<User>()
                // .HasIndex(u => u.Username) 表示：为Username字段创建索引
                .HasIndex(u => u.Username)

                // .IsUnique() 表示：这个索引是唯一的，不能有重复值
                .IsUnique();

            // 为用户表的Email字段创建唯一索引
            // 保证邮箱地址不能重复注册
            modelBuilder.Entity<User>()
                // 为Email字段创建索引
                .HasIndex(u => u.Email)

                // 设置为唯一索引
                .IsUnique();
        }
    }
}