// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Synesthesia.Utils.Tasks;

namespace Synesthesia.Utils.Time;

[StructLayout(LayoutKind.Auto)]
public readonly struct ScheduledTask : IDisposable
{
    private readonly CancellationTokenSource cancellationToken;

    internal ScheduledTask(CancellationTokenSource cancellationToken, Task completion)
    {
        this.cancellationToken = cancellationToken;
        Completion = completion;
    }

    public Task Completion { get; }

    public void Cancel() => cancellationToken.Cancel();

    public Task Then(Action action) => Completion.Then(action);

    public void Dispose() => Cancel();
}
