using Hast.Samples.SampleAssembly;
using Lombiq.Arithmetics.Tests;
using System;
using Xunit;

using Memory = Hast.Transformer.SimpleMemory.SimpleMemory;

namespace Hast.Transformer.Vhdl.Tests;

public class PositDecimalParsingTests
{
    [Fact]
    public void HardwareEntryPointsReturnExactResultsAndSeparateErrors()
    {
        var calculator = new PositDecimalParsingCalculator();
        Verify(8, calculator.ParsePosit8);
        Verify(16, calculator.ParsePosit16);
        Verify(32, calculator.ParsePosit32E2);
        Verify(32, calculator.ParsePosit32);
    }

    private static void Verify(int size, Action<Memory> parse)
    {
        var memory = Memory.CreateSoftwareMemory(131);
        foreach (var (text, bits) in PositDecimalReference.Cases(size)) Check(text, text.Length, bits, 0);
        foreach (var text in PositDecimalReference.Malformed) Check(text, text.Length, 0, 1);
        Check("1x", 1, 1U << (size - 2), 0);
        Check("1", -1, 0, 2);
        Check("1", 129, 0, 2);
        memory.WriteUInt32(1, 0x100_0031);
        Check(string.Empty, 1, 0, 1);

        void Check(string text, int length, uint bits, int status)
        {
            memory.WriteInt32(0, length);
            for (var i = 0; i < text.Length; i++) memory.WriteUInt32(i + 1, text[i]);
            memory.WriteUInt32(129, uint.MaxValue);
            memory.WriteInt32(130, -1);
            parse(memory);
            Assert.Equal(status, memory.ReadInt32(130));
            Assert.Equal(bits, memory.ReadUInt32(129));
        }
    }
}
