using System;
using System.Threading.Tasks;

namespace BEACON.Orbit.Engine
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("BEACON ORBIT ENGINE STARTING...\n");

            bool ok = await ConnectionTester.RunAllChecks();

            if (!ok)
            {
                Console.WriteLine("\n❌ Engine stopped due to connection failures.");
                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("✔ All services OK — Engine is running...\n");

            // 🔥 Engine Loop — runs forever
            while (true)
            {
                Console.WriteLine("\n--- Engine Cycle Start ---");

                // Call Step 5 logic: Check for Released Items
                await ItemReleaseWorker.Run();

                Console.WriteLine("--- Engine Cycle End ---");

                // Sleep for 10 seconds before next cycle
                await Task.Delay(1000);
            }

        }
    }
}
