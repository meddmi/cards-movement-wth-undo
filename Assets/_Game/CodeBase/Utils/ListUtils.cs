using System.Collections.Generic;
using UnityEngine;

namespace CodeBase.Utils
{
    public static class ListUtils
    {
        public static T GetRandom<T>(this List<T> list)
        {
            return list.IsEmpty() ? default : list[Random.Range(0, list.Count)];
        }

        public static T GetRandomWithRemove<T>(this List<T> list)
        {
            if (list.Count == 0)
                return default;

            int randomIndex = Random.Range(0, list.Count);
            T result = list[randomIndex];
            list.RemoveAt(randomIndex);
            return result;
        }

        public static List<T> RandomizeList<T>(this List<T> list)
        {
            for (int i = 1; i < list.Count; i++)
            {
                int pos = Random.Range(0, i + 1);
                (list[i], list[pos]) = (list[pos], list[i]);
            }

            return list;
        }

        public static bool IsEmpty<T>(this List<T> list)
        {
            return list.Count == 0;
        }
    }
}