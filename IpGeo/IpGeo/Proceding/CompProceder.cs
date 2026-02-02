using System;
using System.Collections.Generic;
using System.Linq;

public class CompProceder
{
    public static void UpdateCompReadyContinue(string lastValue) // Парсинг та запис початкових даних (2)
    {
        List<CompRaw> compRawList = DatabaseHandler.ReadData<CompRaw>("CompRaw");
        int startIndex=0;
        if (compRawList.Count > 0)
        {
            startIndex = compRawList.FindIndex(comp => comp.link == lastValue); 
        } else { return; }
        for (int i = startIndex; i < compRawList.Count; i++)
        {
            CompRaw comp = compRawList[i];
            
            Dictionary<string, string> pageCardData = CompanyParser.GetLinkAndAdress(comp.link);


            if (pageCardData.Count >= 1 && pageCardData != null)
            {
                CompReady compReady = new CompReady();

                var firstKeyValuePair = pageCardData.First();

                string link = firstKeyValuePair.Key;

                string address = firstKeyValuePair.Value;
                adressData adres = Proceeding.ParseAddress(address, comp.city);
                string formattedAdress = $"{adres.country}, {adres.city}, {adres.street}, {adres.houseNumber}, {adres.postcode}";

                compReady.link = link;
                compReady.adress = formattedAdress;

                DatabaseHandler.UpsertData<CompReady>("CompReady", compReady, "link");
                DatabaseHandler.UpdateRecord("CompReady", comp.link);

            }

        }
        DatabaseHandler.FinishRecord("CompReady");
    }
    public static void UpdateCompReady() // Парсинг та запис початкових даних (2)
    {
        List<CompRaw> compRawList = DatabaseHandler.ReadData<CompRaw>("CompRaw");
        DatabaseHandler.InsertNewRecord("CompReady");
        foreach (CompRaw comp in compRawList)
        {
            Dictionary<string, string> pageCardData = CompanyParser.GetLinkAndAdress(comp.link);
             
            
            if (pageCardData.Count >= 1 && pageCardData != null)
            {
                CompReady compReady = new CompReady();
                
                var firstKeyValuePair = pageCardData.First();

                string link = firstKeyValuePair.Key;

                string address = firstKeyValuePair.Value;
                adressData adres = Proceeding.ParseAddress(address, comp.city);
                string formattedAdress = $"{adres.country}, {adres.city}, {adres.street}, {adres.houseNumber}, {adres.postcode}";

                compReady.link = link;
                compReady.adress = formattedAdress;

                DatabaseHandler.UpsertData<CompReady>("CompReady", compReady, "link");
                DatabaseHandler.UpdateRecord("CompReady", comp.link);

            }

        }
        DatabaseHandler.FinishRecord("CompReady");
    }
    public async static void WriteGeoIpData_CompanyContinue(string lastValue)
    {
        List<CompReady> compReadyData = DatabaseHandler.ReadData<CompReady>("CompReady");
        string[] valuesTable = lastValue.Split(new string[] { "||" }, StringSplitOptions.None);
        string lastLink = valuesTable[0];

        int startIndex = 0;
        if (compReadyData.Count > 0)
        {
            startIndex = compReadyData.FindIndex(comp => comp.link == lastLink);
        }
        else { return; }

        for (int i = startIndex; i < compReadyData.Count; i++)
        {
            CompReady data = compReadyData[i];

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
                            if (Proceeding.CompareCities(adres.city, apiResponce.city))
                            {
                                string adresToUrl = adres.country + "," + adres.city + "," + adres.street + "," + adres.houseNumber;

                                GeoIp entity = new GeoIp();
                                entity.adress = adresToUrl;
                                entity.url = data.link;
                                entity.ip = ApiService.GetIPAddress(data.link);
                                entity.citiesApi = apiResponce.citiesList;
                                entity.type = "company";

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
            DatabaseHandler.UpdateRecord("GeoIpData", data.link+"||company");

        }

        DatabaseHandler.FinishRecord("GeoIpData");
    }
    public async static void WriteGeoIpData_Company()
    {
        List<CompReady> compReadyData = DatabaseHandler.ReadData<CompReady>("CompReady");

        DatabaseHandler.InsertNewRecord("GeoIpData");
        foreach (var data in compReadyData)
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
                            if (Proceeding.CompareCities(adres.city, apiResponce.city))
                            {
                                string adresToUrl = adres.country + "," + adres.city + "," + adres.street + "," + adres.houseNumber;

                                GeoIp entity = new GeoIp();
                                entity.adress = adresToUrl;
                                entity.url = data.link;
                                entity.ip = ApiService.GetIPAddress(data.link);
                                entity.citiesApi = apiResponce.citiesList;
                                entity.type = "company";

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
            DatabaseHandler.UpdateRecord("GeoIpData", data.link + "||company");

        }

        DatabaseHandler.FinishRecord("GeoIpData");
    }
}