// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;

namespace Synesthesia.Utils.Types
{
    public interface IEither<TL, TR>
    {
        static Left<TL, TR> Left(TL left) => new(left);

        static Right<TL, TR> Right(TR right) => new(right);

        bool IsLeft { get; }
        bool IsRight { get; }

        Left<TL, TR> AsLeft { get; }
        Right<TL, TR> AsRight { get; }
    }

    public record Left<TL, TR>(TL Value) : IEither<TL, TR>
    {
        public bool IsLeft => true;
        public bool IsRight => false;
        public Left<TL, TR> AsLeft => this;
        public Right<TL, TR> AsRight => throw new NotSupportedException();
    }

    public record Right<TL, TR>(TR Value) : IEither<TL, TR>
    {
        public bool IsLeft => false;
        public bool IsRight => true;

        public Left<TL, TR> AsLeft => throw new NotSupportedException();
        public Right<TL, TR> AsRight => this;
    }
}
