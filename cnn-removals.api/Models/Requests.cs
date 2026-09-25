namespace cnn_removals.api.Models;

public class UserRegistrationRequest
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Username { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string MobileNumber { get; set; } = null!;
    public string? Province { get; set; }
    public string? City { get; set; }
}

public class OrderRequest
{
    public Guid UserId { get; set; }
    public string Description { get; set; } = null!;
    public string ItemType { get; set; } = null!;
    public decimal QuotedPrice { get; set; }
}
