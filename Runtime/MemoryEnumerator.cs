using System;
using System.Collections;
using System.Collections.Generic;

namespace Abg
{
    public struct MemoryEnumerator<T> : IEnumerator<T>
    {
        private readonly Memory<T> data;
        private int index;

        public MemoryEnumerator(Memory<T> data)
        {
            this.data = data;
            index = 0;
        }

        public bool MoveNext()
        {
            return index++ < data.Length;
        }

        public void Reset()
        {
            index = 0;
        }

        public T Current => data.Span[index];

        object IEnumerator.Current => Current;

        public void Dispose()
        {
        }
    }
}