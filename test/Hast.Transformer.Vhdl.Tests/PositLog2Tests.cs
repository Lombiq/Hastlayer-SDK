using Hast.Samples.SampleAssembly;
using Lombiq.Arithmetics.Tests;
using System;
using Xunit;

using Memory = Hast.Transformer.SimpleMemory.SimpleMemory;

namespace Hast.Transformer.Vhdl.Tests;

public class PositLog2Tests
{
    [Theory]
    [InlineData(8)]
    [InlineData(16)]
    [InlineData(32)]
    public void HardwareEntryPointsMatchCertifiedLog2(int size)
    {
        var calculator = new PositLog2Calculator();
        var memory = Memory.CreateSoftwareMemory(2);
        Action<Memory> log2 = size switch
        {
            8 => calculator.Log2Posit8,
            16 => calculator.Log2Posit16,
            _ => calculator.Log2Posit32E2,
        };

        foreach (var bits in PositLog2Reference.Inputs(size))
        {
            var expected = PositLog2Reference.Log2(bits, size);
            memory.WriteUInt32(0, bits);
            Check(log2);
            if (size == 32) Check(calculator.Log2Posit32);

            void Check(Action<Memory> entryPoint)
            {
                memory.WriteUInt32(1, ~expected);
                entryPoint(memory);
                Assert.Equal(bits, memory.ReadUInt32(0));
                var actual = memory.ReadUInt32(1);
                Assert.True(
                    expected == actual,
                    $"{entryPoint.Method.Name}(0x{bits:X8}): expected 0x{expected:X8}, got 0x{actual:X8}.");
            }
        }
    }
}
