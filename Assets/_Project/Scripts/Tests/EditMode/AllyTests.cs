using System.Numerics;
using Companion.Domain;
using NUnit.Framework;

namespace Companion.Tests
{
    public sealed class AllyTests
    {
        Ally ellie;

        // Ellie keeps state: each test needs its own, because NUnit reuses the same test class.
        [SetUp]
        public void CreateEllie() => ellie = new Ally();

        [Test]
        public void At_the_start_has_not_shot()
        {
            Assert.AreEqual(0, ellie.Shots);
        }

        [Test]
        public void Each_shot_is_counted_and_its_impact_stored()
        {
            ellie.RecordShot(new Vector3(1f, 2f, 3f));
            ellie.RecordShot(new Vector3(4f, 5f, 6f));

            Assert.AreEqual(2, ellie.Shots);
            Assert.AreEqual(new Vector3(4f, 5f, 6f), ellie.LastImpact);
        }
    }
}
