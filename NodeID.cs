using System.Runtime.CompilerServices;

public readonly struct NodeId
{
    readonly private ushort _location;
    readonly private InlineArray3<byte> _instance;

    public bool IsVolatile => _location < 0;

    public ushort TypeId
    {
        // Ignore the IsVolatile bit.
        get => (ushort)(_location & 0b0111_1111_1111_1111);
    }

    public int Instance()
    {
        return _instance[0] | (_instance[1] << 8) | (_instance[2] << 16);
    }

    public NodeId(ushort typeId, int instance, bool isVolatile = false)
    {
        _location = (ushort)(typeId | (isVolatile ? 0b1000_0000_0000_0000 : 0));
        _instance = default;
        _instance[0] = (byte)instance;
        _instance[1] = (byte)(instance >> 8);
        _instance[2] = (byte)(instance >> 16);
    }
}
