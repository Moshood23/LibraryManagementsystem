using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace LibraryManagementSystem.Services.Interfaces
{
    public interface IRepository<T> where T : class
    {
        IEnumerable<T> GetAll();
        T GetById(int id);
        void Add(T entity);
        void Update(T entity);
        void Delete(int id);
        IEnumerable<T> Find(Expression<Func<T, bool>> predicate);
    }
}