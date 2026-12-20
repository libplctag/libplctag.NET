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
    /// <summary>
    /// This class provides low-level (raw) access to the native libplctag library (which is written in C).
    /// The purpose of this package is to expose the API for this native library, and handle platform and configuration issues.
    /// 
    /// <para>See <see href="https://github.com/libplctag/libplctag/wiki/API"/> for documentation.</para>
    /// </summary>
    public static unsafe class plctag_raw
    {
        const string DLL_NAME = "plctag";

        static plctag_raw()
        {
            NativeLibraryLoader.Load();
        }

        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_check_lib_version), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_check_lib_version(int req_major, int req_minor, int req_patch);

        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_create), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern Int32 plc_tag_create(byte* lpString, int timeout);

        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_create_ex), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern Int32 plc_tag_create_ex(byte* lpString, delegate* unmanaged[Cdecl]<Int32, Int32, Int32, IntPtr, void> func, IntPtr userdata, int timeout);

        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_create_from_tag), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern Int32 plc_tag_create_from_tag(Int32 src_tag_id, byte* attrib_str, delegate* unmanaged[Cdecl]<Int32, Int32, Int32, IntPtr, void> func, IntPtr userdata, int timeout);

        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_destroy), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_destroy(Int32 tag);

        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_shutdown), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void plc_tag_shutdown();

        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_register_callback), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_register_callback(Int32 tag_id, delegate* unmanaged[Cdecl]<Int32, Int32, Int32, void> func);

        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_register_callback_ex), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_register_callback_ex(Int32 tag_id, delegate* unmanaged[Cdecl]<Int32, Int32, Int32, IntPtr, void> func, IntPtr userdata);

        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_unregister_callback), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_unregister_callback(Int32 tag_id);

        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_register_logger), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_register_logger(delegate* unmanaged[Cdecl]<Int32, int, byte*, void> func);

        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_unregister_logger), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_unregister_logger();

        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_lock), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_lock(Int32 tag);

        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_unlock), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_unlock(Int32 tag);

        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_status), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_status(Int32 tag);

        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_decode_error), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern byte* plc_tag_decode_error(int err);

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
        public static extern int plc_tag_get_int_attribute(Int32 tag, byte* attrib_name, int default_value);

        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_set_int_attribute), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_set_int_attribute(Int32 tag, byte* attrib_name, int new_value);

        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_get_byte_array_attribute), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_get_byte_array_attribute(Int32 tag, byte* attrib_name, byte* buffer, int buffer_length);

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
        public static extern int plc_tag_get_string(Int32 tag_id, int string_start_offset, byte* buffer, int buffer_length);

        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_set_string), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_set_string(Int32 tag_id, int string_start_offset, byte* string_val);

        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_get_string_length), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_get_string_length(Int32 tag_id, int string_start_offset);

        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_get_string_capacity), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_get_string_capacity(Int32 tag_id, int string_start_offset);

        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_get_string_total_length), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_get_string_total_length(Int32 tag_id, int string_start_offset);

        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_get_raw_bytes), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_get_raw_bytes(Int32 tag_id, int start_offset, byte* buffer, int buffer_length);

        [DllImport(DLL_NAME, EntryPoint = nameof(plc_tag_set_raw_bytes), CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int plc_tag_set_raw_bytes(Int32 tag_id, int start_offset, byte* buffer, int buffer_length);
    }
}
