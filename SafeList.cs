using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    public class SafeList<T>
    {
        private readonly List<T> _items = new();

        public void Add(T item) => _items.Add(item);

        public T? Get(int index)
        {
            if (index < 0 || index >= _items.Count)
                return default;

            return _items[index];

        }
    }
}
//Q15: Covariance allows a generic type of a derived type to be used where one of a base type is expected. The out keyword marks T as output only.
//Q16: Contravariance allows a generic type of a base type to be used where one of a derived type is expected. The in keyword marks T as input only.
//Q17:  
//Covariance   
//in
//Base to derived
//Input (parameter)
//IComparer<in T> 
//    -----
//Contravariance    
//out
//Derived to base
//Output (return)
//IEnumerable<out T>

//Q18: Each closed generic type has its own copy of the static members.
