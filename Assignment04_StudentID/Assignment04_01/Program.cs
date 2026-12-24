using System;
using System.Collections.Generic;
using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("====================================");
        Console.WriteLine("SALES SUMMARY PROGRAM");
        Console.WriteLine("====================================");
        Console.Write("Enter sales: ");

        string input = Console.ReadLine() ?? string.Empty;
        string[] entries = input.Split(',');
        List<decimal> sales = new List<decimal>();
        int invalidRecords = 0;

        for (int i = 0; i < entries.Length; i++)
        {
            string entry = entries[i].Trim();

            if (decimal.TryParse(entry, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount)
                && amount > 0)
            {
                sales.Add(amount);
            }
            else
            {
                Console.WriteLine("Invalid data: " + entry);
                invalidRecords++;
            }
        }

        if (sales.Count == 0)
        {
            Console.WriteLine("No valid sales records.");
            Console.WriteLine("====================================");
            return;
        }

        decimal total = 0;
        decimal maximum = sales[0];
        decimal minimum = sales[0];

        for (int i = 0; i < sales.Count; i++)
        {
            total += sales[i];

            if (sales[i] > maximum)
            {
                maximum = sales[i];
            }

            if (sales[i] < minimum)
            {
                minimum = sales[i];
            }
        }

        decimal average = total / sales.Count;

        Console.WriteLine("------------ SALES SUMMARY ---------");
        Console.WriteLine("Valid records : " + sales.Count);
        Console.WriteLine("Invalid records : " + invalidRecords);
        Console.WriteLine("Total sales : " + total.ToString("F2", CultureInfo.InvariantCulture));
        Console.WriteLine("Average sales : " + average.ToString("F2", CultureInfo.InvariantCulture));
        Console.WriteLine("Maximum sales : " + maximum.ToString("F2", CultureInfo.InvariantCulture));
        Console.WriteLine("Minimum sales : " + minimum.ToString("F2", CultureInfo.InvariantCulture));

        Console.WriteLine("Original sales:");
        for (int i = 0; i < sales.Count; i++)
        {
            if (i > 0)
            {
                Console.Write(", ");
            }

            Console.Write(sales[i].ToString("F2", CultureInfo.InvariantCulture));
        }
        Console.WriteLine();

        decimal[] sortedSales = sales.ToArray();
        Array.Sort(sortedSales);
        Array.Reverse(sortedSales);

        Console.WriteLine("Sorted sales (Descending):");
        for (int i = 0; i < sortedSales.Length; i++)
        {
            if (i > 0)
            {
                Console.Write(", ");
            }

            Console.Write(sortedSales[i].ToString("F2", CultureInfo.InvariantCulture));
        }
        Console.WriteLine();

        Console.Write("Enter amount to search: ");
        string searchInput = Console.ReadLine() ?? string.Empty;

        if (!decimal.TryParse(searchInput.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal searchAmount))
        {
            Console.WriteLine("Invalid search amount.");
            Console.WriteLine("Found: 0 record(s)");
        }
        else
        {
            int foundCount = 0;
            for (int i = 0; i < sales.Count; i++)
            {
                if (sales[i] == searchAmount)
                {
                    foundCount++;
                }
            }

            Console.WriteLine("Found: " + foundCount + " record(s)");
        }

        Console.WriteLine("====================================");
    }
}
