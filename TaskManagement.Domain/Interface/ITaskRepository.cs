using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Domain.DTO;
using TaskManagement.Domain.Model;

namespace TaskManagement.Domain.Interface
{
    public interface ITaskRepository : IGenericRepository<TaskItem>
        {

        }
}

