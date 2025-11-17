//using System;
using System.Collections.Generic;

namespace PracticeWork7
{
    class Program
    {
        static void Main(string[] args)
        {
            // Вмикаємо підтримку української мови в консолі
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== ПРАКТИЧНА РОБОТА №7 ===");

            // --- ЗАВДАННЯ 1: Обмін (Swap) ---
            Console.WriteLine("\n[1] Обмін значень (Swap):");
            double x = 10.5, y = 20.5;
            Console.WriteLine($"   До: x={x}, y={y}");
            Swap(ref x, ref y);
            Console.WriteLine($"   Після: x={x}, y={y}");

            string s1 = "Привіт", s2 = "Студент";
            Console.WriteLine($"   До: s1={s1}, s2={s2}");
            Swap(ref s1, ref s2);
            Console.WriteLine($"   Після: s1={s1}, s2={s2}");

            // --- ЗАВДАННЯ 2: Min/Max ---
            Console.WriteLine("\n[2] Пошук Min/Max:");
            int[] nums = { 5, 12, -3, 8, 0 };
            FindMinMax(nums, out int minI, out int maxI);
            Console.WriteLine($"   Масив int: Min={minI}, Max={maxI}");

            double[] dbls = { 2.5, 9.1, 0.01, -5.5 };
            FindMinMax(dbls, out double minD, out double maxD);
            Console.WriteLine($"   Масив double: Min={minD}, Max={maxD}");

            // --- ЗАВДАННЯ 3: Універсальний клас ---
            Console.WriteLine("\n[3] Універсальний клас (порівняння):");
            MyGenericClass<int> comp = new MyGenericClass<int>();
            Console.WriteLine($"   Менше між 100 та 50: {comp.GetSmaller(100, 50)}");

            // --- ЗАВДАННЯ 4: Організації ---
            Console.WriteLine("\n[4] Список Організацій:");
            GenericList<Organization> orgList = new GenericList<Organization>();
            orgList.Add(new Organization("Google", 200000));
            orgList.Add(new Organization("Сільпо", 4500));
            orgList.PrintAll();

            Console.WriteLine("\nГотово! Натисни Enter для виходу.");
            Console.ReadLine();
        }

        // --- Методи ---
        public static void Swap<T>(ref T lhs, ref T rhs)
        {
            T temp = lhs;
            lhs = rhs;
            rhs = temp;
        }

        public static void FindMinMax<T>(T[] array, out T min, out T max) where T : IComparable<T>
        {
            min = array[0];
            max = array[0];
            foreach (T item in array)
            {
                if (item.CompareTo(min) < 0) min = item;
                if (item.CompareTo(max) > 0) max = item;
            }
        }
    }

    // --- Класи ---
    public class MyGenericClass<T> where T : IComparable<T>
    {
        public T GetSmaller(T a, T b) => a.CompareTo(b) < 0 ? a : b;
    }

    public class Organization
    {
        public string Name { get; set; }
        public int Staff { get; set; }
        public Organization(string n, int s) { Name = n; Staff = s; }
        public override string ToString() => $"   Організація: {Name}, Штат: {Staff}";
    }

    public class GenericList<T> where T : Organization
    {
        List<T> list = new List<T>();
        public void Add(T item) => list.Add(item);
        public void PrintAll() { foreach (var i in list) Console.WriteLine(i); }
    }
}