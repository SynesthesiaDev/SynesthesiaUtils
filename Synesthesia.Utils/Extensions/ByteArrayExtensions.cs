// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Linq;
using System.Text;

namespace Synesthesia.Utils.Extensions;

public static class ByteArrayExtensions
{
    public static byte[] RemoveBom(this byte[] data)
    {
        var bom = Encoding.UTF8.GetPreamble();
        if (data.Length > bom.Length)
        {
            for(int i = 0; i< bom.Length; i++)
            {
                if (data[i] != bom[i])
                    return data;
            }
        }
        return [.. data.Skip(3)];
    }
}
