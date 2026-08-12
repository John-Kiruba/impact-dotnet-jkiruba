using Task_3_9;

Console.WriteLine("=== Adapter demo: JSON -> XML for third-party report generator ===\n");

string json = """
{
  "InvoiceNumber": 1042,
  "Customer": "Rohan Mehta",
  "Amount": 4599.00,
  "Items": [ "Laptop Stand", "Wireless Mouse" ]
}
""";

var adapter = new XmlReportAdapter(new ThirdPartyXmlReportGenerator());
adapter.GenerateReportFromJson(json);

Console.WriteLine("\n=== Facade demo: OrderFacade coordinating Inventory/Payment/Shipping ===\n");

var orderFacade = new OrderFacade();
orderFacade.PlaceOrder("Priya Nair", "Wireless Keyboard", 2, 1899.00m);
