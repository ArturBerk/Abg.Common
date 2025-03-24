using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace Abg
{
    public static class TransformExtensions
    {
        public static void GetChildrenOfType<TItem, TStop>(this Transform transform, List<TItem> result)
        {
            using var _ = ListPool<TItem>.Get(out var modulesList);
            transform.GetComponents(modulesList);
            if (modulesList.Count > 0)
                result.AddRange(modulesList);
            foreach (Transform child in transform.transform)
            {
                if (child.TryGetComponent<TStop>(out var t))
                    continue;
                GetChildrenOfType<TItem, TStop>(child, result);
            }
        }

        public static void GetChildrenOfType<TItem>(this Transform transform, List<TItem> result,
            Func<Transform, bool> stopPredicate = null)
        {
            using var _ = ListPool<TItem>.Get(out var modulesList);
            transform.GetComponents(modulesList);
            if (modulesList.Count > 0)
                result.AddRange(modulesList);
            foreach (Transform child in transform.transform)
            {
                if (stopPredicate != null && stopPredicate(child))
                    continue;
                GetChildrenOfType(child, result);
            }
        }
    }
}