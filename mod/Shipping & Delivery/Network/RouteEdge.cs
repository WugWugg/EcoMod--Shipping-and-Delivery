using System;
using System.Collections.Generic;
using System.Text;

namespace Shipping___Delivery.Network
{
    public record RouteId 
    {
        public int Value { get; }

        public RouteId(int value) {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value));
            Value = value;
        }
    };

    /// <summary>
    /// Represents a bi-directional connection between nodes A and B.
    /// </summary>
    public class RouteEdge
    {
        public RouteId Id { get; }
        public DepotId DepotA { get; }
        public DepotId DepotB { get; }

        public int Capacity { get; private set; }

        /// <summary>
        /// Creates a new connection between nodes A to B with zero capacity.
        /// </summary>
        /// <param name="depoA">Node A</param>
        /// <param name="depoB">Node B</param>
        public RouteEdge(RouteId id, DepotId depoA, DepotId depoB)
        {
            Id = id;
            DepotA = depoA;
            DepotB = depoB;
            Capacity = 0;
        }

        public void SetCapacity(int capacity)
        {
            Capacity = capacity;
        }

        public DepotId GetOtherDepot(DepotId depot)
        {
            if (depot == DepotA) return DepotB;
            if (depot == DepotB) return DepotA;
            throw new ArgumentException($"Depot is not connected to this route. Depot: {depot.ToString()}");
        }

        /// <summary>
        /// Returns if this route is connecting these two depots. Argument order does not matter.<br/>
        /// <code>Connects(FirstDepo, SecondDepo)</code> is the same as calling <code>Connects(SecondDepo, FirstDepo)</code>.
        /// </summary>
        /// <param name="a">One of the two depots.</param>
        /// <param name="b">The other of the two depots.</param>
        /// <returns></returns>
        public bool Connects(DepotId a, DepotId b)
        {
            return (DepotA == a && DepotB == b)
                || (DepotA == b && DepotB == a);
        }
    }
}
