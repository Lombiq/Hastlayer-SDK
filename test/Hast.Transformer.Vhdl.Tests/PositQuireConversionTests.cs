using Hast.Samples.SampleAssembly;
using Lombiq.Arithmetics.Tests;
using System;
using Xunit;

using Memory = Hast.Transformer.SimpleMemory.SimpleMemory;

namespace Hast.Transformer.Vhdl.Tests;

public class PositQuireConversionTests
{
    [Theory]
    [InlineData(8)]
    [InlineData(16)]
    [InlineData(32)]
    public void PositToQuireMatchesIndependentScaling(int size)
    {
        var calculator = new PositQuireConversionCalculator();
        var memory = Memory.CreateSoftwareMemory(size == 32 ? 33 : 1 + (size / 2));
        Action<Memory> toQuire = size switch
        {
            8 => calculator.ConvertPosit8ToQuire,
            16 => calculator.ConvertPosit16ToQuire,
            _ => calculator.ConvertPosit32ToQuire,
        };

        foreach (var bits in PositUnaryReference.Inputs(size))
        {
            var expected = PositQuireReference.ToQuire(bits, size);
            memory.WriteUInt32(0, bits);
            for (var i = 1; i <= (size == 32 ? 32 : size / 2); i++) memory.WriteUInt32(i, 0xA5A5_A5A5);
            toQuire(memory);
            Assert.Equal(bits, memory.ReadUInt32(0));
            for (var i = 1; i <= size / 2; i++)
            {
                var word = (uint)(expected & uint.MaxValue);
                Assert.Equal(word, memory.ReadUInt32(i));
                if (size == 32) Assert.Equal(word, memory.ReadUInt32(i + 16));
                expected >>= 32;
            }
        }
    }

    [Theory]
    [InlineData(8)]
    [InlineData(16)]
    [InlineData(32)]
    public void QuireToPositMatchesIndependentRounding(int size)
    {
        var calculator = new PositQuireConversionCalculator();
        var memory = Memory.CreateSoftwareMemory(size == 32 ? 18 : 1 + (size / 2));
        Action<Memory> toPosit = size switch
        {
            8 => calculator.ConvertQuireToPosit8,
            16 => calculator.ConvertQuireToPosit16,
            _ => calculator.ConvertQuireToPosit32,
        };

        foreach (var raw in PositQuireReference.QuireInputs(size))
        {
            var expected = PositQuireReference.ToPosit(raw, size);
            memory.WriteUInt32(0, ~expected);
            if (size == 32) memory.WriteUInt32(17, ~expected);
            for (var i = 0; i < size / 2; i++)
            {
                memory.WriteUInt32(i + 1, (uint)((raw >> (32 * i)) & uint.MaxValue));
            }

            toPosit(memory);
            Assert.Equal(expected, memory.ReadUInt32(0));
            if (size == 32) Assert.Equal(expected, memory.ReadUInt32(17));
        }
    }
}
