namespace SocialBoater.Application.Data.Interfaces
{
    public interface IDataService
    {
        Task<bool> AddAsync<T>(string endpoint, T item);
        Task<bool> UpdateAsync<T>(string endpoint, int id, T item);
    }
}
