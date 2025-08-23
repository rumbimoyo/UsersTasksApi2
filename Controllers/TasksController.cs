using Microsoft.AspNetCore.Mvc;
using UsersTasksAPI.Models;
using UsersTasksAPI.Repositories;


namespace UsersTasksAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskRepository _taskRepository;

        public TasksController(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        
        [HttpGet]
        public async Task<ActionResult<List<UserTask>>> GetAllTasks()
        {
            var tasks = await _taskRepository.GetAllTasks();
            return Ok(tasks);
        }

        
        [HttpGet("{title}")]
        public async Task<ActionResult<UserTask>> GetTaskByTitle(string title)
        {
            var task = await _taskRepository.GetTaskByTitle(title);
            if (task == null)
                return NotFound();

            return Ok(task);
        }

        
        [HttpPost]
        public async Task<ActionResult<UserTask>> AddNewTask(UserTask newTask)
        {
            var success = await _taskRepository.AddNewTask(newTask);
            if (!success)
                return BadRequest();

            return CreatedAtAction(nameof(GetTaskByTitle), new { title = newTask.Title }, newTask);
        }

        
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, UserTask updatedTask)
        {
            var success = await _taskRepository.UpdateTask(id, updatedTask);
            if (!success)
                return NotFound();

            return NoContent();
        }

        
        [HttpDelete("{title}")]
        public async Task<IActionResult> DeleteTaskByTitle(string title)
        {
            var success = await _taskRepository.DeleteTaskByTitle(title);
            if (!success)
                return NotFound();

            return NoContent();
        }

        
        [HttpGet("filter")]
        public async Task<IActionResult> FilterTasks([FromQuery] string keyword)
        {
            var tasks = await _taskRepository.FilterTasks(keyword);
            return Ok(tasks);
        }

        
        [HttpGet("expired")]
        public async Task<IActionResult> GetExpiredTasks()
        {
            var tasks = await _taskRepository.GetExpiredTasks();
            return Ok(tasks);
        }

        
        [HttpGet("active")]
        public async Task<IActionResult> GetActiveTasks()
        {
            var tasks = await _taskRepository.GetActiveTasks();
            return Ok(tasks);
        }

        
        [HttpGet("bydate")]
        public async Task<IActionResult> GetTasksByDueDate([FromQuery] DateTime date)
        {
            var tasks = await _taskRepository.GetTasksByDueDate(date);
            return Ok(tasks);
        }

        
        [HttpGet("byuser/{userId}")]
        public async Task<IActionResult> GetTasksByUser(int userId)
        {
            var tasks = await _taskRepository.GetTasksByUser(userId);
            return Ok(tasks);
        }
    }
}
