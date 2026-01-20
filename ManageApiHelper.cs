using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace BEACON.Orbit.Engine.Helpers
{
    public class ManageApiHelper
    {
        private readonly HttpClient _client;
        private readonly string _baseUrl;

        public ManageApiHelper(string baseUrl, string token)
        {
            if (string.IsNullOrWhiteSpace(baseUrl))
                throw new ArgumentException("API baseUrl is empty");

            _baseUrl = baseUrl.TrimEnd('/') + "/";
            _client = new HttpClient();
            _client.DefaultRequestHeaders.Add("Authorization", token);
        }

        // ============================================================
        // STEP 1: Get latest RELEASED IM Approval (Object 117)
        // ============================================================
        public async Task<ManageRecord> GetLatestIMApproval()
        {
            Console.WriteLine("🔎 Fetching IM Approval records (Object 117)...");

            string url = _baseUrl +
              "Objects/ObjectRecords?object_id=117&show_recent=true&descending=true&page_number=1&page_size=50";

            var response = await _client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"❌ API Error while fetching IM Approval: {response.StatusCode}");
                return null;
            }

            string json = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<ObjectRecordsResponse>(json);

            if (result?.records == null || result.records.Count == 0)
            {
                Console.WriteLine("⚠ No IM Approval records found.");
                return null;
            }

            // ✅ FILTER FIRST → ONLY RELEASED PROCESSES
            var releasedProcesses = result.records
                .Where(r =>
                    string.Equals(r.GetFieldValue("_System_CurrentStage"), "Release", StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(r.GetFieldValue("fld006229"), "Item Released", StringComparison.OrdinalIgnoreCase)
                )
                .OrderByDescending(r => r.record_id)
                .ToList();

            if (!releasedProcesses.Any())
            {
                Console.WriteLine("⚠ No IM Approval Process in Released state.");
                return null;
            }

            var latestReleased = releasedProcesses.First();

            Console.WriteLine(
                $"🧾 Using IM Approval → Process={latestReleased.GetFieldValue("_System_objNBS")}, " +
                $"RecordId={latestReleased.record_id}, " +
                $"Stage={latestReleased.GetFieldValue("_System_CurrentStage")}, " +
                $"Status={latestReleased.GetFieldValue("fld006229")}"
            );

            return latestReleased;
        }

        // ============================================================
        // STEP 2: Get affected items via ObjectRelated
        // ============================================================
        public async Task<List<string>> GetAffectedItemsByProcess(int processRecordId)
        {
            Console.WriteLine($"🔗 Fetching affected items for IM Approval {processRecordId}");

            var items = new List<string>();

            string url = _baseUrl +

                //$"Objects/ObjectRecordValues?object_id=117" +
                //$"&record_id={processRecordId}" +
                //$"&show_all=true";

                // $"Objects/ObjectRelated" +
                //$"?object_id=117" +
                //$"&record_id={processRecordId}" +
                //$"&related_object_id=110";


                // New api to test 
                $"Objects/ObjectRelated" +
                $"?object_id=117" +
                $"&record_id={processRecordId}" +
                $"&relationship_id=14"; // <-- your actual ID


            var response = await _client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine("❌ Failed to fetch related items");
                return items;
            }

            string json = await response.Content.ReadAsStringAsync();
            var obj = JObject.Parse(json);

            foreach (var rec in obj["records"] ?? new JArray())
            {
                // var itemNo = rec["record_fields"]
                // Item Number from Item Master
                var itemNo = rec["related_record_fields"]
                            ?.FirstOrDefault(f => (string)f["system_name"] == "_System_objNBS")
                    ?["value"]?.ToString();

                if (!string.IsNullOrWhiteSpace(itemNo))
                    items.Add(itemNo);
            }

            Console.WriteLine($"✔ Found {items.Count} affected items.");
            return items;
        }

        // ============================================================
        // STEP 3: Get Item Master (Object 110)
        // ============================================================
        public async Task<ItemMasterRecord> GetItemMasterByNumber(string ItemNumber)
        {
            string url = _baseUrl +
              $"Objects/ObjectRecords?object_id=110&simple_text={ItemNumber}&show_all=true";
            //$"Objects/ObjectRecords?object_id=110&simple_text={itemNumber}&show_all=true&include_subfolders=true";

            var response = await _client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return null;

            string json = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<ObjectRecordsResponse>(json);

            var r = result?.records?.FirstOrDefault();
            if (r == null) return null;

            return new ItemMasterRecord
            {
                ItemNumber = ItemNumber,
                RecordId = r.record_id,
                Guid = r.record_guid,
                Fields = r.record_fields
            };

        }

        

    // ============================================================
    // MODELS
    // ============================================================
    public class ObjectRecordsResponse
        {
            public List<ManageRecord> records { get; set; }
        }

        public class ManageRecord
        {
            public int record_id { get; set; }
            public string record_guid { get; set; }
            public List<RecordField> record_fields { get; set; }

            public string GetFieldValue(string systemName)
            {
                return record_fields?
                    .FirstOrDefault(f => f.system_name == systemName)
                    ?.value?.ToString();
            }
        }

        public class RecordField
        {
            public string system_name { get; set; }
            public object value { get; set; }
        }

        public class ItemMasterRecord
        {
            public string ItemNumber { get; set; }
            public int RecordId { get; set; }
            public string Guid { get; set; }
            public List<RecordField> Fields { get; set; }
        }
    }
}
 