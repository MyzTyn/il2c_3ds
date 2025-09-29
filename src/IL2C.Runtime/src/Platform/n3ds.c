////////////////////////////////////////////////////////////////////////////
//
// IL2C - A translator for ECMA-335 CIL/MSIL to C language.
// Copyright (c) Kouji Matsui (@kozy_kekyo, @kekyo@mastodon.cloud)
//
// Licensed under Apache-v2: https://opensource.org/licenses/Apache-2.0
//
////////////////////////////////////////////////////////////////////////////

#include <il2c_private.h>

//////////////////////////////////////////////////
// Linux

#if defined(__3DS__)

void il2c_initialize(void)
{
    il2c_initialize__();
}

void il2c_shutdown(void)
{
    il2c_shutdown__();
}

#include <time.h>

void il2c_sleep(uint32_t milliseconds)
{
    struct timespec tm1 = { (time_t)(milliseconds) / 1000, ((long)(milliseconds) % 1000) * 1000 * 1000 };
    struct timespec tm2;
    while (1)
    {
        if (nanosleep(&tm1, &tm2) == 0) break;
        if (nanosleep(&tm2, &tm1) == 0) break;
    }
}

#if defined(IL2C_USE_RUNTIME_DEBUG_LOG)
void il2c_runtime_debug_log(const char* message)
{
    // TODO: syslog
    fputws(message, stderr);
}
#endif

void il2c_write(const char* s)
{
    il2c_assert(s != NULL);

    fputs(s, stdout);  // Output entire UTF-8 string
}

void il2c_writeline(const char* s)
{
    il2c_write(s);
    fputc('\n', stdout);
}

// For now, dummy function
bool il2c_readline(char* buffer, int32_t length)
{
    il2c_assert(buffer != NULL);
    il2c_assert(length >= 1);

    return false;
}


#endif
