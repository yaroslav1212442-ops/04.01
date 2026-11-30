using System;
using System.IO;
using System.Text.Json;

namespace ClassroomBooking.Configuration
{
    public static class ConfigService
    {
        public static AppSettings Load()
        {
            string path = Path.Combine(
                AppContext.BaseDirectory,
                "appsettings.json");

            string json = File.ReadAllText(path);

            return JsonSerializer.Deserialize<AppSettings>(json)
                ?? new AppSettings();
        }
    }
}