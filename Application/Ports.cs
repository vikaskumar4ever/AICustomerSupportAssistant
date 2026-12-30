using AICustomerSupportAssistant.Domain;
namespace AICustomerSupportAssistant.Application;
public interface ISupportData {
 Customer? GetCustomer(string customerId);
 Order? GetOrder(string customerId,string orderId);
 Booking? GetBooking(string customerId,string bookingId);
}
public interface ISupportAssistant {
 Task<string> AskAsync(string customerId,string question,CancellationToken ct);
}