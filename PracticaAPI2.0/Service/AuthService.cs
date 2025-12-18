using Microsoft.EntityFrameworkCore;
using PracticaAPI2._0.Data;
using PracticaAPI2._0.Models;
namespace PracticaAPI2._0.Service
{
    

    public class AuthService
    {
        private readonly AppDbContext _db;

        public AuthService(AppDbContext db)
        {
            _db = db;
        }

        public async Task Register(string login, string password, string role)
        {
            if (await _db.Users.AnyAsync(u => u.Login == login))
                throw new Exception("Пользователь уже существует");

            var user = new User
            {
                Login = login,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                Role = role
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();
        }

        public async Task<User> Login(string login, string password)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Login == login);
            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                throw new Exception("Неверный логин или пароль");

            return user;
        }
    }

}
