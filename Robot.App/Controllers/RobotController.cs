using Microsoft.AspNetCore.Mvc;
using Robot.Core;

namespace Robot.App.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RobotController : ControllerBase
    {
        private readonly Manager? manager;

        public RobotController(Manager manager)
        {
            this.manager = manager;
        }

        [HttpGet("run/{name}")]
        public IActionResult Run(string name)
        {
            try
            {
                manager?.RunScenario(name);
                return Ok($"Сценарий {name} успешно отработал");
            }
            catch (Exception ex)
            {
                return BadRequest($"Ошибка внутри робота: {ex.Message} \n {ex.StackTrace}");
            }
            //Task.Run(() => manager?.RunScenario(name));
            //return Ok($"Задача {name} поставлена в очередь выполнения");
        }
    }
}