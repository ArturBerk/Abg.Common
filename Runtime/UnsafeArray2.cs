using System;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Mathematics;

namespace Abg
{
    public struct UnsafeArray2<T> : IDisposable where T : unmanaged
    {
        private UnsafeArray<T> data;
        private int2 size;

        public ref T this[int x, int y]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => ref data[y * size.x + x];
        }

        public UnsafeArray2(int2 size, AllocatorManager.AllocatorHandle allocatorHandle)
        {
            data = new UnsafeArray<T>(size.x * size.y, allocatorHandle, true);
            this.size = size;
        }

        public void Dispose()
        {
            data.Dispose();
        }
    }
}