namespace Task_3_9;

// Simulates a third-party library that only accepts XML input — we cannot
// change this interface or its implementation.
public interface IXmlReportGenerator
{
    void GenerateReport(string xmlData);
}

public class ThirdPartyXmlReportGenerator : IXmlReportGenerator
{
    public void GenerateReport(string xmlData)
    {
        Console.WriteLine("[ThirdPartyGenerator] Received XML:");
        Console.WriteLine(xmlData);
    }
}
