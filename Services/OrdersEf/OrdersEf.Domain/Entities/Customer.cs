namespace OrdersEf.Domain.Entities;

public class Customer
{
    public int CustomerId { get; private set; }
    public string FirstName { get; private set; } = "";
    public string LastName { get; private set; } = "";
    public string Email { get; private set; } = "";
    public string? Phone { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public ICollection<Order> Orders { get; private set; } = new List<Order>();

    private Customer() { }

    public Customer(string firstName, string lastName, string email, string? phone = null)
    {
        if (string.IsNullOrWhiteSpace(firstName)) throw new DomainException("First name is required.");
        if (string.IsNullOrWhiteSpace(lastName)) throw new DomainException("Last name is required.");
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@')) throw new DomainException("A valid email is required.");
        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        Email = email.Trim().ToLowerInvariant();
        Phone = phone;
    }
}
