using AICoachService.BusinessLogic.Implementation;
using AICoachService.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace AICoachService.Controllers
{
    public class CoachController : Controller
    {
        private readonly CoachService _coachService;

        public CoachController(
            CoachService coachService)
        {
            _coachService = coachService;
        }

        [HttpPost("ask")]
        public async Task<IActionResult> Ask(
            CoachQuestionRequest request)
        {
            var response =
                await _coachService.AskQuestionAsync(request);

            return Ok(response);
        }
    }
}
