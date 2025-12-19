using Microsoft.AspNetCore.Authentication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Application.Models;
using TaskManagement.Domain.Interface;

namespace TaskManagement.Repository
{
    public class TaskRepository :GenericRepository<TaskItem>, ITaskRepository
    {
        public TaskRepository(TaskDbContext context) : base(context)
        {

        }

        public Task<Domain.Model.TaskItem> AddAsync(Domain.Model.TaskItem entity)
        {
            throw new NotImplementedException();
        }

        public Domain.Model.TaskItem Edit(Domain.Model.TaskItem entity)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Domain.Model.TaskItem>> FindAsync(Expression<Func<Domain.Model.TaskItem, bool>> predicate)
        {
            throw new NotImplementedException();
        }

        public Domain.Model.TaskItem Remove(Domain.Model.TaskItem entity)
        {
            throw new NotImplementedException();
        }

        Task<IEnumerable<Domain.Model.TaskItem>> IGenericRepository<Domain.Model.TaskItem>.GetAllAsync()
        {
            throw new NotImplementedException();
        }

        Task<Domain.Model.TaskItem> IGenericRepository<Domain.Model.TaskItem>.GetAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
