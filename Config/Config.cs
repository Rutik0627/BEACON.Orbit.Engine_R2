using System.Configuration;

namespace BEACON.Orbit.Engine.Config
{
    public static class App
    {
        public static string ApiUrl =>
            ConfigurationManager.AppSettings["ApiUrl"];

        public static string ApiToken =>
            ConfigurationManager.AppSettings["ApiToken"];

        public static readonly string TempDbConnection =
            ConfigurationManager.ConnectionStrings["TempDbConnection"]?.ConnectionString;

    }
}
