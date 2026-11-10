using Companion.Domain;
using NUnit.Framework;

namespace Companion.Tests
{
    public sealed class DetectionMeterTests
    {
        static readonly VisionParameters Vision = new VisionParameters(55f, 12f, 2f, 4f);

        [Test]
        public void Starts_empty()
        {
            var meter = new DetectionMeter();

            Assert.AreEqual(0f, meter.Value);
            Assert.IsFalse(meter.IsFull);
        }

        [Test]
        public void While_seeing_rises_according_to_the_fill_time()
        {
            var meter = new DetectionMeter();

            meter.Update(true, 1f, Vision);

            Assert.AreEqual(0.5f, meter.Value, 0.0001f);
        }

        [Test]
        public void If_it_stops_seeing_drops_according_to_the_empty_time()
        {
            var meter = new DetectionMeter();
            meter.Update(true, 1f, Vision);

            meter.Update(false, 1f, Vision);

            Assert.AreEqual(0.25f, meter.Value, 0.0001f);
        }

        [Test]
        public void Does_not_drop_below_zero()
        {
            var meter = new DetectionMeter();

            meter.Update(false, 10f, Vision);

            Assert.AreEqual(0f, meter.Value);
        }

        [Test]
        public void Fill_completes_it_at_once()
        {
            var meter = new DetectionMeter();

            meter.Fill();

            Assert.IsTrue(meter.IsFull);
        }

        [Test]
        public void When_filled_it_stays_full_and_no_longer_drops()
        {
            var meter = new DetectionMeter();
            meter.Update(true, 5f, Vision);

            meter.Update(false, 10f, Vision);

            Assert.IsTrue(meter.IsFull);
            Assert.AreEqual(1f, meter.Value);
        }
    }
}
