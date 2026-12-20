// Copyright (c) libplctag.NET contributors
// https://github.com/libplctag/libplctag.NET
//
// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.

using System;
using System.Runtime.InteropServices;

namespace libplctag.NativeImport
{
    static class NativeLibraryLoader
    {
        internal static void Load()
        {
#if NETSTANDARD
            // .NET Core/5+ resolve runtimes/{rid}/native via deps.json; on .NET Framework load X86\, X64\ or ARM64\plctag.dll
            // by full path, and the [DllImport]s in plctag and plctag_raw bind to the already-loaded module.
            if (RuntimeInformation.FrameworkDescription.StartsWith(".NET Framework", StringComparison.Ordinal))
            {
                // The assembly's original folder: Assembly.Location is the shadow-copy cache under shadow copying (ASP.NET, xUnit).
                // EscapedCodeBase, not CodeBase: CodeBase leaves '#' unescaped (#157).
                string assemblyDirectory = System.IO.Path.GetDirectoryName(new Uri(typeof(NativeLibraryLoader).Assembly.EscapedCodeBase).LocalPath);
                string system;
                switch (RuntimeInformation.ProcessArchitecture)
                {
                    case Architecture.X86: system = "X86"; break;
                    case Architecture.X64: system = "X64"; break;
                    case Architecture.Arm64: system = "ARM64"; break;
                    default: system = null; break;
                }
                if (system != null)
                {
                    LoadLibrary(System.IO.Path.Combine(assemblyDirectory, system, "plctag.dll"));
                }
            }
#endif
        }

        // CharSet.Unicode calls LoadLibraryW (UTF-16 path). The default (Ansi) would call LoadLibraryA, which converts the path
        // to the system code page and fails for characters outside it (e.g. non-ASCII user names in the install path).
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr LoadLibrary(string lpFileName);
    }
}
