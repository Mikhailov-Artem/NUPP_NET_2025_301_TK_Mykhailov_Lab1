using System;
using System.Collections.Generic;
using System.Linq;
using GameStore.Common.Models;

namespace GameStore.Common.Services
{
    // generic CRUD service
    public class CrudService<T> : ICrudService<T> where T : Product
    {
        private List<T> _items = new List<T>();

        public void Create(T element)
        {
            _items.Add(element);
        }

        public T Read(Guid id)
        {
            return _items.FirstOrDefault(x => x.Id == id);
        }

        public IEnumerable<T> ReadAll()
        {
            return _items;
        }

        public void Update(T element)
        {
            var oldItem = Read(element.Id);

            if (oldItem != null)
            {
                _items.Remove(oldItem);
                _items.Add(element);
            }
        }

        public void Remove(T element)
        {
            _items.Remove(element);
        }
    }
}
