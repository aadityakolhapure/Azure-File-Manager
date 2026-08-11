using System.ComponentModel.DataAnnotations;

namespace AzureFileManager.Models
{
    public class UploadFileModel
    {
        [Required]
        public string ContainerName { get; set; } = string.Empty;

        [Required]
        public IFormFile File { get; set; } = default!;
    }
}
