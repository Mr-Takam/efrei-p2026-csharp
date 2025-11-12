namespace Shard.Shared.Core;

public interface IClock
{
    DateTime Now { get; }

    IShardTimer CreateTimer(TimerCallback callback);
    IShardTimer CreateTimer(TimerCallback callback, object? state, int dueTime, int period);
    IShardTimer CreateTimer(TimerCallback callback, object? state, long dueTime, long period);
    IShardTimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period);
    IShardTimer CreateTimer(TimerCallback callback, object? state, uint dueTime, uint period);
    Task Delay(int millisecondsDelay);
    Task Delay(int millisecondsDelay, CancellationToken cancellationToken);
    Task Delay(TimeSpan delay);
    Task Delay(TimeSpan delay, CancellationToken cancellationToken);
    void Sleep(int millisecondsTimeout);
    void Sleep(TimeSpan timeout);
}

public record Period(DateTime Start, DateTime End)
{
    public bool IntersectsWith(Period other)
    {
        return End > other.Start
            && Start < other.End;
    }
}