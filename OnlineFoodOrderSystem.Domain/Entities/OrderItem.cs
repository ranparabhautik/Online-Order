using OnlineFoodOrderSystem.Domain.Common;

namespace OnlineFoodOrderSystem.Domain.Entities;

public class OrderItem:AuditableEntity
{
    public int OrderId { get; set; }
    public Order Order { get; set; }

    public int MenuItemId { get; set; }
    public MenuItem MenuItem { get; set; }
    public int Quantity { get; set; }
    public int Price { get; set; }
}
