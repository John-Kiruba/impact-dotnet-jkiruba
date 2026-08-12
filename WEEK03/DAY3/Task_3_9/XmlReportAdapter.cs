using System.Text;
using System.Text.Json;

namespace Task_3_9;

// Adapter: our system produces JSON, but the third-party generator only accepts
// XML. This class adapts the JSON-producing side to the XML-only interface,
// without modifying either the third-party class or the calling code.
public class XmlReportAdapter
{
    private readonly IXmlReportGenerator _thirdPartyGenerator;

    public XmlReportAdapter(IXmlReportGenerator thirdPartyGenerator)
    {
        _thirdPartyGenerator = thirdPartyGenerator;
    }

    public void GenerateReportFromJson(string json)
    {
        string xml = ConvertJsonToXml(json);
        _thirdPartyGenerator.GenerateReport(xml);
    }

    private static string ConvertJsonToXml(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var sb = new StringBuilder();
        sb.Append("<Report>");
        BuildXml(doc.RootElement, sb);
        sb.Append("</Report>");
        return sb.ToString();
    }

    private static void BuildXml(JsonElement element, StringBuilder sb)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                foreach (var prop in element.EnumerateObject())
                {
                    sb.Append($"<{prop.Name}>");
                    BuildXml(prop.Value, sb);
                    sb.Append($"</{prop.Name}>");
                }
                break;

            case JsonValueKind.Array:
                foreach (var item in element.EnumerateArray())
                {
                    sb.Append("<Item>");
                    BuildXml(item, sb);
                    sb.Append("</Item>");
                }
                break;

            default:
                sb.Append(element.ToString());
                break;
        }
    }
}
