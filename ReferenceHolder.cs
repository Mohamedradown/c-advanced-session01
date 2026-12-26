using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    public class ReferenceHolder<T> where T:class
    {
        //Q8:It restricts T to reference types.
        public T Value { get; set; }
        //Q9:It requires T to have a public parameterless constructor.
        public static T Create<T>() where T : new() => new T();

    }
}
