using Hast.Samples.SampleAssembly;
using Lombiq.Arithmetics.Tests;
using System;
using Xunit;

using Memory = Hast.Transformer.SimpleMemory.SimpleMemory;

namespace Hast.Transformer.Vhdl.Tests;

public class PositIeeeConversionTests
{
    [Fact]
    public void HardwareEntryPointsMatchExactIeeeConversions()
    {
        var calculator = new PositIeeeConversionCalculator();
        Check(8, calculator.ConvertPosit8);
        Check(16, calculator.ConvertPosit16);
        Check(32, calculator.ConvertPosit32E2);
        Check(32, calculator.ConvertPosit32);
    }

    private static void Check(int size, Action<Memory> convert)
    {
        var memory = Memory.CreateSoftwareMemory(10);
        foreach (var bits in PositIeeeReference.IeeeInputs(size))
        {
            memory.WriteUInt32(0, (uint)bits);
            memory.WriteUInt32(1, (uint)(bits >> 32));
            convert(memory);
            var expected = PositIeeeReference.FromIeee(bits, size);
            Assert.Equal(expected.Half, memory.ReadUInt32(3));
            Assert.Equal(expected.Single, memory.ReadUInt32(4));
            Assert.Equal(expected.Double, memory.ReadUInt32(5));
        }

        foreach (var bits in PositIeeeReference.PositInputs(size))
        {
            memory.WriteUInt32(2, bits);
            convert(memory);
            var expected = PositIeeeReference.ToIeee(bits, size);
            Assert.Equal(expected.Half, memory.ReadUInt32(6));
            Assert.Equal(expected.Single, memory.ReadUInt32(7));
            Assert.Equal(expected.Double, memory.ReadUInt32(8) | ((ulong)memory.ReadUInt32(9) << 32));
        }
    }
}
