using System.Runtime.CompilerServices;
using UnityEngine;

namespace Abg
{
    public static class MathExtensions
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetBit(this byte[] array, int byteIndex, int bitIndex, bool state)
        {
            SetBit(ref array[byteIndex], bitIndex, state);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetBit(ref byte s, int bitIndex, bool state)
        {
            s = state ? (byte)(s | (1 << bitIndex)) : (byte)(s & ~(1 << bitIndex));
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 ToXZ(in this Vector3 v)
        {
            return new Vector2(v.x, v.z);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 ToX0Y(in this Vector2 v)
        {
            return new Vector3(v.x, 0, v.y);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 ToX_Y(in this Vector2 v, float y)
        {
            return new Vector3(v.x, y, v.y);
        }
    }
}