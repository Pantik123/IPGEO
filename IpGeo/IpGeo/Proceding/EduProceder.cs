using AngleSharp.Text;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Net;
using System.Windows.Forms;
using static System.Windows.Forms.LinkLabel;

public class EduProceder
{
    public static void FillEduData_File(string type)
    {
        string path = $"D:\\C#\\2022\\IpGeo\\{type}.txt";
        DatabaseHandler.InsertNewRecord("EduReady");
        foreach (string line in File.ReadAllLines(path))
        {
            string[] parts = line.Split(new string[] { "||" }, StringSplitOptions.None);

            EduReady eduReady = new EduReady();

            string siteLink = parts[parts.Length - 1].Trim();
            string fullAddress = parts[0];

            // Split the combined latitude and longitude string
            string[] latLongString = parts[2].Split(' ');

            if (latLongString.Length == 2)
            {
                // Parse latitude and longitude
                if (float.TryParse(latLongString[0].Replace(",", "").Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float latSite))
                {
                    if (float.TryParse(latLongString[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float longSite))
                    {
                        if (siteLink != "") 
                        {
                            eduReady.url = siteLink;
                            eduReady.x = latSite;
                            eduReady.y = longSite;
                            eduReady.fullAdress = fullAddress;

                            DatabaseHandler.UpsertData<EduReady>("EduReady", eduReady, "url");
                            DatabaseHandler.UpdateRecord("EduReady", eduReady.url);
                        }
                    }
                }
            }

        }
        DatabaseHandler.FinishRecord("EduReady");
    }

    public static void FillEduData(string parseLink) // Оновлення даних про університети ++(EduParser опрацьовано)
    {
        // отримання списку всіх міст
        DataParser dataParser = new DataParser();
        List<string> univerLinks = dataParser.GetAllSities("https://www.education.ua/" + parseLink + "/cities/");

        if (univerLinks == null)
        {
            //MessageBox.Show("Error getting sities!");
            File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", "Error getting sities!\n");
            return;
        }

        DatabaseHandler.InsertNewRecord("EduReady");

        // Перебір по містах
        foreach (var linkSity in univerLinks)
        {
            string readyLink = "https://www.education.ua" + linkSity;

            // Отримання інформації про заклади
            Dictionary<string, string> cardData = dataParser.GetCardTitlesAndLinks(readyLink);

            if (cardData == null)
            {
                //MessageBox.Show("Not found for the city! " + linkSity);
                File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", "Not found for the city! " + linkSity + "\n");
                return;
            }

            // Перебір усіх закладів по кожному місті
            foreach (var kvp in cardData)
            {
                string link = cardData.TryGetValue(kvp.Key, out string value) ? value : "Not found";

                // Якщо отримане посилання на сайт - запис у БД
                if (link != "Not found")
                {
                    string eduLink = "https://www.education.ua" + link;
                    EduReady additionalInfo = DataParser.ParseEducationData(eduLink);

                    if (additionalInfo != null)
                    {
                        DatabaseHandler.UpsertData<EduReady>("EduReady", additionalInfo, "url");
                        DatabaseHandler.UpdateRecord("EduReady", additionalInfo.url+"||"+ linkSity);
                    }
                    else
                    {
                        //MessageBox.Show($"Failed to insert {eduLink}!");
                        File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", $"Failed to insert {eduLink}!" + "\n");
                    }
                }
            }

        }
        DatabaseHandler.FinishRecord("EduReady");
    }

    public static void UpdateEduData(string valueTable) // Оновлення даних про університети ++(EduParser опрацьовано)
    {
        string[] valuesTable = valueTable.Split(new string[] { "||" }, StringSplitOptions.None);

        string linkNew = valuesTable[0];
        string cityNew = valuesTable[valuesTable.Length - 1];

        if (cityNew == null || cityNew == "") { DatabaseHandler.StatusChange("EnterReady", "error"); return; }

        string[] splitResult = cityNew.Split(new char[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
        string parseLink = splitResult[0]; 


        // отримання списку всіх міст
        DataParser dataParser = new DataParser();
        List<string> univerLinks = dataParser.GetAllSities("https://www.education.ua/" + parseLink + "/cities/");

        if (univerLinks == null)
        {
            //MessageBox.Show("Error getting sities!");
            File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", "Error getting sities!\n");
            return;
        }


        // Перевірка, чи міститься початкова точка в списку
        if (univerLinks.Contains(cityNew))
        {
            int startIndex = univerLinks.IndexOf(cityNew);

            // Почати ітерацію з моменту, де знаходиться linkNew
            for (int i = startIndex; i < univerLinks.Count; i++)
            {
                var link = univerLinks[i];

                string readyLink = "https://www.education.ua" + link;

                // Отримання інформації про заклади
                Dictionary<string, string> cardData = dataParser.GetCardTitlesAndLinks(readyLink);

                // Перебір усіх закладів по кожному місті
                foreach (var kvp in cardData)
                {
                    string linkEdu = cardData.TryGetValue(kvp.Key, out string value) ? value : "Not found";

                    // Якщо отримане посилання на сайт - запис у БД
                    if (linkEdu != "Not found")
                    {
                        string eduLink = "https://www.education.ua" + linkEdu;
                        EduReady additionalInfo = DataParser.ParseEducationData(eduLink);

                        if (additionalInfo != null)
                        {
                            DatabaseHandler.UpsertData<EduReady>("EduReady", additionalInfo, "url");
                            DatabaseHandler.UpdateRecord("EduReady", additionalInfo.url + "||" + cityNew);
                        }
                        else
                        {
                            //MessageBox.Show($"Failed to insert {eduLink}!");
                            File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", $"Failed to insert {eduLink}!" + "\n");
                        }
                    }
                }

            }
            DatabaseHandler.FinishRecord("EduReady");
        }

        
    }
    public async static void WriteGeoIpData_EduContinue(string lastValue) // Оновлення даних навчальних закладів 
    {
        List<EduReady> eduReadyData = DatabaseHandler.ReadData<EduReady>("EduReady");

        string[] valuesTable = lastValue.Split(new string[] { "||" }, StringSplitOptions.None);
        string lastLink = valuesTable[0];

        int startIndex = 0;
        if (eduReadyData.Count > 0)
        {
            startIndex = eduReadyData.FindIndex(comp => comp.url == lastLink);
        }
        else { return; }

        for (int i = startIndex; i < eduReadyData.Count; i++)
        {
            EduReady eduReady = eduReadyData[i];

            if (eduReady != null)
            {
                if (await ApiService.IsWebsiteReachable(eduReady.url))
                {
                    // Отримання даних
                    ApiData apiResponce = await ApiService.GetAPIData(eduReady.url);
                    adressData adres = Proceeding.ParseAddress(eduReady.fullAdress);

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
                                    entity.url = eduReady.url;
                                    entity.ip = ApiService.GetIPAddress(eduReady.url);
                                    entity.citiesApi = apiResponce.citiesList;
                                    entity.type = "education";

                                    string apiKey2 = "pk.d43f892e3f5ecde8bce9453a36b42023";
                                    string urlToGeo = $"https://us1.locationiq.com/v1/search?key={apiKey2}&q={Uri.EscapeDataString(adresToUrl)}&format=json";
                                    LocationData locationGeo = await ApiService.GetLocationGeoCode(urlToGeo);


                                    string urlReverse = $"https://api.geoapify.com/v1/geocode/reverse?lat={locationGeo.Latitude.ToString().Replace(',', '.')}&lon={locationGeo.Longitude.ToString().Replace(',', '.')}&apiKey=6f7a78d171eb49e0ad079f5532f0426a&lang={await ApiService.DetectLang(adres.city)}";
                                    var (cityReverse, streetReverse, houseNumberReverse) = await ApiService.GetReverseData(urlReverse);


                                    if (!string.IsNullOrEmpty(streetReverse) && Proceeding.HowSimilar(adres.street, streetReverse) >= 50) { entity.adressMatch = true; }
                                    else { entity.adressMatch = false; }


                                    if (Proceeding.CalculateDistance(new float[] { eduReady.x, eduReady.y }, new float[] { locationGeo.Latitude, locationGeo.Longitude }) <= 25)
                                    {
                                        entity.x = eduReady.x;
                                        entity.y = eduReady.y;
                                    }
                                    else
                                    {
                                        entity.x = locationGeo.Latitude;
                                        entity.y = locationGeo.Longitude;
                                    }

                                    DatabaseHandler.UpsertData<GeoIp>("GeoIpData", entity, "ip");
                                }

                            }
                        }
                    }
                }
            }
            DatabaseHandler.UpdateRecord("GeoIpData", eduReady.url + "||education");
        }
        DatabaseHandler.FinishRecord("GeoIpData");
    }
    public async static void WriteGeoIpData_Edu() // Оновлення даних навчальних закладів 
    {
        List<EduReady> eduReadyData = DatabaseHandler.ReadData<EduReady>("EduReady");

        DatabaseHandler.InsertNewRecord("GeoIpData");

        foreach (var eduReady in eduReadyData)
        {
            if (eduReady != null)
            {
                if (await ApiService.IsWebsiteReachable(eduReady.url))
                {
                    // Отримання даних
                    ApiData apiResponce = await ApiService.GetAPIData(eduReady.url);
                    adressData adres = Proceeding.ParseAddress(eduReady.fullAdress);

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
                                    entity.url = eduReady.url;
                                    entity.ip = ApiService.GetIPAddress(eduReady.url);
                                    entity.citiesApi = apiResponce.citiesList;
                                    entity.type = "education";

                                    string apiKey2 = "pk.d43f892e3f5ecde8bce9453a36b42023";
                                    string urlToGeo = $"https://us1.locationiq.com/v1/search?key={apiKey2}&q={Uri.EscapeDataString(adresToUrl)}&format=json";
                                    LocationData locationGeo = await ApiService.GetLocationGeoCode(urlToGeo);


                                    string urlReverse = $"https://api.geoapify.com/v1/geocode/reverse?lat={locationGeo.Latitude.ToString().Replace(',', '.')}&lon={locationGeo.Longitude.ToString().Replace(',', '.')}&apiKey=6f7a78d171eb49e0ad079f5532f0426a&lang={await ApiService.DetectLang(adres.city)}";
                                    var (cityReverse, streetReverse, houseNumberReverse) = await ApiService.GetReverseData(urlReverse);

                                    if (!string.IsNullOrEmpty(streetReverse) && Proceeding.HowSimilar(adres.street, streetReverse) >= 50) { entity.adressMatch = true; }
                                    else { entity.adressMatch = false; }


                                    if (Proceeding.CalculateDistance(new float[] { eduReady.x, eduReady.y }, new float[] { locationGeo.Latitude, locationGeo.Longitude }) <= 25)
                                    {
                                        entity.x = eduReady.x;
                                        entity.y = eduReady.y;
                                    }
                                    else {
                                        entity.x = locationGeo.Latitude;
                                        entity.y = locationGeo.Longitude;
                                    }

                                    DatabaseHandler.UpsertData<GeoIp>("GeoIpData", entity, "ip");
                                }
                            
                            }
                        }
                    }
                }
            }
            DatabaseHandler.UpdateRecord("GeoIpData", eduReady.url + "||education");
        }
        DatabaseHandler.FinishRecord("GeoIpData");
    }
}