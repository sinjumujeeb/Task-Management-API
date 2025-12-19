using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Domain.Model;

namespace TaskManagement.Domain.Interface
{
    public interface IUnitOfWork
    {
        public ITaskRepository TaskRepo { get; }
        public Task<int> SaveChangesAsync();
    }
}
