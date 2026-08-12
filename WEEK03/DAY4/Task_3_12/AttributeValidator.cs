using System.Reflection;

namespace Task_3_12;

public static class AttributeValidator
{
    // Reflects over all string properties of the given object and checks any
    // that are decorated with [MaxLength] against their actual value length.
    public static List<string> Validate(object obj)
    {
        var warnings = new List<string>();
        var type = obj.GetType();

        foreach (PropertyInfo prop in type.GetProperties())
        {
            if (prop.PropertyType != typeof(string))
                continue;

            var maxLengthAttr = prop.GetCustomAttribute<MaxLengthAttribute>();
            if (maxLengthAttr is null)
                continue;

            var value = prop.GetValue(obj) as string ?? string.Empty;
            if (value.Length > maxLengthAttr.Length)
            {
                warnings.Add(
                    $"Warning: '{prop.Name}' exceeds max length of {maxLengthAttr.Length} " +
                    $"(actual length: {value.Length}, value: \"{value}\").");
            }
        }

        return warnings;
    }
}
