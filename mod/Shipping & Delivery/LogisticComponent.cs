using Eco.Gameplay.Objects;
using Eco.Shared.Serialization;

using Eco.Core.Controller;

namespace Shipping___Delivery
{
    [Serialized, CreateComponentTabLoc("Logistics", true), HasIcon]

    public class LogisticComponent: WorldObjectComponent
    {
        [SyncToView, Autogen]
        public string Content { get; set; } = "Hello";
    }
}
