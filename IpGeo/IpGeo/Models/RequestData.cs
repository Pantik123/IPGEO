public class IpInfoApi
{
    public string ip { get; set; }
    public string city { get; set; }
    public string region { get; set; }
    public string country { get; set; }
    public string loc { get; set; }
    public string postal { get; set; }
    public string timezone { get; set; }
}
public class WhoIs
{
    public string ip { get; set; }
    public bool success { get; set; }
    public string type { get; set; }
    public string country { get; set; }
    public string region { get; set; }
    public string city { get; set; }
    public float latitude { get; set; }
    public float longitude { get; set; }




}
public class GeoIpApi
{
    public string ip { get; set; }
    public string city { get; set; }
    public string countrycode { get; set; }
    public string countryname { get; set; }
    public float latitude { get; set; }
    public float longitude { get; set; }

}
public class GeoRegistry
{
    public string ip { get; set; }
    public LocationInfo location { get; set; }



}
public class LocationInfo
{
    public CountryInfo country { get; set; }
    public RegionInfo region { get; set; }
    public string city { get; set; }
    public float latitude { get; set; }
    public float longitude { get; set; }
}
public class CountryInfo
{
    public string name { get; set; }

}
public class RegionInfo
{
    public string name { get; set; }
}



//======================================================
public class GeolocationData
{
    public string ip { get; set; }
    public GeoCountryInfo country { get; set; }
    public GeoLocation location { get; set; }
}

public class GeoCountryInfo
{
    public string name { get; set; }
    public string isoNameFull { get; set; }
}

public class GeoLocation
{
    public string principalSubdivision { get; set; } // Region
    public string city { get; set; }
    public string latitude { get; set; } // x
    public string longitude { get; set; } // y
}

public class IpFyApiResponse
{
    public string ip { get; set; }
    public Location location { get; set; }
}

public class Location
{
    public string country { get; set; }
    public string region { get; set; }
}


public class IpGeolocation
{
    public string ip { get; set; }
    public string country_name { get; set; }
    public string state_prov { get; set; }
    public string city { get; set; }
    public string latitude { get; set; }
    public string longitude { get; set; }
}


public class ApiData
{
    public string city { get; set; }
    public string country { get; set; }
    public string region { get; set; }

    public string citiesList { get; set; }

}

public class LocationData
{
    public float Latitude { get; set; }
    public float Longitude { get; set; }

    public string message { get; set; }
}