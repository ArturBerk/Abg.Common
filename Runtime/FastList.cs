using System;
using System.Runtime.CompilerServices;

namespace Abg
{
    public struct FastList<T>
    {
        private T[] buffer;
        private int count;

        public FastList(int initialSize)
        {
            count = 0;
            buffer = new T[initialSize];
        }

        public int Count
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => count;
        }

        public ref T this[int i]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => ref buffer[i];
        }

        public void Add(in T item)
        {
            if (count == buffer.Length)
                AllocateMore();

            buffer[count++] = item;
        }

        public void Clear()
        {
            Array.Clear(buffer, 0, buffer.Length);
            count = 0;
        }

        /// <summary>
        ///     Careful, you could keep on holding references you don't want to hold to anymore
        ///     Use DeepClear in case.
        /// </summary>
        public void FastClear()
        {
            count = 0;
        }

        public void Release()
        {
            count = 0;
            buffer = null;
        }

        public void Resize(int newSize)
        {
            if (newSize > buffer.Length)
            {
                AllocateMore(newSize);
            }
            count = newSize;
        }

        private void AllocateMore()
        {
            Array.Resize(ref buffer, buffer.Length == 0 ? 4 : (int)Math.Ceiling(buffer.Length * 1.4));
        }

        private void AllocateMore(int newSize)
        {
            var oldLength = buffer.Length;

            while (oldLength < newSize)
                oldLength = (int)Math.Ceiling(oldLength * 1.4);

            Array.Resize(ref buffer, oldLength);
        }

        public void Trim()
        {
            if (count < buffer.Length)
                Resize(count);
        }

        public T[] ToArray()
        {
            var result = new T[count];
            Array.Copy(buffer, result, count);
            return result;
        }

        public Span<T> AsSpan()
        {
            return buffer.AsSpan(0, count);
        }

        public MemoryEnumerator<T> GetEnumerator()
        {
            return new MemoryEnumerator<T>(new Memory<T>(buffer, 0, count));
        }

        public void RemoveAt(int index)
        {
            Arrays.RemoveAt(ref buffer, index);
            count--;
        }
    }
}