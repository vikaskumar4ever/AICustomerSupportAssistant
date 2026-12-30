using AICustomerSupportAssistant.Domain;
using AICustomerSupportAssistant.Application;
namespace AICustomerSupportAssistant.Infrastructure;
public sealed class DemoSupportData : ISupportData {
 public Customer? GetCustomer(string customerId) => customerId=="demo" ? new(customerId,"Demo Customer") : null;
 public Order? GetOrder(string customerId,string orderId) => customerId=="demo" && orderId=="ORD-100" ? new(orderId,customerId,"Shipped") : null;
 public Booking? GetBooking(string customerId,string bookingId) => customerId=="demo" && bookingId=="BK-100" ? new(bookingId,customerId,"Confirmed") : null;
}