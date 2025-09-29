////////////////////////////////////////////////////////////////////////////
//
// IL2C - A translator for ECMA-335 CIL/MSIL to C language.
// Copyright (c) Kouji Matsui (@kozy_kekyo, @kekyo@mastodon.cloud)
//
// Licensed under Apache-v2: https://opensource.org/licenses/Apache-2.0
//
////////////////////////////////////////////////////////////////////////////

// It uses for internal purpose only.

#ifndef IL2C_PRIVATE_STRINGS_H__
#define IL2C_PRIVATE_STRINGS_H__

#pragma once

#ifdef __cplusplus
extern "C" {
#endif

///////////////////////////////////////////////////
// String manipulators compatibility

#include <stdio.h>
#include <stdlib.h>
#include <stdint.h>
#include <string.h>
// #include <wchar.h>

#if defined(_WIN32)
#define il2c_snprintf _snprintf
#define il2c_atoi32 strtol
#define il2c_atou32 strtoul
#define il2c_atoi64 _strtoi64
#define il2c_atou64 _strtoui64
#define il2c_ctof strtof
#define il2c_ctod strtod
#define il2c_strcpy strcpy
#define il2c_strcmp strcmp
#define il2c_stricmp _stricmp
#define il2c_strlen strlen
#elif defined(__GNUC__)
#define il2c_snprintf snprintf
#define il2c_atoi32 strtol
#define il2c_atou32 strtoul
#define il2c_atoi64 strtoll
#define il2c_atou64 strtoull
#define il2c_ctof strtof
#define il2c_ctod strtod
#define il2c_strcpy strcpy
#define il2c_strcmp strcmp
#define il2c_stricmp strcasecmp
#define il2c_strlen strlen
#endif

#if defined(IL2C_USE_ITOW)
extern char* il2c_i32tow(int32_t value, char* buffer, int radix);
extern char* il2c_u32tow(uint32_t value, char* buffer, int radix);
extern char* il2c_i64tow(int64_t value, char* buffer, int radix);
extern char* il2c_u64tow(uint64_t value, char* buffer, int radix);
#elif defined(_WIN32)
#define il2c_i32tow _itow
#define il2c_u32tow _ultow
#define il2c_i64tow _i64tow
#define il2c_u64tow _ui64tow
#elif defined(__GNUC__)
#define il2c_i32tow itow
#define il2c_u32tow ultow
#define il2c_i64tow i64tow
#define il2c_u64tow ui64tow
#endif

#if defined(IL2C_USE_TWTOI)
extern bool il2c_twtoi(const char *_Str, int32_t* value);
#endif

#if defined(IL2C_USE_WTOI)
extern long il2c_wtoi32(const char *nptr, char **endptr, int base);
#endif

#ifdef __cplusplus
}
#endif

#endif
