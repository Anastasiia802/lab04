using System;
using System.Collections.Generic;

public struct BuyerStruct
{
    public string FullName;
    public string Address;
    public string Phone;
    public string CardNumber;
}

public record BuyerRecord(string FullName, string Address, string Phone, string CardNumber);

class Program3
{
    static void Main()
    {
        Console.WriteLine("--- Структури ---");
        var buyersStruct = new List<BuyerStruct>
        {
            new BuyerStruct { FullName = "Іванов І.І.", Address = "Київ", Phone = "111", CardNumber = "0001" },
            new BuyerStruct { FullName = "Петров П.П.", Address = "Львів", Phone = "222", CardNumber = "0002" },
            new BuyerStruct { FullName = "Сидоров С.С.", Address = "Одеса", Phone = "333", CardNumber = "0003" },
            new BuyerStruct { FullName = "Дмитров Д.Д.", Address = "Дніпро", Phone = "444", CardNumber = "0004" }
        };

        if (buyersStruct.Count >= 3) buyersStruct.RemoveRange(0, 3);

        for (int i = 1; i <= 3; i++)
            buyersStruct.Add(new BuyerStruct { FullName = $"Новий покупець {i} (Struct)" });

        foreach (var b in buyersStruct) Console.WriteLine(b.FullName);


        Console.WriteLine("\n--- Кортежі ---");
        var buyersTuple = new List<(string FullName, string Address, string Phone, string CardNumber)>
        {
            ("Іванов І.І.", "Київ", "111", "0001"),
            ("Петров П.П.", "Львів", "222", "0002"),
            ("Сидоров С.С.", "Одеса", "333", "0003"),
            ("Дмитров Д.Д.", "Дніпро", "444", "0004")
        };

        if (buyersTuple.Count >= 3) buyersTuple.RemoveRange(0, 3);

        for (int i = 1; i <= 3; i++)
            buyersTuple.Add(($"Новий покупець {i} (Tuple)", "", "", ""));

        foreach (var b in buyersTuple) Console.WriteLine(b.FullName);


        Console.WriteLine("\n--- Записи ---");
        var buyersRecord = new List<BuyerRecord>
        {
            new BuyerRecord("Іванов І.І.", "Київ", "111", "0001"),
            new BuyerRecord("Петров П.П.", "Львів", "222", "0002"),
            new BuyerRecord("Сидоров С.С.", "Одеса", "333", "0003"),
            new BuyerRecord("Дмитров Д.Д.", "Дніпро", "444", "0004")
        };

        if (buyersRecord.Count >= 3) buyersRecord.RemoveRange(0, 3);

        for (int i = 1; i <= 3; i++)
            buyersRecord.Add(new BuyerRecord($"Новий покупець {i} (Record)", "", "", ""));

        foreach (var b in buyersRecord) Console.WriteLine(b.FullName);
    }
}