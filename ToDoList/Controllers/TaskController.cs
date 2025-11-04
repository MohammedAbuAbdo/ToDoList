using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Any;
using ToDoList.DTOs.Request;
using ToDoList.Helper.Enums;
using static ToDoList.Helper.Enums.TaskEnum;

namespace ToDoList.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {

        private readonly TaksDbcontext _context;
        public TaskController(TaksDbcontext context)
        {
            _context = context;
        }
        [HttpPost("Create Task")]
        public async Task<IActionResult> CreateTask(TaskReqestDTO Input)
        {
            try
            {
                if (!_conntext.Users.Any(x => x.Id==Input.Id))
                {
                    throw new Exception ("User does not exist");
                }
                Task task=new Task();
                task.Title=Input.Title;
                task.Description=Input.Description;
                task.UserId=Input.UserId;
                task.StartDate=Input.StartDate;
                task.EndDate=Input.EndDate;
                task.Status= TaskTypeEnum.New.ToString();
                await  _context.Tasks.AddAsync(task);
                await _context.SaveChangesAsync();
                if (task.Id==0)
                {
                    return BadRequest("Task creation failed");
                }
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPatch("UpdateTask")]
        public async Task<IActionResult> updateTask(UpdateTaskRequestDTO Input )
        {
            try
            {
                if(!_context.Task.any(x => x.Id == Input.Id))
                {
                    throw new Exception("wefjkb");
                }

                if (Enum.TryParse()
                {

                }
                Task task = new Task();
                task.Id = Input.Id;
                task.Description= Input.Description;
                task.StartDate = Input.StartDate;
                task.EndDate = Input.EndDate;
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
