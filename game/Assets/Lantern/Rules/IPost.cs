namespace Lantern.Rules
{
    /// <summary>
    /// What carries a WorldSession's bytes to another PC: FishNet in the game, a pretend line in a test. Each way is
    /// reliable and keeps the order.
    /// </summary>
    public interface IPost
    {
        /// <summary>to: the number of the Guest's connection, or WorldSession.TheHost from a Guest.</summary>
        void Send(int to, byte[] message);
    }
}
