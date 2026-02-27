using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;

class Program
{
    static void Main()
    {
        ArrayList list = new ArrayList() { 1, 2, 5, "string", 7.7 };
        Console.WriteLine("Исходный список:");
        PrintList(list);
        ArrayList newCollection = new ArrayList() { "новый1", "новый2", 100, 200.5 };
        Console.Write("\nВведите индекс n1 для вставки новой коллекции: ");
        int n1 = int.Parse(Console.ReadLine());
        list.InsertRange(n1, newCollection);
        Console.WriteLine("\nСписок после вставки новой коллекции:");
        PrintList(list);
        int n = n1 / 2;
        Console.Write($"\nВведите количество элементов k для удаления (начиная с индекса {n}): ");
        int k = int.Parse(Console.ReadLine());
        if (n >= 0 && n < list.Count && k > 0 && n + k <= list.Count)
        {
            list.RemoveRange(n, k);
            Console.WriteLine("\nСписок после удаления:");
            PrintList(list);
        }
        else
        {
            Console.WriteLine("Некорректные параметры для удаления!");
        }
        Console.ReadLine();
    }
    static void PrintList(ArrayList list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            Console.WriteLine($"Индекс {i}: {list[i]}");
        }
        Console.WriteLine($"Всего элементов: {list.Count}");
    }
}
