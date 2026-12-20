using System.Globalization;
using Microsoft.VisualBasic.FileIO;

namespace Tyuiu.KotlovaEA.Sprint7.Project.V2.Lib;

public record Delivery(int StoreId, string Store, string Address, string Phone,
    int OwnerId, string Owner, string OwnerAddress, string OwnerPhone, decimal Capital,
    int SupplierId, string Supplier, string SupplierAddress, string SupplierPhone, decimal Cost)
{
    public string[] Fields() => [StoreId.ToString(), Store, Address, Phone,
        OwnerId.ToString(), Owner, OwnerAddress, OwnerPhone, Capital.ToString(CultureInfo.InvariantCulture),
        SupplierId.ToString(), Supplier, SupplierAddress, SupplierPhone, Cost.ToString(CultureInfo.InvariantCulture)];
}

public record Statistics(int Count, decimal Total, decimal Average, decimal Min, decimal Max);

public class DataService
{
    public static readonly string[] Headers = ["№ магазина", "Магазин", "Адрес магазина", "Телефон магазина",
        "№ владельца", "ФИО владельца", "Адрес владельца", "Телефон владельца", "Капитал",
        "№ поставщика", "ФИО поставщика", "Адрес поставщика", "Телефон поставщика", "Стоимость"];

    public Delivery Parse(string[] values)
    {
        if (values.Length != Headers.Length) throw new FormatException("Ожидается 14 полей.");
        var f = values.Select(s => s.Trim()).ToArray();
        for (int i = 0; i < f.Length; i++)
            if (f[i].Length == 0) throw new FormatException($"Заполните поле «{Headers[i]}».");

        int Id(int i) => int.TryParse(f[i], out int n) && n > 0 ? n :
            throw new FormatException($"{Headers[i]} — целое число больше нуля.");

        decimal Money(int i) => decimal.TryParse(f[i].Replace(',', '.'), NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out decimal n) && n <= 999999999999999m && decimal.Round(n, 2) == n ? n :
            throw new FormatException($"{Headers[i]} — от 0 до 999999999999999 рублей, до двух знаков после запятой.");

        return new(Id(0), f[1], f[2], f[3], Id(4), f[5], f[6], f[7], Money(8),
            Id(9), f[10], f[11], f[12], Money(13));
    }

    public List<Delivery> Read(TextReader reader)
    {
        using var parser = new TextFieldParser(reader)
        { Delimiters = [";"], HasFieldsEnclosedInQuotes = true };
        var rows = new List<Delivery>();
        if (parser.EndOfData || !parser.ReadFields()!.SequenceEqual(Headers))
            throw new FormatException("Проверьте заголовки CSV по образцу Stores.csv.");
        while (!parser.EndOfData)
        {
            long line = parser.LineNumber;
            try { rows.Add(Parse(parser.ReadFields()!)); }
            catch (Exception ex) when (ex is FormatException or MalformedLineException)
            { throw new FormatException($"Строка {line}. {ex.Message}", ex); }
        }
        return rows;
    }

    public void Write(TextWriter writer, IEnumerable<Delivery> rows)
    {
        writer.WriteLine(string.Join(';', Headers));
        foreach (var row in rows)
            writer.WriteLine(string.Join(';', row.Fields().Select(s => "\"" + s.Replace("\"", "\"\"") + "\"")));
    }

    public List<Delivery> SelectRows(IEnumerable<Delivery> rows, string query, int? storeId, int sort)
    {
        string term = query.Trim();
        var result = rows.Where(r => (!storeId.HasValue || r.StoreId == storeId) &&
            (term == "" || r.Fields().Any(s => s.Contains(term, StringComparison.CurrentCultureIgnoreCase))));
        return (sort switch
        {
            1 => result.OrderBy(r => r.Store),
            2 => result.OrderBy(r => r.Cost),
            3 => result.OrderByDescending(r => r.Cost),
            4 => result.OrderBy(r => r.Supplier),
            _ => result
        }).ToList();
    }

    public Statistics Calculate(IReadOnlyList<Delivery> rows) => rows.Count == 0
        ? new(0, 0, 0, 0, 0)
        : new(rows.Count, rows.Sum(r => r.Cost), rows.Average(r => r.Cost),
            rows.Min(r => r.Cost), rows.Max(r => r.Cost));

    public Dictionary<string, decimal> ByStore(IEnumerable<Delivery> rows) =>
        rows.GroupBy(r => r.StoreId).OrderByDescending(g => g.Sum(r => r.Cost))
            .ToDictionary(g => $"{g.First().Store} №{g.Key}", g => g.Sum(r => r.Cost));
}