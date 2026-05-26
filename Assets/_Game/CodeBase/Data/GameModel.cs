using System;
using System.Collections.Generic;
using CodeBase.Data.Solitaire;
using UnityEngine;

namespace CodeBase.Data
{
    [Serializable]
    public class GameModel
    {
        private readonly List<CardStackState> _stacks = new();

        public IReadOnlyList<CardStackState> Stacks => _stacks;
        public event Action Changed;

        public void CleanUp()
        {
            _stacks.Clear();
            NotifyChanged();
        }

        public void AddStack(CardStackState stack)
        {
            _stacks.Add(stack);
        }

        public bool IsValidStackIndex(int index)
        {
            return index >= 0 && index < _stacks.Count;
        }

        public bool TryRemoveTopCard(int stackIndex, out CardData card)
        {
            card = null;

            if (!IsValidStackIndex(stackIndex))
            {
                Debug.LogError("Invalid stack index: " + stackIndex);
                return false;
            }

            CardStackState stack = _stacks[stackIndex];

            if (!stack.HasCards)
            {
                Debug.LogError("Stack is empty.");
                return false;
            }

            card = stack.TopCard;
            stack.Cards.RemoveAt(stack.Cards.Count - 1);
            return true;
        }

        public bool TryAddCardToStack(int stackIndex, CardData card)
        {
            if (!IsValidStackIndex(stackIndex) || card == null)
            {
                Debug.LogError("Invalid stack index or card: " + stackIndex + ", " + card);
                return false;
            }

            _stacks[stackIndex].Cards.Add(card);
            return true;
        }

        public void PublishChanged()
        {
            NotifyChanged();
        }

        private void NotifyChanged()
        {
            Changed?.Invoke();
        }
    }
}