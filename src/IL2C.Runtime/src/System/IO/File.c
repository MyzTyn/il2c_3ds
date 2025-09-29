////////////////////////////////////////////////////////////////////////////
//
// IL2C - A translator for ECMA-335 CIL/MSIL to C language.
// Copyright (c) Kouji Matsui (@kozy_kekyo, @kekyo@mastodon.cloud)
//
// Licensed under Apache-v2: https://opensource.org/licenses/Apache-2.0
//
////////////////////////////////////////////////////////////////////////////

#include "il2c_private.h"

/////////////////////////////////////////////////////////////
// System.IO.File

System_String* System_IO_File_ReadAllText__System_String(System_String* value)
{
    if (value == NULL) return NULL;

    const char* path = il2c_c_str(value);
    if (path == NULL) return NULL;

    FILE* file = fopen(path, "rb");
    if (file == NULL) {
        return NULL;
    }
    
    // Seek to end to get file size
    if (fseek(file, 0, SEEK_END) != 0)
    {
        fclose(file);
        return NULL;
    }

    long size = ftell(file);
    if (size < 0)
    {
        fclose(file);
        return NULL;
    }
    rewind(file);

    char* buffer = (char*)malloc(size + 1);
    if (buffer == NULL)
    {
        fclose(file);
        return NULL;
    }

    size_t read = fread(buffer, 1, size, file);
    fclose(file);

    if (read != (size_t)size)
    {
        free(buffer);
        return NULL;
    }

    buffer[size] = '\0'; // null-terminate

    // Create System_String from UTF-8 buffer
    System_String* result = il2c_new_string(buffer);

    free(buffer);
    return result;
}

/////////////////////////////////////////////////
// VTable and runtime type info declarations

IL2C_RUNTIME_TYPE_STATIC(
    System_IO_File,
    "System.IO.File",
    System_Object);
