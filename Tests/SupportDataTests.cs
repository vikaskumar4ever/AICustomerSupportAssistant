using Xunit;
using AICustomerSupportAssistant.Infrastructure;
public class SupportDataTests {
 [Fact] public void OwnOrderIsVisible()=>Assert.Equal("Shipped",new DemoSupportData().GetOrder("demo","ORD-100")?.Status);
 [Fact] public void OtherCustomerCannotReadOrder()=>Assert.Null(new DemoSupportData().GetOrder("other","ORD-100"));
 [Fact] public void BookingIsConfirmed()=>Assert.Equal("Confirmed",new DemoSupportData().GetBooking("demo","BK-100")?.Status);
}