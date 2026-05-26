using System;
using CodeBase.Utils;

namespace CodeBase.Data.Extensions
{
    public class Publisher<T>
    {
        public Publisher()
        {
        }

        public Publisher(T initialValue)
        {
            Value = initialValue;
        }

        public T Value { get; private set; }
        public event Action<T> ValueChanged;

        public virtual void SetValue(T value)
        {
            Value = value;
            ValueChanged.TryToCall(Value);
        }
    }
}