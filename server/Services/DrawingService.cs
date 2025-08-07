using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using server.Models;
using System.Threading.Tasks;

namespace server.Services
{
    public class DrawingService
    {
        private readonly AppDbContext _context;

        public DrawingService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> SaveDrawingAsync(string drawingName, string commandsJson, int userId)
        {
            var newDrawing = new Drawing
            {
                Name = drawingName,
                CommandsJson = commandsJson,
                UserId = userId
            };

            await _context.Drawings.AddAsync(newDrawing);
            await _context.SaveChangesAsync();

            return newDrawing.Id;
        }

        public async Task<Drawing> GetDrawingByIdAsync(int drawingId)
        {
            return await _context.Drawings.FindAsync(drawingId);
        }

        internal async Task<IEnumerable<Drawing>> GetDrawingsByUserIdAsync(int userId)
        {
            var drawings = await _context.Drawings
               .Where(d => d.UserId == userId)
               .ToListAsync();

            return drawings;
        }
    }
}