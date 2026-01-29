using TaskManagementAPI.Data;
using TaskManagementAPI.Repositories.Interfaces;

namespace TaskManagementAPI.Repositories.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IUserRepository? _users;
        private IProjectRepository? _projects;
        private ITaskRepository? _tasks;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        public IUserRepository Users => 
            _users ??= new UserRepository(_context);

        public IProjectRepository Projects => 
            _projects ??= new ProjectRepository(_context);

        public ITaskRepository Tasks => 
            _tasks ??= new TaskRepository(_context);

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
