using Il2CppInterop.Runtime.InteropTypes;

namespace HideoutSiege
{
    internal static class Interop
    {
        /// <summary>The same object. One of the game's by what it wraps: each look at one can give a new wrapper.</summary>
        internal static bool Same(object a, object b) =>
            a is Il2CppObjectBase x && b is Il2CppObjectBase y ? x.Pointer == y.Pointer : ReferenceEquals(a, b);
    }
}
