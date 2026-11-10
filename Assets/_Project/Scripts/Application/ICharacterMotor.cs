using System.Numerics;

namespace Companion.Application
{
    /// <summary>
    /// What the AI asks Unity for in order to move a character. The logic decides where to go;
    /// how to get there (finding the path, dodging obstacles) is up to whoever implements this.
    /// </summary>
    public interface ICharacterMotor
    {
        void GoTo(Vector3 point);

        void Stop();
    }
}
