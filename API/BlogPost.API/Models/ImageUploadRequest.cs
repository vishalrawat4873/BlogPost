using Microsoft.AspNetCore.Http;

namespace BlogPost.API.Models
{
    public class ImageUploadRequest
    {
        public IFormFile File { get; set; } = default!;
        public string? FileName { get; set; }
        public string? Title { get; set; }
    }
}