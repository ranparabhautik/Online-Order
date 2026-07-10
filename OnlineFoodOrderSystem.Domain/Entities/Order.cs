using OnlineFoodOrderSystem.Domain.Common;
using OnlineFoodOrderSystem.Domain.Enums;

namespace OnlineFoodOrderSystem.Domain.Entities;

public class Order:AuditableEntity
{
    public int CustomerId { get; set; } 
    public Customer Customer { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.Now;

    public int DeliveryPartnerId { get; set; }
    public DeliveryPartner DeliveryPartner { get; set; }

    public int TotalAmount { get; set; }    
    public OrderStatus Status { get; set; } = OrderStatus.Placed;
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
