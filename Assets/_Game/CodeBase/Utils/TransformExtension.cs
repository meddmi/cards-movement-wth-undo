using UnityEngine;

namespace CodeBase.Utils
{
    public static class TransformExtension 
    {
        public static void TurnAlongDirection(this Transform transform, float positionX)
        {
            Vector3 scale = transform.localScale;
            int direction = transform.position.x > positionX ? 1 : -1;
            float newScaleX = Mathf.Abs(transform.localScale.x) * direction;
            transform.localScale = new Vector3(newScaleX, scale.y, scale.z);
        }
    }
}