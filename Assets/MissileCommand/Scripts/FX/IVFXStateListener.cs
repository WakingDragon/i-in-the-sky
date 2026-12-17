namespace BP.MissileCommand
{
    /// <summary>
    /// Any system implementing this will get the orders that control it so it can do clever things with itself
    /// </summary>
    public interface IVFXStateListener
    {
        void Initialise(); //happens once
        void Play();
        void Repack();
    }
}
