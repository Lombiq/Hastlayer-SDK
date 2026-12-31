using Hast.Transformer.SimpleMemory;
using Lombiq.Arithmetics;

namespace Hast.Samples.SampleAssembly;

/// <summary>
/// Cell 0 holds the signed length, cells 1-128 one ASCII code each. Cell 129 receives the raw posit bits
/// and cell 130 the status (0 success, 1 malformed, 2 capacity exceeded).
/// </summary>
public class PositDecimalParsingCalculator
{
    public virtual void ParsePosit8(SimpleMemory memory)
    {
        var characters = new uint[PositDecimal.Capacity];
        ReadCharacters(memory, characters);
        var result = Posit8E2.ParseDecimal(characters, memory.ReadInt32(0), out var status);
        memory.WriteUInt32(129, result.PositBits);
        memory.WriteInt32(130, status);
    }

    public virtual void ParsePosit16(SimpleMemory memory)
    {
        var characters = new uint[PositDecimal.Capacity];
        ReadCharacters(memory, characters);
        var result = Posit16E2.ParseDecimal(characters, memory.ReadInt32(0), out var status);
        memory.WriteUInt32(129, result.PositBits);
        memory.WriteInt32(130, status);
    }

    public virtual void ParsePosit32E2(SimpleMemory memory)
    {
        var characters = new uint[PositDecimal.Capacity];
        ReadCharacters(memory, characters);
        var result = Posit32E2.ParseDecimal(characters, memory.ReadInt32(0), out var status);
        memory.WriteUInt32(129, result.PositBits);
        memory.WriteInt32(130, status);
    }

    public virtual void ParsePosit32(SimpleMemory memory)
    {
        var characters = new uint[PositDecimal.Capacity];
        ReadCharacters(memory, characters);
        var result = Posit32.ParseDecimal(characters, memory.ReadInt32(0), out var status);
        memory.WriteUInt32(129, result.PositBits);
        memory.WriteInt32(130, status);
    }

    private static void ReadCharacters(SimpleMemory memory, uint[] characters)
    {
        for (var i = 0; i < characters.Length; i++) characters[i] = memory.ReadUInt32(i + 1);
    }
}
