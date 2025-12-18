namespace PracticaAPI2._0.Models
{
    public class ActivityLog
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Action { get; set; } = null!;
        public Guid? FileId { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

}
