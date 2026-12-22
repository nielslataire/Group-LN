using System.Data.Common;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace CPMCore.Services.Diagnostics;

/// <summary>Tijdmeting per aanvraag: totale tijd, aantal database-opdrachten en de tijd die daarin zat. Zie de middleware in Program.cs.
/// Zichtbaar in DevTools → Netwerk → Timing (Server-Timing: app, db) en als waarschuwing in de log bij een trage aanvraag.</summary>
public sealed class RequestTimingStats
{
    private int _queries;
    private long _dbTicks;
    public int Queries => _queries;
    public long DbMs => (long)(_dbTicks * 1000.0 / Stopwatch.Frequency);
    public void Add(TimeSpan duration) { Interlocked.Increment(ref _queries); Interlocked.Add(ref _dbTicks, (long)(duration.TotalSeconds * Stopwatch.Frequency)); }

    private readonly List<(string Name, long Ms)> _marks = new();
    /// <summary>Eigen tijdmeting van een onderdeel (bv. "build" voor het opbouwen van de gegevens), zichtbaar in Server-Timing.</summary>
    public void Mark(string name, long ms) { lock (_marks) _marks.Add((name, ms)); }
    public string MarksHeader() { lock (_marks) return string.Concat(_marks.Select(m => $", {m.Name};dur={m.Ms}")); }
}

public static class RequestTiming
{
    private static readonly AsyncLocal<RequestTimingStats?> Holder = new();
    public static RequestTimingStats? Current { get => Holder.Value; set => Holder.Value = value; }
}

/// <summary>Telt elke database-opdracht en haar duur op bij de lopende aanvraag.</summary>
public sealed class DbTimingInterceptor : DbCommandInterceptor
{
    private static void Add(CommandExecutedEventData e) => RequestTiming.Current?.Add(e.Duration);

    public override DbDataReader ReaderExecuted(DbCommand command, CommandExecutedEventData eventData, DbDataReader result) { Add(eventData); return result; }
    public override ValueTask<DbDataReader> ReaderExecutedAsync(DbCommand command, CommandExecutedEventData eventData, DbDataReader result, CancellationToken cancellationToken = default) { Add(eventData); return new(result); }
    public override object? ScalarExecuted(DbCommand command, CommandExecutedEventData eventData, object? result) { Add(eventData); return result; }
    public override ValueTask<object?> ScalarExecutedAsync(DbCommand command, CommandExecutedEventData eventData, object? result, CancellationToken cancellationToken = default) { Add(eventData); return new(result); }
    public override int NonQueryExecuted(DbCommand command, CommandExecutedEventData eventData, int result) { Add(eventData); return result; }
    public override ValueTask<int> NonQueryExecutedAsync(DbCommand command, CommandExecutedEventData eventData, int result, CancellationToken cancellationToken = default) { Add(eventData); return new(result); }
}
