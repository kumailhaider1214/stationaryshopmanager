namespace App.Core.Data;

public static class DatabasePath
{
    public static string GetDefaultPath()
    {
        var baseDir = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        return Path.Combine(baseDir, "StationeryShopManager", "app.db");
    }
}
