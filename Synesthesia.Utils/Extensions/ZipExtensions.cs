// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.IO;
using System.IO.Compression;

namespace Synesthesia.Utils.Extensions;

public static class ZipExtensions
{
    public static byte[] ReadAllBytes(this ZipArchiveEntry entry)
    {
        using Stream entryStream = entry.Open();
        return entryStream.ToByteArray();
    }
}
