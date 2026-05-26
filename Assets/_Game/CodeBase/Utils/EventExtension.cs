using System;

namespace CodeBase.Utils
{
    public static class EventExtension
    {
        public static void TryToCall(this Action action)
        {
            action?.Invoke();
        }

        public static void TryToCall<T>(this Action<T> action, T arg)
        {
            action?.Invoke(arg);
        }

        public static void TryToCall<T, K>(this Action<T, K> action, T arg1, K arg2)
        {
            action?.Invoke(arg1, arg2);
        }
    }
}