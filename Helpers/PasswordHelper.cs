// 引入命名空间（需要的工具箱）
// System.Security.Cryptography：提供加密相关功能
// System.Text：提供字符串编码功能
// System.Linq：提供SequenceEqual方法用于比较数组
using System.Security.Cryptography;
using System.Text;
using System.Linq;

// 命名空间：将密码帮助类放在TaskManagementAPI.Helpers分类下
namespace TaskManagementAPI.Helpers
{
    /// <summary>
    /// 密码帮助类 - 专门处理用户密码的加密和验证
    /// 注意：这个类中的所有方法都是静态的，不需要创建对象就能使用
    /// </summary>
    public class PasswordHelper
    {
        /// <summary>
        /// 创建密码哈希和盐 - 将用户明文密码转换为加密的哈希值
        /// </summary>
        /// <param name="password">用户输入的原始密码（明文）</param>
        /// <param name="passwordHash">输出参数：加密后的密码哈希值</param>
        /// <param name="passwordSalt">输出参数：用于加密的随机盐值</param>
        public static void CreatePasswordHash(string password,
            out byte[] passwordHash,   // out关键字：这个参数在方法内会被赋值并传出
            out byte[] passwordSalt)   // 另一个输出参数
        {
            // using语句：创建一个HMACSHA512加密对象，用完后自动释放资源
            // HMACSHA512是一种安全的哈希算法，生成64字节哈希值
            using var hmac = new HMACSHA512();

            // hmac.Key：获取自动生成的随机密钥，用作密码盐
            // 赋值给passwordSalt输出参数
            passwordSalt = hmac.Key;

            // hmac.ComputeHash()：计算密码的哈希值
            // Encoding.UTF8.GetBytes(password)：将字符串密码转换为字节数组
            // 计算结果赋值给passwordHash输出参数
            passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));

            // using语句结束，hmac对象自动释放，防止内存泄漏
        }

        /// <summary>
        /// 验证密码是否正确 - 检查用户输入的密码是否与存储的哈希值匹配
        /// </summary>
        /// <param name="password">用户输入的密码（登录时输入）</param>
        /// <param name="storedHash">数据库中存储的密码哈希值</param>
        /// <param name="storedSalt">数据库中存储的盐值</param>
        /// <returns>布尔值：true=密码正确，false=密码错误</returns>
        public static bool VerifyPasswordHash(string password,
            byte[] storedHash,    // 从数据库读取的哈希值
            byte[] storedSalt)    // 从数据库读取的盐值
        {
            // 使用相同的盐值创建HMACSHA512对象
            // storedSalt作为密钥传入，确保哈希计算与注册时一致
            using var hmac = new HMACSHA512(storedSalt);

            // 用相同的算法计算输入密码的哈希值
            var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));

            // SequenceEqual：逐字节比较两个字节数组是否完全相同
            // 如果完全相同，说明密码正确；否则密码错误
            return computedHash.SequenceEqual(storedHash);

            // using语句结束，hmac对象自动释放
        }
    }
}