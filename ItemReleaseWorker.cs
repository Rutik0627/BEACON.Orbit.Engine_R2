using System;
using System.Linq;
using System.Threading.Tasks;
using BEACON.Orbit.Engine.Config;
using BEACON.Orbit.Engine.Helpers;

namespace BEACON.Orbit.Engine
{
    internal class ItemReleaseWorker
    {
        public static async Task Run()
        {
            Console.WriteLine("\n🔍 Checking for IM Approval Released Items...");

            try
            {
                var api = new ManageApiHelper(App.ApiUrl, App.ApiToken);

                // STEP 1: Latest released IM Approval
                var process = await api.GetLatestIMApproval();
                if (process == null)
                {
                    Console.WriteLine("⚠ No IM Approval Process in Released state.");
                    return;
                }

                // STEP 2: Affected items
                var affectedItems =
                    await api.GetAffectedItemsByProcess(process.record_id);

                if (affectedItems == null || affectedItems.Count == 0)
                {
                    Console.WriteLine("⚠ No affected items found.");
                    return;
                }

                Console.WriteLine($"✔ Found {affectedItems.Count} affected items.");

                // STEP 3: Process each item
                foreach (var itemNo in affectedItems)
                {
                    Console.WriteLine($"\n➡ Fetching Item Master: {itemNo}");

                    var item = await api.GetItemMasterByNumber(itemNo);
                    if (item == null)
                    {
                        Console.WriteLine("❌ Item not found in Item Master.");
                        continue;
                    }

                    // STEP 4: Item Status check (fld006228)
                    string itemStatus = item.Fields?
                        .FirstOrDefault(f => f.system_name == "fld006228")
                        ?.value?.ToString();

                    Console.WriteLine($"🧾 Item Status = {itemStatus}");

                    if (!string.Equals(itemStatus, "Item Released",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("⏭ Skipping (not released)");
                        continue;
                    }

                    // STEP 5: Insert into TempDB
                    TempDbHelper.InsertItemMasterRecord(item, process.record_id);

                    Console.WriteLine($"✔ Inserted {itemNo} into TempDB");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ ERROR: " + ex);
            }
        }
    }
}
