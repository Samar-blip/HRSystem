using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common
{
    public interface IFileService
    {
        Task<string> UploadFileAsync(IFormFile file, string folder);
        bool DeleteFile(string filePath);
    }

    public class FileService : IFileService
    {
        private readonly string _uploadPath;

        public FileService()
        {
            // 配置上传路径，可以从配置文件中读取
            _uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

            if (!Directory.Exists(_uploadPath))
            {
                Directory.CreateDirectory(_uploadPath);
            }
        }

        /// <summary>
        /// 上传文件
        /// </summary>
        public async Task<string> UploadFileAsync(IFormFile file, string folder)
        {
            if (file == null || file.Length == 0)
                return null;

            // 创建文件夹路径
            var folderPath = Path.Combine(_uploadPath, folder);
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // 生成唯一文件名
            var fileExtension = Path.GetExtension(file.FileName);
            var fileName = $"{Guid.NewGuid():N}{fileExtension}";
            var filePath = Path.Combine(folderPath, fileName);

            // 保存文件
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // 返回相对路径
            return $"/uploads/{folder}/{fileName}";
        }

        /// <summary>
        /// 删除文件
        /// </summary>
        public bool DeleteFile(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                return false;

            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", filePath.TrimStart('/'));

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
                return true;
            }

            return false;
        }
    }
}
