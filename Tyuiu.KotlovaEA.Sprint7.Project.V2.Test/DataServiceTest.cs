using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.KotlovaEA.Sprint7.Project.V2.Lib;

namespace Tyuiu.KotlovaEA.Sprint7.Project.V2.Test;

[TestClass]
public class DataServiceTest
{
    DataService ds = new DataService();

    private readonly Delivery first = new(1, "Липа", "Мира, 2", "123", 2, "Анна", "Лесная, 1",
        "234", 1000, 3, "Иван", "Полевая, 7", "345", 25.50m);

    [TestMethod]
    public void CsvPreservesQuotesAndSeparators()
    {
        var item = first with { Store = "ТД \"Липа\"; центр" };
        using var output = new StringWriter();
        ds.Write(output, [item]);
        Assert.AreEqual(item, ds.Read(new StringReader(output.ToString())).Single());
    }

    [TestMethod]
    public void SampleLoadsAndGroupsDeliveries()
    {
        string tempPath = Path.Combine(Path.GetTempPath(), "StoresTest_KEA.csv");
        File.WriteAllText(tempPath,
            "\"№ магазина\";\"Магазин\";\"Адрес магазина\";\"Телефон магазина\";\"№ владельца\";\"ФИО владельца\";\"Адрес владельца\";\"Телефон владельца\";\"Капитал\";\"№ поставщика\";\"ФИО поставщика\";\"Адрес поставщика\";\"Телефон поставщика\";\"Стоимость\"\r\n" +
            "\"1\";\"Липа\";\"Мира, 2\";\"123\";\"2\";\"Анна\";\"Лесная, 1\";\"234\";\"1000\";\"3\";\"Иван\";\"Полевая, 7\";\"345\";\"25,50\"\r\n" +
            "\"1\";\"Липа\";\"Мира, 2\";\"123\";\"2\";\"Анна\";\"Лесная, 1\";\"234\";\"1000\";\"3\";\"Иван\";\"Полевая, 7\";\"345\";\"113974,50\"\r\n" +
            "\"2\";\"Клён\";\"Садовая, 5\";\"456\";\"4\";\"Пётр\";\"Речная, 3\";\"567\";\"2000\";\"5\";\"Олег\";\"Луговая, 9\";\"678\";\"40,00\"\r\n" +
            "\"2\";\"Клён\";\"Садовая, 5\";\"456\";\"4\";\"Пётр\";\"Речная, 3\";\"567\";\"2000\";\"6\";\"Мария\";\"Городская, 1\";\"789\";\"15,00\"\r\n" +
            "\"3\";\"Дуб\";\"Центральная, 1\";\"890\";\"7\";\"Ирина\";\"Южная, 2\";\"901\";\"3000\";\"8\";\"Сергей\";\"Северная, 4\";\"012\";\"70,00\"\r\n" +
            "\"3\";\"Дуб\";\"Центральная, 1\";\"890\";\"7\";\"Ирина\";\"Южная, 2\";\"901\";\"3000\";\"9\";\"Татьяна\";\"Восточная, 6\";\"123\";\"10,00\"\r\n" +
            "\"4\";\"Ель\";\"Лесная, 8\";\"234\";\"10\";\"Дмитрий\";\"Полевая, 3\";\"345\";\"4000\";\"11\";\"Алексей\";\"Мира, 5\";\"456\";\"30,00\"\r\n" +
            "\"4\";\"Ель\";\"Лесная, 8\";\"234\";\"10\";\"Дмитрий\";\"Полевая, 3\";\"345\";\"4000\";\"12\";\"Наталья\";\"Садовая, 7\";\"567\";\"20,00\"");

        using var reader = File.OpenText(tempPath);
        var rows = ds.Read(reader);

        Assert.AreEqual(8, rows.Count);
        Assert.AreEqual(4, ds.ByStore(rows).Count);
        Assert.AreEqual(114000m, ds.ByStore(rows)["Липа №1"]);
    }

    [TestMethod]
    public void SearchAndFilterWorkTogether()
    {
        var other = first with { StoreId = 2 };
        Assert.AreEqual(other, ds.SelectRows([first, other], "ивАН", 2, 0).Single());
        Assert.AreEqual(0, ds.SelectRows([first], "Олег", 1, 0).Count);
    }

    [TestMethod]
    public void CostSortIsNumeric()
    {
        var items = new[] { first, first with { Cost = 120 }, first with { Cost = 5 } };
        Assert.AreEqual(5m, ds.SelectRows(items, "", null, 2)[0].Cost);
        Assert.AreEqual(120m, ds.SelectRows(items, "", null, 3)[0].Cost);
    }

    [TestMethod]
    public void StatisticsUseSelectedRows()
    {
        Assert.AreEqual(new Statistics(2, 40m, 20m, 14.5m, 25.5m),
            ds.Calculate([first, first with { Cost = 14.5m }]));
        Assert.AreEqual(new Statistics(0, 0, 0, 0, 0), ds.Calculate([]));
    }

    [TestMethod]
    public void ParseAcceptsDecimalComma()
    {
        var fields = first.Fields();
        fields[13] = "12,35";
        Assert.AreEqual(12.35m, ds.Parse(fields).Cost);
    }

    [TestMethod]
    [DataRow(0, "0")]
    [DataRow(1, " ")]
    [DataRow(8, "-15")]
    [DataRow(13, "5.345")]
    public void InvalidValuesAreRejected(int index, string value)
    {
        var fields = first.Fields();
        fields[index] = value;
        Assert.ThrowsExactly<FormatException>(() => ds.Parse(fields));
    }

    [TestMethod]
    public void BadHeaderIsRejected()
    {
        Assert.ThrowsExactly<FormatException>(() => ds.Read(new StringReader("A;B")));
    }
}