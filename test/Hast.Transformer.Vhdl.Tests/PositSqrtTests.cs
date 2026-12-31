using Hast.Samples.SampleAssembly;
using Lombiq.Arithmetics.Tests;
using System;
using Xunit;

using Memory = Hast.Transformer.SimpleMemory.SimpleMemory;

namespace Hast.Transformer.Vhdl.Tests;

public class PositSqrtTests
{
    [Theory]
    [InlineData(8, false)]
    [InlineData(16, false)]
    [InlineData(32, false)]
    [InlineData(8, true)]
    [InlineData(16, true)]
    [InlineData(32, true)]
    public void HardwareEntryPointsMatchIndependentSquareRoots(int size, bool reciprocal)
    {
        var calculator = new PositSqrtCalculator();
        var reciprocalCalculator = new PositRSqrtCalculator();
        var memory = Memory.CreateSoftwareMemory(2);
        Action<Memory> sqrt = (size, reciprocal) switch
        {
            (8, true) => reciprocalCalculator.RSqrtPosit8,
            (16, true) => reciprocalCalculator.RSqrtPosit16,
            (32, true) => reciprocalCalculator.RSqrtPosit32E2,
            (8, false) => calculator.SqrtPosit8,
            (16, false) => calculator.SqrtPosit16,
            _ => calculator.SqrtPosit32E2,
        };

        foreach (var bits in PositSqrtReference.Inputs(size, reciprocal))
        {
            var expected = PositSqrtReference.Sqrt(bits, size, reciprocal);
            memory.WriteUInt32(0, bits);
            Check(sqrt);
            if (size == 32) Check(reciprocal ? reciprocalCalculator.RSqrtPosit32 : calculator.SqrtPosit32);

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
