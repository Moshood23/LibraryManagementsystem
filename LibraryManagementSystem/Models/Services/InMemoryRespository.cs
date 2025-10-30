using LibraryManagementSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace LibraryManagementSystem.Services
{
    public class InMemoryRepository<T> : IRepository<T> where T : class
    {
        protected static List<T> _items = new List<T>();
        protected static int _nextId = 1;

        public virtual IEnumerable<T> GetAll()
        {
            return _items.ToList();
        }

        public virtual T GetById(int id)
        {
            var idProperty = typeof(T).GetProperty("Id");
            return _items.FirstOrDefault(item => (int)idProperty.GetValue(item) == id);
        }

        public virtual void Add(T entity)
        {
            var idProperty = typeof(T).GetProperty("Id");
            idProperty.SetValue(entity, _nextId++);
            _items.Add(entity);
        }

        public virtual void Update(T entity)
        {
            var idProperty = typeof(T).GetProperty("Id");
            var id = (int)idProperty.GetValue(entity);
            var existing = GetById(id);
            if (existing != null)
            {
                _items.Remove(existing);
                _items.Add(entity);
            }
        }

        public virtual void Delete(int id)
        {
            var item = GetById(id);
            if (item != null)
            {
                _items.Remove(item);
            }
        }

        public virtual IEnumerable<T> Find(Expression<Func<T, bool>> predicate)
        {
            return _items.AsQueryable().Where(predicate).ToList();
        }
    }
}