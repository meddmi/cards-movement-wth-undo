using UnityEngine;

namespace CodeBase.Infrastructure.Services.Inputs
{
    public abstract class InputService : IInputService
    {
        protected const string Horizontal = "Horizontal";

        public abstract Vector2 Axis { get; }
  
        protected static Vector2 UnityInputAxis() => 
            new Vector2(Input.GetAxis(Horizontal), 0f);
    }
}