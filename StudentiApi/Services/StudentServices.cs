using Azure;
using Microsoft.EntityFrameworkCore;
using StudentiApi.Models.Entity;


namespace StudentiApi.Services
{
    public class StudentServices
    {
        private readonly ApplicationDbContext _context;

        public StudentServices(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<Student>> GetsAsNoTracking()
        {
            // get async all tags without tracking
            return await this._context.Student.AsNoTracking().ToListAsync();
        }
        public async Task<Student> GetByIdAsNoTracking(Guid Id)
        {
            // get tag async by id
            return await this._context.Student.AsNoTracking().FirstOrDefaultAsync(t => t.Id == Id);
        }
        public async Task<bool> Create(Student student)
        {
            await this._context.Student.AddAsync(student);
            return await this._context.SaveChangesAsync() > 0;
        }
    }
}
