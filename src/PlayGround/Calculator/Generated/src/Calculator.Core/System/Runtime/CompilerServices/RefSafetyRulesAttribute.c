// [15-2] This is Calculator.Core native code translated by IL2C, do not edit.

#include <Calculator.Core.h>
#include <Calculator.Core_internal.h>

#include <System.Private.CoreLib.h>

#ifdef __cplusplus
extern "C" {
#endif

//////////////////////////////////////////////////////////////////////////////////
// [9-1] Type: System.Runtime.CompilerServices.RefSafetyRulesAttribute

//////////////////////////////////////////////////////////////////////////////////
// [9-2] File scope prototypes:

//////////////////////////////////////////////////////////////////////////////////
// [9-7] Type: System.Runtime.CompilerServices.RefSafetyRulesAttribute

///////////////////////////////////////
// [3] System.Runtime.CompilerServices.RefSafetyRulesAttribute..ctor(System.Int32)

//-------------------
// [3-7] Declare execution frame:

typedef struct System_Runtime_CompilerServices_RefSafetyRulesAttribute__ctor__System_Int32_EXECUTION_FRAME_DECL
{
    const IL2C_EXECUTION_FRAME* pNext__;
    const uint16_t objRefCount__;
    const uint16_t valueCount__;
    //-------------------- objref
    System_Runtime_CompilerServices_RefSafetyRulesAttribute* stack0_0__;
} System_Runtime_CompilerServices_RefSafetyRulesAttribute__ctor__System_Int32_EXECUTION_FRAME__;

//-------------------
// [3-2] Function body:

void System_Runtime_CompilerServices_RefSafetyRulesAttribute__ctor__System_Int32(System_Runtime_CompilerServices_RefSafetyRulesAttribute* this__, int32_t arg1__)
{
    il2c_assert(this__ != NULL);

    //-------------------
    // [3-4] Evaluation stacks (!objref):

    int32_t stack1_0__;

    //-------------------
    // [3-5] Setup execution frame:

    System_Runtime_CompilerServices_RefSafetyRulesAttribute__ctor__System_Int32_EXECUTION_FRAME__ frame__ =
        { NULL, 1 };
    il2c_link_execution_frame(&frame__);

    //-------------------
    // [3-6] IL body:

    /* IL_0000: ldarg.0  */
    frame__.stack0_0__ = this__;
    /* IL_0001: call System.Attribute..ctor() */
    System_Attribute__ctor((System_Attribute*)frame__.stack0_0__);
    /* IL_0006: nop  */
    /* IL_0007: ldarg.0  */
    frame__.stack0_0__ = this__;
    /* IL_0008: ldarg.1  */
    stack1_0__ = arg1__;
    /* IL_0009: stfld System.Runtime.CompilerServices.RefSafetyRulesAttribute.Version */
    frame__.stack0_0__->Version = stack1_0__;
    /* IL_000e: ret  */
    il2c_return_unlink(&frame__);
}

//////////////////////
// [7] Runtime helpers:

// [7-10-1] VTable (Not defined, same as System.Attribute)

// [7-8] Runtime type information
IL2C_RUNTIME_TYPE_BEGIN(System_Runtime_CompilerServices_RefSafetyRulesAttribute, "System.Runtime.CompilerServices.RefSafetyRulesAttribute", IL2C_TYPE_REFERENCE, sizeof(System_Runtime_CompilerServices_RefSafetyRulesAttribute), System_Attribute, 0, 0)
IL2C_RUNTIME_TYPE_END();

#ifdef __cplusplus
}
#endif
