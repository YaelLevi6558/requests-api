using System.ComponentModel.DataAnnotations;

namespace PublicRequestsApi.Dto
{
    public class RequestDTO
    {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }
        public string Subject { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
