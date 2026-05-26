using CodeBase.Infrastructure;

namespace CodeBase.Logic.Solitaire.Commands
{
    public abstract class SolitaireCommand : ICommand
    {
        public bool IsExecuted { get; protected set; }

        public abstract void Execute();
        public abstract void Undo();
    }
}
