using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ImageEditor.Core.Entities;
using ImageEditor.Core.Interfaces;

namespace ImageEditor.Core.Data
{
    // Зверніть увагу на IRepository<Project> (без змін тут, але інтерфейс змінився)
    public class ProjectRepository : IRepository<Project>
    {
        private readonly LocalDbContext _context;

        public ProjectRepository()
        {
            _context = new LocalDbContext();
            _context.Database.EnsureCreated();
        }

        public async Task AddAsync(Project entity)
        {
            await _context.Projects.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var p = await _context.Projects.FindAsync(id);
            if (p != null)
            {
                _context.Projects.Remove(p);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Project>> GetAllAsync()
        {
            return await _context.Projects.Include(p => p.Layers).ToListAsync();
        }

        // Змінюємо тип повернення на Task<Project?>
        public async Task<Project?> GetByIdAsync(int id)
        {
            return await _context.Projects
                .Include(p => p.Layers)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task UpdateAsync(Project entity)
        {
            _context.Projects.Update(entity);
            await _context.SaveChangesAsync();
        }
    }
}