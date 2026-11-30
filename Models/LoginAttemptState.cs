namespace PISMS_Project.Models;

public sealed class LoginAttemptState
{
    public int FailedAttempts { get; set; }
    public DateTimeOffset? LockedUntil { get; set; }
}
