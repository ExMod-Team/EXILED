// -----------------------------------------------------------------------
// <copyright file="CollectionExtensions.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Extensions
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    /// A set of extensions for easily interact with collections.
    /// </summary>
    public static class CollectionExtensions
    {
        /// <summary>
        /// Removes elements from the enumerable that satisfy the specified condition.
        /// </summary>
        /// <typeparam name="T">The type of elements in the enumerable.</typeparam>
        /// <param name="enumerable">The enumerable to remove elements from.</param>
        /// <param name="func">The condition used to determine which elements to remove.</param>
        /// <returns>A new enumerable with elements removed based on the specified condition.</returns>
        public static IEnumerable<T> RemoveSpecified<T>(this IEnumerable<T> enumerable, Func<T, bool> func)
        {
            foreach (T item in enumerable)
            {
                if (!func(item))
                {
                    yield return item;
                }
            }
        }

        /// <summary>
        /// Gets a random item from an <see cref="IEnumerable{T}"/>.
        /// </summary>
        /// <param name="enumerable">The <see cref="IEnumerable{T}"/> to get the item from.</param>
        /// <typeparam name="T">Type of <see cref="IEnumerable{T}"/> elements.</typeparam>
        /// <returns>A random item from the <see cref="IEnumerable{T}"/>.</returns>
        public static T Random<T>(this IEnumerable<T> enumerable) =>
            (enumerable as IList<T> ?? enumerable.ToArray()) is { Count: > 0 } arr ? arr[UnityEngine.Random.Range(0, arr.Count)] : throw new InvalidOperationException("The provided IEnumerable must contain at least 1 element!");

        /// <summary>
        /// Gets a random item from an <see cref="IEnumerable{T}"/> given a condition.
        /// </summary>
        /// <param name="enumerable">The <see cref="IEnumerable{T}"/> to get the item from.</param>
        /// <typeparam name="T">Type of <see cref="IEnumerable{T}"/> elements.</typeparam>
        /// <param name="predicate">The specified condition.</param>
        /// <returns>A random item from the <see cref="IEnumerable{T}"/> matching the given condition.</returns>
        public static T Random<T>(this IEnumerable<T> enumerable, Func<T, bool> predicate) =>
            enumerable.Where(predicate).Random();

        /// <summary>
        /// Shuffles an <see cref="IEnumerable{T}"/>.
        /// </summary>
        /// <typeparam name="T">The type of the elements of <see cref="IEnumerable{T}"/>.</typeparam>
        /// <param name="enumerable">The <see cref="IEnumerable{T}"/>.</param>
        /// <param name="iterations">The amount of times to repeat the shuffle operation.</param>
        /// <exception cref="ArgumentNullException">Thrown when the <see cref="IEnumerable{T}"/> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the amount of iterations is less than 1.</exception>
        /// <returns>A shuffled version of the <see cref="IEnumerable{T}"/>.</returns>
        public static IEnumerable<T> Shuffle<T>(this IEnumerable<T> enumerable, int iterations = 1)
        {
            if (enumerable is null)
                throw new ArgumentNullException(nameof(enumerable));
            if (iterations < 1)
                throw new ArgumentOutOfRangeException(nameof(iterations));

            T[] array = enumerable.ToArray();

            for (int i = 0; i < iterations; i++)
            {
                array.ShuffleList();
            }

            return array;
        }
    }
}