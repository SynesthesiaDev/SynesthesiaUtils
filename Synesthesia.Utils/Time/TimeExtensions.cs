// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;

namespace Synesthesia.Utils.Time;

public static class TimeExtensions
{
    extension(int source)
    {
        public TimeSpan Ticks => TimeSpan.FromTicks(source);
        public TimeSpan Microseconds => TimeSpan.FromMicroseconds(source);
        public TimeSpan Milliseconds => TimeSpan.FromMilliseconds(source);
        public TimeSpan Seconds => TimeSpan.FromSeconds(source);
        public TimeSpan Minutes => TimeSpan.FromMinutes(source);
        public TimeSpan Hours => TimeSpan.FromHours(source);
    }

    extension(long source)
    {
        public TimeSpan Ticks => TimeSpan.FromTicks(source);
        public TimeSpan Microseconds => TimeSpan.FromMicroseconds(source);
        public TimeSpan Milliseconds => TimeSpan.FromMilliseconds(source);
        public TimeSpan Seconds => TimeSpan.FromSeconds(source);
        public TimeSpan Minutes => TimeSpan.FromMinutes(source);
        public TimeSpan Hours => TimeSpan.FromHours(source);
    }

    extension(double source)
    {
        public TimeSpan Microseconds => TimeSpan.FromMicroseconds(source);
        public TimeSpan Milliseconds => TimeSpan.FromMilliseconds(source);
        public TimeSpan Seconds => TimeSpan.FromSeconds(source);
        public TimeSpan Minutes => TimeSpan.FromMinutes(source);
        public TimeSpan Hours => TimeSpan.FromHours(source);
    }

    extension(float source)
    {
        public TimeSpan Microseconds => TimeSpan.FromMicroseconds(source);
        public TimeSpan Milliseconds => TimeSpan.FromMilliseconds(source);
        public TimeSpan Seconds => TimeSpan.FromSeconds(source);
        public TimeSpan Minutes => TimeSpan.FromMinutes(source);
        public TimeSpan Hours => TimeSpan.FromHours(source);
    }
}
