using UnityEngine;

namespace CodeBase.Common.Components
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class FullScreenSprite : MonoBehaviour
    {
        private SpriteRenderer _spriteRenderer;
        private Camera _camera;

        private void Awake()
        {
            Initialize();
            RescaleSprite();
        }

        private void Initialize()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _camera = Camera.main;
        }

        private void RescaleSprite()
        {
            float cameraHeight = _camera.orthographicSize * 2;
            Vector2 cameraSize = new Vector2(_camera.aspect * cameraHeight, cameraHeight);
            Vector3 spriteSize = _spriteRenderer.sprite.bounds.size;
            Vector3 currentScale = transform.localScale;
            float scaleMultiplayer = cameraSize.x >= cameraSize.y ? cameraSize.x / spriteSize.x : cameraSize.y / spriteSize.y; 
            transform.localScale = currentScale * scaleMultiplayer;
        }

        [ContextMenu(nameof(ReinitializeAndRescale))]
        private void ReinitializeAndRescale()
        {
            Initialize();
            RescaleSprite();
        }
    }
}