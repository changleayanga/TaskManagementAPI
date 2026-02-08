using Microsoft.AspNetCore.Authentication.JwtBearer;  // JWT认证
using Microsoft.EntityFrameworkCore;                    // 数据库操作
using Microsoft.IdentityModel.Tokens;                 // 令牌相关
using Microsoft.OpenApi.Models;                       // Swagger配置
using System.Reflection;
using System.Text;                                    // 字符串编码
using TaskManagementAPI.Data;                         // 我们的数据库上下文
using TaskManagementAPI.Models;
using TaskManagementAPI.Models.Responses;                       // 我们的模型类

// 这是为Railway部署添加的配置
var port = Environment.GetEnvironmentVariable("PORT") ?? "5000";

// 创建一个Web应用构建器
// 这行代码是程序的起点，创建了一个可以配置Web应用的对象
var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls($"http://*:{port}");//部署

// ======================= 第一部分：添加服务到容器 =======================

// 1. 配置数据库连接（重要！把程序连接到数据库）
// AddDbContext：告诉程序我们要使用ApplicationDbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    // 使用SQLite数据库，连接字符串从配置文件读取
    // builder.Configuration.GetConnectionString("DefaultConnection") 
    // 这行代码从appsettings.json中读取"DefaultConnection"的值
    // 我们配置的是："Data Source=taskmanagement.db"
    // 意思是在当前目录创建一个叫taskmanagement.db的SQLite数据库文件
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. 配置JWT身份认证（用户登录验证）
// AddAuthentication：告诉程序我们要用认证功能
// JwtBearerDefaults.AuthenticationScheme：使用JWT Bearer方案（最常用的）
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    // 配置JWT Bearer的具体参数
    .AddJwtBearer(options =>
    {
        // 配置令牌验证参数
        options.TokenValidationParameters = new TokenValidationParameters
        {
            // ValidateIssuerSigningKey：是否验证令牌的签名
            // true：要验证，确保令牌没有被篡改
            ValidateIssuerSigningKey = true,

            // IssuerSigningKey：用于验证签名的密钥
            // 从配置文件读取AppSettings:Token的值作为密钥
            // Encoding.UTF8.GetBytes()：把字符串转换为字节数组
            // builder.Configuration.GetSection("AppSettings:Token").Value!
            // 这行代码从appsettings.json读取AppSettings下的Token值
            // 最后的!表示"这个值肯定不为null"
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8
                .GetBytes(builder.Configuration.GetSection("AppSettings:Token").Value!)),

            // ValidateIssuer：是否验证令牌的颁发者
            // false：不验证（简单项目可以这样，大型项目需要验证）
            ValidateIssuer = false,

            // ValidateAudience：是否验证令牌的接收者
            // false：不验证（简单项目可以这样）
            ValidateAudience = false,
            // 添加时钟偏移，防止时间不同步问题
            ClockSkew = TimeSpan.Zero
        };
    });

// 3. 添加授权服务（控制哪些API需要登录才能访问）
//AddAuthorization：启用授权功能
// 有了这个，我们可以在API上添加[Authorize]属性，要求用户登录
builder.Services.AddAuthorization();

// 4. 配置Swagger/OpenAPI（API文档工具）
// AddSwaggerGen：配置Swagger文档生成器
builder.Services.AddSwaggerGen(option =>
{
    // 配置Swagger文档的基本信息
    // SwaggerDoc：创建一个API文档，版本号为v1
    option.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "任务管理系统 API",
        Version = "v1",
        Description = "基于ASP.NET Core 8开发的任务管理系统，包含用户认证和任务管理功能。",
        Contact = new OpenApiContact
        {
            Name = "开发者",
            Email = "your-email@example.com"
        },
        License = new OpenApiLicense
        {
            Name = "MIT License"
        }
    });
    // 启用XML注释
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

    if (File.Exists(xmlPath))
    {
        option.IncludeXmlComments(xmlPath);
    }
    // 为所有模型属性添加示例（需要安装Swagger示例包）
    // c.ExampleFilters();

    // 按标签分组排序
    option.TagActionsBy(api => new[] { api.GroupName });
    option.DocInclusionPredicate((name, api) => true);

    // 优化泛型类型显示
    option.CustomSchemaIds(type =>
    {
        //if (type.IsGenericType)
        //{
        //    // 把 ApiResponse«LoginResponseData» 显示为更友好的名字
        //    var genericType = type.GetGenericTypeDefinition();
        //    if (genericType == typeof(ApiResponse<>))
        //    {
        //        var innerType = type.GetGenericArguments()[0];
        //        // 移除"Data"后缀
        //        var typeName = innerType.Name;
        //        if (typeName.EndsWith("Data"))
        //        {
        //            typeName = typeName.Substring(0, typeName.Length - 4);
        //        }
        //        return $"ApiResponseOf{typeName}";
        //    }
        //}
        if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(ApiResponse<>))
        {
            var innerType = type.GetGenericArguments()[0];
            // 简化为 AR_LoginResponse 格式
            return $"ApiResponse[{innerType.Name}]";
        }
        return type.Name;
    });

    // 配置Swagger如何识别JWT令牌
    // AddSecurityDefinition：定义安全方案
    option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        // In：令牌放在请求的哪个位置
        // ParameterLocation.Header：放在HTTP请求头中
        In = ParameterLocation.Header,

        // Description：在Swagger界面显示的描述文字
        Description = "请输入JWT Token，格式为：Bearer {你的Token}",

        // Name：HTTP头的名称
        // 通常用Authorization作为头名称
        Name = "Authorization",

        // Type：安全方案的类型
        // SecuritySchemeType.ApiKey：API密钥类型
        Type = SecuritySchemeType.ApiKey,

        // BearerFormat：令牌格式说明
        // JWT：表示这是JWT格式的令牌
        BearerFormat = "JWT",

        // Scheme：使用的认证方案
        // Bearer：Bearer方案（最常用的）
        Scheme = "Bearer"
    });

    // 配置哪些API需要安全认证
    // AddSecurityRequirement：添加安全要求
    option.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            // 引用的安全方案（就是上面定义的"Bearer"方案）
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,  // 引用类型是安全方案
                    Id = "Bearer"                        // 引用上面定义的Bearer方案
                }
            },
            // 需要的权限范围（这里为空数组，表示只需要认证，不需要特定权限）
            new string[]{}
        }
    });
});

// 添加HttpContextAccessor服务
builder.Services.AddHttpContextAccessor();

// 5. 添加控制器服务（让程序能够处理HTTP请求）
// AddControllers：添加MVC控制器服务
// 这是Web API的核心，有了这个才能写API接口
builder.Services.AddControllers();

//精简日志
builder.Logging.AddFilter("Microsoft", LogLevel.Warning);

// ======================= 第二部分：构建并配置应用 =======================

// 构建Web应用对象
// 这一步会把上面配置的所有服务组合起来，创建一个可运行的应用
var app = builder.Build();

// 1. 配置HTTP请求管道（请求从进入到响应的处理流程）

// 如果是开发环境，使用Swagger UI和开发者异常页面
if (app.Environment.IsDevelopment())
{
    // UseSwagger：启用Swagger中间件（生成API文档JSON）
    app.UseSwagger();

    // UseSwaggerUI：启用Swagger UI界面（可视化API文档）
    // 访问 https://localhost:xxxx/swagger 就能看到API文档
    app.UseSwaggerUI();
}

// 2. 启用HTTPS重定向（安全考虑）
// 把HTTP请求自动重定向到HTTPS
// UseHttpsRedirection：启用HTTPS重定向中间件
app.UseHttpsRedirection();

// 3. 启用认证中间件（重要！）
// 这个中间件会检查每个请求是否带有有效的JWT令牌
// UseAuthentication：必须在UseAuthorization之前调用
app.UseAuthentication();

// 4. 启用授权中间件
// 这个中间件会检查用户是否有权限访问某个API
// UseAuthorization：启用授权中间件
app.UseAuthorization();

// 5. 映射控制器路由
// 告诉程序："当有HTTP请求过来时，去找Controllers文件夹下的控制器处理"
// MapControllers：映射所有控制器的路由
app.MapControllers();
// ================ 自动创建数据库 ================
Console.WriteLine("🔧 正在检查数据库...");

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    try
    {
        // 检查是否已有数据库
        if (dbContext.Database.CanConnect())
        {
            Console.WriteLine("✅ 数据库已存在，跳过创建");
        }
        else
        {
            Console.WriteLine("📁 创建新数据库...");

            // 创建数据库和所有表
            dbContext.Database.EnsureCreated();

            Console.WriteLine("🎉 数据库创建成功！");
            Console.WriteLine("📊 已创建表：Users, TaskItems");
            Console.WriteLine("📍 文件位置: " + Directory.GetCurrentDirectory() + "\\taskmanagement.db");

            // 添加一条测试数据
            var testUser = new User
            {
                Username = "admin",
                Email = "admin@test.com",
                CreatedAt = DateTime.UtcNow
            };

            dbContext.Users.Add(testUser);
            dbContext.SaveChanges();

            Console.WriteLine("📝 已添加测试用户: admin");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ 数据库错误: {ex.Message}");
        Console.WriteLine("💡 提示: 尝试删除现有的 taskmanagement.db 文件后重试");
    }
}

Console.WriteLine("========================================");
// ================ 数据库创建结束 ================

#region 数据库链接验证
// ================ 数据库连接验证 ================
Console.WriteLine("🔍 开始数据库验证...");
Console.WriteLine($"📁 当前工作目录: {Directory.GetCurrentDirectory()}");

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    try
    {
        // 1. 检查数据库文件
        var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "taskmanagement.db");
        Console.WriteLine($"📄 数据库文件路径: {dbPath}");
        Console.WriteLine($"📊 文件是否存在: {File.Exists(dbPath)}");
        if (File.Exists(dbPath))
        {
            var fileInfo = new FileInfo(dbPath);
            Console.WriteLine($"📏 文件大小: {fileInfo.Length} 字节");
        }

        // 2. 测试数据库连接
        Console.WriteLine($"🔗 测试数据库连接...");
        var canConnect = dbContext.Database.CanConnect();
        Console.WriteLine($"✅ 数据库连接: {(canConnect ? "成功" : "失败")}");

        // 3. 检查表是否存在
        if (canConnect)
        {
            var usersCount = dbContext.Users.Count();
            var tasksCount = dbContext.TaskItems.Count();
            Console.WriteLine($"👤 Users表记录数: {usersCount}");
            Console.WriteLine($"📋 TaskItems表记录数: {tasksCount}");

            // 如果有数据，显示前几条
            if (usersCount > 0)
            {
                Console.WriteLine("📝 Users表数据:");
                foreach (var user in dbContext.Users.Take(5))
                {
                    Console.WriteLine($"  ID: {user.Id}, 用户名: {user.Username}, 邮箱: {user.Email}");
                }
            }

            if (tasksCount > 0)
            {
                Console.WriteLine("📝 TaskItems表数据:");
                foreach (var task in dbContext.TaskItems.Take(5))
                {
                    Console.WriteLine($"  ID: {task.Id}, 标题: {task.Title}, 用户ID: {task.UserId}");
                }
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ 数据库验证异常: {ex.Message}");
        Console.WriteLine($"📋 异常详情: {ex.StackTrace}");
    }
}
Console.WriteLine("========================================");
// ================ 验证结束 ================
#endregion


//部署
// 添加健康检查端点（Railway需要）
app.MapGet("/health", () => "OK");
app.MapGet("/", () => "Task Management API is running!");

// 6. 运行应用程序
// 这行代码会让程序开始监听HTTP请求（比如localhost:5000）
// 程序会一直运行，直到你停止它
app.Run();