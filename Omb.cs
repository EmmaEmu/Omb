using SapList;

namespace Omb;

public class Omb
{
    private Type[] _idMap = new Type[1];
    private readonly List<SapList<object>> _volatilePool = [];
    private readonly List<object> _uniquePool = [];

    public NodeID Spawn<T>(T node, bool isVolatile = false) where T : notnull
    {
        var storage = _uniquePool;

        var nodeType = typeof(T);
        var typeIndex = _idMap.IndexOf(nodeType);
        int instanceIndex;

        // Assign an index to this newly discovered node type.
        if (typeIndex == -1)
        {
            typeIndex = _idMap.Length;
            _idMap = [.. _idMap, nodeType];
        }

        if (isVolatile)
        {
            // Create a list to store this node type if one does not exist yet.
            if (typeIndex == -1)
            {
                var list = new SapList<T>();
                //_volatilePool.Add;
            }
        }

        instanceIndex = storage.Count;
        storage.Add(node);
        return new NodeID((ushort)typeIndex, instanceIndex, isVolatile);
    }

    public T Get<T>(NodeID nodeID) {
        if (!nodeID.IsVolatile)
        {
            return (T)_uniquePool[nodeID.Instance];
        }

        return (T)_volatilePool[nodeID.TypeID][nodeID.Instance];
    }
}
