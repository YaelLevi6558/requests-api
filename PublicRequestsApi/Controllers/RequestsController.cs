using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PublicRequestsApi.Dto;
using PublicRequestsApi.Interfaces;
using PublicRequestsApi.Models;
using PublicRequestsApi.Services;

namespace PublicRequestsApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RequestsController : ControllerBase
    {
        private readonly IRequestsService _service;

        public RequestsController(IRequestsService service)
        {
            _service = service;
        }

        [HttpGet("getRequest")]
        public async Task<ActionResult<List<Dto.RequestDTO>>> GetAllRequests()
        {
            try
            {
                var requests = await _service.GetAllRequest();
                return Ok(requests);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error occurred while adding request: {ex.Message}");
            }
        }

        [HttpPost("addRequest")]
        public async Task<IActionResult> AddRequest([FromBody] RequestCreateDTO dto)
        {
            try
            {           
                var created = await _service.AddRequest(dto);

                return CreatedAtAction(nameof(GetAllRequests), new { id = created.Id }, created);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error occurred while adding request: {ex.Message}");
            }
        }
    }
}