using Eco.Shared.Utils;
using Shipping___Delivery.Network;
using System;
using System.Collections.Generic;
using System.Runtime.Versioning;
using System.Text;

namespace Shipping___Delivery.Test
{

    [SupportedOSPlatform("windows7.0")]
    internal class LogisticNetworkInvariants: TestGroup
    {
        public string DisplayName { get => $"Invariants for {nameof(LogisticNetwork)}"; }

        public void Run()
        {
            var methods = this.GetType()
                .GetMethods()
                .Where(x => x.GetCustomAttributes(typeof(TestAttribute), false).Any());
        }

        private void creating_a_route_adds_exactly_one_route() 
        {
            var network = new LogisticNetwork();
            var depotA = DepotNode.CreateFake(1);
            var depotB = DepotNode.CreateFake(2);
            var edge = network.CreateRoute(depotA, depotB);
            TestingUtils.Assert(
                1 == network.Routes.Count,
                "Too many routes created!");
            TestingUtils.Assert(
                edge == network.Routes[edge.Id.Value],
                "Route was not added to the network!");
        }
    }
}
