using Hast.Samples.SampleAssembly;
using Lombiq.Arithmetics.Tests;
using System;
using Xunit;

using Memory = Hast.Transformer.SimpleMemory.SimpleMemory;

namespace Hast.Transformer.Vhdl.Tests;

public class PositDecimalFormattingTests
{
    [Fact]
    public void HardwareEntryPointsWriteExactCharactersAndSeparateErrors()
    {
        var calculator = new PositDecimalFormattingCalculator();
        Verify(8, calculator.FormatPosit8);
        Verify(16, calculator.FormatPosit16);
        Verify(32, calculator.FormatPosit32E2);
        Verify(32, calculator.FormatPosit32);
    }

    private static void Verify(int size, Action<Memory> format)
    {
        var memory = Memory.CreateSoftwareMemory(132);
        foreach (var bits in PositUnaryReference.Inputs(size))
        {
            var expected = PositDecimalReference.Format(bits, size);
            Check(bits, expected.Length, 0, expected);
            Check(bits, expected.Length - 1, 2, string.Empty);
        }

        Check(0, -1, 2, string.Empty);
        Check(0, 129, 2, string.Empty);
        Check(1, 128, 0, PositDecimalReference.Format(1, size));

        void Check(uint bits, int capacity, int status, string text)
        {
            memory.WriteUInt32(0, bits);
            memory.WriteInt32(1, capacity);
            memory.WriteInt32(2, -1);
            memory.WriteInt32(3, -1);
            memory.WriteUInt32(4 + text.Length, uint.MaxValue);
            format(memory);
            Assert.Equal(status, memory.ReadInt32(2));
            Assert.Equal(text.Length, memory.ReadInt32(3));
            for (var i = 0; i < text.Length; i++) Assert.Equal(text[i], memory.ReadUInt32(i + 4));
            Assert.Equal(uint.MaxValue, memory.ReadUInt32(4 + text.Length));
        }
    }
}
