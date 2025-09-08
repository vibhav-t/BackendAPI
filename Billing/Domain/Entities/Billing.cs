using System.ComponentModel.DataAnnotations.Schema;

namespace BackendAPI.Billing;

[Table("billing")]
public class Billing
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal Total { get; set; }
}

