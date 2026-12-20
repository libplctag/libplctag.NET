// Copyright (c) libplctag.NET contributors
// https://github.com/libplctag/libplctag.NET
//
// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.

using System;
using System.Runtime.InteropServices;
using System.Text;

namespace libplctag.NativeImport
{
    /// <summary>
    /// This class provides low-level (raw) access to the native libplctag library (which is written in C).
    /// The purpose of this package is to expose the API for this native library, and handle platform and configuration issues.
    /// 
    /// <para>See <see href="https://github.com/libplctag/libplctag/wiki/API"/> for documentation.</para>
    /// </summary>
    public static class plctag
    {

        const string DLL_NAME = "plctag";

        static plctag()
        {
            NativeLibraryLoader.Load();
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void callback_func(Int32 tag_id, Int32 event_id, Int32 status);

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void callback_func_ex(Int32 tag_id, Int32 event_id, Int32 status, IntPtr userdata);

        // (UnmanagedType)48 is UnmanagedType.LPUTF8Str, which .NET Standard 2.0 does not define.
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void log_callback_func(Int32 tag_id, int debug_level, [MarshalAs((UnmanagedType)48)] string message);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_check_lib_version), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_check_lib_version(int req_major, int req_minor, int req_patch);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_create), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern Int32 plc_tag_create(byte[] lpString, int timeout);

        public static Int32 plc_tag_create(string lpString, int timeout)
        {
            return plc_tag_create(Encoding.UTF8.GetBytes(lpString + "\0"), timeout);
        }

        public static unsafe Int32 plc_tag_create(ReadOnlySpan<byte> lpString, int timeout)
        {
            fixed (byte* p = lpString)
            {
                return plctag_raw.plc_tag_create(p, timeout);
            }
        }

        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_create_ex), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern Int32 plc_tag_create_ex(byte[] lpString, callback_func_ex func, IntPtr userdata, int timeout);

        public static Int32 plc_tag_create_ex(string lpString, callback_func_ex func, IntPtr userdata, int timeout)
        {
            return plc_tag_create_ex(Encoding.UTF8.GetBytes(lpString + "\0"), func, userdata, timeout);
        }

        public static unsafe Int32 plc_tag_create_ex(ReadOnlySpan<byte> lpString, callback_func_ex func, IntPtr userdata, int timeout)
        {
            fixed (byte* p = lpString)
            {
                var result = plctag_raw.plc_tag_create_ex(p, ToPointer(func), userdata, timeout);
                GC.KeepAlive(func);
                return result;
            }
        }

        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_create_from_tag), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern Int32 plc_tag_create_from_tag(Int32 src_tag_id, byte[] attrib_str, callback_func_ex func, IntPtr userdata, int timeout);

        public static Int32 plc_tag_create_from_tag(Int32 src_tag_id, string attrib_str, callback_func_ex func, IntPtr userdata, int timeout)
        {
            return plc_tag_create_from_tag(src_tag_id, Encoding.UTF8.GetBytes(attrib_str + "\0"), func, userdata, timeout);
        }

        public static unsafe Int32 plc_tag_create_from_tag(Int32 src_tag_id, ReadOnlySpan<byte> attrib_str, callback_func_ex func, IntPtr userdata, int timeout)
        {
            fixed (byte* p = attrib_str)
            {
                var result = plctag_raw.plc_tag_create_from_tag(src_tag_id, p, ToPointer(func), userdata, timeout);
                GC.KeepAlive(func);
                return result;
            }
        }

        static unsafe delegate* unmanaged[Cdecl]<Int32, Int32, Int32, IntPtr, void> ToPointer(callback_func_ex func)
        {
            if (func == null)
            {
                return null;
            }
            return (delegate* unmanaged[Cdecl]<Int32, Int32, Int32, IntPtr, void>)Marshal.GetFunctionPointerForDelegate(func);
        }

        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_destroy), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_destroy(Int32 tag);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_shutdown), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void plc_tag_shutdown();


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_register_callback), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_register_callback(Int32 tag_id, callback_func func);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_register_callback_ex), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_register_callback_ex(Int32 tag_id, callback_func_ex func, IntPtr userdata);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_unregister_callback), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_unregister_callback(Int32 tag_id);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_register_logger), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_register_logger(log_callback_func func);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_unregister_logger), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_unregister_logger();


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_lock), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_lock(Int32 tag);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_unlock), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_unlock(Int32 tag);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_status), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_status(Int32 tag);


        public static unsafe string plc_tag_decode_error(int err)
        {
            return Marshal.PtrToStringAnsi((IntPtr)plctag_raw.plc_tag_decode_error(err));
        }


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_read), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_read(Int32 tag, int timeout);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_write), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_write(Int32 tag, int timeout);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_get_size), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_get_size(Int32 tag);

        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_set_size), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_set_size(Int32 tag, int new_size);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_abort), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_abort(Int32 tag);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_get_int_attribute), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_get_int_attribute(Int32 tag, byte[] attrib_name, int default_value);

        public static int plc_tag_get_int_attribute(Int32 tag, string attrib_name, int default_value)
        {
            return plc_tag_get_int_attribute(tag, Encoding.UTF8.GetBytes(attrib_name + "\0"), default_value);
        }

        public static unsafe int plc_tag_get_int_attribute(Int32 tag, ReadOnlySpan<byte> attrib_name, int default_value)
        {
            fixed (byte* p = attrib_name)
            {
                return plctag_raw.plc_tag_get_int_attribute(tag, p, default_value);
            }
        }


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_set_int_attribute), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_set_int_attribute(Int32 tag, byte[] attrib_name, int new_value);

        public static int plc_tag_set_int_attribute(Int32 tag, string attrib_name, int new_value)
        {
            return plc_tag_set_int_attribute(tag, Encoding.UTF8.GetBytes(attrib_name + "\0"), new_value);
        }

        public static unsafe int plc_tag_set_int_attribute(Int32 tag, ReadOnlySpan<byte> attrib_name, int new_value)
        {
            fixed (byte* p = attrib_name)
            {
                return plctag_raw.plc_tag_set_int_attribute(tag, p, new_value);
            }
        }


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_get_byte_array_attribute), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_get_byte_array_attribute(Int32 tag, byte[] attrib_name, byte[] buffer, int buffer_length);

        public static int plc_tag_get_byte_array_attribute(Int32 tag, string attrib_name, byte[] buffer, int buffer_length)
        {
            return plc_tag_get_byte_array_attribute(tag, Encoding.UTF8.GetBytes(attrib_name + "\0"), buffer, buffer_length);
        }

        public static unsafe int plc_tag_get_byte_array_attribute(Int32 tag, ReadOnlySpan<byte> attrib_name, Span<byte> buffer)
        {
            fixed (byte* p = attrib_name)
            fixed (byte* b = buffer)
            {
                return plctag_raw.plc_tag_get_byte_array_attribute(tag, p, b, buffer.Length);
            }
        }


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_get_uint64), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern UInt64 plc_tag_get_uint64(Int32 tag, int offset);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_get_int64), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern Int64 plc_tag_get_int64(Int32 tag, int offset);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_set_uint64), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_set_uint64(Int32 tag, int offset, UInt64 val);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_set_int64), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_set_int64(Int32 tag, int offset, Int64 val);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_get_float64), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern double plc_tag_get_float64(Int32 tag, int offset);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_set_float64), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_set_float64(Int32 tag, int offset, double val);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_get_uint32), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern UInt32 plc_tag_get_uint32(Int32 tag, int offset);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_get_int32), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern Int32 plc_tag_get_int32(Int32 tag, int offset);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_set_uint32), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_set_uint32(Int32 tag, int offset, UInt32 val);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_set_int32), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_set_int32(Int32 tag, int offset, Int32 val);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_get_float32), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern float plc_tag_get_float32(Int32 tag, int offset);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_set_float32), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_set_float32(Int32 tag, int offset, float val);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_get_uint16), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern UInt16 plc_tag_get_uint16(Int32 tag, int offset);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_get_int16), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern Int16 plc_tag_get_int16(Int32 tag, int offset);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_set_uint16), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_set_uint16(Int32 tag, int offset, UInt16 val);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_set_int16), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_set_int16(Int32 tag, int offset, Int16 val);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_get_uint8), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern byte plc_tag_get_uint8(Int32 tag, int offset);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_get_int8), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern sbyte plc_tag_get_int8(Int32 tag, int offset);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_set_uint8), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_set_uint8(Int32 tag, int offset, byte val);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_set_int8), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_set_int8(Int32 tag, int offset, sbyte val);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_get_bit), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_get_bit(Int32 tag, int offset_bit);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_set_bit), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_set_bit(Int32 tag, int offset_bit, int val);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_set_debug_level), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void plc_tag_set_debug_level(int debug_level);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_get_debug_level), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_get_debug_level();


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_set_debug_module_level), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_set_debug_module_level(int module, int debug_level);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_get_debug_module_level), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_get_debug_module_level(int module);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_get_string), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_get_string(Int32 tag_id, int string_start_offset, byte[] buffer, int buffer_length);

        public static unsafe int plc_tag_get_string(Int32 tag_id, int string_start_offset, Span<byte> buffer)
        {
            fixed (byte* b = buffer)
            {
                return plctag_raw.plc_tag_get_string(tag_id, string_start_offset, b, buffer.Length);
            }
        }

        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_set_string), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_set_string(Int32 tag_id, int string_start_offset, byte[] string_val);

        public static unsafe int plc_tag_set_string(Int32 tag_id, int string_start_offset, ReadOnlySpan<byte> string_val)
        {
            fixed (byte* p = string_val)
            {
                return plctag_raw.plc_tag_set_string(tag_id, string_start_offset, p);
            }
        }

        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_get_string_length), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_get_string_length(Int32 tag_id, int string_start_offset);

        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_get_string_capacity), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_get_string_capacity(Int32 tag_id, int string_start_offset);

        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_get_string_total_length), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_get_string_total_length(Int32 tag_id, int string_start_offset);


        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_get_raw_bytes), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_get_raw_bytes(Int32 tag_id, int start_offset, byte[] buffer, int buffer_length);

        public static unsafe int plc_tag_get_raw_bytes(Int32 tag_id, int start_offset, Span<byte> buffer)
        {
            fixed (byte* b = buffer)
            {
                return plctag_raw.plc_tag_get_raw_bytes(tag_id, start_offset, b, buffer.Length);
            }
        }

        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_set_raw_bytes), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_set_raw_bytes(Int32 tag_id, int start_offset, byte[] buffer, int buffer_length);

        public static unsafe int plc_tag_set_raw_bytes(Int32 tag_id, int start_offset, ReadOnlySpan<byte> buffer)
        {
            fixed (byte* b = buffer)
            {
                return plctag_raw.plc_tag_set_raw_bytes(tag_id, start_offset, b, buffer.Length);
            }
        }
    }
}
