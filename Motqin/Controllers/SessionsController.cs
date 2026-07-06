using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Motqin.Models.Session;
using Motqin.Services;

namespace Motqin.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SessionsController : ControllerBase
    {
        private readonly SessionService _sessionService;

        public SessionsController(SessionService service)
        {
            _sessionService = service;
        }
        [HttpGet("Start/{sessionId}")]
        public async Task<ActionResult<StudySession>> StartStudySession(int sessionId, DateTime start)
        {
            var session = await _sessionService.GetStudySessionById(sessionId);
            if (session is null) return NotFound();
            session.Start = start;
            session.Status = Enums.StudySessionStatuses.Inprogress;
            var spacedRepititionSession = session.SpacedRepetitionSession;
            if (spacedRepititionSession != null)
            {
                spacedRepititionSession.LastReviewDate = DateOnly.FromDateTime(start);
            }
            return Ok(session);
        }
        [HttpGet("End/{sessionId}")]
        public async Task<ActionResult<StudySession>> EndStudySession(int sessionId, int score)
        {
            var session = await _sessionService.GetStudySessionById(sessionId);
            if (session is null) return NotFound();
            session.DurationMinutes = (int)(DateTime.UtcNow - session.Start).TotalMinutes;
            session.Score = score;
            session.Status = Enums.StudySessionStatuses.Completed;

            var spacedRepititionSession = session.SpacedRepetitionSession;
            if (spacedRepititionSession != null)
            {
                spacedRepititionSession.Score = (spacedRepititionSession.Score * spacedRepititionSession.RepetitionNumber + score) / (++spacedRepititionSession.RepetitionNumber);
            }
            return Ok(session);
        }
    }
}
