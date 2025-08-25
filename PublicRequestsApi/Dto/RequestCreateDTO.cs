using System.ComponentModel.DataAnnotations;

namespace PublicRequestsApi.Dto
{
    public class RequestCreateDTO
    {
        [Required(ErrorMessage = "חובה למלא שם הפונה")]
        public string Name { get; set; }

        [Required(ErrorMessage = "חובה למלא נושא")]
        [MinLength(5, ErrorMessage = "הנושא חייב להיות לפחות 5 תווים")]
        public string Subject { get; set; }

        [Required(ErrorMessage = "חובה למלא תוכן הפנייה")]
        public string Content { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
