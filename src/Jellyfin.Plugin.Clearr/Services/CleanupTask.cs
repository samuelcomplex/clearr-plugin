using Clearr.Core;
using MediaBrowser.Model.Tasks;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.Clearr.Services;

/// <summary>
/// The daily runs, as Jellyfin scheduled tasks (Dashboard → Scheduled Tasks → Clearr): one for shows and one for movies,
/// so each can have its own schedule. Each follows its own cleanup mode.
/// </summary>
public abstract class CleanupTaskBase : IScheduledTask
{
    private readonly ClearrHost _host;
    private readonly CleanupScope _kind;
    private readonly ILogger _log;

    protected CleanupTaskBase(ClearrHost host, CleanupScope kind, ILogger log)
    {
        _host = host;
        _kind = kind;
        _log = log;
    }

    public abstract string Name { get; }

    public abstract string Key { get; }

    public abstract string Description { get; }

    public string Category => "Clearr";

    protected abstract TimeSpan DefaultTime { get; }

    public async Task ExecuteAsync(IProgress<double> progress, CancellationToken cancellationToken)
    {
        _host.WeeklyBackup();
        if (ClearrEngine.ScheduledDryRun(_host.Settings.Get().ModeFor(_kind)) is not bool dryRun)
        {
            progress.Report(100);
            return;
        }

        // A server that can't be reached (Sonarr restarting, say) gets another try every 30 minutes, up to 3 times;
        // the task shows as running meanwhile and can be stopped from Scheduled Tasks.
        CleanupResult r;
        for (var attempt = 0; ; attempt++)
        {
            try
            {
                r = await _host.Engine.CleanupAsync(dryRun, record: true, cancellationToken, _kind).ConfigureAwait(false);
                break;
            }
            catch (Exception ex) when (ClearrEngine.IsUnreachable(ex) && attempt < ClearrEngine.MaxRetries)
            {
                _log.LogWarning("Clearr {Kind} cleanup failed: {Message}. Trying again in {Minutes} minutes ({Retry} of {Max} retries)", _kind, ex.Message, ClearrEngine.RetryDelay.TotalMinutes, attempt + 1, ClearrEngine.MaxRetries);
                progress.Report(100.0 * (attempt + 1) / (ClearrEngine.MaxRetries + 1));
                await Task.Delay(ClearrEngine.RetryDelay, cancellationToken).ConfigureAwait(false);
            }
        }

        var name = _kind == CleanupScope.Movies ? "movies" : "shows";
        _host.LastRunAt = DateTime.UtcNow;
        _host.LastRunSummary = new Msg($"run.{name}{(r.DryRun ? "Dry" : "Cleanup")}", new()
        {
            ["items"] = r.Actions.Count(a => a.Action is "Deleted" or "WouldDelete"),
            ["gb"] = Math.Round(r.TotalBytes / 1073741824.0, 1),
        });
        progress.Report(100);
    }

    public IEnumerable<TaskTriggerInfo> GetDefaultTriggers() => new[]
    {
        new TaskTriggerInfo { Type = TaskTriggerInfoType.DailyTrigger, TimeOfDayTicks = DefaultTime.Ticks },
    };
}

/// <summary>"Clear finished shows": seasons and whole shows, in the shows' cleanup mode.</summary>
public class ShowsCleanupTask : CleanupTaskBase
{
    public ShowsCleanupTask(ClearrHost host, ILogger<ShowsCleanupTask> log)
        : base(host, CleanupScope.Shows, log)
    {
    }

    public override string Name => "Clear finished shows";

    public override string Key => "ClearrShows";

    public override string Description => "Removes seasons and shows that everyone who started has finished (or logs what would be removed, in Dry run mode). Follows the shows' cleanup mode.";

    protected override TimeSpan DefaultTime => TimeSpan.FromHours(4);
}

/// <summary>"Clear finished movies", in the movies' cleanup mode.</summary>
public class MoviesCleanupTask : CleanupTaskBase
{
    public MoviesCleanupTask(ClearrHost host, ILogger<MoviesCleanupTask> log)
        : base(host, CleanupScope.Movies, log)
    {
    }

    public override string Name => "Clear finished movies";

    public override string Key => "ClearrMovies";

    public override string Description => "Removes movies that everyone who started has finished (or logs what would be removed, in Dry run mode). Follows the movies' cleanup mode.";

    protected override TimeSpan DefaultTime => TimeSpan.FromHours(4.5);
}
