namespace Companion.Domain
{
    /// <summary>Why an enemy sees or does not see someone. It is what is read on screen.</summary>
    public enum DetectionResult
    {
        OutsideCone,
        Blocked,
        Seen,
        IgnoredByCheat,
    }
}
