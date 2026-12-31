using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Win_CBZ.Extensions
{
    public static class DictionaryExtensions
    {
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
    }
}
