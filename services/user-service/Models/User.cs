namespace UserService.Models;

public class User
{
    public long Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateOnly BirthDay { get; set; }
    public string Occupation { get; set; } = string.Empty;
    public string Sex { get; set; } = string.Empty;
    public Guid ProfileId { get; set; }
    public DateTime CreatedAt { get; set; }
}
