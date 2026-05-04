using Eco.Mods.TechTree;
using Eco.Shared.Utils;
using Eco.World.Blocks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Shipping___Delivery.Network
{
    /// <summary>
    /// A graph of connected logistic depots.
    /// </summary>
    /// 
    /// Invariants:
    ///     - All routes are bi-directional and connections mirrored in both <see cref="DepotNode.Connections"/> list.
    ///     - A route cannot be created between the same depot.
    public class LogisticNetwork
    {
        Dictionary<DepotId, DepotNode> Depots = new();

        /// <summary>
        /// Indexed by the value of a <see cref="RouteId"/>. Routes are automatically added to this list on creation, <see cref="CreateRoute"/>.
        /// </summary>
        public List<RouteEdge> Routes = new();

        private int NextRouteId = 0;

        /// <summary>
        /// Creates a new bi-directional route between depots A and B.
        /// </summary>
        /// <param name="depotA">An existing depo. Call this depo A.</param>
        /// <param name="depotB">A different, existing depo. Call this depo B.</param>
        /// <returns>A <see cref="RouteEdge"/> with zero capacity.</returns>
        /// <exception cref="ArgumentException">Thrown if the route is between the same depot, either A or B isn't registered in this network, or a route connecting these depots already exists.</exception>
        public RouteEdge CreateRoute(DepotNode depotA, DepotNode depotB)
        {
            if (depotA.Id == depotB.Id)
                throw new ArgumentException($"A route cannot be created between the same depot. Depot: {depotA}");
            if (!Depots.ContainsKey(depotA.Id))
                throw new ArgumentException($"The route cannot be created because the depot is not registered in this network. Depot: {depotA}");
            if (!Depots.ContainsKey(depotB.Id))
                throw new ArgumentException($"The route cannot be created because the depot is not registered in this network. Depot: {depotB}");
            if (depotA.Connections.Any(routeId => Routes[routeId.Value].Connects(depotA.Id, depotB.Id))) // Invariant: All routes are bi-directional and connections mirrored in both depo's Connections list.
                throw new ArgumentException($"A route already exists between these depots. Depot A: {depotA}, Depot B: {depotB}");
            var id = new RouteId(NextRouteId);
            NextRouteId++;
            var edge = new RouteEdge(id, depotA.Id, depotB.Id);
            Routes.Add(edge);
            // Update the depo's routes
            depotA.Connections.Add(id);
            depotB.Connections.Add(id);
            return edge;
        }
    }
}
