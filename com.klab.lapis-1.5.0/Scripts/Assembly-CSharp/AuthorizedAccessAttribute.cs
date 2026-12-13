// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AuthorizedAccessAttribute
//  来源：dump_model.json + IDA ARM64（smalltypes.json）
// =============================================================================

using System;

[AttributeUsage(AttributeTargets.All)]
public class AuthorizedAccessAttribute : Attribute
{
    // RVA: 0x198C508
    public AuthorizedAccessAttribute() : base() { }
}
