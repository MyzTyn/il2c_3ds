////////////////////////////////////////////////////////////////////////////
//
// IL2C - A translator for ECMA-335 CIL/MSIL to C language.
// Copyright (c) Kouji Matsui (@kozy_kekyo, @kekyo@mastodon.cloud)
//
// Licensed under Apache-v2: https://opensource.org/licenses/Apache-2.0
//
////////////////////////////////////////////////////////////////////////////

#ifndef System_IO_File_H__
#define System_IO_File_H__

#pragma once

#include <il2c.h>

#ifdef __cplusplus
extern "C" {
#endif

/////////////////////////////////////////////////////////////
// System.IO.File

IL2C_DECLARE_RUNTIME_TYPE(System_IO_File);

extern /* static */ System_String* System_IO_File_ReadAllText__System_String(System_String* value);

#ifdef __cplusplus
}
#endif

#endif
