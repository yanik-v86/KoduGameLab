// Copyright (c) Microsoft Corporation.
// Licensed under the MIT license.
// Linux port: managed replacement for Win32.FileTimeToDosDateTime (kernel32.dll P/Invoke).

using System;

namespace Cab
{
    public static class Win32
    {
        /// <summary>
        /// Converts a FILETIME structure to MS-DOS date and time values.
        /// Managed replacement for kernel32.dll!FileTimeToDosDateTime.
        /// </summary>
        public static bool FileTimeToDosDateTime(
            ref System.Runtime.InteropServices.ComTypes.FILETIME lpFileTime,
            out ushort lpFatDate,
            out ushort lpFatTime)
        {
            // FILETIME is 100-nanosecond intervals since 1601-01-01 UTC.
            // Convert to DateTime.
            long fileTime = ((long)lpFileTime.dwHighDateTime << 32) | (long)(uint)lpFileTime.dwLowDateTime;
            DateTime dt = DateTime.FromFileTimeUtc(fileTime);

            // DOS date format:
            //   bits 0-4:   day (1-31)
            //   bits 5-8:   month (1-12)
            //   bits 9-15:  year - 1980 (0-127)
            lpFatDate = (ushort)(
                ((ushort)(dt.Year - 1980) << 9) |
                ((ushort)dt.Month << 5) |
                (ushort)dt.Day);

            // DOS time format:
            //   bits 0-4:   seconds / 2 (0-29)
            //   bits 5-10:  minutes (0-59)
            //   bits 11-15: hours (0-23)
            lpFatTime = (ushort)(
                ((ushort)dt.Hour << 11) |
                ((ushort)dt.Minute << 5) |
                (ushort)(dt.Second / 2));

            return true;
        }
    }
}
