using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    //Q3:A generic type or method can declare more than one independent type parameter.
    public class Pair<TKey, TValue>
    {
        public TKey Key { get; }
        public TValue Value { get; }

        public Pair(TKey key, TValue value)
        {
            Key = key;
            Value = value;

        }
        //Q4:A generic method declares its own type parameter, which the compiler can usually infer from the arguments.


        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }
        //Q5:
        public static T FindMax<T>(T[] items) where T : IComparable<T>
        {
            if (items == null || items.Length == 0)
                throw new ArgumentException("Array is empty", nameof(items));

            T max = items[0];
            foreach (T item in items)
            {
                if (item.CompareTo(max) > 0)
                    max = item;
            }
            return max;
        }
    }
}
