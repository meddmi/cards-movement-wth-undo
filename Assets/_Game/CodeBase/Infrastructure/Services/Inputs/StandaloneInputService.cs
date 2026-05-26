using UnityEngine;

namespace CodeBase.Infrastructure.Services.Inputs
{
    public class StandaloneInputService: InputService
    {
        public override Vector2 Axis
        {
            get
            {
                Vector2 axis = UnityInputAxis();
                return axis;
            }
        }
    }
}