using System.Globalization;
using System.Reflection;
using System.Text;

using ErrorOr;

namespace ExpenseTracker.Application.Infrastructure.Repositories;

internal static class CsvDataStore
{
    public static async Task<ErrorOr<List<T>>> LoadAsync<T>(
        string path,
        CancellationToken cancellationToken,
        char delimiter = CsvDataStoreOption.Delimiter)
        where T : new()
    {
        var contentResult = await DataStoreFile.ReadTextAsync(path, cancellationToken);
        if (contentResult.IsError)
        {
            return contentResult.Errors;
        }

        var content = contentResult.Value;
        if (string.IsNullOrWhiteSpace(content))
        {
            return new List<T>();
        }

        return Deserialize<T>(content, delimiter);
    }

    public static async Task<ErrorOr<Success>> SaveAsync<T>(
        string path,
        IReadOnlyList<T> items,
        CancellationToken cancellationToken,
        char delimiter = CsvDataStoreOption.Delimiter)
    {
        var content = Serialize(items, delimiter);
        return await DataStoreFile.WriteTextAtomicAsync(path, content, cancellationToken);
    }

    public static string Serialize<T>(
        IReadOnlyList<T> items,
        char delimiter = CsvDataStoreOption.Delimiter)
    {
        var properties = GetReadableProperties<T>();
        var content = new StringBuilder();
        content.AppendLine(string.Join(
            delimiter,
            properties.Select(property => property.Name)));
        foreach (var item in items)
        {
            content.AppendLine(string.Join(
                delimiter,
                properties.Select(property => EscapeField(FormatValue(property.GetValue(item)), delimiter))));
        }

        return content.ToString().TrimEnd('\r', '\n');
    }

    private static ErrorOr<List<T>> Deserialize<T>(string content, char delimiter)
        where T : new()
    {
        try
        {
            var rows = SplitRows(content, delimiter);
            if (rows.Count == 0)
            {
                return new List<T>();
            }

            var propertiesByColumn = rows[0]
                .Select(column => GetWritableProperty<T>(column))
                .ToList();
            if (propertiesByColumn.Any(property => property is null))
            {
                return JsonDataStoreError.CorruptData;
            }

            var items = new List<T>();
            foreach (var row in rows.Skip(1))
            {
                if (row.Count == 1 && string.IsNullOrWhiteSpace(row[0]))
                {
                    continue;
                }

                if (row.Count != propertiesByColumn.Count)
                {
                    return JsonDataStoreError.CorruptData;
                }

                var item = new T();
                for (var index = 0; index < row.Count; index++)
                {
                    var property = propertiesByColumn[index]!;
                    property.SetValue(item, ParseValue(row[index], property.PropertyType));
                }

                items.Add(item);
            }

            return items;
        }
        catch (Exception ex) when (ex is FormatException or OverflowException)
        {
            return JsonDataStoreError.CorruptData;
        }
    }

    private static PropertyInfo[] GetReadableProperties<T>() =>
        typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(property => property.CanRead)
            .ToArray();

    private static PropertyInfo? GetWritableProperty<T>(string column) =>
        typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .FirstOrDefault(property =>
                property.CanWrite &&
                string.Equals(property.Name, column.Trim(), StringComparison.OrdinalIgnoreCase));

    private static string FormatValue(object? value) =>
        value switch
        {
            null => string.Empty,
            string text => text,
            Guid guid => guid.ToString(),
            DateTime date => date.ToString(CsvDataStoreOption.DateTimeFormat, CultureInfo.InvariantCulture),
            decimal amount => amount.ToString("0.00", CultureInfo.InvariantCulture),
            IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
            _ => value.ToString() ?? string.Empty
        };

    private static object? ParseValue(string value, Type targetType)
    {
        var type = Nullable.GetUnderlyingType(targetType) ?? targetType;
        if (type == typeof(string))
        {
            return value;
        }

        if (value.Length == 0)
        {
            return Nullable.GetUnderlyingType(targetType) is null
                ? Activator.CreateInstance(type)
                : null;
        }

        if (type == typeof(Guid))
        {
            return Guid.Parse(value);
        }

        if (type == typeof(DateTime))
        {
            return DateTime.ParseExact(
                value,
                CsvDataStoreOption.DateTimeFormat,
                CultureInfo.InvariantCulture);
        }

        if (type == typeof(decimal))
        {
            return decimal.Parse(value, CultureInfo.InvariantCulture);
        }

        if (type == typeof(int))
        {
            return int.Parse(value, CultureInfo.InvariantCulture);
        }

        if (type == typeof(long))
        {
            return long.Parse(value, CultureInfo.InvariantCulture);
        }

        if (type == typeof(bool))
        {
            return bool.Parse(value);
        }

        return Convert.ChangeType(value, type, CultureInfo.InvariantCulture);
    }

    private static List<List<string>> SplitRows(string content, char delimiter)
    {
        var rows = new List<List<string>>();
        var row = new List<string>();
        var field = new StringBuilder();
        var inQuotes = false;

        void EndField()
        {
            row.Add(field.ToString());
            field.Clear();
        }

        void EndRow()
        {
            EndField();
            rows.Add(row);
            row = [];
        }

        for (var index = 0; index < content.Length; index++)
        {
            var current = content[index];
            if (inQuotes)
            {
                if (current == '"')
                {
                    if (index + 1 < content.Length && content[index + 1] == '"')
                    {
                        field.Append('"');
                        index++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    field.Append(current);
                }

                continue;
            }

            switch (current)
            {
                case '"':
                    inQuotes = true;
                    break;
                case char delimiterValue when delimiterValue == delimiter:
                    EndField();
                    break;
                case '\r':
                    if (index + 1 < content.Length && content[index + 1] == '\n')
                    {
                        index++;
                    }

                    EndRow();
                    break;
                case '\n':
                    EndRow();
                    break;
                default:
                    field.Append(current);
                    break;
            }
        }

        if (inQuotes)
        {
            throw new FormatException("Unterminated quoted CSV field.");
        }

        if (field.Length > 0 || row.Count > 0)
        {
            EndRow();
        }

        return rows;
    }

    private static string EscapeField(string field, char delimiter) =>
        field.Contains(delimiter) ||
        field.Contains('"') ||
        field.Contains('\n') ||
        field.Contains('\r')
            ? $"\"{field.Replace("\"", "\"\"")}\""
            : field;
}