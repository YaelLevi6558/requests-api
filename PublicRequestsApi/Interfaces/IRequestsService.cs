using PublicRequestsApi.Dto;
using PublicRequestsApi.Models;

namespace PublicRequestsApi.Interfaces
{
    public interface IRequestsService
    {
        public Task<List<RequestDTO>> GetAllRequest();
        public Task<Request> AddRequest(RequestCreateDTO dto);
    }
}
