namespace PracticaAPI2._0.Models
{
    public class StoredFile
    {
        public int Id { get; set; }
        public int UserId { get; set; }

        public string OriginalFileName { get; set; } = null!;
        public string StoredFileName { get; set; } = null!;
        public string Hash { get; set; } = null!;
        public long FileSize { get; set; }

        public DateTime UploadDate { get; set; } = DateTime.UtcNow;
    }

}
