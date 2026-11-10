using System.Numerics;

namespace Companion.Domain
{
    /// <summary>
    /// What the rules need to know about any character: where it is, where it looks and where its
    /// eyes are. It is seen eye to eye: that way, crouched behind a low wall, Joel stays hidden.
    /// </summary>
    public abstract class Character
    {
        public Vector3 Position { get; private set; }
        public Vector3 Direction { get; private set; } = Vector3.UnitZ;
        public Vector3 Eyes { get; private set; }

        public void Place(Vector3 position, Vector3 direction, Vector3 eyes)
        {
            Position = position;
            Direction = direction;
            Eyes = eyes;
        }
    }
}
