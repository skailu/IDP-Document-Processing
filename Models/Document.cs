namespace IDP.DocumentProcessing.API.Models
{
    public class Document
    {
        public int DocumentId { get; set; }

        public string? FileName { get; set; }

        public string? FilePath { get; set; }

        public string? DocumentType { get; set; }   
        public string? Status { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
