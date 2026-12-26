using System.Diagnostics.Metrics;
using System.Timers;
using static ConsoleApp1.Employee;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            //Q1: A generic class is a class declared with a type parameter such as T, which is specified when the class is used.Generics provide code reuse, compile-time type safety, and better performance by avoiding boxing and casting.



            // Q2
            var container = new Container<int>();
            container.Add(10);
            Console.WriteLine(container.Get(0));

            // Q3
            var pair = new Pair<int, string>(1, "Ahmed");
            Console.WriteLine($"{pair.Key}: {pair.Value}");

            // Q4
            int x = 1, y = 2;
            Swap(ref x, ref y);
            Console.WriteLine($"x = {x}, y = {y}");

            // Q5
            Console.WriteLine(FindMax(new[] { 3, 9, 4 }));

            // Q7, Q8
            var number = new ValueHolder<int> { Value = 5 };
            var text = new ReferenceHolder<string> { Value = "Hello" };
            Console.WriteLine($"{number.Value}, {text.Value}");

            // Q9
            var list = Create<List<int>>();
            Console.WriteLine(list.Count);

            // Q10
            PrintAll(new[] { new DemoReport() });

            // Q11
            var payroll = new Payroll<Employee>();
            Console.WriteLine(payroll.Total(new[] { new Employee { Salary = 5000 } }));

            // Q14
            var safe = new SafeList<int>();
            safe.Add(7);
            Console.WriteLine(safe.Get(0));
            Console.WriteLine(safe.Get(10)); // 0

            // Methods
            static void Swap<T>(ref T a, ref T b)
            {
                T temp = a;
                a = b;
                b = temp;
            }

            static T FindMax<T>(T[] items) where T : IComparable<T>
            {
                T max = items[0];
                foreach (T item in items)
                    if (item.CompareTo(max) > 0)
                        max = item;
                return max;
            }

            static T Create<T>() where T : new() => new T();

            static void PrintAll<T>(IEnumerable<T> items) where T : IPrintable
            {
                foreach (var item in items)
                    item.Print();
            }
        }



    }
    
}
