using Application.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{

    [Route("[controller]/[action]")]
    public class FileController : ControllerBase
    {
        private readonly IFileService _fileService;

        public FileController(IFileService fileService)
        {
            _fileService = fileService;
        }

        /// <summary>
        /// 上传照片
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> UploadPhoto(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest(new { code = 400, message = "请选择文件" });

                // 检查文件类型
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };
                var fileExtension = System.IO.Path.GetExtension(file.FileName).ToLower();

                if (!allowedExtensions.Contains(fileExtension))
                    return BadRequest(new { code = 400, message = "只支持图片文件（jpg、jpeg、png、gif、bmp）" });

                // 检查文件大小（限制为5MB）
                if (file.Length > 5 * 1024 * 1024)
                    return BadRequest(new { code = 400, message = "文件大小不能超过5MB" });

                // 生成唯一文件名
                var fileName = $"{Guid.NewGuid():N}{fileExtension}";

                // 物理保存路径
                var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "photos");
                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                var filePath = Path.Combine(uploadPath, fileName);

                // 保存文件
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // 返回URL路径
                var urlPath = $"/uploads/photos/{fileName}";

                return Ok(new
                {
                    code = 200,
                    data = urlPath,
                    message = "上传成功"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { code = 500, message = $"上传失败：{ex.Message}" });
            }
        }

        /// <summary>
        /// 上传附件（支持压缩包）
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> UploadAttachment(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest(new { code = 400, message = "请选择文件" });

                // 检查文件类型（文档文件 + 压缩包）
                var allowedExtensions = new[] {
                    ".doc", ".docx", ".pdf", ".xls", ".xlsx", ".txt",  // 文档
                    ".zip", ".rar", ".7z"  // 压缩包
                };
                var fileExtension = System.IO.Path.GetExtension(file.FileName).ToLower();

                if (!allowedExtensions.Contains(fileExtension))
                    return BadRequest(new { code = 400, message = "只支持文档文件（doc、docx、pdf、xls、xlsx、txt）和压缩包（zip、rar、7z）" });

                // 检查文件大小（限制为50MB，压缩包可能较大）
                if (file.Length > 50 * 1024 * 1024)
                    return BadRequest(new { code = 400, message = "文件大小不能超过50MB" });

                // 生成唯一文件名
                var fileName = $"{Guid.NewGuid():N}{fileExtension}";

                // 物理保存路径
                var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "attachments");
                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                var filePath = Path.Combine(uploadPath, fileName);

                // 保存文件
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // 返回URL路径
                var urlPath = $"/uploads/attachments/{fileName}";

                return Ok(new
                {
                    code = 200,
                    data = urlPath,
                    message = "上传成功"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { code = 500, message = $"上传失败：{ex.Message}" });
            }
        }

        /// <summary>
        /// 删除照片
        /// </summary>
        [HttpPost]
        public IActionResult DeletePhoto(string filePath)
        {
            try
            {
                var result = _fileService.DeleteFile(filePath);
                if (result)
                    return Ok(new { code = 200, message = "删除成功" });
                else
                    return BadRequest(new { code = 400, message = "删除失败，文件不存在" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { code = 500, message = $"删除失败：{ex.Message}" });
            }
        }

        /// <summary>
        /// 删除附件
        /// </summary>
        [HttpPost]
        public IActionResult DeleteAttachment(string filePath)
        {
            try
            {
                if (string.IsNullOrEmpty(filePath))
                    return BadRequest(new { code = 400, message = "文件路径不能为空" });

                string fullPath;

                // 判断传入的是完整路径还是文件名
                if (filePath.Contains("/"))
                {
                    // 如果是完整路径，提取文件名
                    var fileName = Path.GetFileName(filePath);
                    fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "attachments", fileName);
                }
                else
                {
                    // 直接是文件名
                    fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "attachments", filePath);
                }

                Console.WriteLine($"尝试删除文件: {fullPath}");

                if (System.IO.File.Exists(fullPath))
                {
                    System.IO.File.Delete(fullPath);
                    return Ok(new { code = 200, message = "删除成功" });
                }
                else
                {
                    return BadRequest(new { code = 400, message = "文件不存在" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { code = 500, message = $"删除失败：{ex.Message}" });
            }
        }
    }
}