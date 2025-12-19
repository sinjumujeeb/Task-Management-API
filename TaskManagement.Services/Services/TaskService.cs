using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Domain.DTO;
using TaskManagement.Domain.Interface;
using TaskManagement.Domain.Model;
using TaskManagement.Services.Interface;

namespace TaskManagement.Services.Services
{
    public class TaskService : ITaskService
    {
        private readonly IUnitOfWork _unitOfWork;
        public TaskService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

            public async Task<TaskItemDTO> AddTask(TaskItemDTO taskDTO)
            {
                try
                {
                    var ItemFromFrontEnd = new TaskItem
                    {
                        Id = taskDTO.Id,
                        Title = taskDTO.Title,
                        Description = taskDTO.Description,
                        CreatedDate = taskDTO.CreatedDate,
                        DueDate = taskDTO.DueDate,
                        AssignedTo = taskDTO.AssignedTo                       
                    };
                    var AddedTask = await _unitOfWork.TaskRepo.AddAsync(ItemFromFrontEnd);
                    await _unitOfWork.SaveChangesAsync();

                    var ItemToFrontEnd = new TaskItemDTO
                    {
                        Id = AddedTask.Id,
                        Title = AddedTask.Title,
                        Description = AddedTask.Description,
                        CreatedDate = AddedTask.CreatedDate,
                        DueDate = AddedTask.DueDate,
                        AssignedTo = AddedTask.AssignedTo
                    };
                    return ItemToFrontEnd;
                }
                catch (Exception ex)
                {
                    return taskDTO;
                }
            }


        public async Task<TaskItemDTO> DeleteTask(int id)
            {
                var ItemToBeDeleted = await _unitOfWork.TaskRepo.GetAsync(id);
                if (ItemToBeDeleted == null)
                    return null;
                else
                {
                    var deletedItem = _unitOfWork.TaskRepo.Remove(ItemToBeDeleted);
                    await _unitOfWork.SaveChangesAsync();

                    var ItemToFrontEnd = new TaskItemDTO
                    {
                        Id = deletedItem.Id,
                        Title = deletedItem.Title,
                        Description = deletedItem.Description,
                        CreatedDate = deletedItem.CreatedDate,
                        DueDate = deletedItem.DueDate,
                        AssignedTo = deletedItem.AssignedTo
                       };
                    return ItemToFrontEnd;
                }
            }

            public async Task<IEnumerable<TaskItemDTO>> GetAllTasks()
            {
                var list = await _unitOfWork.TaskRepo.GetAllAsync();

                var userDtoList = list.Select(x => new TaskItemDTO
                {
                    Id = x.Id,
                    Title = x.Title,
                    Description = x.Description,
                    CreatedDate = x.CreatedDate,
                    DueDate = x.DueDate,                   
                    AssignedTo = x.AssignedTo
                });
                return userDtoList;
            }

            public async Task<TaskItemDTO> GetByTaskId(int id)
            {
                var item = await _unitOfWork.TaskRepo.GetAsync(id);
                if (item == null)
                    return null;
                else
                {
                    var ItemToFrontEnd = new TaskItemDTO
                    {
                        Id = item.Id,
                        Title = item.Title,
                        Description = item.Description,
                        CreatedDate = item.CreatedDate,
                        DueDate = item.DueDate,
                        AssignedTo = item.AssignedTo
                    };
                    return ItemToFrontEnd;
                }
            }

            public async Task<TaskItemDTO> UpdateTask(int id, TaskItemDTO taskDTO)
                {
            var itemToBeUpdated = await _unitOfWork.TaskRepo.GetAsync(id);
            if (itemToBeUpdated == null)
                return null;
            else
            {
                itemToBeUpdated.Id = taskDTO.Id;
                itemToBeUpdated.Title = taskDTO.Title;
                itemToBeUpdated.Description = taskDTO.Description;
                itemToBeUpdated.CreatedDate = taskDTO.CreatedDate;
                itemToBeUpdated.DueDate = taskDTO.DueDate;
                itemToBeUpdated.AssignedTo = taskDTO.AssignedTo;

                var UpdatedItem = _unitOfWork.TaskRepo.Edit(itemToBeUpdated);
                await _unitOfWork.SaveChangesAsync();

                var ItemToFrontEnd = new TaskItemDTO
                {
                    Id = UpdatedItem.Id,
                    Title = UpdatedItem.Title,
                    Description = UpdatedItem.Description,
                    CreatedDate = UpdatedItem.CreatedDate,
                    DueDate = UpdatedItem.DueDate,                  
                    AssignedTo = UpdatedItem.AssignedTo
                };
                return ItemToFrontEnd;
            }
        }
    }
}
