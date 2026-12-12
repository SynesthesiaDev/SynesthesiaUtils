// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Threading;
using System.Threading.Tasks;

namespace Synesthesia.Utils.Time;

public static class Scheduler
{
    public static ScheduledTask RunLater(TimeSpan delay, Action action)
    {
        ArgumentNullException.ThrowIfNull(action);
        return RunLater(delay, () =>
        {
            action();
            return Task.CompletedTask;
        });
    }

    public static ScheduledTask RunLater(TimeSpan delay, Func<Task> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        ArgumentOutOfRangeException.ThrowIfLessThan(delay, TimeSpan.Zero);

        return start(async token =>
        {
            await Task.Delay(delay, token).ConfigureAwait(ConfigureAwaitOptions.ForceYielding);
            token.ThrowIfCancellationRequested();
            await action().ConfigureAwait(false);
        });
    }

    public static ScheduledTask Repeating(TimeSpan interval, Func<Task> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        ArgumentOutOfRangeException.ThrowIfLessThan(interval, TimeSpan.FromMilliseconds(1));

        return start(async token =>
        {
            using var timer = new PeriodicTimer(interval);
            while (await timer.WaitForNextTickAsync(token).ConfigureAwait(false))
            {
                token.ThrowIfCancellationRequested();
                await action().ConfigureAwait(false);
            }
        });
    }

    public static ScheduledTask RepeatWithDelay(int times, TimeSpan delay, Func<int, Task> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        ArgumentOutOfRangeException.ThrowIfNegative(times);
        ArgumentOutOfRangeException.ThrowIfLessThan(delay, TimeSpan.Zero);

        return start(async token =>
        {
            for (var i = 0; i < times; i++)
            {
                await Task.Delay(delay, token).ConfigureAwait(ConfigureAwaitOptions.ForceYielding);
                token.ThrowIfCancellationRequested();
                await action(i).ConfigureAwait(false);
            }
        });
    }

    private static ScheduledTask start(Func<CancellationToken, Task> body)
    {
        var cts = new CancellationTokenSource();
        return new ScheduledTask(cts, run(body, cts.Token));
    }

    private static async Task run(Func<CancellationToken, Task> body, CancellationToken token)
    {
        try
        {
            await body(token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (Exception e)
        {
            //OnError(e);
        }
    }
}
