namespace AICoachService.BusinessLogic.Interface
{
    public interface IVectorStoreService
    {
        Task StoreActivityLogAsync(Guid userId, Guid activityId, string content);

        Task<List<string>> SearchRelevantLogsAsync(Guid userId, string question);
    }
}
