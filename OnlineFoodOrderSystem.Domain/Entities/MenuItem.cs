using OnlineFoodOrderSystem.Domain.Common;

namespace OnlineFoodOrderSystem.Domain.Entities;

public class MenuItem:BaseEntity
{
    public int RestaurantId { get; set; }
    public Restaurant Restaurant { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int Price { get; set; }
    public string Category { get; set; }
    public bool IsAvailable { get; set; } = true;
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

}
