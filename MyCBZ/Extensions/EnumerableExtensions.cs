using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Win_CBZ.Extensions.ArrayExtensions;
using static Win_CBZ.Extensions.EnumerableExtensions;

namespace Win_CBZ.Extensions
{
    public static class EnumerableExtensions
    {

        /// <summary>
        /// just like the forEach in JavaScript, but with a callback that
        /// returns a boolean to indicate whether to continue iterating or not.
        /// (True to continue, False to break)
        /// </summary>

        public static void EachUntil<T>(this IEnumerable<T> source, Func<T, bool> callback)
        {
            foreach (T item in source)
            {
                if (!callback(item))
                {
                    break;
                }
            }
        }

        /// <summary>
        /// just like the forEach in JavaScript
        /// </summary>
        public static void Each<T>(this IEnumerable<T> source, Action<T> callback)
        {
            foreach (T item in source)
            {
                callback(item);
            }
        }


        /// <summary>
        /// 
        /// Maps an array of type <b>TSource</b> to a new <c>IEnumerable</c>, transforming each element to type <b>TResult</b>
        /// inside the callback function
        /// 
        /// <para><c>
        /// var result = source.Map(x => x * 2);
        /// </c></para>
        /// 
        /// </summary>
        /// <typeparam name="TSource"></typeparam>
        /// <typeparam name="TResult">Result type</typeparam>
        /// <param name="source"></param>
        /// <param name="callback">An anonymous function that takes an element of type <b>TSource</b> and returns an element of type <b>TResult</b></param>
        /// <returns>IEnumerable&lt;TResult&gt;</returns>
        public static IEnumerable<TResult> Map<TSource, TResult>(this TSource[] source, Func<TSource, TResult> callback)
        {
            foreach (TSource item in source)
            {
                yield return callback(item);
            }
        }
    }
}
