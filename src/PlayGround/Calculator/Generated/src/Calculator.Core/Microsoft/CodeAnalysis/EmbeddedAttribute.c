// [15-2] This is Calculator.Core native code translated by IL2C, do not edit.

#include <Calculator.Core.h>
#include <Calculator.Core_internal.h>

#ifdef __cplusplus
extern "C" {
#endif

//////////////////////////////////////////////////////////////////////////////////
// [9-1] Type: Microsoft.CodeAnalysis.EmbeddedAttribute

//////////////////////////////////////////////////////////////////////////////////
// [9-2] File scope prototypes:

//////////////////////////////////////////////////////////////////////////////////
// [9-7] Type: Microsoft.CodeAnalysis.EmbeddedAttribute

///////////////////////////////////////
// [3] Microsoft.CodeAnalysis.EmbeddedAttribute..ctor()

//-------------------
// [3-7] Declare execution frame:

typedef struct Microsoft_CodeAnalysis_EmbeddedAttribute__ctor_EXECUTION_FRAME_DECL
{
    const IL2C_EXECUTION_FRAME* pNext__;
    const uint16_t objRefCount__;
    const uint16_t valueCount__;
    //-------------------- objref
    Microsoft_CodeAnalysis_EmbeddedAttribute* stack0_0__;
} Microsoft_CodeAnalysis_EmbeddedAttribute__ctor_EXECUTION_FRAME__;

//-------------------
// [3-2] Function body:

void Microsoft_CodeAnalysis_EmbeddedAttribute__ctor(Microsoft_CodeAnalysis_EmbeddedAttribute* this__)
{
    il2c_assert(this__ != NULL);

    //-------------------
    // [3-5] Setup execution frame:

    Microsoft_CodeAnalysis_EmbeddedAttribute__ctor_EXECUTION_FRAME__ frame__ =
        { NULL, 1 };
    il2c_link_execution_frame(&frame__);

    //-------------------
    // [3-6] IL body:

    /* IL_0000: ldarg.0  */
    frame__.stack0_0__ = this__;
    /* IL_0001: call System.Attribute..ctor() */
    System_Attribute__ctor((System_Attribute*)frame__.stack0_0__);
    /* IL_0006: nop  */
    /* IL_0007: ret  */
    il2c_return_unlink(&frame__);
}

//////////////////////
// [7] Runtime helpers:

// [7-10-1] VTable (Not defined, same as System.Attribute)

// [7-8] Runtime type information
IL2C_RUNTIME_TYPE_BEGIN(Microsoft_CodeAnalysis_EmbeddedAttribute, "Microsoft.CodeAnalysis.EmbeddedAttribute", IL2C_TYPE_REFERENCE, sizeof(Microsoft_CodeAnalysis_EmbeddedAttribute), System_Attribute, 0, 0)
IL2C_RUNTIME_TYPE_END();

#ifdef __cplusplus
}
#endif
