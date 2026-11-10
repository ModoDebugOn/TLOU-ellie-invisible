using Companion.Application;
using Companion.Presentation;
using UnityEngine;

namespace Companion.Infrastructure
{
    /// <summary>
    /// Answers Ellie with Joel's camera and Unity's physics: a point is seen if it falls inside the frame
    /// and no wall stands between the camera and it. Characters do not block (as in the hunter's vision).
    /// </summary>
    public sealed class PhysicalJoelView : IJoelView
    {
        readonly Camera camera;
        readonly LayerMask walls;

        public PhysicalJoelView(Camera camera, LayerMask walls)
        {
            this.camera = camera;
            this.walls = walls;
        }

        public bool SeesPoint(System.Numerics.Vector3 point)
        {
            Vector3 world = point.ToUnity();

            Vector3 screen = camera.WorldToViewportPoint(world);
            bool insideFrame = screen.z > 0f && screen.x >= 0f && screen.x <= 1f && screen.y >= 0f && screen.y <= 1f;
            if (!insideFrame) return false;

            return !Physics.Linecast(camera.transform.position, world, walls, QueryTriggerInteraction.Ignore);
        }
    }
}
