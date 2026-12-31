using Hast.Samples.SampleAssembly;
using Lombiq.Arithmetics.Tests;
using System;
using Xunit;

using Memory = Hast.Transformer.SimpleMemory.SimpleMemory;

namespace Hast.Transformer.Vhdl.Tests;

public class PositSqrtTests
{
    [Theory]
    [InlineData(8)]
    [InlineData(16)]
    [InlineData(32)]
    public void HardwareEntryPointsMatchIndependentSquareRoots(int size)
    {
        var calculator = new PositSqrtCalculator();
        var memory = Memory.CreateSoftwareMemory(2);
        Action<Memory> sqrt = size switch
        {
            8 => calculator.SqrtPosit8,
            16 => calculator.SqrtPosit16,
            _ => calculator.SqrtPosit32E2,
        };

        foreach (var bits in PositSqrtReference.Inputs(size))
        {
            var expected = PositSqrtReference.Sqrt(bits, size);
            memory.WriteUInt32(0, bits);
            Check(sqrt);
            if (size == 32) Check(calculator.SqrtPosit32);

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
