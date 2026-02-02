public class adressData
{
    public string postcode { get; set; }
    public string country { get; set; }
    public string city { get; set; }
    public string street { get; set; }
    public string houseNumber { get; set; }
}

public class CityData
{
    public string Name { get; set; }
    public float[] Coordinates { get; set; }
}