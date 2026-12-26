using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    public class Employee
    {
        //Q11:It requires T to be a specific class or derive from it.
        public decimal Salary { get; set; }
        public class Payroll<T> where T : Employee
        {
            public decimal Total(IEnumerable<T> staff) => staff.Sum(e => e.Salary);
        }

    }
}
