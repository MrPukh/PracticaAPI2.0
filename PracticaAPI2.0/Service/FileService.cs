using Microsoft.EntityFrameworkCore;
using PracticaAPI2._0.Data;
using PracticaAPI2._0.Models;

namespace PracticaAPI2._0.Service
{
    

    public class FileService
    {
        private readonly AppDbContext _db;
        private readonly HashService _hash;

        public FileService(AppDbContext db, HashService hash)
        {
            _db = db;
            _hash = hash;
        }

        public async Task Upload(int userId, IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new Exception("Файл не выбран");

            using var stream = file.OpenReadStream();
            var hash = _hash.ComputeHash(stream);

            if (await _db.Files.AnyAsync(f => f.UserId == userId && f.Hash == hash))
                throw new Exception("Файл уже загружен");

            var storedName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var path = Path.Combine("uploads", storedName);

            using var fs = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(fs);

            _db.Files.Add(new StoredFile
            {
                UserId = userId,
                OriginalFileName = file.FileName,
                StoredFileName = storedName,
                Hash = hash,
                FileSize = file.Length
            });

            _db.Logs.Add(new ActivityLog
            {
                UserId = userId,
                Action = "Upload"
            });

            await _db.SaveChangesAsync();
        }

        public async Task<(byte[] content, string fileName)> Download(int userId, int fileId)
        {
            var file = await _db.Files
                .FirstOrDefaultAsync(f => f.Id == fileId && f.UserId == userId);

            if (file == null)
                throw new Exception("Файл не найден");

            var path = Path.Combine("uploads", file.StoredFileName);

            if (!System.IO.File.Exists(path))
                throw new Exception("Файл отсутствует на сервере");

            var bytes = await System.IO.File.ReadAllBytesAsync(path);
            return (bytes, file.OriginalFileName);
        }

    }

}
