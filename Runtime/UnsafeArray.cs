using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

namespace Abg
{
    public unsafe struct UnsafeRef<T> : IDisposable where T : unmanaged
    {
        private AllocatorManager.AllocatorHandle allocatorHandle;
        private T* element;

        public bool IsCreated
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get { return element != null; }
        }

        public ref T Value => ref UnsafeUtility.AsRef<T>(element);

        public UnsafeRef(T data, Allocator allocator) : this()
        {
            allocatorHandle = allocator;
            element = AllocatorManager.Allocate<T>(allocatorHandle);
            UnsafeUtility.AsRef<T>(element) = data;
        }

        public UnsafeRef(NativeReference<T> data) : this()
        {
            allocatorHandle = Allocator.None;
            element = data.GetUnsafePtrWithoutChecks();
        }

        public void Dispose()
        {
            if (IsCreated && allocatorHandle.ToAllocator > Allocator.None)
            {
                AllocatorManager.Free(allocatorHandle, element);
                allocatorHandle = AllocatorManager.Invalid;
            }
            element = null;
        }
    }
    
    [DebuggerTypeProxy(typeof(UnsafeArray<>.DebuggerProxy))]
    public unsafe struct UnsafeArray<T> : IEnumerable<T>, IDisposable where T : unmanaged
    {
        private AllocatorManager.AllocatorHandle allocatorHandle;
        private T* elements;
        private int length;

        public bool IsCreated
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get { return elements != null; }
        }

        public T* Elements
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get { return elements; }
        }

        public int Length
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get { return length; }
        }

        public ref T this[int index]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                if (index < 0 || index >= length) throw new IndexOutOfRangeException();
                return ref elements[index];
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ref T GetUnsafe(int index)
        {
            return ref elements[index];
        }

        public UnsafeArray(int length, AllocatorManager.AllocatorHandle allocator, bool clear = false) : this()
        {
            allocatorHandle = allocator;
            elements = AllocatorManager.Allocate<T>(allocatorHandle, length);
            this.length = length;
            if (clear)
                UnsafeUtility.MemClear(elements, length * UnsafeUtility.SizeOf<T>());
        }

        public UnsafeArray(T[] source, AllocatorManager.AllocatorHandle allocator) : this()
        {
            allocatorHandle = allocator;
            length = source.Length;
            elements = AllocatorManager.Allocate<T>(allocatorHandle, source.Length);
            fixed (T* sourcePtr = source)
            {
                UnsafeUtility.MemCpy(elements, sourcePtr, UnsafeUtility.SizeOf<T>() * length);
            }
        }
        
        public UnsafeArray(Span<T> source, AllocatorManager.AllocatorHandle allocator) : this()
        {
            allocatorHandle = allocator;
            length = source.Length;
            elements = AllocatorManager.Allocate<T>(allocatorHandle, source.Length);
            fixed (T* sourcePtr = source)
            {
                UnsafeUtility.MemCpy(elements, sourcePtr, UnsafeUtility.SizeOf<T>() * length);
            }
        }

        public void Dispose()
        { 
            if (allocatorHandle.ToAllocator > Allocator.None)
            {
                AllocatorManager.Free(allocatorHandle, elements);
                allocatorHandle = AllocatorManager.Invalid;
            }
            elements = null;
            length = 0;
        }

        public void CopyFrom(T[] array)
        {
            if (array.Length != this.Length) throw new Exception();
            fixed (T* source = array)
            {
                UnsafeUtility.MemCpy(elements, source, UnsafeUtility.SizeOf<T>() * Length);
            }
        }

        public void CopyFrom(NativeArray<T> array)
        {
            if (array.Length != this.Length) throw new Exception();
            UnsafeUtility.MemCpy(elements, array.GetUnsafeReadOnlyPtr(), UnsafeUtility.SizeOf<T>() * array.Length);
        }

        public void CopyFrom(UnsafeList<T> array)
        {
            if (array.Length != this.Length) throw new Exception();
            UnsafeUtility.MemCpy(elements, array.Ptr, UnsafeUtility.SizeOf<T>() * array.Length);
        }

        public void CopyTo(UnsafeList<T> array)
        {
            array.Length = length;
            UnsafeUtility.MemCpy(elements, array.Ptr, UnsafeUtility.SizeOf<T>() * array.Length);
        }

        public void CopyTo(UnsafeArray<T> array)
        {
            if (array.Length != Length)
                throw new Exception("Length!");
            UnsafeUtility.MemCpy(array.elements, elements, UnsafeUtility.SizeOf<T>() * array.Length);
        }
        
        public T[] ToArray()
        {
            var array = new T[Length];
            fixed (T* dest = array)
            {
                UnsafeUtility.MemCpy(dest, elements, UnsafeUtility.SizeOf<T>() * Length);
            }

            return array;
        }
        
        private class DebuggerProxy
        {
            public int Count;
            public T[] Items;

            public DebuggerProxy(UnsafeArray<T> collection)
            {
                Count = collection.Length;
                if (Count > 0)
                {
                    Items = new T[Count];
                    fixed (T* dest = Items)
                    {
                        UnsafeUtility.MemCpy(dest, collection.elements, UnsafeUtility.SizeOf<T>() * Count);
                    }
                }
            }
        }
        
        

        public IEnumerator<T> GetEnumerator()
        {
            return new Enumerator(this);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public struct Enumerator : IEnumerator<T>
        {
            private int index;
            private UnsafeArray<T> array;

            public Enumerator(UnsafeArray<T> array)
            {
                this.array = array;
                index = -1;
            }

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public bool MoveNext()
            {
                return ++index < array.Length;
            }

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public void Reset()
            {
                index = -1;
            }

            object IEnumerator.Current => Current;

            public T Current
            {
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                get => array[index];
            }

            public void Dispose()
            {
            }
        }
    }
}