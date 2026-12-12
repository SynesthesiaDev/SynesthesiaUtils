// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Threading.Tasks;

namespace Synesthesia.Utils.Tasks;

public static class TaskExtensions
{
    extension(Task task)
    {
        public Task Then(Action action)
        {
            return task.ContinueWith(t =>
            {
                t.GetAwaiter().GetResult();
                action();
            }, TaskScheduler.Default);
        }

        public void Join() => task.GetAwaiter().GetResult();
    }

    extension<T>(Task<T> task)
    {
        public Task<T> Then(Action<T> action)
        {
            return task.ContinueWith(t =>
            {
                var result = t.GetAwaiter().GetResult();
                action(result);
                return result;
            }, TaskScheduler.Default);
        }

        public Task<TD> ThenApply<TD>(Func<T, TD> func)
        {
            return task.ContinueWith(
                t => func(t.GetAwaiter().GetResult()),
                TaskScheduler.Default);
        }

        public Task<T> OrTimeout(TimeSpan timeout) => task.WaitAsync(timeout);

        public async Task<T> Exceptionally(Func<Exception, T> fallback)
        {
            try { return await task.ConfigureAwait(false); }
            catch (Exception e) { return fallback(e); }
        }

        public static T Join(Task<T> source) => source.GetAwaiter().GetResult();
    }
}
