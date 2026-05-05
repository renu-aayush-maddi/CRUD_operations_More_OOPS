using Notification_System.Interfaces;

namespace Notification_System.Repositories
{
    internal abstract class AbstractRepository<K,T>: IRepository<K,T> where T : class
    {
        protected Dictionary<K, T> items;

        public abstract T Add(T item);

        public T? Get(K key)
        {
            if (items.ContainsKey(key))
                return items[key];

            return null;
        }

        public List<T> GetAll()
        {
            if(items.Count == 0)
            {
                return null;
            }
            return items.Values.ToList();
        }

        public T? Update(K key, T item)
        {
            if (!items.ContainsKey(key))
            {
                return null;     
            }
            items[key] = item;
            return item;
        }
        public T? Delete(K key)
        {
            if (!items.ContainsKey(key))
                return null;

            T item = items[key];
            items.Remove(key);
            return item;
        }

    }

}