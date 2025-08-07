using Microsoft.EntityFrameworkCore;
using server.Models;
using System.Threading.Tasks;

namespace server.Services
{
    public class UserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User> CreateUserAsync(string fullName)
        {
            var newUser = new User
            {
                FullName = fullName
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();
            return newUser;
        }

        public async Task<User> GetUserByIdAsync(int userId)
        {
            return await _context.Users.FindAsync(userId);
        }

        public async Task<User?> GetUserByFullNameAsync(string fullName)
        {
            // חיפוש המשתמש בטבלת Users לפי השדה FullName
            return await _context.Users.FirstOrDefaultAsync(u => u.FullName == fullName);
        }

    }
}