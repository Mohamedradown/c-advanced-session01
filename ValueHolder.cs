using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Text;

namespace ConsoleApp1
{
    public class ValueHolder<T> where T :struct
    {
        //Q7:It restricts T to non - nullable value types.

        public T? Value { get; set; }
    }
}
