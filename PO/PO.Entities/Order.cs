namespace PO.Entities;

public class Order : BaseEntity
{

    public int  OrderId { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime RequiredDate { get; set; }
    public int CustomerId { get; set; }
    public Customer customer { get; set; }
    public Invoice? Invoice { get; set; }
}
