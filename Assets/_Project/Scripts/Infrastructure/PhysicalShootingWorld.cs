using System;
using Companion.Application;
using Companion.Presentation;
using UnityEngine;

namespace Companion.Infrastructure
{
    /// <summary>
    /// Answers Joel with Unity's physics: a ray leaving from the center of the camera. Joel does not count
    /// (the camera is right behind him); the first thing it touches among the rest decides whether the shot hits the
    /// hunter or is lost in a wall.
    /// </summary>
    public sealed class PhysicalShootingWorld : IShootingWorld
    {
        const float Reach = 100f;

        readonly Transform camera;
        readonly Transform joel;
        readonly Transform hunter;

        public PhysicalShootingWorld(Transform camera, Transform joel, Transform hunter)
        {
            this.camera = camera;
            this.joel = joel;
            this.hunter = hunter;
        }

        public ShotImpact Cast()
        {
            var ray = new Ray(camera.position, camera.forward);
            RaycastHit[] hits = Physics.RaycastAll(ray, Reach, ~0, QueryTriggerInteraction.Ignore);
            Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            foreach (RaycastHit hit in hits)
            {
                if (hit.transform.IsChildOf(joel)) continue;
                return new ShotImpact(hit.point.ToNumerics(), hit.transform.IsChildOf(hunter));
            }

            return new ShotImpact(ray.GetPoint(Reach).ToNumerics(), false);
        }
    }
}
