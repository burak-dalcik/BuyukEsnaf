namespace BuyukEsnaf.Entities
{
    public class FileAttachment
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string OriginalFileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public string FilePath { get; set; } = string.Empty;  // wwwroot/uploads/...
        public string? Description { get; set; }
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
        public DateTime? DeletedAt { get; set; }

        // Navigation - hangi faturaya ait
        public int? InvoiceId { get; set; }
        public virtual Invoice? Invoice { get; set; }

        // Navigation - hangi belgeye ait
        public int? DocumentId { get; set; }
        public virtual Document? Document { get; set; }
    }
}
