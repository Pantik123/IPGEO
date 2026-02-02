using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.IO;
using IpGeo.APIsCore;

using System.Linq;
using System.Text.RegularExpressions;

using Newtonsoft.Json.Linq;
using System.Net.Http;
using System.Net;
using DnsClient;
using System.Windows.Forms;

public class ApiService
{
    // =============== Отримання даних з API  сервісів ==================
    //public static LocationData GetLocationGeoCode(string url)
    //{
    //    using (var client = new HttpClient())
    //    {
    //        try
    //        {
    //            HttpResponseMessage response = client.GetAsync(url).Result;

    //            if (response.IsSuccessStatusCode)
    //            {
    //                string json = response.Content.ReadAsStringAsync().Result;
    //                JArray data = JArray.Parse(json);

    //                if (data.Count > 0)
    //                {
    //                    float lat = (float)data[0]["lat"];
    //                    float lon = (float)data[0]["lon"];

    //                    return new LocationData { Latitude = lat, Longitude = lon };
    //                }
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", $"Error geolocation: " + ex.Message + "\n");
    //            return null;
    //        }
    //    }
    //    return null;
    //}

    public static async Task<LocationData> GetLocationGeoCode(string url)
    {
        using (var client = new HttpClient())
        {
            //string url = $"https://us1.locationiq.com/v1/search?key={apiKey}&q={Uri.EscapeDataString(address)}&format=json";
            //MessageBox.Show(url);
            try
            {
                HttpResponseMessage response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    JArray data = JArray.Parse(json);

                    if (data.Count > 0)
                    {
                        float lat = (float)data[0]["lat"];
                        float lon = (float)data[0]["lon"];

                        return new LocationData { Latitude = lat, Longitude = lon };
                    }
                }

            }
            catch (Exception ex)
            {
                File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", $"Error geolocation: " + ex.Message + "\n");

                return null;
            }
        }
        return null;
    }
    //public static bool IsWebsiteReachable(string websiteUrl)
    //{
    //    try
    //    {
    //        using (HttpClient client = new HttpClient())
    //        {
    //            var response = client.GetAsync(websiteUrl).Result;
    //            return response.IsSuccessStatusCode;
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", $"Error reacable{websiteUrl}: " + ex.Message + "\n");
    //        return false;
    //    }
    //}

    public static async Task<bool> IsWebsiteReachable(string websiteUrl)
    {
        try
        {
            //using (Ping ping = new Ping())
            //{
            //    PingReply reply = ping.Send(new Uri(websiteUrl).Host);
            //    return reply.Status == IPStatus.Success;
            //}
            using (HttpClient client = new HttpClient())
            {
                var response = await client.GetAsync(websiteUrl);
                return response.IsSuccessStatusCode;
            }
        }
        catch (Exception ex)
        {
            File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", $"Error reacable{websiteUrl}: " + ex.Message + "\n");
            //ssageBox.Show($"Error reacable{websiteUrl}: " + ex.Message);

            // An exception may occur if the URL is invalid or if there is a network issue.
            return false;
        }
    }

    private static async Task<ApiData> PerformAllApiQueries(string ipAddress)
    {

        try
        {
            List<string> countries = new List<string>();
            List<string> regions = new List<string>();
            List<string> cities = new List<string>();

            ApiData apiDataIpInfo = await PerformIPInfoQuery(ipAddress);
            HandleApiData(apiDataIpInfo, ref countries, ref regions, ref cities);

            ApiData apiDataWhoIs = await PerformWhoIsQuery(ipAddress);
            HandleApiData(apiDataWhoIs, ref countries, ref regions, ref cities);

            ApiData apiDataGeoIp = await PerformGeoIpQuery(ipAddress);
            HandleApiData(apiDataGeoIp, ref countries, ref regions, ref cities);

            ApiData apiDataGeoRegistry = await PerformGeoRegistryQuery(ipAddress);
            HandleApiData(apiDataGeoRegistry, ref countries, ref regions, ref cities);

            ApiData apiDataBigData = await PerformBigDataQuery(ipAddress);
            HandleApiData(apiDataBigData, ref countries, ref regions, ref cities);

            //ApiData apiDataIpFy = await PerformIpFyQuery(ipAddress);
            //HandleApiData(apiDataIpFy, ref countries, ref regions, ref cities);

            ApiData apiDataGeoIpInfo = await PerformIPGeolocationQuery(ipAddress);
            HandleApiData(apiDataGeoIpInfo, ref countries, ref regions, ref cities);

            ApiData api = GetReadyApiData(cities, countries, regions);

            string citiesList = "";
            foreach (string city in cities) { citiesList += city + "; "; }
            api.citiesList = citiesList.Trim();

            return api;
        }
        catch (Exception ex)
        {
            // Handle other exceptions
            //log or display the exception details
            File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", $"Error ip {ipAddress}: " + ex.Message + "\n");
            //MessageBox.Show($"Error {ipAddress}: " + ex.Message);
            return null;
        }
    }
    //public static ApiData GetAPIData(string url)
    //{
    //    try
    //    {
    //        using (WebClient client = new WebClient())
    //        {
    //            string ipAddress = GetIPAddress(url);
    //            if (!string.IsNullOrEmpty(ipAddress))
    //            {
    //                //listBox1.Items.Add(ipAddress);
    //                return PerformAllApiQueries(ipAddress).Result;
    //            }
    //            else
    //            {
    //                //listBox1.Items.Add("No valid IP address found.");
    //                File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", $"Error API {url}: " + "No valid IP address found." + "\n");
    //                return null;
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", $"Error getting API {url}: " + ex.Message + "\n");
    //        return null;
    //    }
    //}

    public static async Task<ApiData> GetAPIData(string url)
    {
        try
        {
            using (WebClient client = new WebClient())
            {

                string ipAddress = GetIPAddress(url);
                if (!string.IsNullOrEmpty(ipAddress))
                {
                    //listBox1.Items.Add(ipAddress);
                    return await PerformAllApiQueries(ipAddress);
                }
                else
                {
                    //listBox1.Items.Add("No valid IP address found.");
                    File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", $"Error API {url}: " + "No valid IP address found." + "\n");
                    //MessageBox.Show($"Error API {url}: " + "No valid IP address found.");
                    return null;
                }
            }
        }
        catch (Exception ex)
        {
            File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", $"Error getting API {url}: " + ex.Message + "\n");
            //MessageBox.Show($"Error getting API {url}: " + ex.Message);
            return null;
        }
    }

    public static string GetIPAddress(string url)
    {
        var lookupClient = new LookupClient();
        var domainName = new Uri(url).Host;

        try
        {
            // Query for IPv4 (A) records
            var ipv4Result = lookupClient.Query(domainName, QueryType.A);

            if (!ipv4Result.HasError)
            {
                var ipv4Records = ipv4Result.Answers.ARecords();

                foreach (var record in ipv4Records)
                {
                    return record.Address.ToString();
                }
            }

            // If no IPv4 records are found, try to get an IPv6 record
            var ipv6Result = lookupClient.Query(domainName, QueryType.AAAA);

            if (!ipv6Result.HasError)
            {
                var ipv6Records = ipv6Result.Answers.AaaaRecords();

                foreach (var record in ipv6Records)
                {
                    // You may choose to handle IPv6 addresses here
                    // or simply return null if IPv4 is preferred.
                    return null;
                }
            }
        }
        catch (DnsResponseException ex)
        {
            File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", $"Error getting ip {url}: " + ex.Message + "\n");
            //MessageBox.Show($"Error getting ip {url}: " + ex.Message);
            //MessageBox.Show($"DNS query exception: {ex.Message}");
        }
        return null; // Return null if no valid IP address is found.

    }


    // Опрацювання даних з декількох сервісів
    public static void HandleApiData(ApiData apiData, ref List<string> countries, ref List<string> regions, ref List<string> cities)
    {
        if (apiData.country != "Unknown") { countries.Add(apiData.country); }
        if (apiData.region != "Unknown") { regions.Add(apiData.region); }
        if (apiData.city != "Unknown") { cities.Add(NormalizeRegionName(apiData.region)+"|"+apiData.city); }
    }
    public static ApiData GetReadyApiData(List<string> cities, List<string> countries, List<string> regions)
    {
        // Calculate the most frequent city, country, and region
        string mostFrequentCountry = GetMostFrequentCountry(countries);
        string mostFrequentRegion = GetMostFrequentRegion(regions);
        string mostFrequentCity = GetMostFrequentCity(cities, mostFrequentRegion);

        // Create an ApiData object with the most frequent values
        var mostFrequentApiData = new ApiData
        {
            city = mostFrequentCity,
            country = mostFrequentCountry,
            region = mostFrequentRegion
        };

        return mostFrequentApiData;
    }


    // =============== Обробка країни ==================
    // Create a dictionary to map ISO 3166-1 alpha-2 country codes to country names
    public static Dictionary<string, string> countryCodeToName = new Dictionary<string, string>
{
    // Europe
    { "AL", "Albania" },
    { "AD", "Andorra" },
    { "AT", "Austria" },
    { "BY", "Belarus" },
    { "BE", "Belgium" },
    { "BA", "Bosnia and Herzegovina" },
    { "BG", "Bulgaria" },
    { "HR", "Croatia" },
    { "CY", "Cyprus" },
    { "CZ", "Czech Republic" },
    { "DK", "Denmark" },
    { "EE", "Estonia" },
    { "FI", "Finland" },
    { "FR", "France" },
    { "DE", "Germany" },
    { "GR", "Greece" },
    { "HU", "Hungary" },
    { "IS", "Iceland" },
    { "IE", "Ireland" },
    { "IT", "Italy" },
    { "LV", "Latvia" },
    { "LI", "Liechtenstein" },
    { "LT", "Lithuania" },
    { "LU", "Luxembourg" },
    { "MT", "Malta" },
    { "MD", "Moldova" },
    { "MC", "Monaco" },
    { "ME", "Montenegro" },
    { "NL", "Netherlands" },
    { "MK", "North Macedonia" },
    { "NO", "Norway" },
    { "PL", "Poland" },
    { "PT", "Portugal" },
    { "RO", "Romania" },
    { "RU", "Russia" },
    { "SM", "San Marino" },
    { "RS", "Serbia" },
    { "SK", "Slovakia" },
    { "SI", "Slovenia" },
    { "ES", "Spain" },
    { "SE", "Sweden" },
    { "CH", "Switzerland" },
    { "UA", "Ukraine" },
    { "GB", "United Kingdom" },
    { "VA", "Vatican City" },
    
    // America
    { "US", "United States" },
    { "CA", "Canada" },
    { "MX", "Mexico" },
    { "BR", "Brazil" },
    { "AR", "Argentina" },
    { "CL", "Chile" },
    { "CO", "Colombia" },
    { "VE", "Venezuela" },
    { "PE", "Peru" },
    { "BO", "Bolivia" },
    { "UY", "Uruguay" },
    
    // Asia-Oceania
    { "CN", "China" },
    { "JP", "Japan" },
    { "KR", "South Korea" },
    { "IN", "India" },
    { "ID", "Indonesia" },
    { "AU", "Australia" },
    { "NZ", "New Zealand" },
    { "MY", "Malaysia" },
    { "TH", "Thailand" },
    { "SG", "Singapore" },
    { "VN", "Vietnam" },
    { "PH", "Philippines" },
};
    public static string GetCountryName(string countryCode)
    {
        if (countryCodeToName.TryGetValue(countryCode, out string countryName))
        {
            return countryName;
        }
        return countryCode; // Return the code itself if no mapping is found
    }
    public static string GetMostFrequentCountry(List<string> items)
    {
        if (items.Count == 0)
        {
            return "Unknown"; // Return "Unknown" if the list is empty
        }

        var mostFrequentItem = items
            .GroupBy(x => x)
            .OrderByDescending(g => g.Count())
            .First()
            .Key;

        return mostFrequentItem;
    }


    // =============== Обробка області ==================
    public static string GetMostFrequentRegion(List<string> inputStrings)
    {
        Dictionary<string, int> regionCount = new Dictionary<string, int>();

        // Remove "oblast" and "lska" and normalize the region names
        foreach (string input in inputStrings)
        {
            string normalizedRegion = NormalizeRegionName(input);
            if (regionCount.ContainsKey(normalizedRegion))
            {
                regionCount[normalizedRegion]++;
            }
            else
            {
                regionCount[normalizedRegion] = 1;
            }
        }

        // Find the region with the highest count
        string mostFrequentRegion = regionCount.OrderByDescending(kvp => kvp.Value).First().Key;

        return mostFrequentRegion;
    }
    public static string NormalizeRegionName(string regionName)
    {
        // Remove "oblast," "lska," and normalize the region name
        string normalizedRegion = regionName.ToLower();
        normalizedRegion = Regex.Replace(normalizedRegion, @"(oblast|lska|\W)", ""); // Remove "oblast," "lska," and non-word characters

        return normalizedRegion;
    }


    // =============== Обробка міста (+звірка по кількості схожих символів) ================== 
    static string GetMostFrequentCity(List<string> inputStrings, string reg)
    {
        Dictionary<string, int> cityCount = new Dictionary<string, int>();


        foreach (string elem in inputStrings)
        {
            string region = elem.Split('|')[0];
            string input = elem.Split('|')[1];
            if (region == reg) 
            {
                // Count the frequency of the current city
                int frequency = 1;

                foreach (string otherCity in inputStrings)
                {
                    if (AreCitiesSimilar(input, otherCity))
                    {
                        frequency++;
                    }
                }

                // Update the most frequent city
                if (!cityCount.ContainsKey(input) || frequency > cityCount[input])
                {
                    cityCount[input] = frequency;
                }
            }
        }

        // Find the city with the highest count
        string mostFrequentCity = cityCount.OrderByDescending(kvp => kvp.Value).First().Key;

        return mostFrequentCity;
    }

    public static bool AreCitiesSimilar(string city1, string city2)
    {
        // Compare cities for similarity with a tolerance of 1-2 character differences
        int differenceCount = 0;

        if (city1.Length == city2.Length)
        {
            for (int i = 0; i < city1.Length; i++)
            {
                if (city1[i] != city2[i])
                {
                    differenceCount++;
                }
            }
        }
        else if (Math.Abs(city1.Length - city2.Length) == 1)
        {
            // Handle cases where one city name is longer by one character
            if (city1.Length > city2.Length)
            {
                differenceCount = CountCharacterDifferences(city1, city2);
            }
            else
            {
                differenceCount = CountCharacterDifferences(city2, city1);
            }
        }

        return differenceCount <= 2;
    }

    public static int CountCharacterDifferences(string longer, string shorter)
    {
        int differenceCount = 0;
        for (int i = 0; i < shorter.Length; i++)
        {
            if (longer[i] != shorter[i])
            {
                differenceCount++;
            }
        }
        return differenceCount;
    }


    // =============== API для перевірки отриманих координат ==================
    //public static (string city, string street, string houseNumber) GetReverseData(string url)
    //{
    //    using (var client = new HttpClient())
    //    {
    //        try
    //        {
    //            var response = client.GetAsync(url).Result;

    //            string json = response.Content.ReadAsStringAsync().Result;

    //            JObject jObject = JObject.Parse(json);
    //            JToken features = jObject["features"];

    //            if (features != null && features.HasValues)
    //            {
    //                JToken feature = features[0];
    //                string city = (string)feature["properties"]["city"];
    //                string street = (string)feature["properties"]["street"];
    //                string houseNumber = (string)feature["properties"]["housenumber"];

    //                return (city, street, houseNumber);
    //            }
    //            else
    //            {
    //                return (null, null, null);
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", $"Error getting reverse street {url}: " + ex.Message + "\n");
    //            return (null, null, null);
    //        }
    //    }
    //}

    public static async Task<(string city, string street, string houseNumber)> GetReverseData(string url)
    {
        using (var client = new HttpClient())
        {
            try
            {

                var response = await client.GetAsync(url);

                string json = await response.Content.ReadAsStringAsync();

                //MessageBox.Show(json);

                JObject jObject = JObject.Parse(json);
                JToken features = jObject["features"];

                if (features != null && features.HasValues)
                {
                    JToken feature = features[0];
                    string city = (string)feature["properties"]["city"];
                    string street = (string)feature["properties"]["street"];
                    string houseNumber = (string)feature["properties"]["housenumber"];

                    return (city, street, houseNumber);
                }
                else
                {
                    return (null, null, null);

                }
            }
            catch (Exception ex)
            {
                File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", $"Error getting reverse street {url}: " + ex.Message + "\n");
                return (null, null, null);
            }

        }
        //return (null, null, null);
    }

    //public static string DetectLang(string text)
    //{
    //    var client = new HttpClient();
    //    var request = new HttpRequestMessage
    //    {
    //        Method = HttpMethod.Post,
    //        RequestUri = new Uri("https://microsoft-translator-text.p.rapidapi.com/BreakSentence?api-version=3.0"),
    //        Headers =
    //    {
    //        { "X-RapidAPI-Key", "cdb60f0428msh35be3b0bf8d9ac9p1e338cjsn6aa014531b11" },
    //        { "X-RapidAPI-Host", "microsoft-translator-text.p.rapidapi.com" },
    //    },
    //    };
    //    var contentText = "[\r\n    {\r\n        \"Text\": \"" + text + "\"\r\n    }\r\n]";
    //    request.Content = new StringContent(contentText, System.Text.Encoding.UTF8, "application/json");

    //    using (var response = client.SendAsync(request).Result)
    //    {
    //        response.EnsureSuccessStatusCode();
    //        var responseBody = response.Content.ReadAsStringAsync().Result;
    //        var detectedLanguageCode = ExtractLanguageCode(responseBody);
    //        return detectedLanguageCode;
    //    }
    //}


    public static async Task<string> DetectLang(string text)
    {
        var client = new HttpClient();
        var request = new HttpRequestMessage
        {
            Method = HttpMethod.Post,
            RequestUri = new Uri("https://microsoft-translator-text.p.rapidapi.com/BreakSentence?api-version=3.0"),
            Headers =
            {
                { "X-RapidAPI-Key", "cdb60f0428msh35be3b0bf8d9ac9p1e338cjsn6aa014531b11" },
                { "X-RapidAPI-Host", "microsoft-translator-text.p.rapidapi.com" },
            },

        };
        var contentText = "[\r\n    {\r\n        \"Text\": \"" + text + "\"\r\n    }\r\n]";
        request.Content = new StringContent(contentText, System.Text.Encoding.UTF8, "application/json");

        using (var response = await client.SendAsync(request))
        {
            response.EnsureSuccessStatusCode();
            var responseBody = await response.Content.ReadAsStringAsync();
            var detectedLanguageCode = ExtractLanguageCode(responseBody);
            return detectedLanguageCode;
        }

    }
    private static string ExtractLanguageCode(string response)
    {
        try
        {
            // Parse the JSON response to extract the detected language code.
            var jsonArray = JArray.Parse(response);
            var firstItem = jsonArray[0];
            var detectedLanguage = firstItem["detectedLanguage"]["language"].ToString();
            return detectedLanguage;
        }
        catch (Exception ex)
        {
            //Console.WriteLine("Error extracting language code: " + ex.Message);
            return null;
        }
    }



    // Звернення до API сервісів
    private static Requst uniqRequest = new Requst();
    public static async Task<ApiData> PerformIPGeolocationQuery(string ipAddress)
    {
        try
        {
            string res_IpInfo = await uniqRequest.GetDataAsync<string>($"https://api.ipgeolocation.io/ipgeo", "apiKey", "55df064cc4b84195aab1d1767b8690b5", "ip", "");
            //string res_IpInfo = await uniqRequest.GetDataAsync<string>($"https://api.ipgeolocation.io/ipgeo", "apiKey", "55df064cc4b84195aab1d1767b8690b5", "ip", ipAddress);
            // Perform the IPInfo API query
            IpGeolocation ipInfo = JsonConvert.DeserializeObject<IpGeolocation>(res_IpInfo);

            // Create a formatted result
            string result = $"IPInfo API: IP address - {ipInfo.ip}, City - {ipInfo.city}, Country - {ipInfo.country_name}, Geographic Coordinate - {ipInfo.longitude + ";" + ipInfo.latitude}, Region - {ipInfo.state_prov}";

            // Create an ApiData object
            var apiData = new ApiData
            {
                city = ipInfo.city ?? "Unknown",
                region = ipInfo.state_prov ?? "Unknown",
                country = ipInfo.country_name ?? "Unknown",
            };

            // Return the ApiData object
            return apiData;
        }
        catch (Exception ex)
        {
            // Log the exception
            File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", "Error in IP geolocation query: " + ex.Message + "\n");
            //MessageBox.Show("Error in IP geolocation query: " + ex.Message);

            // Rethrow the caught exception
            throw;
        }
    }

    public static async Task<ApiData> PerformIPInfoQuery(string ipAddress)
    {
        try
        {
            string res_IpInfo = await uniqRequest.GetDataAsync<string>($"https://ipinfo.io/{ipAddress}", "token", "288770ec87491d");
            // Perform the IPInfo API query
            IpInfoApi ipInfo = JsonConvert.DeserializeObject<IpInfoApi>(res_IpInfo);

            // Create a formatted result
            string result = $"IPInfo API: IP address - {ipInfo.ip}, City - {ipInfo.city}, Country - {ipInfo.country}, Geographic Coordinate - {ipInfo.loc}, Postal Code - {ipInfo.postal}, Timezone - {ipInfo.timezone}";
            //listBox1.Items.Add(result);
            // Return the formatted result
            // Create an ApiData object
            var apiData = new ApiData
            {
                city = ipInfo.city ?? "Unknown",
                region = ipInfo.region ?? "Unknown",
                country = GetCountryName(ipInfo.country) ?? "Unknown",
            };

            // Return the ApiData object
            return apiData;
        }
        catch (Exception ex)
        {
            // Log the exception
            File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", "Error in IP geolocation query: " + ex.Message + "\n");
            //MessageBox.Show("Error in IP geolocation query: " + ex.Message);

            // Rethrow the caught exception
            throw;
        }
    }

    public static async Task<ApiData> PerformWhoIsQuery(string ipAddress)
    {
        try
        {
            string res_WhoIs = await uniqRequest.GetDataAsync<string>($"http://ipwho.is/{ipAddress}", "", "");
            // Perform the WhoIs API query
            WhoIs whoIs = JsonConvert.DeserializeObject<WhoIs>(res_WhoIs);

            // Create a formatted result
            string result = $"WhoIs API: IP address - {whoIs.ip}, City - {whoIs.city}, Country - {whoIs.country}, Geographic Coordinate - {whoIs.longitude} {whoIs.latitude}, Region - {whoIs.region}";

            var apiData = new ApiData
            {
                city = whoIs.city ?? "Unknown",
                region = whoIs.region ?? "Unknown",
                country = whoIs.country ?? "Unknown",
            };

            // Return the ApiData object
            return apiData;
        }
        catch (Exception ex)
        {
            // Log the exception
            File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", "Error in IP geolocation query: " + ex.Message + "\n");
            //MessageBox.Show("Error in IP geolocation query: " + ex.Message);

            // Rethrow the caught exception
            throw;
        }
    }

    public static async Task<ApiData> PerformGeoIpQuery(string ipAddress)
    {
        try
        {
            string res_AG = await uniqRequest.GetDataAsync<string>("https://api.geoiplookup.net/", "query", ipAddress, "json", "true");

            // Perform the GeoIp API query
            GeoIpApi geoIp = JsonConvert.DeserializeObject<GeoIpApi>(res_AG);

            // Create a formatted result
            string result = $"GeoIp API: IP address - {geoIp.ip}, City - {geoIp.city}, Country - {geoIp.countryname}, Geographic Coordinate - {geoIp.longitude} {geoIp.latitude}";

            var apiData = new ApiData
            {
                city = geoIp.city ?? "Unknown",
                region = "Unknown",
                country = geoIp.countryname ?? "Unknown",

            };

            return apiData;
        }
        catch (Exception ex)
        {
            // Log the exception
            File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", "Error in IP geolocation query: " + ex.Message + "\n");
            //MessageBox.Show("Error in IP geolocation query: " + ex.Message);

            // Rethrow the caught exception
            throw;
        }
    }

    public static async Task<ApiData> PerformGeoRegistryQuery(string ipAddress)
    {
        try
        {
            string res_AR = await uniqRequest.GetDataAsync<string>($"https://api.ipregistry.co/{ipAddress}", "key", "isxooj13tz7mzmbq");
            // Perform the GeoRegistry API query
            GeoRegistry geoReg = JsonConvert.DeserializeObject<GeoRegistry>(res_AR);

            // Extract the region and country names
            string regionName = geoReg.location?.region?.name;
            string countryName = geoReg.location?.country?.name;

            // Create a formatted result
            string result = $"GeoRegistry API: IP address - {geoReg.ip}, " +
                            $"City - {geoReg.location.city}, " +
                            $"Region - {regionName}, " +
                            $"Country - {countryName}, " +
                            $"Geographic Coordinate - {geoReg.location.longitude} {geoReg.location.latitude}";

            var apiData = new ApiData
            {
                city = geoReg.location.city ?? "Unknown",
                region = regionName ?? "Unknown",
                country = countryName ?? "Unknown",
            };

            // Return the ApiData object
            return apiData;

        }
        catch (Exception ex)
        {
            // Log the exception
            File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", "Error in IP geolocation query: " + ex.Message + "\n");
            //MessageBox.Show("Error in IP geolocation query: " + ex.Message);

            // Rethrow the caught exception
            throw;
        }
    }

    public static async Task<ApiData> PerformBigDataQuery(string ipAddress)
    {
        try
        {
            // Perform the BigData API query
            string res_BD = await uniqRequest.GetDataAsync<string>("https://api-bdc.net/data/ip-geolocation", "ip", ipAddress, "localityLanguage", "en", "key", "bdc_e930164d877c45579e737d2435ef3710");
            GeolocationData geolocationData = Newtonsoft.Json.JsonConvert.DeserializeObject<GeolocationData>(res_BD);

            string output = $"IP address: {geolocationData.ip}, " +
                            $"Country: {geolocationData.country.name}, " +
                            $"Region: {geolocationData.location.principalSubdivision}, " + // Access the region
                            $"City: {geolocationData.location.city}, " +
                            $"coord: {geolocationData.location.latitude};{geolocationData.location.longitude}";

            // Return the formatted result
            var apiData = new ApiData
            {
                city = geolocationData.location.city ?? "Unknown",
                region = geolocationData.location.principalSubdivision ?? "Unknown",
                country = geolocationData.country.name ?? "Unknown",
            };

            // Return the ApiData object
            return apiData;

        }
        catch (Exception ex)
        {
            // Log the exception
            File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", "Error in IP geolocation query: " + ex.Message + "\n");
            //MessageBox.Show("Error in IP geolocation query: " + ex.Message);

            // Rethrow the caught exception
            throw;
        }
    }

    public static async Task<ApiData> PerformIpFyQuery(string ipAddress)
    {
        try
        {
            // Perform the IpFy API query
            //string res_IpFy = await uniqRequest.GetDataAsync<string>("https://geo.ipify.org/api/v2/country,city", "apiKey", "at_bD0Ma7TSSjchgnJ85lnF7vTZGu3pY", "ipAddress", ipAddress);


            string responseJson = await uniqRequest.GetDataAsync<string>("https://geo.ipify.org/api/v2/country", "apiKey", "at_bD0Ma7TSSjchgnJ85lnF7vTZGu3pY", "ipAddress", ipAddress);

            // Deserialize the JSON response into an instance of IpFyApiResponse
            IpFyApiResponse ipFyResponse = JsonConvert.DeserializeObject<IpFyApiResponse>(responseJson);

            // Access the fields from the response
            string ipAddressFromApi = ipFyResponse.ip;
            string country = ipFyResponse.location.country;
            string region = ipFyResponse.location.region;

            // Create a formatted string with the extracted information
            string formattedResult = $"IP address: {ipAddressFromApi}, Country: {country}, Region: {region}";

            // Add the formatted result to the list box
            var apiData = new ApiData
            {
                city = "Unknown",
                region = region ?? "Unknown",
                country = GetCountryName(country) ?? "Unknown",
            };

            // Return the ApiData object
            return apiData;
        }
        catch (Exception ex)
        {
            // Log the exception
            File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", "Error in IP geolocation query: " + ex.Message + "\n");
            //MessageBox.Show("Error in IP geolocation query: " + ex.Message);

            // Rethrow the caught exception
            throw;
        }
    }
}
