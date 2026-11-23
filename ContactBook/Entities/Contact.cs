namespace ContactBook.Entities
{
    public class Contact
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        //public ICollection<Note> Notes { get; set; } = new List<Note>();
        //public ICollection<Tag> Tag { get; set; } = new List<Tag>();
        public List<Note> Notes { get; set; } = new List<Note>();
        public List<Tag> Tags { get; set; } = new List<Tag>();

        public List<ContactTag> ContactTags { get; set; } = new List<ContactTag>();
    }

}
