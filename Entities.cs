using System.ComponentModel.DataAnnotations;

namespace SoftwarePackageFLOWMODEL
{
    public class User : IEntityWithId
    {

        [Key]
        public int id { get; set; }

        public string? Name { get; set; }

        public string? Password { get; set; }

        public string? Rights { get; set; }

        public User() { }

        public User(int id, string? Name, string? Password, string? Rights)
        {
            this.id = id;
            this.Name = Name;
            this.Password = Password;
            this.Rights = Rights;
        }
    }
}
