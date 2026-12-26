using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace ConsoleApp1
{
    internal class BaseEntity
    {
        //Q12:Separate them with commas: class, struct or a base class comes first, then interfaces, and new() last.Each type parameter has its own where clause.
        public int Id { get; set; }
        public class Manager<TEntity, TKey>
        where TEntity : BaseEntity, IComparable<TEntity>, new()
        where TKey : struct
        {
            public TEntity Create() => new TEntity();
        }
        //Q13:It returns the default value of T: null for reference types, 0 for numbers, false for bool, and a struct with all fields set to their defaults.
    }
}
