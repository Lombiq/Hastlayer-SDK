using Hast.Samples.SampleAssembly;
using Lombiq.Arithmetics.Tests;
using System;
using Xunit;

using Memory = Hast.Transformer.SimpleMemory.SimpleMemory;

namespace Hast.Transformer.Vhdl.Tests;

public class PositFmmTests
{
    [Theory]
    [InlineData(8)]
    [InlineData(16)]
    [InlineData(32)]
    public void HardwareEntryPointsMatchExactTripleProducts(int size)
    {
        var calculator = new PositFmmCalculator();
        var memory = Memory.CreateSoftwareMemory(4);
        Action<Memory>[] entryPoints = size switch
        {
            8 => [calculator.FmmPosit8],
            16 => [calculator.FmmPosit16],
            _ => [calculator.FmmPosit32E2, calculator.FmmPosit32],
        };

        foreach (var (a, b, c) in PositMultiplicationReference.HardAndSeededTriples(size))
        {
            var expected = PositMultiplicationReference.FusedProduct(a, b, c, size);
            foreach (var calculate in entryPoints)
            {
                memory.WriteUInt32(0, a);
                memory.WriteUInt32(1, b);
                memory.WriteUInt32(2, c);
                memory.WriteUInt32(3, ~expected);
                calculate(memory);

                Assert.Equal(a, memory.ReadUInt32(0));
                Assert.Equal(b, memory.ReadUInt32(1));
                Assert.Equal(c, memory.ReadUInt32(2));
                var actual = memory.ReadUInt32(3);
                Assert.True(
                    actual == expected,
                    $"{calculate.Method.Name}(0x{a:X}, 0x{b:X}, 0x{c:X}): expected 0x{expected:X}, got 0x{actual:X}.");
            }
        }
    }
}
