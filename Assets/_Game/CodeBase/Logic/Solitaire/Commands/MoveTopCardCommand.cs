using CodeBase.Data;
using CodeBase.Data.Solitaire;
using UnityEngine;

namespace CodeBase.Logic.Solitaire.Commands
{
    public class MoveTopCardCommand : SolitaireCommand
    {
        private readonly int _fromStackIndex;
        private readonly GameModel _gameModel;
        private readonly int _toStackIndex;
        private readonly int _expectedCardId;

        private CardData _movedCard;

        public MoveTopCardCommand(GameModel gameModel, int fromStackIndex, int toStackIndex, int expectedCardId)
        {
            _gameModel = gameModel;
            _fromStackIndex = fromStackIndex;
            _toStackIndex = toStackIndex;
            _expectedCardId = expectedCardId;
        }

        public override void Execute()
        {
            IsExecuted = false;

            if (_fromStackIndex == _toStackIndex)
            {
                Debug.LogError("Cannot move card to the same stack.");
                return;
            }

            if (!_gameModel.IsValidStackIndex(_fromStackIndex) || !_gameModel.IsValidStackIndex(_toStackIndex))
            {
                Debug.LogError("Invalid stack index.");
                return;
            }

            if (!_gameModel.TryRemoveTopCard(_fromStackIndex, out _movedCard))
            {
                return;
            }

            if (_movedCard.Id != _expectedCardId)
            {
                _gameModel.TryAddCardToStack(_fromStackIndex, _movedCard);
                _movedCard = null;
                return;
            }

            if (!_gameModel.TryAddCardToStack(_toStackIndex, _movedCard))
            {
                _gameModel.TryAddCardToStack(_fromStackIndex, _movedCard);
                _movedCard = null;
                return;
            }

            IsExecuted = true;
            _gameModel.PublishChanged();
        }

        public override void Undo()
        {
            if (!IsExecuted || _movedCard == null)
            {
                return;
            }

            if (!_gameModel.TryRemoveTopCard(_toStackIndex, out CardData removedCard))
            {
                return;
            }

            if (removedCard.Id != _movedCard.Id)
            {
                _gameModel.TryAddCardToStack(_toStackIndex, removedCard);
                return;
            }

            if (!_gameModel.TryAddCardToStack(_fromStackIndex, removedCard))
            {
                _gameModel.TryAddCardToStack(_toStackIndex, removedCard);
                return;
            }

            IsExecuted = false;
            _gameModel.PublishChanged();
        }
    }
}
