// 引入命名空间
using Microsoft.AspNetCore.Mvc;          // 提供ControllerBase、ApiController等特性
using Microsoft.EntityFrameworkCore;      // 提供数据库查询功能
using TaskManagementAPI.Data;            // 我们的数据库上下文
using TaskManagementAPI.Helpers;         // 我们刚创建的密码帮助类
using TaskManagementAPI.Models;          // 我们的数据模型
using TaskManagementAPI.Models.Responses;
using TaskManagementAPI.Models.Responses.Auth;

// 命名空间：控制器都放在TaskManagementAPI.Controllers分类下
namespace TaskManagementAPI.Controllers
{
    /// <summary>
    /// 认证控制器 - 处理用户注册、登录等认证相关功能
    /// ApiController特性：启用Web API的特定行为（自动模型验证等）
    /// Route特性：定义控制器的路由模板，[controller]会自动替换为Auth
    /// </summary>
    [ApiController]                      // 标识这是一个API控制器
    [Route("api/[controller]")]          // 路由模板：访问地址为/api/Auth
    public class AuthController : ControllerBase  // 继承ControllerBase，提供HTTP响应方法
    {
        // 私有字段：数据库上下文，用于操作数据库
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        public AuthController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;  // 用于读取配置
        }

        /// <summary>
        /// 测试接口 - 验证API是否正常工作
        /// HttpGet特性：指定这个方法响应HTTP GET请求
        /// ("test")：路由后缀，完整路径是/api/Auth/test
        /// </summary>
        [HttpGet("test")]                // HTTP GET方法，路由：/api/Auth/test
        public IActionResult Test()       // 返回IActionResult，可以返回各种HTTP响应
        {
            // Ok()：返回200 OK状态码和JSON数据
            return Ok(new                // 创建匿名对象作为响应数据
            {
                message = "API运行正常",   // 消息字段
                time = DateTime.UtcNow    // 当前UTC时间
            });
        }

        /// <summary>
        /// 用户注册接口 - 创建新用户账号
        /// HttpPost特性：指定这个方法响应HTTP POST请求
        /// ("register")：路由后缀，完整路径是/api/Auth/register
        /// </summary>
        /// <param name="request">从请求体自动反序列化的注册数据</param>
        /// <returns>注册结果（成功或错误信息）</returns>
        [HttpPost("register")]           // HTTP POST方法，路由：/api/Auth/register
        [ProducesResponseType(typeof(ApiResponse<RegisterResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        // async：异步方法，可以等待数据库操作
        // Task<IActionResult>：返回一个包含IActionResult的任务
        // [FromBody]：从HTTP请求体读取JSON数据并转换为RegisterRequest对象
        {
            Console.WriteLine($"收到注册请求:{request.Username},{request.Email}");
            try
            {
                // 1. 验证输入数据是否完整
                // string.IsNullOrWhiteSpace：检查字符串是否为null、空或只包含空白字符
                if (string.IsNullOrWhiteSpace(request.Username) ||   // 检查用户名
                    string.IsNullOrWhiteSpace(request.Password) ||   // 检查密码
                    string.IsNullOrWhiteSpace(request.Email))        // 检查邮箱
                {
                    // BadRequest()：返回400 Bad Request状态码和错误信息
                    return BadRequest(new { message = "用户名、密码和邮箱不能为空" });
                }

                // 2. 检查用户名是否已被注册
                // Any()：检查数据库中是否有满足条件的记录
                if (_context.Users.Any(u => u.Username == request.Username))
                // Lambda表达式：u代表User对象，检查u.Username是否等于请求的用户名
                {
                    return BadRequest(new { message = "用户名已存在" });
                }

                // 3. 检查邮箱是否已被注册
                if (_context.Users.Any(u => u.Email == request.Email))
                {
                    return BadRequest(new { message = "邮箱已被注册" });
                }

                // 4. 创建密码哈希和盐
                // 声明两个字节数组变量，用于接收CreatePasswordHash的输出
                byte[] passwordHash;   // 存储密码哈希值
                byte[] passwordSalt;   // 存储密码盐值

                // 调用PasswordHelper的静态方法，将明文密码转换为哈希值
                // out关键字：方法会修改这两个变量的值
                PasswordHelper.CreatePasswordHash(request.Password,
                    out passwordHash,  // 输出参数：接收哈希值
                    out passwordSalt); // 输出参数：接收盐值

                // 5. 创建用户对象
                var user = new User    // 创建User类的新实例
                {
                    Username = request.Username,      // 设置用户名
                    Email = request.Email,            // 设置邮箱
                    PasswordHash = passwordHash,      // 设置密码哈希值
                    PasswordSalt = passwordSalt,      // 设置密码盐值
                    CreatedAt = DateTime.UtcNow       // 设置创建时间为当前UTC时间
                };

                // 6. 保存用户到数据库
                // Add()：将用户对象添加到数据库上下文的跟踪中
                _context.Users.Add(user);

                // SaveChangesAsync()：将更改异步保存到数据库
                // await：等待数据库操作完成，期间线程可以处理其他请求
                await _context.SaveChangesAsync();

                // 构建响应数据
                var responseData = new RegisterResponse
                {
                    UserId = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    CreatedAt = user.CreatedAt
                };
                // 使用统一响应
                var response = ApiResponse<RegisterResponse>.Succeed(
                    responseData,
                    "注册成功",
                    $"/api/Auth/register"
                );

                //// 7. 返回成功响应（不包含敏感信息）
                //return Ok(new      // 返回200 OK状态码和成功信息
                //{
                //    message = "注册成功",          // 成功消息
                //    userId = user.Id,             // 返回自动生成的用户ID
                //    username = user.Username,     // 返回用户名
                //    email = user.Email            // 返回邮箱
                //                                  // 注意：不返回密码哈希和盐，这是安全要求
                //});
                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"注册过程异常:{ex.Message}");
                Console.WriteLine($"异常堆栈:{ex.Message}");
                var errorResponse = ApiResponse<object>.ServerError("注册过程中发生错误",$"/api/Auth/register");
                return StatusCode(500, errorResponse);
            }
        }
        /// <summary>
        /// 用户登录接口 - 验证用户身份并返回登录结果
        /// </summary>
        /// <param name="request">登录请求数据</param>
        /// <returns>登录结果（成功或失败）</returns>
        [HttpPost("login")]
        [ProducesResponseType(typeof(ApiResponse<LoginResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            Console.WriteLine($"🔑 收到登录请求: 用户名={request.Username}");

            try
            {
                // 1. 验证输入
                if (string.IsNullOrWhiteSpace(request.Username) ||
                    string.IsNullOrWhiteSpace(request.Password))
                {
                    Console.WriteLine("❌ 登录失败: 用户名或密码为空");
                    return BadRequest(new { message = "用户名和密码不能为空" });
                }

                // 2. 查找用户
                Console.WriteLine($"🔍 在数据库中查找用户: {request.Username}");
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Username == request.Username);

                // 3. 检查用户是否存在
                if (user == null)
                {
                    Console.WriteLine($"❌ 用户不存在: {request.Username}");
                    var errorResponse = ApiResponse<object>.Unauthorized("用户名或密码错误",$"/api/Auth/login");
                    return Unauthorized(errorResponse);
                }

                Console.WriteLine($"✅ 找到用户: ID={user.Id}, 邮箱={user.Email}");

                // 4. 验证密码
                Console.WriteLine($"🔐 开始验证密码...");
                bool isPasswordValid = PasswordHelper.VerifyPasswordHash(
                    request.Password,
                    user.PasswordHash,
                    user.PasswordSalt
                );

                // 5. 检查密码是否正确
                if (!isPasswordValid)
                {
                    Console.WriteLine($"❌ 密码验证失败");
                    return BadRequest(new { message = "用户名或密码错误" });
                }

                Console.WriteLine($"✅ 密码验证成功");
                // ================ 生成JWT令牌 ================
                var tokenSecret = _configuration.GetSection("AppSettings:Token").Value;
                if (string.IsNullOrEmpty(tokenSecret))
                {
                    Console.WriteLine("⚠️ JWT密钥未配置，使用模拟令牌");
                    tokenSecret = "DefaultKeyForDevelopmentOnly";
                }

                var token = JwtHelper.GenerateToken(user.Id, user.Username, tokenSecret);
                Console.WriteLine($"🔑 JWT令牌生成成功，长度: {token.Length}");

                // 6. 返回登录成功信息
                // 注意：目前我们还没有实现JWT令牌，先返回基本用户信息
                // 等启用JWT后，这里会返回Token
                // 构建响应数据
                var responseData = new LoginResponse
                {
                    UserId = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    Token = token,
                    TokenType = "Bearer",
                    ExpiresIn = 7 * 24 * 60 * 60,
                    CreatedAt = user.CreatedAt
                };

                var response = ApiResponse<LoginResponse>.Succeed(
                    responseData,
                    "登录成功",
                    $"/api/Auth/login"
                );

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"💥 登录过程异常: {ex.Message}");
                Console.WriteLine($"📋 异常堆栈: {ex.StackTrace}");
                var errorResponse = ApiResponse<object>.ServerError(
            "登录过程中发生错误",
            $"/api/Auth/login"
        );
                return StatusCode(500, errorResponse);
            }
        }
    }

    /// <summary>
    /// 注册请求模型 - 专门用于接收注册请求的数据
    /// 这不是数据库实体，只是数据传输对象（DTO）
    /// </summary>
    public class RegisterRequest
    {
        /// <summary>
        /// 用户名 - 用户登录时使用的名称
        /// </summary>
        public string Username { get; set; } = string.Empty;  // 初始化为空字符串

        /// <summary>
        /// 邮箱地址 - 用于找回密码等
        /// </summary>
        public string Email { get; set; } = string.Empty;     // 初始化为空字符串

        /// <summary>
        /// 密码 - 用户输入的明文密码（会在服务器端加密）
        /// </summary>
        public string Password { get; set; } = string.Empty;  // 初始化为空字符串
    }
    /// <summary>
    /// 登录请求模型 - 用于接收用户登录数据
    /// </summary>
    public class LoginRequest
    {
        /// <summary>
        /// 用户名 - 用户输入的用户名
        /// </summary>
        public string Username { get; set; } = string.Empty;

        /// <summary>
        /// 密码 - 用户输入的明文密码
        /// </summary>
        public string Password { get; set; } = string.Empty;
    }
}