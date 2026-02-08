// 引入命名空间
// System.ComponentModel.DataAnnotations：提供数据验证相关功能
using System.ComponentModel.DataAnnotations;
// 引入控制器中的请求模型，用于验证
using TaskManagementAPI.Controllers;

// 命名空间：TaskManagementAPI.Validators
// 将所有验证器类放在这个分类下
namespace TaskManagementAPI.Validators
{
    /// <summary>
    /// 任务验证器 - 专门验证任务相关数据的正确性
    /// 静态类：不需要创建对象，直接通过类名调用方法
    /// </summary>
    public static class TaskValidator
    {
        /// <summary>
        /// 验证创建任务请求的数据是否合法
        /// </summary>
        /// <param name="request">创建任务的请求数据</param>
        /// <returns>
        /// ValidationResult.Success：验证通过
        /// ValidationResult：验证失败，包含错误信息
        /// </returns>
        public static ValidationResult ValidateCreateTask(CreateTaskRequest request)
        {
            // 1. 验证任务标题是否为空或空白
            // string.IsNullOrWhiteSpace：检查字符串是否为null、空字符串或只包含空白字符
            if (string.IsNullOrWhiteSpace(request.Title))
            {
                // 返回验证失败结果，包含错误信息
                return new ValidationResult("任务标题不能为空");
            }

            // 2. 验证任务标题长度是否超过限制
            // 数据库中的Title字段通常有长度限制，这里限制为200字符
            if (request.Title.Length > 200)
            {
                return new ValidationResult("任务标题不能超过200个字符");
            }

            // 3. 验证任务描述长度（如果提供了描述）
            // request.Description?：使用空条件运算符，如果Description为null则不检查
            if (request.Description?.Length > 1000)
            {
                return new ValidationResult("任务描述不能超过1000个字符");
            }

            // 4. 验证截止时间是否合理
            // request.DueDate.HasValue：检查DueDate是否有值（不是null）
            // request.DueDate < DateTime.UtcNow：检查截止时间是否早于当前时间
            if (request.DueDate.HasValue && request.DueDate < DateTime.UtcNow)
            {
                return new ValidationResult("截止时间不能是过去的时间");
            }

            // 5. 所有验证都通过，返回成功结果
            return ValidationResult.Success;
            // ValidationResult.Success是一个静态属性，表示验证成功
        }

        /// <summary>
        /// 验证更新任务请求的数据是否合法
        /// </summary>
        /// <param name="request">更新任务的请求数据</param>
        /// <returns>验证结果</returns>
        public static ValidationResult ValidateUpdateTask(UpdateTaskRequest request)
        {
            // 1. 验证标题（如果提供了标题）
            // 注意：更新时Title是可选的，所以只有当提供了Title时才验证
            if (request.Title != null)
            {
                // 检查Title是否为空字符串（只包含空白字符）
                if (string.IsNullOrWhiteSpace(request.Title))
                {
                    return new ValidationResult("任务标题不能为空");
                }

                // 检查Title长度
                if (request.Title.Length > 200)
                {
                    return new ValidationResult("任务标题不能超过200个字符");
                }
            }

            // 2. 验证描述长度（如果提供了描述）
            if (request.Description?.Length > 1000)
            {
                return new ValidationResult("任务描述不能超过1000个字符");
            }

            // 3. 验证截止时间（如果提供了截止时间）
            if (request.DueDate.HasValue && request.DueDate < DateTime.UtcNow)
            {
                return new ValidationResult("截止时间不能是过去的时间");
            }

            // 所有验证通过
            return ValidationResult.Success;
        }
    }
}