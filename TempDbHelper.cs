using System;
using System.Data.SqlClient;
using BEACON.Orbit.Engine.Helpers;

namespace BEACON.Orbit.Engine.Helpers
{
    public static class TempDbHelper
    {
        private static readonly string ConnectionString =
            System.Configuration.ConfigurationManager
            .ConnectionStrings["TempDbConnection"].ConnectionString;

        // -------------------------------------------------
        // Check if IM already processed
        // -------------------------------------------------
        public static bool IsIMAlreadyProcessed(int manageRecordId)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                con.Open();

                string sql = @"
                    SELECT COUNT(1)
                    FROM ManageItems
                    WHERE ManageRecordId = @id
                      AND IsSynced = 1";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", manageRecordId);
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        // -------------------------------------------------
        // Insert Item Master
        // -------------------------------------------------
        public static void InsertItemMasterRecord(
            ManageApiHelper.ItemMasterRecord item,
            int manageRecordId)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                con.Open();

                string sql = @"
                    INSERT INTO ManageItems
                    (PartNumber, ManageRecordId, CreatedAt, IsSynced)
                    VALUES (@p, @r, GETDATE(), 0)";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@p", item.ItemNumber);
                    cmd.Parameters.AddWithValue("@r", manageRecordId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // -------------------------------------------------
        // Mark IM as processed
        // -------------------------------------------------
        public static void MarkIMAsSynced(int manageRecordId)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                con.Open();

                string sql = @"
                    UPDATE ManageItems
                    SET IsSynced = 1,
                        LastSyncAt = GETDATE()
                    WHERE ManageRecordId = @id";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", manageRecordId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
