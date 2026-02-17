namespace NotesContactsApp.Models
{
    public class Contact
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string MobilePhone { get; set; } = string.Empty;

        public string? AlternativePhone { get; set; }

        public string Email { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string GetContactInfo()
        {
            return $"{Name} - {MobilePhone}";
        }
    }
}
