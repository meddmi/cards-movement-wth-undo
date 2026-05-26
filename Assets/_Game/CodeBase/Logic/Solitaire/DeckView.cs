using UnityEngine;

namespace CodeBase.Logic.Solitaire
{
    public class DeckView : MonoBehaviour
    {
        private static Sprite _placeholderSprite;

        [SerializeField] private SpriteRenderer _spriteRenderer;
        [SerializeField] private BoxCollider2D _boxCollider;
        [SerializeField] private Transform _сardsRoot;

        public int DeckIndex { get; private set; }
        public Transform CardsRoot => _сardsRoot;

        public void Construct(Transform parent, int deckIndex, Vector3 position)
        {
            DeckIndex = deckIndex;

            transform.SetParent(parent, false);
            transform.position = position;
        }
    }
}
