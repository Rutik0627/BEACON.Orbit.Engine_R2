using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Net.Http;
using System.Threading.Tasks;

namespace BEACON.Orbit.Engine
{
    internal static class ConnectionTester
    {
        private static readonly HttpClient httpClient = new HttpClient();

        /// <summary>
        /// Run API + Database connection checks
        /// </summary>
        public static async Task<bool> RunAllChecks()
        {
            Console.WriteLine("Running startup checks...\n");

            bool apiOk = await TestApiConnection();
            bool dbOk = TestDatabaseConnection();

            Console.WriteLine("\nStartup check completed.\n");

            return apiOk && dbOk;
        }

        /// <summary>
        /// Test SWManage API connection
        /// </summary>
        private static async Task<bool> TestApiConnection()
        {
            try
            {
                string apiBase = ConfigurationManager.AppSettings["ApiUrl"];

                if (string.IsNullOrEmpty(apiBase))
                {
                    Console.WriteLine("❌ API URL missing in App.config");
                    return false;
                }

                Console.WriteLine($"Checking API: {apiBase}");

                var response = await httpClient.GetAsync(apiBase + "Authentication/License");

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("✔ API Connection OK");
                    return true;
                }
                else
                {
                    Console.WriteLine($"❌ API FAILED: Status {response.StatusCode}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ API Connection Error: " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Test SQL Server TempDB connection
        /// </summary>
        private static bool TestDatabaseConnection()
        {
            try
            {
                var connStr = ConfigurationManager.ConnectionStrings["TempDbConnection"]?.ConnectionString;

                if (string.IsNullOrEmpty(connStr))
                {
                    Console.WriteLine("❌ TempDbConnection missing in App.config");
                    return false;
                }

                Console.WriteLine("Checking SQL TempDB...");

                using (var conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    Console.WriteLine("✔ SQL TempDB Connected Successfully");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ SQL Connection Error: " + ex.Message);
                return false;
            }
        }
    }
}
