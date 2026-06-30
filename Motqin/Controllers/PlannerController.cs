using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Motqin.Dtos.Planner;
using Motqin.Models;
using Motqin.Services;

namespace Motqin.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlannerController : ControllerBase
    {
        private readonly IPlannerService plannerService;

        public PlannerController(IPlannerService plannerService)
        {
            this.plannerService = plannerService;
        }

        [HttpPost("Times/")]
        public async Task<ActionResult<FreeTime>> AddFreetime(FreetimeDto freetime)
        {
            var _freetime = await plannerService.AddFreeTime(freetime);
            return Ok(_freetime);
        }

        [HttpPost("UserLessons/")]
        public async Task<ActionResult<UserLessons>> AddLessonToBeStudied(ToBeStudiedDto toBeStudied)
        {
            var lesson = await plannerService.AddLessonToBeStudied(toBeStudied);
            return Ok(lesson);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteFreetime(int id)
        {
            await plannerService.DeleteFreeTime(id);
            return NoContent();
        }

        [HttpGet]
        public async Task<IActionResult> MakePlan(string UserId)
        {
            await plannerService.Plan(UserId);
            return Ok();
        }
    }
}
