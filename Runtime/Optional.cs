using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Abg
{
    [DebuggerDisplay("{DebuggerValue}")]
    public struct Optional<T>
    {
        public T Value;
        public bool HasValue;

        private string DebuggerValue => HasValue ? Value?.ToString() : "Null";

        public Optional(T value) : this()
        {
            Value = value;
            HasValue = true;
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator T(Optional<T> o)
        {
            return o.Value;
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator Optional<T>(T v)
        {
            return new Optional<T>(v);
        }
    }
}