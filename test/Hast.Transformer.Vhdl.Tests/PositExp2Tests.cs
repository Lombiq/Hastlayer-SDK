using Hast.Samples.SampleAssembly;
using Lombiq.Arithmetics.Tests;
using Xunit;

using Memory = Hast.Transformer.SimpleMemory.SimpleMemory;

namespace Hast.Transformer.Vhdl.Tests;

public class PositExp2Tests
{
    [Fact]
    public void HardwareEntryPointMatchesCertifiedExp2ForEveryInput()
    {
        var calculator = new PositExp2Calculator();
        var memory = Memory.CreateSoftwareMemory(2);
        for (uint bits = 0; bits <= byte.MaxValue; bits++)
        {
            memory.WriteUInt32(0, bits);
            calculator.Exp2Posit8(memory);
            Assert.Equal(bits, memory.ReadUInt32(0));
            Assert.Equal(PositExp2Reference.Exp2(bits), memory.ReadUInt32(1));
        }
    }
}
