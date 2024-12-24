using System;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

namespace Abg
{
    public static unsafe class NativeUtilites
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Span<T> AsSpan<T>(this UnsafeList<T> list) where T : unmanaged
        {
            return new Span<T>(list.Ptr, list.Length);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Span<T> AsSpan<T>(this UnsafeArray<T> list) where T : unmanaged
        {
            return new Span<T>(list.Elements, list.Length);
        }

        public static NativeArray<U> ConvertToTempArray<T, U>(this Span<T> span) 
            where T : unmanaged
            where U : unmanaged
        {
            if (span.Length < 0)
                throw new ArgumentOutOfRangeException(nameof(span.Length), "Length must be >= 0");

            fixed (T* objPtr = &span.GetPinnableReference())
            {
                var array = NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<U>(objPtr, span.Length,
                    Allocator.None);
#if ENABLE_UNITY_COLLECTIONS_CHECKS
                NativeArrayUnsafeUtility.SetAtomicSafetyHandle(ref array,
                    AtomicSafetyHandle.GetTempUnsafePtrSliceHandle());
#endif
                return array;
            }
        }
        
        public static NativeArray<T> ConvertToTempArray<T>(this Span<T> span) where T : unmanaged
        {
            if (span.Length < 0)
                throw new ArgumentOutOfRangeException(nameof(span.Length), "Length must be >= 0");

            fixed (T* objPtr = &span.GetPinnableReference())
            {
                var array = NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<T>(objPtr, span.Length,
                    Allocator.None);
#if ENABLE_UNITY_COLLECTIONS_CHECKS
                NativeArrayUnsafeUtility.SetAtomicSafetyHandle(ref array,
                    AtomicSafetyHandle.GetTempUnsafePtrSliceHandle());
#endif
                return array;
            }
        }
    }
}