using System;
using System.Collections.Generic;
public class EnterProceder
{
    public async static void WriteGeoIpData_EnterpriseContinue(string lastValue)
    {
        List<EnterReady> enterReadyData = DatabaseHandler.ReadData<EnterReady>("EnterReady");

        string[] valuesTable = lastValue.Split(new string[] { "||" }, StringSplitOptions.None);
        string lastLink = valuesTable[0];

        int startIndex = 0;
        if (enterReadyData.Count > 0)
        {
            startIndex = enterReadyData.FindIndex(comp => comp.link == lastLink);
        }
        else { return; }
        for (int i = startIndex; i < enterReadyData.Count; i++)
        {
            EnterReady data = enterReadyData[i];

            if (data != null)
            {
                if (await ApiService.IsWebsiteReachable(data.link))
                {
                    // Отримання даних
                    ApiData apiResponce = await ApiService.GetAPIData(data.link);
                    adressData adres = Proceeding.ParseAddress(data.adress);
                    // Перевірка
                    if (adres != null)
                    {
                        if (apiResponce != null)
                        {
                            if (Proceeding.isCountry(apiResponce.country))
                            {
                                if (adres.city != "" && Proceeding.CompareCities(adres.city, apiResponce.city))
                                {
                                    string adresToUrl = adres.country + "," + adres.city + "," + adres.street + "," + adres.houseNumber;

                                    GeoIp entity = new GeoIp();
                                    entity.adress = adresToUrl;
                                    entity.url = data.link;
                                    entity.ip = ApiService.GetIPAddress(data.link);
                                    entity.citiesApi = apiResponce.citiesList;
                                    entity.type = "enterprise";

                                    string apiKey2 = "pk.d43f892e3f5ecde8bce9453a36b42023";
                                    string urlToGeo = $"https://us1.locationiq.com/v1/search?key={apiKey2}&q={Uri.EscapeDataString(adresToUrl)}&format=json";
                                    LocationData locationGeo = await ApiService.GetLocationGeoCode(urlToGeo);


                                    string urlReverse = $"https://api.geoapify.com/v1/geocode/reverse?lat={locationGeo.Latitude.ToString().Replace(',', '.')}&lon={locationGeo.Longitude.ToString().Replace(',', '.')}&apiKey=6f7a78d171eb49e0ad079f5532f0426a&lang={await ApiService.DetectLang(adres.city)}";
                                    var (cityReverse, streetReverse, houseNumberReverse) = await ApiService.GetReverseData(urlReverse);

                                    if (Proceeding.HowSimilar(adres.street, streetReverse) >= 50 && !string.IsNullOrEmpty(streetReverse)) { entity.adressMatch = true; }
                                    else { entity.adressMatch = false; }


                                    entity.x = locationGeo.Latitude;
                                    entity.y = locationGeo.Longitude;


                                    DatabaseHandler.UpsertData<GeoIp>("GeoIpData", entity, "ip");
                                }

                            }
                        }
                    }
                }
            }
            DatabaseHandler.UpdateRecord("GeoIpData", data.link+"||enterprise");
        }
        DatabaseHandler.FinishRecord("GeoIpData");
    }
    public async static void WriteGeoIpData_Enterprise()
    {
        List<EnterReady> enterReadyData = DatabaseHandler.ReadData<EnterReady>("EnterReady");

        DatabaseHandler.InsertNewRecord("GeoIpData");

        foreach (var data in enterReadyData)
        {
            if (data != null)
            {
                if (await ApiService.IsWebsiteReachable(data.link))
                {
                    // Отримання даних
                    ApiData apiResponce = await ApiService.GetAPIData(data.link);
                    adressData adres = Proceeding.ParseAddress(data.adress);
                    // Перевірка
                    if (adres != null)
                    {
                        if (apiResponce != null)
                        {
                            if (Proceeding.isCountry(apiResponce.country))
                            {
                                if (adres.city != "" && Proceeding.CompareCities(adres.city, apiResponce.city))
                                {
                                    string adresToUrl = adres.country + "," + adres.city + "," + adres.street + "," + adres.houseNumber;

                                    GeoIp entity = new GeoIp();
                                    entity.adress = adresToUrl;
                                    entity.url = data.link;
                                    entity.ip = ApiService.GetIPAddress(data.link);
                                    entity.citiesApi = apiResponce.citiesList;
                                    entity.type = "enterprise";

                                    string apiKey2 = "pk.d43f892e3f5ecde8bce9453a36b42023";
                                    string urlToGeo = $"https://us1.locationiq.com/v1/search?key={apiKey2}&q={Uri.EscapeDataString(adresToUrl)}&format=json";
                                    LocationData locationGeo = await ApiService.GetLocationGeoCode(urlToGeo);


                                    string urlReverse = $"https://api.geoapify.com/v1/geocode/reverse?lat={locationGeo.Latitude.ToString().Replace(',', '.')}&lon={locationGeo.Longitude.ToString().Replace(',', '.')}&apiKey=6f7a78d171eb49e0ad079f5532f0426a&lang={await ApiService.DetectLang(adres.city)}";
                                    var (cityReverse, streetReverse, houseNumberReverse) = await ApiService.GetReverseData(urlReverse);

                                    if (Proceeding.HowSimilar(adres.street, streetReverse) >= 50 && !string.IsNullOrEmpty(streetReverse)) { entity.adressMatch = true; }
                                    else { entity.adressMatch = false; }


                                    entity.x = locationGeo.Latitude;
                                    entity.y = locationGeo.Longitude;


                                    DatabaseHandler.UpsertData<GeoIp>("GeoIpData",entity, "ip");
                                }

                            }
                        }
                    }
                }
            }
            DatabaseHandler.UpdateRecord("GeoIpData", data.link + "||enterprise");
        }
        DatabaseHandler.FinishRecord("GeoIpData");
    }
}