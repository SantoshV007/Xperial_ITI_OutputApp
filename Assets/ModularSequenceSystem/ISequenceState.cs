namespace ModularSequenceSystem
{
    /// <summary>
    /// Interface for state implementation in the Modular Sequence system.
    /// </summary>
    public interface ISequenceState
    {
        void Enter();
        void Update();
        void Exit();
    }
}
