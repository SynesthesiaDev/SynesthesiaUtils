// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Synesthesia.Utils.Extensions;

public static class StreamExtensions

{
    extension(Stream stream)
    {
        public byte[] ToByteArray()
        {
            byte[] data;

            if (stream is MemoryStream ms)
            {
                data = ms.ToArray();
            }
            else
            {
                using var memoryStream = new MemoryStream();
                stream.CopyTo(memoryStream);
                data = memoryStream.ToArray();
            }

            return data;
        }

        public List<string> ReadAllLines()
        {
            return [..stream.ReadString().Split("\n")];
        }

        public string ReadString() => Encoding.UTF8.GetString(stream.ToByteArray());
    }
}
