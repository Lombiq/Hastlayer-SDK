using Hast.Transformer.SimpleMemory;
using Lombiq.Arithmetics;

namespace Hast.Samples.SampleAssembly;

/// <summary>
/// Cell 0 holds the raw bits and cell 1 the signed capacity. Cells 2 and 3 receive the status (0 success,
/// 2 capacity exceeded) and length. Cells 4-131 receive one ASCII code per character up to that length.
/// </summary>
public class PositDecimalFormattingCalculator
{
    public virtual void FormatPosit8(SimpleMemory memory)
    {
        var value = new Posit8E2((byte)memory.ReadUInt32(0), fromBitMask: true);
        var characters = new uint[PositDecimal.Capacity];
        var status = value.FormatDecimal(characters, memory.ReadInt32(1), out var length);
        WriteCharacters(memory, characters, status, length);
    }

    public virtual void FormatPosit16(SimpleMemory memory)
    {
        var value = new Posit16E2((ushort)memory.ReadUInt32(0), fromBitMask: true);
        var characters = new uint[PositDecimal.Capacity];
        var status = value.FormatDecimal(characters, memory.ReadInt32(1), out var length);
        WriteCharacters(memory, characters, status, length);
    }

    public virtual void FormatPosit32E2(SimpleMemory memory)
    {
        var value = new Posit32E2(memory.ReadUInt32(0), fromBitMask: true);
        var characters = new uint[PositDecimal.Capacity];
        var status = value.FormatDecimal(characters, memory.ReadInt32(1), out var length);
        WriteCharacters(memory, characters, status, length);
    }

    public virtual void FormatPosit32(SimpleMemory memory)
    {
        var value = new Posit32(memory.ReadUInt32(0), fromBitMask: true);
        var characters = new uint[PositDecimal.Capacity];
        var status = value.FormatDecimal(characters, memory.ReadInt32(1), out var length);
        WriteCharacters(memory, characters, status, length);
    }

    private static void WriteCharacters(SimpleMemory memory, uint[] characters, int status, int length)
    {
        memory.WriteInt32(2, status);
        memory.WriteInt32(3, length);
        for (var i = 0; i < length; i++) memory.WriteUInt32(i + 4, characters[i]);
    }
}
