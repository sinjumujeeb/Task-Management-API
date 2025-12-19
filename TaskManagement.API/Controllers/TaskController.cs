using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Domain.DTO;
using TaskManagement.Domain.Model;
using TaskManagement.Services.Interface;
using TaskManagement.Services.Services;

namespace TaskManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {

        private readonly ITaskService _taskService;
        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        // GET: api/<TaskController>
        [HttpGet]
        public async Task<IEnumerable<TaskItemDTO>> Get()
        {
            var list = await _taskService.GetAllTasks();
            return list;
        }

        // GET api/<TaskController>/5
        [HttpGet("{id}")]
        public async Task<TaskItemDTO> Get(int id)
        {
            var item = await _taskService.GetByTaskId(id);
            return item;
        }

        // POST api/<TaskController>
        [HttpPost]
        public async Task<TaskItemDTO> Post([FromBody] TaskItemDTO taskDTO)
        {
            var item = await _taskService.AddTask(taskDTO);
            return item;
        }

        // PUT api/<TaskController>/5
        [HttpPut("{id}")]
        public async Task<TaskItemDTO> Put(int id, [FromBody] TaskItemDTO taskDTO)
        {
            var item = await _taskService.UpdateTask(id, taskDTO);
            return item;
        }

        // DELETE api/<TasksController>/5
        [HttpDelete("{id}")]
        public async Task<TaskItemDTO> Delete(int id)
        {
            var item = await _taskService.DeleteTask(id);
            return item;
        }
    }
}
