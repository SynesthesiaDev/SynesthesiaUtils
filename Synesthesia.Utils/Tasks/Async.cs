// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Threading.Tasks;

namespace Synesthesia.Utils.Tasks;

public static class Async
{
    public static Task<T> Supply<T>(Func<T> supplier) => Task.Run(supplier);
    public static Task Run(Action action) => Task.Run(action);
    public static Task<T> Completed<T>(T value) => Task.FromResult(value);
    public static Task<T> Failed<T>(Exception error) => Task.FromException<T>(error);

}
