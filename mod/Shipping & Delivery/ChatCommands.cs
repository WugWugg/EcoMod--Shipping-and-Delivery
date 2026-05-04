using Eco.Core.Utils.Logging;
using Eco.Gameplay.Systems.Chat;
using Eco.Gameplay.Systems.Messaging.Chat.Commands;
using Shipping___Delivery.Test;
using System;
using System.Collections.Generic;
using System.Runtime.Versioning;
using System.Text;

namespace Shipping___Delivery
{
    [ChatCommandHandler]
    [SupportedOSPlatform("windows7.0")]
    internal class ChatCommands
    {
        [ChatCommand("Prints available commands for this mod.", ChatAuthorizationLevel.Admin)]
        public static void shippingAndDelivery() { }

        [ChatSubCommand("shippingAndDelivery", "Ensures the mod is working properly.", ChatAuthorizationLevel.Admin)]
        public static void runTest(IChatClient chat)
        {
            TestingUtils.RunAll(out string result);
            chat.MsgLocStr(result);
        }
    }
}
