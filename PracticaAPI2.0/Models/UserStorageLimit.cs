namespace PracticaAPI2._0.Models
{
    public class UserStorageLimit
    {
        public int Id { get; set; }
        public int UserId { get; set; }

        public string AllowedFileTypes { get; set; } = "jpg,png,pdf";
        public long MaxFileSize { get; set; } = 5_000_000;
        public bool CanDeleteFiles { get; set; } = false;
        public bool RequiresEncryption { get; set; } = false;
    }

}
