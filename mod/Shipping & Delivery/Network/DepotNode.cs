using System;
using System.Collections.Generic;
using System.Text;

namespace Shipping___Delivery.Network
{
    public record DepotId
    {
        public int Value { get; } // TODO: Figure out what ID can reused for this. (e.g. WorldObject.GetId())?

        public DepotId(int value)
        {
            // TODO: Check here, on construct, to make sure that this ID is a valid Eco id and returns something expected (maybe like a WorldObject?)
            Value = value;
        }
    }

    public class DepotNode
    {
        public DepotId Id { get; }
        public List<RouteId> Connections { get; set; } = new();

        public DepotNode(DepotId id) { Id = id; }

        /// <summary>
        /// Creates a fake depo for testing purposes.
        /// </summary>
        /// <param name="i">ID # of this depot.</param>
        /// <returns>A Depot with fake data.</returns>
        internal static DepotNode CreateFake(int i)
        {
            return new DepotNode(new DepotId(i));
        }
    }
}
