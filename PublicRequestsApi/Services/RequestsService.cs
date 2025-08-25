using Microsoft.EntityFrameworkCore;
using PublicRequestsApi.Dto;
using PublicRequestsApi.Interfaces;
using PublicRequestsApi.Models;
using PublicRequestsApi.Repository;

namespace PublicRequestsApi.Services
{
    public class RequestsService : IRequestsService
    {
        private readonly IRequestsRepository _repository;

        public RequestsService(IRequestsRepository repository)
        {
            _repository = repository;
        }
        public async Task<Request> AddRequest(RequestCreateDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new ArgumentException("Name is required");

            var request = new Request
            {
                Name = dto.Name,
                Subject = dto.Subject,
                Content = dto.Content,
                CreatedAt = DateTime.UtcNow 
            };

           return await _repository.AddRequest(request);
        }

        public async Task<List<RequestDTO>> GetAllRequest()
        {
           var requests = await _repository.GetAllRequest();
            return requests.Select(r => new RequestDTO
            {
                Name = r.Name,
                Subject = r.Subject,
                CreatedAt = r.CreatedAt ?? DateTime.MinValue
            }).ToList();
        }
    }
}
