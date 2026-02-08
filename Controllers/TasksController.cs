using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagementAPI.Data;
using TaskManagementAPI.Models;
using TaskManagementAPI.Helpers;
using TaskManagementAPI.Models.Responses;
using TaskManagementAPI.Models.Responses.Tasks;

namespace TaskManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TasksController(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// 获取当前用户的所有任务
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<TaskListResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetMyTasks()
        {
            try
            {
                var userId = JwtHelper.GetUserIdFromContext(_httpContextAccessor.HttpContext);
                if (userId == null)
                {
                    var errorResponse = ApiResponse<object>.Unauthorized(
                        "请先登录",
                        "/api/Tasks"
                    );
                    return Unauthorized(errorResponse);
                }

                var tasks = await _context.TaskItems
                    .Where(t => t.UserId == userId)
                    .OrderByDescending(t => t.CreatedAt)
                    .ToListAsync();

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

                var successResponse = ApiResponse<TaskListResponse>.Succeed(
                    responseData,
                    "获取任务列表成功",
                    "/api/Tasks"
                );

                return Ok(successResponse);
            }
            catch (Exception ex)
            {
                var errorResponse = ApiResponse<object>.ServerError(
                    "获取任务失败",
                    "/api/Tasks"
                );
                return StatusCode(500, errorResponse);
            }
        }

        /// <summary>
        /// 根据ID获取单个任务
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<TaskResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetTaskById(int id)
        {
            try
            {
                var userId = JwtHelper.GetUserIdFromContext(_httpContextAccessor.HttpContext);
                if (userId == null)
                {
                    var errorResponse = ApiResponse<object>.Unauthorized(
                        "请先登录",
                        $"/api/Tasks/{id}"
                    );
                    return Unauthorized(errorResponse);
                }

                var task = await _context.TaskItems
                    .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

                if (task == null)
                {
                    var errorResponse = ApiResponse<object>.NotFound(
                        "任务不存在或无权限访问",
                        $"/api/Tasks/{id}"
                    );
                    return NotFound(errorResponse);
                }

                var responseData = new TaskResponse
                {
                    Id = task.Id,
                    Title = task.Title,
                    Description = task.Description,
                    IsCompleted = task.IsCompleted,
                    CreatedAt = task.CreatedAt,
                    DueDate = task.DueDate,
                    UserId = task.UserId
                };

                var successResponse = ApiResponse<TaskResponse>.Succeed(
                    responseData,
                    "获取任务成功",
                    $"/api/Tasks/{id}"
                );

                return Ok(successResponse);
            }
            catch (Exception ex)
            {
                var errorResponse = ApiResponse<object>.ServerError(
                    "获取任务失败",
                    $"/api/Tasks/{id}"
                );
                return StatusCode(500, errorResponse);
            }
        }

        /// <summary>
        /// 创建新任务
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<TaskCreateResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateTask([FromBody] CreateTaskRequest request)
        {
            try
            {
                // 验证输入
                if (string.IsNullOrWhiteSpace(request.Title))
                {
                    var errorResponse = ApiResponse<object>.BadRequest(
                        "任务标题不能为空",
                        "/api/Tasks"
                    );
                    return BadRequest(errorResponse);
                }

                var userId = JwtHelper.GetUserIdFromContext(_httpContextAccessor.HttpContext);
                if (userId == null)
                {
                    var errorResponse = ApiResponse<object>.Unauthorized(
                        "请先登录",
                        "/api/Tasks"
                    );
                    return Unauthorized(errorResponse);
                }

                // 创建任务
                var task = new TaskItem
                {
                    Title = request.Title,
                    Description = request.Description,
                    DueDate = request.DueDate,
                    UserId = userId.Value,
                    CreatedAt = DateTime.UtcNow,
                    IsCompleted = false
                };

                _context.TaskItems.Add(task);
                await _context.SaveChangesAsync();

                // 创建响应数据
                var responseData = new TaskCreateResponse
                {
                    TaskId = task.Id,
                    Title = task.Title,
                    UserId = task.UserId,
                    CreatedAt = task.CreatedAt
                };

                var successResponse = ApiResponse<TaskCreateResponse>.Created(
                    responseData,
                    "任务创建成功",
                    "/api/Tasks"
                );

                return StatusCode(201, successResponse);
            }
            catch (Exception ex)
            {
                var errorResponse = ApiResponse<object>.ServerError(
                    "创建任务失败",
                    "/api/Tasks"
                );
                return StatusCode(500, errorResponse);
            }
        }

        /// <summary>
        /// 更新任务
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<TaskResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateTask(int id, [FromBody] UpdateTaskRequest request)
        {
            try
            {
                var userId = JwtHelper.GetUserIdFromContext(_httpContextAccessor.HttpContext);
                if (userId == null)
                {
                    var errorResponse = ApiResponse<object>.Unauthorized(
                        "请先登录",
                        $"/api/Tasks/{id}"
                    );
                    return Unauthorized(errorResponse);
                }

                var task = await _context.TaskItems
                    .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

                if (task == null)
                {
                    var errorResponse = ApiResponse<object>.NotFound(
                        "任务不存在或无权限修改",
                        $"/api/Tasks/{id}"
                    );
                    return NotFound(errorResponse);
                }

                // 更新字段
                if (!string.IsNullOrWhiteSpace(request.Title))
                    task.Title = request.Title;

                if (request.Description != null)
                    task.Description = request.Description;

                if (request.DueDate.HasValue)
                    task.DueDate = request.DueDate;

                if (request.IsCompleted.HasValue)
                    task.IsCompleted = request.IsCompleted.Value;

                task.CreatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                // 返回更新后的任务
                var responseData = new TaskResponse
                {
                    Id = task.Id,
                    Title = task.Title,
                    Description = task.Description,
                    IsCompleted = task.IsCompleted,
                    CreatedAt = task.CreatedAt,
                    DueDate = task.DueDate,
                    UserId = task.UserId
                };

                var successResponse = ApiResponse<TaskResponse>.Succeed(
                    responseData,
                    "任务更新成功",
                    $"/api/Tasks/{id}"
                );

                return Ok(successResponse);
            }
            catch (Exception ex)
            {
                var errorResponse = ApiResponse<object>.ServerError(
                    "更新任务失败",
                    $"/api/Tasks/{id}"
                );
                return StatusCode(500, errorResponse);
            }
        }

        /// <summary>
        /// 切换任务完成状态
        /// </summary>
        [HttpPatch("{id}/toggle")]
        [ProducesResponseType(typeof(ApiResponse<TaskResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ToggleTaskCompletion(int id)
        {
            try
            {
                var userId = JwtHelper.GetUserIdFromContext(_httpContextAccessor.HttpContext);
                if (userId == null)
                {
                    var errorResponse = ApiResponse<object>.Unauthorized(
                        "请先登录",
                        $"/api/Tasks/{id}/toggle"
                    );
                    return Unauthorized(errorResponse);
                }

                var task = await _context.TaskItems
                    .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

                if (task == null)
                {
                    var errorResponse = ApiResponse<object>.NotFound(
                        "任务不存在或无权限操作",
                        $"/api/Tasks/{id}/toggle"
                    );
                    return NotFound(errorResponse);
                }

                task.IsCompleted = !task.IsCompleted;
                await _context.SaveChangesAsync();

                var responseData = new TaskResponse
                {
                    Id = task.Id,
                    Title = task.Title,
                    Description = task.Description,
                    IsCompleted = task.IsCompleted,
                    CreatedAt = task.CreatedAt,
                    DueDate = task.DueDate,
                    UserId = task.UserId
                };

                var successResponse = ApiResponse<TaskResponse>.Succeed(
                    responseData,
                    $"任务已标记为{(task.IsCompleted ? "完成" : "未完成")}",
                    $"/api/Tasks/{id}/toggle"
                );

                return Ok(successResponse);
            }
            catch (Exception ex)
            {
                var errorResponse = ApiResponse<object>.ServerError(
                    "操作失败",
                    $"/api/Tasks/{id}/toggle"
                );
                return StatusCode(500, errorResponse);
            }
        }

        /// <summary>
        /// 删除任务
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteTask(int id)
        {
            try
            {
                var userId = JwtHelper.GetUserIdFromContext(_httpContextAccessor.HttpContext);
                if (userId == null)
                {
                    var errorResponse = ApiResponse<object>.Unauthorized(
                        "请先登录",
                        $"/api/Tasks/{id}"
                    );
                    return Unauthorized(errorResponse);
                }

                var task = await _context.TaskItems
                    .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

                if (task == null)
                {
                    var errorResponse = ApiResponse<object>.NotFound(
                        "任务不存在或无权限删除",
                        $"/api/Tasks/{id}"
                    );
                    return NotFound(errorResponse);
                }

                _context.TaskItems.Remove(task);
                await _context.SaveChangesAsync();

                var successResponse = ApiResponse<object>.Succeed(
                    new { deletedTaskId = id },
                    "任务删除成功",
                    $"/api/Tasks/{id}"
                );

                return Ok(successResponse);
            }
            catch (Exception ex)
            {
                var errorResponse = ApiResponse<object>.ServerError(
                    "删除任务失败",
                    $"/api/Tasks/{id}"
                );
                return StatusCode(500, errorResponse);
            }
        }
    }

    // 请求模型
    public class CreateTaskRequest
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }
    }

    public class UpdateTaskRequest
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }
        public bool? IsCompleted { get; set; }
    }
}