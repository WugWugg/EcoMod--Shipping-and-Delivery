using Eco.Core.Utils.Logging;
using Eco.Simulation.Time;
using System;
using System.Collections.Generic;
using System.Runtime.Versioning;
using System.Text;

namespace Shipping___Delivery.Test
{
    [AttributeUsage(AttributeTargets.Method)]
    public class TestAttribute : Attribute { }

    [SupportedOSPlatform("windows7.0")]
    internal class TestingUtils
    {
        private static void Log(string message) 
        {
            NLogManager.GetEcoLogWriter().Write($"[{ShippingAndDeliveryPlugin.DisplayName}] {message}");
        }

        internal static int Now()
        {
            return (int)Math.Floor(WorldTime.Seconds);
        }

        internal static void Assert(bool cond, string failMsg)
        {
            if (!cond)
            {
                Log($"Assert Failed: {failMsg}");
                throw new Exception(failMsg);
            }
        }

        /// <summary>
        /// Runs the action and generates a messaage based on the result.
        /// </summary>
        /// <param name="name">Test name.</param>
        /// <param name="test">Test function. An thrown exception will fail the test.</param>
        /// <param name="result">The string to print the result to.</param>
        /// <returns>If the test passed or failed.</returns>
        internal static bool Run(string name, Action test, out string result)
        {
            try
            {
                test();
            }
            catch (Exception e)
            {                
                result = $"[FAIL] {name}{Environment.NewLine}\tReason: {e.Message}";
                Log(result);
                return false;
            }
            result = $"[PASS] {name}";
            Log(result);
            return true;
        }

        internal static void RunAll(out string result)
        {
            var testGroups = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(a => a.GetTypes())
                .Where(t => 
                    typeof(TestGroup).IsAssignableFrom(t) &&
                    !t.IsInterface &&
                    !t.IsAbstract);
            Log($"Running All Test...");
            var sb = new StringBuilder();
            foreach (var type in testGroups)
            {
                var instance = (TestGroup)Activator.CreateInstance(type)!;

                Console.WriteLine($"Running: {instance.DisplayName}");

                RunTests(instance);
            }
            foreach (var t in tests)
            {
                Run(t.DisplayName, t.Run, out string testResult);
                sb.AppendLine(testResult);
            }
            result = sb.ToString();
            Log(result);
        }
    }

    internal interface TestGroup
    {
        public string DisplayName { get; }
    }
}
