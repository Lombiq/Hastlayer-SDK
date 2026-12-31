using Hast.Samples.SampleAssembly;
using Lombiq.Arithmetics.Tests;
using System;
using Xunit;

using Memory = Hast.Transformer.SimpleMemory.SimpleMemory;

namespace Hast.Transformer.Vhdl.Tests;

public class PositIntegerConversionTests
{
    [Fact]
    public void HardwareEntryPointsMatchExactIntegerConversions()
    {
        var calculator = new PositIntegerConversionCalculator();
        Check(8, calculator.ConvertPosit8);
        Check(16, calculator.ConvertPosit16);
        Check(32, calculator.ConvertPosit32E2);
        Check(32, calculator.ConvertPosit32);
    }

    private static void Check(int size, Action<Memory> convert)
    {
        var memory = Memory.CreateSoftwareMemory(21);
        foreach (var bits in PositIntegerReference.IntegerInputs(size))
        {
            memory.WriteUInt32(0, (uint)bits);
            memory.WriteUInt32(1, (uint)(bits >> 32));
            convert(memory);
            var expected = PositIntegerReference.FromIntegers(bits, size);
            for (var i = 0; i < expected.Length; i++) Assert.Equal(expected[i], memory.ReadUInt32(3 + i));
        }

        foreach (var bits in PositIntegerReference.PositInputs(size))
        {
            memory.WriteUInt32(2, bits);
            convert(memory);
            var expected = PositIntegerReference.ToIntegers(bits, size);
            for (var i = 0; i < 6; i++) Assert.Equal(expected[i], memory.ReadUInt32(11 + i));
            Assert.Equal(expected[6], memory.ReadUInt32(17) | ((ulong)memory.ReadUInt32(18) << 32));
            Assert.Equal(expected[7], memory.ReadUInt32(19) | ((ulong)memory.ReadUInt32(20) << 32));
        }
    }
}
