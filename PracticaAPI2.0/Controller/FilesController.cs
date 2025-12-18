using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PracticaAPI2._0.Models;
using PracticaAPI2._0.Service;
using System.Security.Claims;

namespace PracticaAPI2._0.Controller
{
    [ApiController]
    [Route("api/files")]
    [Authorize]
    public class FilesController : ControllerBase
    {
        private readonly FileService _files;

        public FilesController(FileService files)
        {
            _files = files;
        }

        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Upload([FromForm] FileUploadRequest request)
        {
            var userId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            await _files.Upload(userId, request.File);
            return Ok("Файл загружен");
        }
        [HttpGet("download/{id}")]
        public async Task<IActionResult> Download(int id)
        {
            var userId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var result = await _files.Download(userId, id);

            return File(
                result.content,
                "application/octet-stream",
                result.fileName);
        }

    }



}
