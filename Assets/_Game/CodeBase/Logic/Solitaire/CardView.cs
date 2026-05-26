using UnityEngine;
using UnityEngine.EventSystems;

namespace CodeBase.Logic.Solitaire
{
    public class CardView : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerUpHandler
    {
        [SerializeField] private SpriteRenderer _spriteRenderer;
        [SerializeField] private BoxCollider2D _boxCollider;
        
        private Camera _camera;
        private Transform _dragRoot;

        private Sprite _faceSprite;
        private Sprite _backSprite;
        private Transform _originalParent;
        private Vector3 _dragOffset;
        private Vector3 _originalPosition;
        private bool _isDragging;
        private bool _releaseHandled;
        private int _originalSortingOrder;

        public int CardId { get; private set; }
        public int SourceDeckIndex { get; private set; }
        public bool IsInteractable { get; private set; }

        public event System.Action<CardView, GameObject> ReleasedOverTarget;

        public void Construct(Transform parent, Transform dragRoot, Camera gameCamera, int cardId, int sourceDeckIndex, Vector3 localPosition)
        {
            _dragRoot = dragRoot;
            _camera = gameCamera;
            CardId = cardId;
            SourceDeckIndex = sourceDeckIndex;

            transform.SetParent(parent, false);
            transform.localPosition = localPosition;
            transform.localRotation = Quaternion.identity;
        }

        public void SetSprites(Sprite faceSprite, Sprite backSprite, bool showFace)
        {
            _faceSprite = faceSprite;
            _backSprite = backSprite;
            _spriteRenderer.sprite = showFace ? _faceSprite : _backSprite;
        }

        public void SetSortingOrder(int sortingOrder)
        {
            _spriteRenderer.sortingOrder = sortingOrder;
        }

        public void SetInteractable(bool interactable)
        {
            IsInteractable = interactable;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!IsInteractable)
            {
                return;
            }

            Vector3 worldPoint = ScreenToWorld(eventData.position);
            _dragOffset = transform.position - worldPoint;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (!IsInteractable)
            {
                return;
            }

            _releaseHandled = false;
            _isDragging = true;
            _originalParent = transform.parent;
            _originalPosition = transform.position;
            _originalSortingOrder = _spriteRenderer.sortingOrder;
            transform.SetParent(_dragRoot, true);
            _spriteRenderer.sortingOrder = 100;
            _boxCollider.enabled = false;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!_isDragging)
            {
                return;
            }

            transform.position = ScreenToWorld(eventData.position) + _dragOffset;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            HandleRelease(eventData);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            HandleRelease(eventData);
        }

        public void SnapBack()
        {
            transform.SetParent(_originalParent, true);
            transform.position = _originalPosition;
            _spriteRenderer.sortingOrder = _originalSortingOrder;
            _boxCollider.enabled = true;
            _isDragging = false;
        }

        public void CompleteMove()
        {
            _spriteRenderer.sortingOrder = _originalSortingOrder;
            _boxCollider.enabled = true;
            _isDragging = false;
        }

        private void HandleRelease(PointerEventData eventData)
        {
            if (!_isDragging || _releaseHandled)
            {
                return;
            }

            _releaseHandled = true;
            GameObject target = eventData.pointerCurrentRaycast.gameObject;
            ReleasedOverTarget?.Invoke(this, target);
        }

        private Vector3 ScreenToWorld(Vector2 screenPosition)
        {
            Vector3 worldPoint = _camera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, -_camera.transform.position.z));
            worldPoint.z = 0f;
            return worldPoint;
        }
    }
}
