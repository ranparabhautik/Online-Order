using OnlineFoodOrderSystem.Domain.Common;

namespace OnlineFoodOrderSystem.Domain.Entities;

public class Restaurant:BaseEntity
{
    public string Name  { get; set; }
    public string Description { get; set; }
    public string Address { get; set; }
    public string PhoneNumber { get; set; } 
    public TimeOnly OpeningTime { get; set; }
    public TimeOnly ClosingTime { get; set; }
    public bool IsActive { get; set; } = true;  

    public ICollection<MenuItem> MenuItems { get; set; } = new List<MenuItem>();     
}
