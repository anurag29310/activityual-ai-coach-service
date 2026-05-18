using AICoachService.DTOs;

namespace AICoachService.BusinessLogic.Interface
{
    public interface ICoachService
    {
        Task<CoachResponse> AskCoachAsync(CoachQuestionRequest request);
    }
}
