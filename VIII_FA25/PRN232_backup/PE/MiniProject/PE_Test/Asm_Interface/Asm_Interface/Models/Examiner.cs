namespace Asm_Interface.Models
{
    public class Examiner
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsAssigned { get; set; }

        public Examiner() { }

        public Examiner(string id, string name, string email)
        {
            Id = id;
            Name = name;
            Email = email;
            IsAssigned = false;
        }
    }
}
