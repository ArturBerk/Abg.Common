using System;
using System.Collections.Generic;

namespace Abg
{
    public static class Arrays
    {
        public static void CreateOrReuse<T>(ref T[] array, int length)
        {
            if (array == null || array.Length != length) array = new T[length];
        }
        
        public static void Add<T>(ref T[] array, T value)
        {
            if (array == null) array = new T[1];
            else Array.Resize(ref array, array.Length + 1);
            array[array.Length - 1] = value;
        }

        public static void Add<T>(ref T[] array, IReadOnlyList<T> values)
        {
            var currentLength = 0;
            if (array == null)
            {
                array = new T[values.Count];
            }
            else
            {
                currentLength = array.Length;
                Array.Resize(ref array, array.Length + values.Count);
            }

            for (int i = 0; i < values.Count; i++)
            {
                array[currentLength + i] = values[i];
            }
        }

        public static void RemoveAt<T>(ref T[] array, int index)
        {
            if (array == null) throw new NullReferenceException();
            if (index < 0 || index >= array.Length) throw new IndexOutOfRangeException();

            if (index < array.Length - 1)
            {
                Array.Copy(array, index + 1, array, index, array.Length - (index + 1));
            }
            Array.Resize(ref array, array.Length - 1);
        }

        public static bool Remove<T>(ref T[] array, T value)
        {
            if (array == null) throw new NullReferenceException();
            var index = Array.IndexOf(array, value);
            if (index < 0) return false;
            if (index < array.Length - 1)
            {
                Array.Copy(array, index + 1, array, index, array.Length - (index + 1));
            }

            Array.Resize(ref array, array.Length - 1);
            return true;
        }
    }
}