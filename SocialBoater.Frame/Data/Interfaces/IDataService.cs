namespace SocialBoater.Frame.Data.Interfaces
{
    public interface IDataService
    {
        Task<List<T>> GetAllAsync<T>(string endpoint);
        Task<bool> AddAsync<T>(string endpoint, T item);
        Task<bool> UpdateAsync<T>(string endpoint, int id, T item);
        Task<bool> DeleteAsync(string endpoint, int id);
        Task<T?> GetByIdAsync<T>(string endpoint, string id);
        Task<T?> SyncAsync<T>(string accessToken);
    }
}
