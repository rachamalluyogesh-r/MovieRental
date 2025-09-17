namespace MovieRental.Entity
{
    public class LoginRequest
    {
        public required string UserName {  get; set; }
        public required string PasswordHash {  get; set; }
    }
}
