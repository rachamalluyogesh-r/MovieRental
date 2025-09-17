using System.ComponentModel.DataAnnotations;

namespace MovieRental.Entity
{
    public class Person
    {
        [Key]
        public int UserID { get; set; }
        public required string UserName { get; set; }
        public required string PasswordHash { get; set; }
        public  required string Role
        {
            get; set;
        }
        public required string MembershipType
        {
            get; set;
        }
        public required string Email { get; set; }
        public  required string CreatedAt {  get; set; }
    }
}
