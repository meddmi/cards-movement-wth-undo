using System.Collections.Generic;
using CodeBase.Data;
using CodeBase.Data.Solitaire;
using CodeBase.Infrastructure.Factory;
using CodeBase.Logic.HUD;
using CodeBase.Logic.Solitaire.Commands;
using UnityEngine;

namespace CodeBase.Logic.Solitaire
{
    public class SolitaireBoardController : MonoBehaviour
    {
        private const float CardStackOffset = 0.25f;
        
        private readonly float[] _deckPositions = { -4.5f, 0f, 4.5f };
        private readonly List<DeckView> _deckViews = new();
        private readonly List<CardView> _cardViews = new();

        private GameModel _gameModel;
        private Hud _hud;
        private Camera _camera;
        private Transform _dragRoot;
        private SolitaireBoardInitializer _boardInitializer;
        private SolitaireCommandHistory _commandHistory;
        private IGameFactory _gameFactory;

        public void Construct(Hud hud, GameModel gameModel, int undoCapacity, IGameFactory gameFactory, Camera gameCamera)
        {
            _hud = hud;
            _gameModel = gameModel;
            _gameFactory = gameFactory;
            _camera = gameCamera;
            _boardInitializer = new SolitaireBoardInitializer();
            _commandHistory = new SolitaireCommandHistory(undoCapacity);

            _gameModel.Changed += Refresh;
            _hud.UndoClicked += OnUndoClicked;
            _hud.SetStatus("Drag the top card to another stack. Invalid drops snap back.");

            CreateRoots();
            _boardInitializer.Initialize(_gameModel);
            BuildBoard();
            Refresh();
        }

        private void OnDestroy()
        {
            if (_gameModel != null)
            {
                _gameModel.Changed -= Refresh;
            }

            if (_hud != null)
            {
                _hud.UndoClicked -= OnUndoClicked;
            }
        }

        private void CreateRoots()
        {
            _dragRoot = new GameObject("SolitaireDragRoot").transform;
            _dragRoot.SetParent(transform, false);
        }

        private void BuildBoard()
        {
            for (int i = 0; i < _gameModel.Stacks.Count; i++)
            {
                DeckView deckView = _gameFactory.CreateDeck(transform);
                deckView.name = $"Deck_{i}";
                deckView.Construct(transform, i, new Vector3(_deckPositions[i], 0f, 0f));
                _deckViews.Add(deckView);
            }
        }

        private void OnUndoClicked()
        {
            bool undone = _commandHistory.UndoLast();
            _hud.SetStatus(undone ? "Last move reverted." : "Nothing to undo.");
            Refresh();
        }

        private void OnCardReleased(CardView cardView, GameObject targetObject)
        {
            DeckView targetDeck = targetObject != null ? targetObject.GetComponentInParent<DeckView>() : null;

            if (targetDeck == null || targetDeck.DeckIndex == cardView.SourceDeckIndex)
            {
                cardView.SnapBack();
                return;
            }

            MoveTopCardCommand command = new(
                _gameModel,
                cardView.SourceDeckIndex,
                targetDeck.DeckIndex,
                cardView.CardId);

            bool moved = _commandHistory.Execute(command);

            if (!moved)
            {
                cardView.SnapBack();
                _hud.SetStatus("Move failed.");
                return;
            }

            cardView.CompleteMove();
            _hud.SetStatus($"Moved top card to Stack {targetDeck.DeckIndex + 1}.");
            Refresh();
        }

        private void Refresh()
        {
            if (_gameModel == null || _hud == null)
            {
                return;
            }

            ClearCards();

            for (int deckIndex = 0; deckIndex < _deckViews.Count; deckIndex++)
            {
                CardStackState stack = _gameModel.Stacks[deckIndex];
                DeckView deckView = _deckViews[deckIndex];

                for (int cardIndex = 0; cardIndex < stack.Cards.Count; cardIndex++)
                {
                    CardData card = stack.Cards[cardIndex];
                    bool isTopCard = cardIndex == stack.Cards.Count - 1;
                    CreateCard(deckView, card, deckIndex, cardIndex, isTopCard);
                }
            }

            _hud.SetUndoInteractable(_commandHistory.CanUndo);
        }

        private void CreateCard(DeckView deckView, CardData card, int deckIndex, int cardIndex, bool isTopCard)
        {
            CardView cardView = _gameFactory.CreateCard(deckView.CardsRoot);
            cardView.name = $"Card_{card.Id}";
            Vector3 localPosition = new(0f, -cardIndex * CardStackOffset, 0f);

            cardView.Construct(deckView.CardsRoot, _dragRoot, _camera, card.Id, deckIndex, localPosition);
            cardView.SetSprites(
                _gameFactory.GetCardSprite(card.FaceSpriteName),
                _gameFactory.GetCardSprite(card.BackSpriteName),
                isTopCard);
            cardView.SetSortingOrder(cardIndex);
            cardView.SetInteractable(isTopCard);
            cardView.ReleasedOverTarget += OnCardReleased;
            _cardViews.Add(cardView);
        }

        private void ClearCards()
        {
            for (int i = 0; i < _cardViews.Count; i++)
            {
                if (_cardViews[i] != null)
                {
                    _cardViews[i].ReleasedOverTarget -= OnCardReleased;
                    Destroy(_cardViews[i].gameObject);
                }
            }

            _cardViews.Clear();
        }
    }
}
