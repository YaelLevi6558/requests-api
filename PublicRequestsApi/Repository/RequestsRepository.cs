using Microsoft.EntityFrameworkCore;
using PublicRequestsApi.Interfaces;
using PublicRequestsApi.Models;

namespace PublicRequestsApi.Repository
{
    public class RequestsRepository : IRequestsRepository
    {
        private readonly RequestsDbContext _context;

        public RequestsRepository(RequestsDbContext context)
        {
            _context = context;
        }

        public async Task<Request> AddRequest(Request request)
        {
            _context.Requests.Add(request);
            await _context.SaveChangesAsync();
            return request;
        }

        public async Task<List<Request>> GetAllRequest()
        {
            return await _context.Requests.ToListAsync();
        }
    }
}
