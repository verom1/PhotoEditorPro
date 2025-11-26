using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Threading.Tasks;
using System;

namespace ImageEditor.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            // Створюємо папку для збереження, якщо немає
            var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "UploadedProjects");
            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            // Генеруємо ім'я файлу
            var fileName = $"project_{DateTime.Now.Ticks}{Path.GetExtension(file.FileName)}";
            var fullPath = Path.Combine(uploadPath, fileName);

            // Зберігаємо
            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return Ok(new { Message = "File uploaded successfully", Path = fullPath });
        }
        
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Server is running!");
        }
    }
}