namespace Robot.Core.Interfaces
{
    public interface IScenario
    {
        string Name { get; }
        void Execute();
    }
}
