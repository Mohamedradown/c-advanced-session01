using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    public interface IRepository<T>where T :class
    {
        //Q6:A generic interface is a contract with a type parameter that can be implemented for different types.
        void Add(T entity);
        T GetById(int id);
        IEnumerable<T> GetAll();
        void Update(T entity);
        void Delete(int id);
    }
}
