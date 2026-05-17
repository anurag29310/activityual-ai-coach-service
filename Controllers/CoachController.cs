using AICoachService.BusinessLogic.Implementation;
using AICoachService.BusinessLogic.Interface;
using AICoachService.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace AICoachService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoachController : Controller
    {
        private readonly ICoachService _coachService;

        public CoachController(ICoachService coachService)
        {
            _coachService = coachService;
        }

        [HttpPost("askCoach")]
        public async Task<IActionResult> AskCoach(CoachQuestionRequest request)
        {
            var response =
                await _coachService.AskCoachAsync(request);

            return Ok(response);
        }
    }
}
