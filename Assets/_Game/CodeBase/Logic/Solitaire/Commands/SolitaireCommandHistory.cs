using System;
using System.Collections.Generic;

namespace CodeBase.Logic.Solitaire.Commands
{
    public class SolitaireCommandHistory
    {
        private readonly int _capacity;
        private readonly List<SolitaireCommand> _history = new();

        public SolitaireCommandHistory(int capacity)
        {
            if (capacity < 1)
                throw new ArgumentOutOfRangeException(nameof(capacity), capacity, "Undo capacity must be at least 1.");

            _capacity = capacity;
        }

        public bool CanUndo => _history.Count > 0;

        public bool Execute(SolitaireCommand command)
        {
            if (command == null)
                return false;

            command.Execute();

            if (!command.IsExecuted)
                return false;

            _history.Add(command);

            if (_history.Count > _capacity)
                _history.RemoveAt(0);

            return true;
        }

        public bool UndoLast()
        {
            if (!CanUndo)
                return false;

            SolitaireCommand command = _history[^1];
            _history.RemoveAt(_history.Count - 1);
            command.Undo();
            return true;
        }

        public void Clear()
        {
            _history.Clear();
        }
    }
}
