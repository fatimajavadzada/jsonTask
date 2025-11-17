namespace jsonTask.Models;

class Geo
{
    public string Lat;
    public string Lng;

    public Geo()
    {
        
    }
    public Geo(string lat, string lng)
    {
        Lat = lat;
        Lng = lng;
    }
}
