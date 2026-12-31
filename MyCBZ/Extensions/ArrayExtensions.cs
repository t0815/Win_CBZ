using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static Win_CBZ.Extensions.EnumerableExtensions;

namespace Win_CBZ.Extensions
{
    public static class ArrayExtensions
    {
        public delegate void EachCallbackArray<T>(T item);

        public delegate T MapCallbackEnumerable<T>(T item);

        public static void Each<T>(this T[] source, EachCallbackArray<T> callback)
        {
            foreach (T item in source)
            {
                callback(item);
            }
        }

        /// <summary>
        /// 
        public static IEnumerable<T> Map<T>(this T[] source, MapCallbackEnumerable<T> callback)
        {
            foreach (T item in source)
            {
                yield return callback(item);
            }
        }
    }
}
