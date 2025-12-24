using UnityEngine;

public static class GeoUtils
{
    const double EarthRadius = 6371000; 

    public static Vector3 GPSOffset(double originLat, double originLon, double targetLat, double targetLon)
    {
        double latRad1 = originLat * Mathf.Deg2Rad;
        double latRad2 = targetLat * Mathf.Deg2Rad;
        double deltaLat = (targetLat - originLat) * Mathf.Deg2Rad;
        double deltaLon = (targetLon - originLon) * Mathf.Deg2Rad;

        double a = Mathf.Sin((float)(deltaLat / 2)) * Mathf.Sin((float)(deltaLat / 2)) +
                   Mathf.Cos((float)latRad1) * Mathf.Cos((float)latRad2) *
                   Mathf.Sin((float)(deltaLon / 2)) * Mathf.Sin((float)(deltaLon / 2));

        double c = 2 * Mathf.Atan2(Mathf.Sqrt((float)a), Mathf.Sqrt((float)(1 - a)));
        double distance = EarthRadius * c;

        double y = Mathf.Sin((float)deltaLon) * Mathf.Cos((float)latRad2);
        double x = Mathf.Cos((float)latRad1) * Mathf.Sin((float)latRad2) -
                   Mathf.Sin((float)latRad1) * Mathf.Cos((float)latRad2) * Mathf.Cos((float)deltaLon);
        double bearing = Mathf.Atan2((float)y, (float)x);

        float offsetX = (float)(distance * Mathf.Sin((float)bearing));
        float offsetZ = (float)(distance * Mathf.Cos((float)bearing));

        return new Vector3(offsetX, 0, offsetZ);
    }
}