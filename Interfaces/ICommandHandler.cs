namespace WavFixer.Interfaces
{
    public interface ICommandHandler
    {
        void RegisterCommand(ICommand command);
        void HandleInput(string[] args);
    }
}