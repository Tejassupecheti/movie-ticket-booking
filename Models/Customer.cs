namespace MOVIETICKETBOOKINGSYSTEM.Models;

public class Customer : BaseEntity
{
    public string Name { get; set; } = "";
    public string MobileNumber { get; set; } = "";
    public string PaymentDetail { get; set; } = "";

    public Customer(
        int id,
        string name,
        string mobileNumber,
        string paymentDetail)
    {
        Id = id;
        Name = name;
        MobileNumber = mobileNumber;
        PaymentDetail = paymentDetail;
    }
}