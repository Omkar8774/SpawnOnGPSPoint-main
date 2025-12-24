using System.Collections;
using UnityEngine;

public class LocationManager : MonoBehaviour
{
    public static LocationManager Instance;
    public double latitude, longitude;

    void Awake() => Instance = this;

    IEnumerator Start()
    {
        if (!Input.location.isEnabledByUser) yield break;
        Input.location.Start();
        while (Input.location.status == LocationServiceStatus.Initializing) yield return null;
    }

    void Update()
    {
        if (Input.location.status == LocationServiceStatus.Running)
        {
            latitude = Input.location.lastData.latitude;
            longitude = Input.location.lastData.longitude;
        }
    }

    public bool IsWithinRadius(double targetLat, double targetLon, double radiusMeters)
    {
        double R = 6371000; // Earth radius in meters
        double dLat = Mathf.Deg2Rad * (float)(targetLat - latitude);
        double dLon = Mathf.Deg2Rad * (float)(targetLon - longitude);
        double a = Mathf.Sin((float)dLat / 2) * Mathf.Sin((float)dLat / 2) +
                   Mathf.Cos(Mathf.Deg2Rad * (float)latitude) * Mathf.Cos(Mathf.Deg2Rad * (float)targetLat) *
                   Mathf.Sin((float)dLon / 2) * Mathf.Sin((float)dLon / 2);
        double c = 2 * Mathf.Atan2(Mathf.Sqrt((float)a), Mathf.Sqrt((float)(1 - a)));
        return R * c <= radiusMeters;
    }
}