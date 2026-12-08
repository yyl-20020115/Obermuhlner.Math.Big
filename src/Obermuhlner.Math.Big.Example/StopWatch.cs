namespace Obermuhlner.Math.Big.Example;

public class StopWatch
{
    private long startNanos;

    public StopWatch()
    {
        Start();
    }

    public void Start() => startNanos = System.Diagnostics.Stopwatch.GetTimestamp();

    public double ElapsedSeconds => ElapsedNanos / 1000_000.0;

    public long ElapsedMillis => ElapsedNanos / 1000;

    public long ElapsedNanos => (System.Diagnostics.Stopwatch.GetTimestamp() - startNanos) / 1000;

    public override string ToString() => ElapsedSeconds + " s";

}

