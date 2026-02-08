using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagementAPI.Data;
using TaskManagementAPI.Helpers;
using TaskManagementAPI.Models.Responses;
using TaskManagementAPI.Models.Responses.Auth;
using TaskManagementAPI.Models.Responses.Tasks;

namespace TaskManagementAPI.Controllers
{
    /// <summary>
    /// 用户个人资料控制器 - 需要登录才能访问
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]  // 这个特性表示所有接口都需要登录
    public class ProfileController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProfileController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 获取当前登录用户的个人信息
        /// </summary>
        [HttpGet("me")]
        [ProducesResponseType(typeof(ApiResponse<UserProfileResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetMyProfile()
        {
            try
            {
                // 从JWT令牌中获取当前用户ID
                var userId = JwtHelper.GetUserIdFromContext(HttpContext);
                if (userId == null)
                {
                    var errorResponse = ApiResponse<object>.Unauthorized(
                        "请先登录",
                        "/api/Profile/me"
                    );
                    return Unauthorized(errorResponse);
                }

                Console.WriteLine($"👤 获取用户资料，用户ID: {userId}");

                // 2. 查询用户信息
                var user = await _context.Users
                    .Include(u => u.Tasks)
                    .Where(u => u.Id == userId)
                    .Select(u => new
                    {
                        u.Id,
                        u.Username,
                        u.Email,
                        u.CreatedAt,
                        TaskCount = u.Tasks.Count,
                        CompletedTaskCount = u.Tasks.Count(t => t.IsCompleted),
                        PendingTaskCount = u.Tasks.Count(t => !t.IsCompleted)
                    })
                    .FirstOrDefaultAsync();

                if (user == null)
                {
                    var errorResponse = ApiResponse<object>.NotFound(
                        "用户不存在",
                        "/api/Profile/me"
                    );
                    return NotFound(errorResponse);
                }

                // 3. 创建响应数据
                var responseData = new UserProfileResponse
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    CreatedAt = user.CreatedAt,
                    TaskCount = user.TaskCount,
                    CompletedTaskCount = user.CompletedTaskCount,
                    PendingTaskCount = user.PendingTaskCount
                };

                // 4. 返回成功响应
                var successResponse = ApiResponse<UserProfileResponse>.Succeed(
                    responseData,
                    "获取用户资料成功",
                    "/api/Profile/me"
                );

                return Ok(successResponse);
            }
            catch (Exception ex)
            {
                var errorResponse = ApiResponse<object>.ServerError(
                    "获取用户资料失败",
                    "/api/Profile/me"
                );
                return StatusCode(500, errorResponse);
            }
        }

        /// <summary>
        /// 获取当前用户的所有任务
        /// </summary>
        [HttpGet("my-tasks")]
        [ProducesResponseType(typeof(ApiResponse<TaskListResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetMyTasks()
        {
            try
            {
                // 从JWT令牌中获取当前用户ID
                var userId = JwtHelper.GetUserIdFromContext(HttpContext);
                if (userId == null)
                {
                    var errorResponse = ApiResponse<object>.Unauthorized(
                        "请先登录",
                        "/api/Profile/my-tasks"
                    );
                    return Unauthorized(errorResponse);
                }

                Console.WriteLine($"📋 获取用户 {userId} 的任务列表");

                // 2. 查询用户的所有任务
                var tasks = await _context.TaskItems
                    .Where(t => t.UserId == userId)
                    .OrderByDescending(t => t.CreatedAt)
                    .ToListAsync();
                // 3. 创建任务列表响应数据
                var taskResponses = tasks.Select(t => new TaskResponse
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    IsCompleted = t.IsCompleted,
                    CreatedAt = t.CreatedAt,
                    DueDate = t.DueDate,
                    UserId = t.UserId
                }).ToList();

                var responseData = new TaskListResponse
                {
                    Total = tasks.Count,
                    Completed = tasks.Count(t => t.IsCompleted),
                    Pending = tasks.Count(t => !t.IsCompleted),
                    Overdue = tasks.Count(t => t.DueDate.HasValue && t.DueDate < DateTime.UtcNow && !t.IsCompleted),
                    Tasks = taskResponses
                };

                // 4. 返回成功响应
                var successResponse = ApiResponse<TaskListResponse>.Succeed(
                    responseData,
                    "获取任务列表成功",
                    "/api/Profile/my-tasks"
                );

                return Ok(successResponse);
            }
            catch (Exception ex)
            {
                var errorResponse = ApiResponse<object>.ServerError(
                    "获取任务列表失败",
                    "/api/Profile/my-tasks"
                );
                return StatusCode(500, errorResponse);
            }
        }
    }
}