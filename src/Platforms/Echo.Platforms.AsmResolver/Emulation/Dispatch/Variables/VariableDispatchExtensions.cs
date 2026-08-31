using System;
using AsmResolver.DotNet.Code.Cil;
using AsmResolver.DotNet.Collections;
using AsmResolver.PE.DotNet.Cil;

namespace Echo.Platforms.AsmResolver.Emulation.Dispatch.Variables
{
    internal static class VariableDispatchExtensions
    {
        public static Parameter GetRequiredParameter(this CilInstruction instruction, CilExecutionContext context)
        {
            var owner = context.CurrentFrame.Body?.Owner
                        ?? throw new InvalidOperationException("The current CIL frame has no method owner.");
            return instruction.GetParameter(owner.Parameters)
                   ?? throw new InvalidOperationException(
                       $"The {instruction.OpCode.Mnemonic} instruction has no valid parameter.");
        }
    }
}
