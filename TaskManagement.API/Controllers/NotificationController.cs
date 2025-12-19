using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Services.Interface;

namespace TaskManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        private readonly ITaskService _taskService;
        public NotificationController(ITaskService taskService)
        {
            _taskService = taskService;
        }

    }
}
