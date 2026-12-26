using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    public class DemoReport: IPrintable
    {
        public void Print() => Console.WriteLine("Report");


    }
}
