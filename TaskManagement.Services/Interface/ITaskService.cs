using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Domain.DTO;
using TaskManagement.Domain.Model;

namespace TaskManagement.Services.Interface
{
    public interface ITaskService
    {
        public Task<IEnumerable<TaskItemDTO>> GetAllTasks();
            public Task<TaskItemDTO> GetByTaskId(int id);
            public Task<TaskItemDTO> AddTask(TaskItemDTO taskDTO);
            public Task<TaskItemDTO> UpdateTask(int id, TaskItemDTO taskDTO);
            public Task<TaskItemDTO> DeleteTask(int id);
        }
    }

