using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    public class Container<T>
    {
        private readonly List<T> _items = new();

        public void Add(T item) => _items.Add(item);

        public T Get(int index) => _items[index];
    }
}
