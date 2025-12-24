[System.Serializable]
public class LocationEntry
{
    public string name;
    public double latitude;
    public double longitude;

    public LocationEntry(string name, double lat, double lon)
    {
        this.name = name;
        latitude = lat;
        longitude = lon;
    }
}