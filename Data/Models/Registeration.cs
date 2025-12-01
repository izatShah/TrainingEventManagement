namespace Data.Models
{
    public class Registeration
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime RegisteredAt { get; set; }
        public bool IsActive { get; set; }
        public string Status { get; set; }
    }
}