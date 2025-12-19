using Microsoft.AspNetCore.Authentication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Domain.Interface;
using TaskManagement.Domain.Model;

namespace TaskManagement.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly TaskDbContext _context;

        public ITaskRepository TaskRepo { get; private set; }
        public UnitOfWork(TaskDbContext context)
        {
            _context = context;
            TaskRepo = new TaskRepository(_context);
        }

        public async Task<int> SaveChangesAsync()
        {
            int rowsaffected = await _context.SaveChangesAsync();
            return rowsaffected;
        }

    }
}
