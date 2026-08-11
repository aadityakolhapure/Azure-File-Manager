using System.ComponentModel.DataAnnotations;

namespace AzureFileManager.Models
{
    public class BlobFileModel
    {
        public string FileName { get; set; } = string.Empty;

        public long Size { get; set; }

        public DateTime UploadedOn { get; set; }

        public string Url { get; set; } = string.Empty;
    }
}
