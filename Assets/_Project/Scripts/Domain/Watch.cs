namespace Companion.Domain
{
    /// <summary>
    /// The hunter watches: he applies the same vision rule to Joel and to Ellie, with a single eye for both.
    /// The eye rises if he sees either. When it fills up, Joel is exposed and loses stealth, even if the one
    /// they saw was Ellie. That is why the cheat exists: if Joel is stealthy and the hunter sees her, he ignores her.
    /// </summary>
    public sealed class Watch
    {
        public void Update(
            Enemy enemy, Player player, Ally ellie, Cheat cheat,
            bool hasLineToJoel, bool hasLineToEllie, float seconds)
        {
            DetectionResult joelResult = Evaluate(enemy, player, hasLineToJoel);
            DetectionResult ellieResult = Evaluate(enemy, ellie, hasLineToEllie);
            if (ellieResult == DetectionResult.Seen && cheat.Active && player.IsStealthy)
                ellieResult = DetectionResult.IgnoredByCheat;
            enemy.Record(joelResult, ellieResult);

            bool seesSomeone = joelResult == DetectionResult.Seen || ellieResult == DetectionResult.Seen;
            enemy.Meter.Update(seesSomeone, seconds, enemy.Vision);

            if (enemy.HasDetected) player.Expose();
        }

        static DetectionResult Evaluate(Enemy enemy, Character target, bool hasLine) =>
            DetectionRule.Evaluate(enemy.Eyes, enemy.Direction, target.Eyes, enemy.Vision, hasLine);
    }
}
