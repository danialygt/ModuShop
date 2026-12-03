using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Customer.Domain.Entities;

public sealed class CustomerProfile : AggregateRoot<Guid>
{
    private readonly List<CustomerAddress> _addresses = [];

    private CustomerProfile()
    {
    }

    public Guid UserId { get; private set; }
    public string FullName { get; private set; } = string.Empty;
    public EmailAddress Email { get; private set; } = EmailAddress.Empty;
    public string? Phone { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public IReadOnlyCollection<CustomerAddress> Addresses => _addresses.AsReadOnly();

    public static CustomerProfile Create(Guid userId, string fullName, string email, string? phone = null)
    {
        if (userId == Guid.Empty)
            throw new DomainException("customer.user_required", "UserId is required.");
        if (string.IsNullOrWhiteSpace(fullName))
            throw new DomainException("customer.name_required", "Full name is required.");

        return new CustomerProfile
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            FullName = fullName.Trim(),
            Email = EmailAddress.Create(email),
            Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    public void Rename(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new DomainException("customer.name_required", "Full name is required.");
        FullName = fullName.Trim();
    }

    public CustomerAddress AddAddress(string title, string line1, string city, string postalCode, bool makeDefault = false)
    {
        var address = CustomerAddress.Create(Id, title, line1, city, postalCode);
        if (makeDefault || _addresses.Count == 0)
        {
            foreach (var existing in _addresses)
                existing.ClearDefault();
            address.MarkDefault();
        }

        _addresses.Add(address);
        return address;
    }
}

public sealed class EmailAddress : ValueObject
{
    public static EmailAddress Empty { get; } = new("__empty__");

    public string Value { get; }

    private EmailAddress(string value) => Value = value;

    public static EmailAddress Create(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new DomainException("customer.email_invalid", "A valid email is required.");
        return new EmailAddress(email.Trim().ToLowerInvariant());
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}

public sealed class CustomerAddress : Entity<Guid>
{
    private CustomerAddress()
    {
    }

    public Guid CustomerId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Line1 { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public string PostalCode { get; private set; } = string.Empty;
    public bool IsDefault { get; private set; }

    public static CustomerAddress Create(Guid customerId, string title, string line1, string city, string postalCode)
    {
        if (string.IsNullOrWhiteSpace(line1) || string.IsNullOrWhiteSpace(city))
            throw new DomainException("customer.address_invalid", "Address line and city are required.");

        return new CustomerAddress
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            Title = string.IsNullOrWhiteSpace(title) ? "Home" : title.Trim(),
            Line1 = line1.Trim(),
            City = city.Trim(),
            PostalCode = postalCode?.Trim() ?? string.Empty
        };
    }

    internal void MarkDefault() => IsDefault = true;
    internal void ClearDefault() => IsDefault = false;
}
