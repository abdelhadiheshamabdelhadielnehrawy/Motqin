using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Motqin.Dtos.Competitions;
using Motqin.Services;

namespace Motqin.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompetitionController : ControllerBase
    {
        private readonly ICompetitionService competitionService;

        public CompetitionController(ICompetitionService competitionService)
        {
            this.competitionService = competitionService;
        }

        [HttpGet("streak/{n:int}")]
        public ActionResult<IEnumerable<Streak>> GetStreak(int n)
        {
            var result = competitionService.GetTopNUsersByStreak(n);
            return Ok(result);
        }
        [HttpGet("referal/{n:int}")]
        public ActionResult<IEnumerable<Referal>> GetReferal(int n)
        {
            var result = competitionService.GetTopNUsersByReferal(n);
            return Ok(result);
        }
        [HttpGet("acheuvement/{n:int}")]
        public ActionResult<IEnumerable<Acheivement>> GetAcheivement(int n)
        {
            var result = competitionService.GetTopNUsersByAcheivement(n);
            return Ok(result);
        }
    }
}
