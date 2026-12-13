# libplctag.NativeImport

libplctag.NativeImport provides low-level (raw) access to the [libplctag core library](https://github.com/libplctag/libplctag) which is written in C.
The purpose of this package is to expose the [API for this library](https://github.com/libplctag/libplctag/wiki/API) to .NET applications, and handle platform and configuration issues.

NOTE: Most application developers will not need to directly reference the Native Import library, it is primarily for use by other wrapper libraries.

## Example

```csharp
var tagHandle = plctag.plc_tag_create("protocol=ab_eip&gateway=10.10.10.10&path=1,0&plc=LGX&elem_size=4&elem_count=1&name=PROGRAM:SomeProgram.SomeDINT", 5000);

var statusAfterCreate = (STATUS_CODES)plctag.plc_tag_status(tagHandle);
if (statusAfterCreate != STATUS_CODES.PLCTAG_STATUS_OK)
{
    throw new Exception($"Something went wrong: {statusAfterCreate}");
}

var statusAfterRead = (STATUS_CODES)plctag.plc_tag_read(tagHandle, 5000);
if (statusAfterRead != STATUS_CODES.PLCTAG_STATUS_OK)
{
    throw new Exception($"Something went wrong: {statusAfterRead}");
}

var theValue = plctag.plc_tag_get_uint32(tagHandle, 0);

Console.WriteLine(theValue);

plctag.plc_tag_destroy(tagHandle);
```

Further examples can be found [here](../examples/CSharp%20NativeImport/).

## Native AOT

libplctag.NativeImport, and libplctag, can be published with [Native AOT](https://learn.microsoft.com/dotnet/core/deploying/native-aot/).
The core library is then linked into the executable, so there is no core library to deploy.

The package includes static core libraries for `win-x64`, `win-x86`, `win-arm64`, `linux-x64`, `linux-arm64`, `linux-arm`, `linux-musl-x64`, `linux-musl-arm64`, `osx-x64` and `osx-arm64`.
Publishing for any other platform fails to link.
The publish folder still contains the core's shared library, but the executable does not use it.
To leave it out, add `ExcludeAssets="native"` to the `libplctag.NativeImport` package reference; the project then has no shared library for builds that are not published with Native AOT.

To use your own core library instead, add `ExcludeAssets="build;buildTransitive"` to the `libplctag.NativeImport` package reference.
Then either link your own static library with `<NativeLibrary Include="path/to/static/library" />` and `<DirectPInvoke Include="plctag" />`, or let the executable load the core's shared library (`plctag.dll`, `libplctag.so` or `libplctag.dylib`) at runtime.
The publish folder contains the package's shared library for that platform, or the nearest one it has; replace it with your own if you need to.

## How it works

The libplctag core library can be compiled for [many platforms](https://github.com/libplctag/libplctag#platform-support), and not all supported platforms are shipped with this wrapper.
If you get a `DllNotFoundException`, chances are that you can still use this wrapper but you will need to build and supply the core libplctag library yourself.

