using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.IO;

namespace GameStore.Common.Services
{
    public interface ICrudServiceAsync<T> : IEnumerable<T>
    {
        Task<bool> CreateAsync(T element);
        Task<T> ReadAsync(Guid id);
        Task<IEnumerable<T>> ReadAllAsync();
        Task<IEnumerable<T>> ReadAllAsync(int page, int amount);
        Task<bool> UpdateAsync(T element);
        Task<bool> RemoveAsync(T element);
        Task<bool> SaveAsync();
    }

    public class CrudServiceAsync<T> : ICrudServiceAsync<T> where T : class
    {
        private readonly List<T> _items = new List<T>();

        private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

        public string FilePath { get; set; } = "data.json";

        public async Task<bool> CreateAsync(T element)
        {
            await _semaphore.WaitAsync();

            try
            {
                _items.Add(element);

                return true;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<T> ReadAsync(Guid id)
        {
            await Task.Delay(1);

            var property = typeof(T).GetProperty("Id");

            return _items.FirstOrDefault(x =>
                (Guid)property.GetValue(x) == id);
        }

        public async Task<IEnumerable<T>> ReadAllAsync()
        {
            await Task.Delay(1);

            return _items;
        }

        public async Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
        {
            await Task.Delay(1);

            return _items
                .Skip((page - 1) * amount)
                .Take(amount);
        }

        public async Task<bool> UpdateAsync(T element)
        {
            await Task.Delay(1);

            return true;
        }

        public async Task<bool> RemoveAsync(T element)
        {
            await _semaphore.WaitAsync();

            try
            {
                _items.Remove(element);

                return true;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<bool> SaveAsync()
        {
            await _semaphore.WaitAsync();

            try
            {
                string json = JsonSerializer.Serialize(
                    _items,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });

                await File.WriteAllTextAsync(FilePath, json);

                return true;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public IEnumerator<T> GetEnumerator()
        {
            return _items.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}