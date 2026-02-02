using System;
using System.Collections.Generic;
using System.Net.Http;

using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using IpGeo.APIsCore;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using DnsClient;
using System.Net.NetworkInformation;

using System.IO;
using System.Net.Http.Headers;


using System.Data.SqlClient;
using System.Data.Entity;
using System.Data;

namespace IpGeo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
      
        private System.Windows.Forms.TextBox input_adress;

        private void btnCopyText_Click(object sender, EventArgs e)
        {
            // Check if any items are selected in the ListBox.
            if (listBox1.SelectedItems.Count > 0)
            {
                // Create a StringBuilder to store the selected text.
                StringBuilder selectedText = new StringBuilder();

                // Iterate through the selected items and append their text to the StringBuilder.
                foreach (var selectedItem in listBox1.SelectedItems)
                {
                    // Assuming your ListBox contains string items. You might need to adapt this part.
                    selectedText.AppendLine(selectedItem.ToString());
                }

                // Copy the selected text to the clipboard.
                Clipboard.SetText(selectedText.ToString());
            }
        }
        
        private async void button1_Click( object sender, EventArgs e)
        {
            // Создаем экземпляр второй формы
            Main form2 = new Main();

            // Отображаем вторую форму немодально (пользователь может взаимодействовать с обеими формами)
            form2.Show();
            //CompanyParser.WriteAllCompanies_File();
            //EnterProceder.Proced();
            //var builder = new SqlConnectionStringBuilder
            //{
            //    DataSource = "DESKTOP-P6LUSS3",
            //    InitialCatalog = "IpGeo",
            //    IntegratedSecurity = true,
            //};

            //string connectionString = builder.ToString();
            //using (SqlConnection connection = new SqlConnection(connectionString))
            //{
            //    connection.Open();

            //    string query = $"SELECT * FROM ApiInfo";

            //    using (SqlCommand command = new SqlCommand(query, connection))
            //    {
            //        using (SqlDataReader reader = command.ExecuteReader())
            //        {
            //            while (reader.Read())
            //            {
            //                // Retrieve values from columns
            //                int id = Convert.ToInt32(reader["id"]);
            //                string ip = reader["ip"].ToString();
            //                string domain = reader["domain"].ToString();
            //                string country = reader["country"].ToString();
            //                string city = reader["city"].ToString();
            //                string x = reader["x"].ToString();
            //                string y = reader["y"].ToString();

            //                // Display values or perform other actions
            //                MessageBox.Show($"ID: {id}\nIP: {ip}\nDomain: {domain}\nCountry: {country}\nCity: {city}\nX: {x}\nY: {y}");
            //            }
            //        }
            //    }


            //    connection.Close();
            //}



            //Requst uniqRequest = new Requst();

            //ApiService.GetAPIData("https://ipgeolocation.io/documentation/ip-geolocation-api.html");

            //string res_IpInfo = await uniqRequest.GetDataAsync<string>($"https://api.ipgeolocation.io/ipgeo", "apiKey", "", "ip", "");

            //string url = input_adress.Text;
            //if (await IsWebsiteReachable(url))
            //{
            //    ApiData apiResponce = await GetAPIData(url);
            //    listBox1.Items.Add($"{apiResponce.country}, {apiResponce.region}, {apiResponce.city}");

            //}
            //else { MessageBox.Show(url + " is not reachable"); skippedLinks++; }

            //string apiKey = "d548c5ed24604be6a9dd0d989631f783"; 
            //string apiKey2 = "pk.d43f892e3f5ecde8bce9453a36b42023";

            //string address3 = "Украина, Одесса, Екатерининская площадь, 8";
            //string address4 = "Киев,Владимирская,101";



            //string url1 = $"https://api.geoapify.com/v1/geocode/search?text={Uri.EscapeDataString(address4)}&apiKey={apiKey}&format=json";
            //string url2 = $"https://us1.locationiq.com/v1/search?key={apiKey2}&q={Uri.EscapeDataString(address4)}&format=json";
            //string url3 = $"https://geocode.maps.co/search?q={Uri.EscapeDataString(address3)}";

            //LocationData location1 = await GetLocationAsync(url1);
            //LocationData location2 = await GetLocationGeoCode(url2);
            //LocationData location3 = await GetLocationGeoCode(url3);

            //listBox1.Items.Add(location1.message);
            //listBox1.Items.Add(1);
            //if (location1 != null)
            //{
            //    listBox1.Items.Add($"x: {location1.Latitude} y: {location1.Longitude}");

            //}
            //if (location2 != null)
            //{
            //    adressData adres = Proceeding.ParseAddress(address4);
            //    listBox1.Items.Add($"x: {location2.Latitude} y: {location2.Longitude}");
            //    string urlReverse = $"https://api.geoapify.com/v1/geocode/reverse?lat={location2.Latitude.ToString().Replace(',', '.')}&lon={location2.Longitude.ToString().Replace(',', '.')}&apiKey=6f7a78d171eb49e0ad079f5532f0426a&lang={await ApiService.DetectLang(adres.city)}";
            //    var (city, street, houseNumber) = await ApiService.GetReverseData(urlReverse);
            //    listBox1.Items.Add(city+","+street+","+houseNumber);

            //    //if (HowSimilar(city, adres.city) >= 50) { MessageBox.Show("City matched!"); }
            //    //else { MessageBox.Show(HowSimilar(city, adres.city).ToString() + city); }


            //}
            //if (location3 != null)
            //{
            //    listBox1.Items.Add($"x: {location3.Latitude} y: {location3.Longitude}");
            //}
            //string address = "Київ, бульв. Шевченка, 13";

            //var smth = Proceeding.ReadAddressDataFromFile("D:\\C#\\2022\\string\\string\\UA.txt", "Київ");
            //if (Proceeding.CompareCities("Kyiv", "Киев")) MessageBox.Show("Compaire");


            //adressData adressData = Proceeding.ParseAddress(input_adress.Text);
            //listBox1.Items.Add($"{adressData.country}, {adressData.city}, {adressData.street}, {adressData.houseNumber}, {adressData.postcode}: {input_adress.Text}:");


            //string inputFile = "D:\\C#\\2022\\IpGeo\\universities.txt";

            //foreach (string line in File.ReadAllLines(inputFile))
            //{
            //    string[] parts = line.Split(new string[] { "||" }, StringSplitOptions.None);

            //    string fullAdress = parts[0];

            //    adressData adressData = Proceeding.ParseAddress(fullAdress);
            //    listBox1.Items.Add($"{adressData.country}, {adressData.city}, {adressData.street}, {adressData.houseNumber}, {adressData.postcode}: {fullAdress}");
            //}
            //if (Proceeding.CompareCities("Kyiv", "Киев")) { MessageBox.Show("Compaire"); }



        }

        private void button2_Click(object sender, EventArgs e)
        {
            EduProceder.FillEduData_File("universities");

            //EduProceder.Proced("https://www.education.ua/universities/cities/");

            //DataParser dataParser = new DataParser();
            //List<string> univerLinks = dataParser.GetAllSities("https://www.education.ua/universities/cities/");


            //listBox1.Items.Clear();

            //string filePath = "D:\\C#\\2022\\IpGeo\\universities.txt";

            //foreach (var linkSity in univerLinks)
            //{
            //    string readyLink = "https://www.education.ua" + linkSity;

            //    Dictionary<string, string> cardData = dataParser.GetCardTitlesAndLinks(readyLink);

            //    int poin = 0;
            //    // Display card titles with their links
            //    foreach (var kvp in cardData)
            //    {
            //        string link = cardData.TryGetValue(kvp.Key, out string value) ? value : "Not found";
            //        string formattedItem = "Заголовок: " + kvp.Key + Environment.NewLine + "Link: " + link;

            //        string eduLink = "https://www.education.ua" + link;

            //        eduData additionalInfo = DataParser.ParseEducationData(eduLink);
            //        //listBox1.Items.Add(eduLink);

            //        string result = "";

            //        if (additionalInfo != null)
            //        {
            //            listBox1.Items.Clear();
            //            poin++;
            //            listBox1.Items.Add(poin.ToString());


            //            result = $"{additionalInfo.fullAdress}||{additionalInfo.city}||{additionalInfo.x}, {additionalInfo.y}||{additionalInfo.url}";
            //            File.AppendAllText(filePath, result + "\n");


            //            // Process and display additional information
            //            //listBox1.Items.Add("Full Address: " + additionalInfo.fullAdress);
            //            //listBox1.Items.Add("City: " + additionalInfo.city);
            //            //listBox1.Items.Add("X: " + additionalInfo.x);
            //            //listBox1.Items.Add("Y: " + additionalInfo.y);
            //            //listBox1.Items.Add("URL: " + additionalInfo.url);
            //        }

            //        //GetAPIData(additionalInfo.url);

            //    }

            //    listBox1.Items.Add("-------------------------------------------------------");

            //    if (cardData.Count == 0)
            //    {
            //        MessageBox.Show("No card titles and links found.");
            //    }



            //}


            //if (univerLinks.Count == 0)
            //{
            //    MessageBox.Show("No universities found.");
            //}
        }

        private void button3_Click(object sender, EventArgs e)
        {
            EduProceder.FillEduData_File("collages");
            //EduProceder.Proced("https://www.education.ua/colleges/cities/");

            //DataParser dataParser = new DataParser();

            //List<string> collages= dataParser.GetAllSities("https://www.education.ua/colleges/cities/");

            //if (collages.Count == 0)
            //{
            //    MessageBox.Show("No collages found!");
            //}

            //foreach (string linkSity in collages)
            //{
            //    string readyLink = "https://www.education.ua" + linkSity;
            //    Dictionary<string, string> cardData = dataParser.GetCardTitlesAndLinks(readyLink);
            //    string filePath = "D:\\C#\\2022\\IpGeo\\collages.txt";

            //    foreach (var kvp in cardData)
            //    {
            //        string link = cardData.TryGetValue(kvp.Key, out string value) ? value : "Not found";

            //        string formattedItem = "Заголовок: " + kvp.Key + Environment.NewLine + "Link: " + link;

            //        string eduLink = "https://www.education.ua" + link;

            //        EduReady additionalInfo = DataParser.ParseEducationData(eduLink);
            //        listBox1.Items.Add(eduLink);

            //        if (additionalInfo != null)
            //        {
            //            // Process and display additional information
            //            listBox1.Items.Add("Full Address: " + additionalInfo.fullAdress);
            //            //listBox1.Items.Add("City: " + additionalInfo.city);
            //            listBox1.Items.Add("X: " + additionalInfo.x);
            //            listBox1.Items.Add("Y: " + additionalInfo.y);
            //            listBox1.Items.Add("URL: " + additionalInfo.url);
            //        }
            //        listBox1.Items.Add("-------------------------------------------------------");
            //        string fileEnter = $"{additionalInfo.fullAdress}||{additionalInfo.x} {additionalInfo.y}||{additionalInfo.url}";
            //        File.AppendAllText(filePath, fileEnter+ "\n");


            //    }
            //}
        }

        private void button4_Click(object sender, EventArgs e)
        {

            //CompanyParser.WriteAllCompanies();
            //CompProceder.Proced();
            //CompanyParser companyParser = new CompanyParser();
            ////Dictionary<string, string> companyLinks = companyParser.GetAllCompanies("https://it-rating.ua/katalog-kompanij/");

    
            //string inputFile = "D:\\C#\\2022\\IpGeo\\companies.txt";
            //string outFile = "D:\\C#\\2022\\IpGeo\\companiesReady.txt";
            //string outFile2 = "D:\\C#\\2022\\IpGeo\\companiesNoStreet.txt";

            //foreach (string elem in File.ReadLines(inputFile).Skip(699))
            //{
            //    string[] parts = elem.Split(new string[] { "||" }, StringSplitOptions.None);

            //    if (parts.Length == 2)
            //    {
            //        Dictionary<string, string> myDict = new Dictionary<string, string> { { parts[0], parts[1] } };

            //        string linkFile = parts[0];
            //        string cityFile = myDict[linkFile];


            //        Dictionary<string, string> pageCardData = companyParser.GetLinkAndAdress(linkFile);

            //        string firstKey = pageCardData.First().Key;

            //        string adressCompany = pageCardData.TryGetValue(firstKey, out string value) ? value : "Not found";
            //        adressData adres = Proceeding.ParseAddress(adressCompany, cityFile);
            //        string formattedItem = $"{adres.country}, {adres.city}, {adres.street}, {adres.houseNumber}, {adres.postcode}" + "||" + firstKey + Environment.NewLine;

            //        if (adres.street != "") File.AppendAllText(outFile, formattedItem);
            //        else File.AppendAllText(outFile2, formattedItem);
            //        //listBox1.Items.Add(formattedItem);


            //    }

            //}
            //MessageBox.Show("All the data is parsed");


        }



        static async Task<LocationData> GetLocationAsync(string url)
        {
            using (var client = new HttpClient())
            {
                HttpResponseMessage response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();

                    dynamic data = JsonConvert.DeserializeObject<dynamic>(json); // Deserialize directly into dynamic

                    var features = data.features;

                    var locationData = new LocationData { message = data.ToString() };
                    return locationData;

                }

                return null; // Return null outside of the loop
            }

        }

        //static async Task<LocationData> GetLocationGeoCode(string url)
        //    {
        //        using (var client = new HttpClient())
        //        {
        //            //string url = $"https://us1.locationiq.com/v1/search?key={apiKey}&q={Uri.EscapeDataString(address)}&format=json";
        //        //MessageBox.Show(url);
        //            HttpResponseMessage response = await client.GetAsync(url);

        //        if (response.IsSuccessStatusCode)
        //        {
        //            string json = await response.Content.ReadAsStringAsync();
        //            JArray data = JArray.Parse(json);

        //            if (data.Count > 0)
        //            {
        //                double lat = (double)data[0]["lat"];
        //                double lon = (double)data[0]["lon"];

        //                return new LocationData { Latitude = lat, Longitude = lon };
        //            }
        //        }
        //        return null;
        //        }
        //    }




        private async void button5_Click(object sender, EventArgs e)
        {

            EduProceder.WriteGeoIpData_Edu();

            //string inputFile = "D:\\C#\\2022\\IpGeo\\universities.txt";

            //foreach (string line in File.ReadAllLines(inputFile))
            //{
            //    EduReady eduReady = new EduReady();
            //    string[] parts = line.Split(new string[] { "||" }, StringSplitOptions.None);

            //    string siteLink = parts[parts.Length - 1].Trim();
            //    string fullAddress = parts[0];

            //    if (fullAddress.Contains('\'')) fullAddress = fullAddress.Replace("'", "''");


            //    // Split the combined latitude and longitude string
            //    string[] latLongString = parts[2].Split(',');

            //    if (latLongString.Length == 2)
            //    {
            //        // Parse latitude and longitude
            //        if (float.TryParse(latLongString[0].Trim().Replace('.', ','), out float latSite) &&
            //            float.TryParse(latLongString[1].Trim().Replace('.', ','), out float longSite))
            //        {
            //            eduReady.url = siteLink;
            //            eduReady.x = latSite;
            //            eduReady.y = longSite;
            //            eduReady.fullAdress = fullAddress;

            //            DatabaseHandler<EduReady>.InsertData("EduReady", eduReady);
            //        }
            //        else
            //        {
            //            Console.WriteLine($"Error parsing latitude and longitude values. Line: {line}");
            //        }
            //    }

            //    DatabaseHandler<EduReady>.InsertData("EduReady", eduReady);
            //}
            //string outFile = "D:\\C#\\2022\\IpGeo\\univ_readyTest.txt";
            //string outFile2 = "D:\\C#\\2022\\IpGeo\\univ_country_not_matched.txt";

            //foreach (string line in File.ReadAllLines(inputFile))
            //{
            //    //string adressa = "Київ, вул. Петропавлівська, 26, Київска обл.";
            //    string[] parts = line.Split(new string[] { "||" }, StringSplitOptions.None);

            //    string siteLink = parts[parts.Length - 1].Trim();

            //    // Перевірка чи доступний сайт
            //    if (await ApiService.IsWebsiteReachable(siteLink))
            //    {
            //        // оголошення початкових змінних
            //        string fullAdress = parts[0];
            //        double latSite = double.Parse(parts[2].Split(',')[0].Trim().Replace('.', ','));
            //        double longSite = double.Parse(parts[2].Split(',')[1].Trim().Replace('.', ','));

            //        bool countryMatch = false;
            //        bool cityMatch = false;
            //        bool coordsMatch = false;
            //        bool streetMatch = false;

            //        // Отримання даних
            //        ApiData apiResponce = await ApiService.GetAPIData(siteLink);

            //        adressData adres = Proceeding.ParseAddress(fullAdress);
            //        //adressData adres = Proceeding.ParseAddress(fullAdress);
            //        listBox1.Items.Add($"{adres.country}, {adres.city}");


            //        // Перевірка інформації API
            //        if (apiResponce != null)
            //        {
            //            listBox1.Items.Add($"{apiResponce.country}, {apiResponce.city}");

            //            if (Proceeding.isCountry(apiResponce.country))
            //            {
            //                countryMatch = true;
            //                if (adres.city != "")
            //                {
            //                    if (Proceeding.CompareCities(adres.city, apiResponce.city))
            //                    {
            //                        cityMatch = true;

            //                        string adresToUrl = adres.country + "," + adres.city + "," + adres.street + "," + adres.houseNumber;

            //                        string apiKey2 = "pk.d43f892e3f5ecde8bce9453a36b42023";
            //                        string urlToGeo = $"https://us1.locationiq.com/v1/search?key={apiKey2}&q={Uri.EscapeDataString(adresToUrl)}&format=json";
            //                        LocationData locationGeo = await ApiService.GetLocationGeoCode(urlToGeo);
            //                        listBox1.Items.Add($"{locationGeo.Latitude}, {locationGeo.Longitude}");


            //                        string urlReverse = $"https://api.geoapify.com/v1/geocode/reverse?lat={locationGeo.Latitude.ToString().Replace(',', '.')}&lon={locationGeo.Longitude.ToString().Replace(',', '.')}&apiKey=6f7a78d171eb49e0ad079f5532f0426a&lang={await ApiService.DetectLang(adres.city)}";
            //                        var (cityReverse, streetReverse, houseNumberReverse) = await ApiService.GetReverseData(urlReverse);
            //                        listBox1.Items.Add($"{cityReverse}, {streetReverse}, {houseNumberReverse}");

            //                        if (Proceeding.HowSimilar(adres.street, streetReverse) >= 50)
            //                        {
            //                            streetMatch = true;
            //                            MessageBox.Show("Streets matched");

            //                        }
            //                        if (Proceeding.CalculateDistance(new double[] { latSite, longSite }, new double[] { locationGeo.Latitude, locationGeo.Longitude }) <= 25)
            //                        {
            //                            coordsMatch = true;
            //                            MessageBox.Show("Coords matched");
            //                        }

            //                    }
            //                    else { listBox1.Items.Add($"{siteLink}: Cities are not equal."); }

            //                }
            //                else { listBox1.Items.Add($"{siteLink}: City not found on adress.");  }

            //            }
            //            else { listBox1.Items.Add($"{siteLink}: Country doesnt match."); }
            //        }
            //        else { listBox1.Items.Add($"{siteLink}: No API response."); }
            //    }
            //    else { listBox1.Items.Add($"{siteLink}: Is not reachable."); }

            //    listBox1.Items.Add("=================================================");
            //}


        }

        private async void button6_Click(object sender, EventArgs e)

        {
            //string inputFile = "D:\\C#\\2022\\IpGeo\\collages.txt";
            //string outFile = "D:\\C#\\2022\\IpGeo\\coll_ready.txt";
            //string outFile2 = "D:\\C#\\2022\\IpGeo\\coll_country_not_matched.txt";

            //foreach (string line in File.ReadAllLines(inputFile))
            //{
            //    string[] parts = line.Split(new string[] { "||" }, StringSplitOptions.None);

            //    string siteLink = parts[parts.Length - 1].Trim();

            //    // Перевірка чи доступний сайт
            //    if (await ApiService.IsWebsiteReachable(siteLink))
            //    {
            //        // оголошення початкових змінних
            //        string fullAdress = parts[0];
            //        float latSite = float.Parse(parts[2].Split(' ')[0].Trim().Replace('.', ','));
            //        float longSite = float.Parse(parts[2].Split(' ')[1].Trim().Replace('.', ','));

            //        bool countryMatch = false;
            //        bool cityMatch = false;
            //        bool coordsMatch = false;
            //        bool streetMatch = false;

            //        // Отримання даних
            //        ApiData apiResponce = await ApiService.GetAPIData(siteLink);

            //        adressData adres = Proceeding.ParseAddress(fullAdress);
            //        listBox1.Items.Add($"{adres.country}, {adres.city}");


            //        // Перевірка інформації API
            //        if (apiResponce != null)
            //        {
            //            listBox1.Items.Add($"{apiResponce.country}, {apiResponce.city}");

            //            if (Proceeding.isCountry(apiResponce.country))
            //            {
            //                countryMatch = true;
            //                if (adres.city != "")
            //                {
            //                    if (Proceeding.CompareCities(adres.city, apiResponce.city))
            //                    {
            //                        cityMatch = true;

            //                        string adresToUrl = adres.country + "," + adres.city + "," + adres.street + "," + adres.houseNumber;

            //                        string apiKey2 = "pk.d43f892e3f5ecde8bce9453a36b42023";
            //                        string urlToGeo = $"https://us1.locationiq.com/v1/search?key={apiKey2}&q={Uri.EscapeDataString(adresToUrl)}&format=json";
            //                        LocationData locationGeo = await ApiService.GetLocationGeoCode(urlToGeo);
            //                        listBox1.Items.Add($"{locationGeo.Latitude}, {locationGeo.Longitude}");


            //                        string urlReverse = $"https://api.geoapify.com/v1/geocode/reverse?lat={locationGeo.Latitude.ToString().Replace(',', '.')}&lon={locationGeo.Longitude.ToString().Replace(',', '.')}&apiKey=6f7a78d171eb49e0ad079f5532f0426a&lang={await ApiService.DetectLang(adres.city)}";
            //                        var (cityReverse, streetReverse, houseNumberReverse) = await ApiService.GetReverseData(urlReverse);
            //                        listBox1.Items.Add($"{cityReverse}, {streetReverse}, {houseNumberReverse}");

            //                        if (Proceeding.HowSimilar(adres.street, streetReverse) >= 50)
            //                        {
            //                            streetMatch = true;
            //                            MessageBox.Show("Streets matched");

            //                        }
            //                        if (Proceeding.CalculateDistance(new float[] { latSite, longSite }, new float[] { locationGeo.Latitude, locationGeo.Longitude }) <= 25)
            //                        {
            //                            coordsMatch = true;
            //                            MessageBox.Show("Coords matched");
            //                        }

            //                    }
            //                    else { listBox1.Items.Add($"{siteLink}: Cities are not equal."); }

            //                }
            //                else { listBox1.Items.Add($"{siteLink}: City not found on adress."); }

            //            }
            //            else { listBox1.Items.Add($"{siteLink}: Country doesnt match."); }
            //        }
            //        else { listBox1.Items.Add($"{siteLink}: No API response."); }
            //    }
            //    else { listBox1.Items.Add($"{siteLink}: Is not reachable."); }

            //    listBox1.Items.Add("=================================================");
            //}


        }

        private async void button7_Click(object sender, EventArgs e)
        {
            CompProceder.WriteGeoIpData_Company();

            //string inputFile = "D:\\C#\\2022\\IpGeo\\companiesReady.txt";
            //string outFile = "D:\\C#\\2022\\IpGeo\\comp_ready.txt";
            //string outFile2 = "D:\\C#\\2022\\IpGeo\\comp_country_not_matched.txt";

            //foreach (string line in File.ReadAllLines(inputFile))
            //{
            //    string[] parts = line.Split(new string[] { "||" }, StringSplitOptions.None);

            //    string siteLink = parts[parts.Length - 1].Trim();

            //    // Перевірка чи доступний сайт
            //    if (await ApiService.IsWebsiteReachable(siteLink))
            //    {
            //        // оголошення початкових змінних
            //        string fullAdress = parts[0];


            //        bool countryMatch = false;
            //        bool cityMatch = false;
            //        bool coordsMatch = false;
            //        bool streetMatch = false;

            //        // Отримання даних
            //        ApiData apiResponce = await ApiService.GetAPIData(siteLink);

            //        adressData adres = Proceeding.ParseAddress(fullAdress);
            //        listBox1.Items.Add($"{adres.country}, {adres.city}");


            //        // Перевірка інформації API
            //        if (apiResponce != null)
            //        {
            //            listBox1.Items.Add($"{apiResponce.country}, {apiResponce.city}");

            //            if (Proceeding.isCountry(apiResponce.country))
            //            {
            //                countryMatch = true;
            //                if (adres.city != "")
            //                {
            //                    if (Proceeding.CompareCities(adres.city, apiResponce.city))
            //                    {
            //                        cityMatch = true;

            //                        string adresToUrl = adres.country + "," + adres.city + "," + adres.street + "," + adres.houseNumber;

            //                        string apiKey2 = "pk.d43f892e3f5ecde8bce9453a36b42023";
            //                        string urlToGeo = $"https://us1.locationiq.com/v1/search?key={apiKey2}&q={Uri.EscapeDataString(adresToUrl)}&format=json";
            //                        LocationData locationGeo = await ApiService.GetLocationGeoCode(urlToGeo);
            //                        listBox1.Items.Add($"{locationGeo.Latitude}, {locationGeo.Longitude}");


            //                        string urlReverse = $"https://api.geoapify.com/v1/geocode/reverse?lat={locationGeo.Latitude.ToString().Replace(',', '.')}&lon={locationGeo.Longitude.ToString().Replace(',', '.')}&apiKey=6f7a78d171eb49e0ad079f5532f0426a&lang={await ApiService.DetectLang(adres.city)}";
            //                        var (cityReverse, streetReverse, houseNumberReverse) = await ApiService.GetReverseData(urlReverse);
            //                        listBox1.Items.Add($"{cityReverse}, {streetReverse}, {houseNumberReverse}");

            //                        if (Proceeding.HowSimilar(adres.street, streetReverse) >= 50)
            //                        {
            //                            streetMatch = true;
            //                            MessageBox.Show("Streets matched");

            //                        }
            //                        //if (Proceeding.CalculateDistance(new double[] { latSite, longSite }, new double[] { locationGeo.Latitude, locationGeo.Longitude }) <= 25)
            //                        //{
            //                        //    coordsMatch = true;
            //                        //    MessageBox.Show("Coords matched");
            //                        //}

            //                    }
            //                    else { listBox1.Items.Add($"{siteLink}: Cities are not equal."); }

            //                }
            //                else { listBox1.Items.Add($"{siteLink}: City not found on adress."); }

            //            }
            //            else { listBox1.Items.Add($"{siteLink}: Country doesnt match."); }
            //        }
            //        else { listBox1.Items.Add($"{siteLink}: No API response."); }
            //    }
            //    else { listBox1.Items.Add($"{siteLink}: Is not reachable."); }

            //    listBox1.Items.Add("=================================================");
            //}


        }

        private void button8_Click(object sender, EventArgs e)
        {
            EnterprisesParser.WriteAllEnterprises_File();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            EnterProceder.WriteGeoIpData_Enterprise();
        }
    }
}
