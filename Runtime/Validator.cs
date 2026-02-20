using UnityEngine;

namespace Fofanius.Tool.Timeline.EventTrack
{
    internal static class Validator
    {
        internal static bool WarnIfReferenceIsNull<T>(T reference, string message = null)
        {
            if (reference is not null) return false;

            Debug.LogWarning(message ?? $"Reference of type {typeof(T)} is null or missing!");
            return true;
        }

        internal static bool WarnIfNotEquals<T>(T a, T b, string message = null)
        {
            var equalityResult = Equals(a, b);
            if (equalityResult) return false;

            Debug.LogWarning(message ?? $"Objects of type {typeof(T)} are not equal: {a} != {b}!");
            return true;
        }
    }
}