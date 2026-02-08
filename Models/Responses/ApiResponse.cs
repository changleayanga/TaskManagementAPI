using System.Text.Json.Serialization;

namespace TaskManagementAPI.Models.Responses
{
    /// <summary>
    /// 统一的API响应模型 - 所有API响应都使用这个格式
    /// </summary>
    /// <typeparam name="T">响应数据的类型</typeparam>
    public class ApiResponse<T>
    {
        /// <summary>
        /// 请求是否成功
        /// </summary>
        /// <example>true</example>
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        /// <summary>
        /// HTTP状态码
        /// </summary>
        /// <example>200</example>
        [JsonPropertyName("code")]
        public int Code { get; set; }

        /// <summary>
        /// 给用户看的消息
        /// </summary>
        /// <example>操作成功</example>
        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// 返回的数据（成功时有值）
        /// </summary>
        [JsonPropertyName("data")]
        public T? Data { get; set; }

        /// <summary>
        /// 服务器处理请求的时间戳
        /// </summary>
        /// <example>2024-03-15T08:00:00Z</example>
        [JsonPropertyName("timestamp")]
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// 请求路径（可选，用于调试）
        /// </summary>
        [JsonPropertyName("path")]
        public string? Path { get; set; }

        // ================ 构造函数（新增） ================

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public ApiResponse()
        {
            Timestamp = DateTime.UtcNow;
        }

        /// <summary>
        /// 带参数的构造函数
        /// </summary>
        public ApiResponse(bool success, int code, string message, T? data, string? path = null)
        {
            Success = success;
            Code = code;
            Message = message;
            Data = data;
            Path = path;
            Timestamp = DateTime.UtcNow;
        }

        // ================ 成功响应的工厂方法 ================

        /// <summary>
        /// 创建成功响应（200 OK）
        /// </summary>
        public static ApiResponse<T> Succeed(T data, string message = "操作成功", string? path = null)
        {
            return new ApiResponse<T>
            {
                Success = true,
                Code = 200,
                Message = message,
                Data = data,
                Path = path,
                Timestamp = DateTime.UtcNow
            };
        }

        /// <summary>
        /// 创建创建成功响应（201 Created）
        /// </summary>
        public static ApiResponse<T> Created(T data, string message = "创建成功", string? path = null)
        {
            return new ApiResponse<T>
            {
                Success = true,
                Code = 201,
                Message = message,
                Data = data,
                Path = path,
                Timestamp = DateTime.UtcNow
            };
        }

        /// <summary>
        /// 创建无内容响应（204 No Content）
        /// </summary>
        public static ApiResponse<object> NoContent(string message = "操作成功", string? path = null)
        {
            return new ApiResponse<object>
            {
                Success = true,
                Code = 204,
                Message = message,
                Data = null,
                Path = path,
                Timestamp = DateTime.UtcNow
            };
        }

        // ================ 错误响应的工厂方法 ================

        /// <summary>
        /// 创建错误响应（400 Bad Request）
        /// </summary>
        public static ApiResponse<object> BadRequest(string message = "请求参数错误", string? path = null)
        {
            return new ApiResponse<object>
            {
                Success = false,
                Code = 400,
                Message = message,
                Data = null,
                Path = path,
                Timestamp = DateTime.UtcNow
            };
        }

        /// <summary>
        /// 创建未授权响应（401 Unauthorized）
        /// </summary>
        public static ApiResponse<object> Unauthorized(string message = "请先登录", string? path = null)
        {
            return new ApiResponse<object>
            {
                Success = false,
                Code = 401,
                Message = message,
                Data = null,
                Path = path,
                Timestamp = DateTime.UtcNow
            };
        }

        /// <summary>
        /// 创建禁止访问响应（403 Forbidden）
        /// </summary>
        public static ApiResponse<object> Forbidden(string message = "没有权限访问", string? path = null)
        {
            return new ApiResponse<object>
            {
                Success = false,
                Code = 403,
                Message = message,
                Data = null,
                Path = path,
                Timestamp = DateTime.UtcNow
            };
        }

        /// <summary>
        /// 创建未找到响应（404 Not Found）
        /// </summary>
        public static ApiResponse<object> NotFound(string message = "资源不存在", string? path = null)
        {
            return new ApiResponse<object>
            {
                Success = false,
                Code = 404,
                Message = message,
                Data = null,
                Path = path,
                Timestamp = DateTime.UtcNow
            };
        }

        /// <summary>
        /// 创建服务器错误响应（500 Internal Server Error）
        /// </summary>
        public static ApiResponse<object> ServerError(string message = "服务器内部错误", string? path = null)
        {
            return new ApiResponse<object>
            {
                Success = false,
                Code = 500,
                Message = message,
                Data = null,
                Path = path,
                Timestamp = DateTime.UtcNow
            };
        }

        /// <summary>
        /// 创建验证错误响应（422 Unprocessable Entity）
        /// </summary>
        public static ApiResponse<object> ValidationError(string message = "数据验证失败", string? path = null)
        {
            return new ApiResponse<object>
            {
                Success = false,
                Code = 422,
                Message = message,
                Data = null,
                Path = path,
                Timestamp = DateTime.UtcNow
            };
        }
    }
}