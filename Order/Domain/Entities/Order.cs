using System.ComponentModel.DataAnnotations.Schema;

namespace BackendAPI.Order;

[Table("order")]
public class Order
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
}
