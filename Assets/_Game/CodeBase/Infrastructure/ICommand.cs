namespace CodeBase.Infrastructure
{
    public interface ICommand
    {
        void Execute();
        void Undo();
    }
}