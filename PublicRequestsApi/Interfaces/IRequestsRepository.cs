using PublicRequestsApi.Models;

namespace PublicRequestsApi.Interfaces
{
    public interface IRequestsRepository
    {
        public Task<List<Request>> GetAllRequest();
        public Task<Request> AddRequest(Request request);

    }
}
