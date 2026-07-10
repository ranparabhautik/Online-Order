using OnlineFoodOrderSystem.Domain.Common;

namespace OnlineFoodOrderSystem.Domain.Entities;

public class Customer:AuditableEntity
{
    public string FirstName { get; set; }
    public string LastName { get; set; }    
    public string PhoneNo { get; set; }
    public string Email { get; set; }
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
