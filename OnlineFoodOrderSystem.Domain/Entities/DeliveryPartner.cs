using OnlineFoodOrderSystem.Domain.Common;

namespace OnlineFoodOrderSystem.Domain.Entities;

public class DeliveryPartner:AuditableEntity
{
    public string Name { get; set; }
    public string PhoneNo { get; set; }
    public string VehicleNo { get; set; }
    public bool IsAvailable { get; set; }
    public ICollection<Order> Orders { get; set; }= new List<Order>();
}
