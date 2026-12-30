namespace AICustomerSupportAssistant.Domain;

public sealed record Customer(string Id, string Name);
public sealed record Order(string Id, string CustomerId, string Status);
public sealed record Booking(string Id, string CustomerId, string Status);
