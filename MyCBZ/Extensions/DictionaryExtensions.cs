using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Win_CBZ.Extensions
{
    public static class DictionaryExtensions
    {

        /// <summary>
        /// 
        /// Returns a new dictionary containing only the key-value pair with the specified key.
        /// 
        /// <code>
        /// var result = dict.Only("key");
        /// </code>
        /// </summary>
        /// 
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="V"></typeparam>
        /// <param name="source"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static Dictionary<T,V> Only<T, V>(this Dictionary<T, V> source, T key)
        {
            Dictionary<T, V> result = new Dictionary<T, V>();

            foreach (var item in source)
            {
                if (item.Key.Equals(key))
                {
                    result.Add(item.Key, item.Value);
                }
            }

            return result;
        }

        /// <summary>
        /// Returns entries whose keys are present in the specified array.
        /// </summary>
        /// <typeparam name="T">The type of the dictionary keys.</typeparam>
        /// <typeparam name="V">The type of the dictionary values.</typeparam>
        /// <param name="source">The dictionary to filter.</param>
        /// <param name="keys">The keys to include in the returned dictionary.</param>
        /// <returns>A dictionary containing entries with keys found in keys.</returns>
        public static Dictionary<T, V> Only<T, V>(this Dictionary<T, V> source, T[] keys)
        {
            Dictionary<T, V> result = new Dictionary<T, V>();

            foreach (var item in source)
            {
                if (keys.Contains(item.Key))
                {
                    result.Add(item.Key, item.Value);
                }
            }

            return result;
        }
    }
}
