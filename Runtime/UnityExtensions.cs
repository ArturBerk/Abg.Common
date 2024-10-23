using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Abg
{
    public static class UnityExtensions
    {

        public static bool IsAncestorOf(this Transform expectedAncestor, Transform expectedDescendant)
        {
            while (expectedDescendant != null)
            {
                if (ReferenceEquals(expectedDescendant, expectedAncestor)) return true;
                expectedDescendant = expectedDescendant.parent;
            }

            return false;
        }

        public static bool IsDescendantOf(this Transform expectedDescendant, Transform expectedAncestor)
        {
            while (expectedDescendant != null)
            {
                if (ReferenceEquals(expectedDescendant, expectedAncestor)) return true;
                expectedDescendant = expectedDescendant.parent;
            }

            return false;
        }
        
        public static void GetTopLevelComponentsInChildren<T>(this Transform transform, IList<T> components)
        {
            for (int i = 0; i < transform.childCount; i++)
            {
                var child = transform.GetChild(i);

                var childTask = child.GetComponent<T>();
                if (childTask != null)
                {
                    components.Add(childTask);
                }
                else
                {
                    GetTopLevelComponentsInChildren(child, components);
                }
            }
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Destroy(this Object obj)
        {
            if (obj == null)
                return;
#if UNITY_EDITOR
            if (Application.isPlaying)
            {
                Object.Destroy(obj);
            }
            else
            {
                Object.DestroyImmediate(obj);
            }
#else
                Object.Destroy(obj);
#endif
        }
    }
}