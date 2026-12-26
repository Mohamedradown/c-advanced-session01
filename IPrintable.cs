using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    public interface IPrintable
    {
        //Q10:It requires T to implement a specific interface.
        void Print();
        public static void PrintAll<T>(IEnumerable<T> items) where T : IPrintable
        {
            foreach (var item in items)
                item.Print();
        }
    }


}
