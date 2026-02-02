using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

using System.IO;
using System.Windows.Forms;


public class Proceeding
{
    // =============== Обробка стрічки з адресою (по кожному компоненту) ==================
    private static List<string> citiesList = new List<string> {
    "бердянськ", "біла церква", ",бахмут", "вінниця", "дніпродзержинськ", "дніпропетровськ",
    "донецьк", "житомир", "запоріжжя", "івано-франківськ", "кам'янець-подільський",
    "київ", "конотоп", "костянтинівка", "краматорськ", "кременчук", "кривий ріг",
    "кропивницький", "луганськ", "луцьк", "львів", "макіївка", "маріуполь",
    "мелітополь", "миколаїв", "нікополь", "одеса", "олександрія", "павлоград",
    "подільськ", "полтава", "рівне", "сєвєродонецьк", "слов'янськ", "суми",
    "тернопіль", "ужгород", "харків", "херсон", "хмельницький", "черкаси",
    "чернівці", "чернігів", "бердянск", "белая церковь", "винница", "днепродзержинск",
    "днепропетровск", "донецк", "житомир", "запорожье", "ивано-франковск",
    "каменец-подольский", "киев", "конотоп", "константиновка", "краматорск",
    "кременчуг", "кривой рог", "кропивницкий", "луганск", "луцк", "львов",
    "макеевка", "мариуполь", "мелитополь", "николаев", "никополь", "одесса",
    "александрия", "павлоград", "подольск", "полтава", "ровно", "северодонецк",
    "славянск", "сумы", "тернополь", "ужгород", "харьков", "херсон",
    "хмельницкий", "черкассы", "черновцы", "чернигов", "berdiansk", "bila tserkva", "vinnytsia",
    "dniprodzerzhynsk", "dnipropetrovsk", "donetsk", "zhytomyr", "zaporizhia",
    "ivano-frankivsk", "kamianets-podilskyi", "kyiv", "konotop", "kostiantynivka",
    "kramatorsk", "kremenchuk", "kryvyi rih", "kropyvnytskyi", "luhansk", "lutsk",
    "lviv", "makiivka", "mariupol", "melitopol", "mykolaiv", "nikopol", "odesa",
    "oleksandriia", "pavlohrad", "podilsk", "poltava", "rivne", "severodonetsk",
    "sloviansk", "sumy", "ternopil", "uzhhorod", "kharkiv", "kherson",
    "khmelnytskyi", "cherkasy", "chernivtsi", "chernihiv"
};
    private static List<string> keyWordsCity = new List<string>
    {
        "місто",
        "м.",
        "г.",
        "город",
        "misto"

    };
    private static List<string> keyWordsStreet = new List<string> {
        "вул.",
        "вулиця",
        "улица",
        "ул.",
        "ул",
        "вул",
        "проспект",
        "просп.",
        "пр.",
        "площадь",
        "площа",
        "пл.",
        "пер.",
        "бульвар",
        "бульв.",
        "бул.",
        "п-р.",
        "проспект",
        "набережная",
        "набережна",
        "наб",
        "square",
    };
    private static List<string> forbiddenList = new List<string> {
        "офис",
        "офіс",
        "оф",
        "кв.",
        "приміщення",
        "поверх",
        "пов.",
        "этаж",
        "обл.",
        "область",
        "р-н",
        "район",
        "\"",
        "«",
        "»"

    };
    private static List<string> removeList = new List<string> {
        "місто",
        "м.",
        "г.",
        "город",
        "misto",
        "вул.",
        "вулиця",
        "улица",
        "ул.",
        "ул",
        "вул",
    };

    public static bool IsNumeric(string str)
    {
        // Define a regular expression pattern for numeric values
        string pattern = @"^[-+]?(\d+|\d*\.\d+|\d+\.\d*)([eE][-+]?\d+)?$";

        // Use the regular expression to check if the input string matches a numeric pattern
        return Regex.IsMatch(str, pattern);
    }
    public static bool isStreet(string street)
    {
        street = street.ToLower();
        foreach (string word in keyWordsStreet)
        {
            if (street.Contains(word)) return true;
        }
        return false;
    }
    public static bool isCity(string city, string cityGive)
    {

        foreach (string line in File.ReadAllLines("D:\\C#\\2022\\string\\string\\UA.txt"))
        {
            if (city == "") return false;
            if (city.Contains("(")) city = city.Split('(')[0].Trim();
            if (IsNumeric(city)) return false;
            if (line.Contains(city) && line.Contains("PPLС") && (city == "Kyiv" || city == "Киев" || city == "Київ")) return true;
            else if (line.Contains(city) && line.Contains("PPL")) return true;

        }
        return false;
    }
    //public static bool isCity(string city, string cityGive)
    //{
    //    if (city.Contains("(")) city = city.Split('(')[0].Trim();
    //    city = city.ToLower();
    //    if (citiesList.Contains(city) || city == cityGive.ToLower()) return true;
    //    foreach (string word in keyWordsCity)
    //    {
    //        if (city.Contains(word)) return true;

    //    }
    //    return false;
    //}
    public static bool isCountry(string country )
    {
        country.Trim();
        if (country == "Україна" || country == "Украина" || country == "Ukraine" || country == "Украіна") return true;
        else return false;
    }
    public static bool isForbidden(string expr)
    {
        expr = expr.ToLower();
        foreach (string word in forbiddenList)
        {
            if (expr.Contains(word)) return true;
        }
        return false;
    }
    public static bool isRemove(string expr)
    {
        expr = expr.ToLower();
        foreach (string word in removeList)
        {
            if (expr.Contains(word)) return true;
        }
        return false;
    }


    public static adressData ParseAddress(string input, string cityGive = "", string country = "Україна")
    {
        string[] addressComponents = input.Split(',');

        if (!input.Contains(","))
        {
            addressComponents = input.Split(' ');
        }
        string city = "";
        string postCode = "";
        string street = "";
        string houseNumber = "";

        
        foreach (string elem in addressComponents)
        {

            string val = elem.Trim();

            if (Regex.IsMatch(val, @"^\d{5}$")) { postCode = val; }
            else if (isCountry(val)) { country = val; }
            else if (isCity(val, cityGive))
            {
                int index = val.Length;
                if (Regex.IsMatch(val, @"\d{5}$"))
                {
                    Match match = Regex.Match(val, @"\d{5}$");

                    postCode = match.Value.ToString();

                    index = match.Index;

                }
                if (isRemove(val))
                {
                    foreach (string remove in removeList)
                    {
                        if (val.Contains(remove)) { val = val.Replace(remove, string.Empty); }
                    }

                }
                city = val.Trim();
            }
            else if (isStreet(val)) // перевырка на слова "ул. Абаба 29, 2 поверх"
            {

                bool numPresent = Regex.IsMatch(val, @"\d+");

                if (numPresent)
                {
                    Match match = Regex.Match(val, @"\d+");

                    houseNumber = match.Value.ToString();
                    int pointer = val.IndexOf(houseNumber);

                    val = val.Remove(pointer);

                }

                foreach (string odd in removeList)
                {
                    if (val.Contains(odd)) { val = val.Replace(odd, ""); break; }
                }

                street = val.Trim();


            }
            else if (!isStreet(val)) // перевырка на слова "Океан Плаза", "Житомирська область", "Червона"
            {
                if (isForbidden(val)) { continue; }
                else if (street == "")
                {
                    if (Regex.IsMatch(val, @"\d"))
                    {
                        Match match = Regex.Match(val, @"\d+");
                        houseNumber = match.Value.ToString();
                        val = val.Remove(val.IndexOf(houseNumber));
                    }
                    street = val.Trim();
                }
                else if (houseNumber == "")
                {
                    if (Regex.IsMatch(val, @"\d"))
                    {
                        Match match = Regex.Match(val, @"\d+");
                        houseNumber = match.Value.ToString();
                    }
                }
            }

        }

        if (city == "") { city = cityGive; }
       
        return new adressData
        {
            street = street,
            country = country,
            postcode = postCode,
            city = city,
            houseNumber = houseNumber,
        };
    }


    // =============== Визначення спорідненості слів в % ==================
    public static float HowSimilar(string str1, string str2)
    {
        int distance = ComputeLevenshteinDistance(str1.ToLower(), str2.ToLower());

        int maxLength = Math.Max(str1.Length, str2.Length);
        float similarityPercentage = 100.0f - (distance / (float)maxLength) * 100.0f;

        return similarityPercentage;
    }
    static int ComputeLevenshteinDistance(string s, string t)
    {
        int n = s.Length;
        int m = t.Length;
        int[,] d = new int[n + 1, m + 1];

        if (n == 0) return m;
        if (m == 0) return n;

        for (int i = 0; i <= n; i++) d[i, 0] = i;
        for (int j = 0; j <= m; j++) d[0, j] = j;

        for (int j = 1; j <= m; j++)
        {
            for (int i = 1; i <= n; i++)
            {
                int cost = (t[j - 1] == s[i - 1]) ? 0 : 1;
                d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + cost);
            }
        }

        return d[n, m];
    }


    // =============== Співпадання міст з API та реальної адреси ==================
    public static bool CompareCities(string  address1, string address2)
    {
        string filePath = "D:\\C#\\2022\\string\\string\\UA.txt";

        char firstLetter = char.ToUpper(address1[0]);
        address1 = firstLetter + address1.Substring(1);

        firstLetter = char.ToUpper(address2[0]);
        address2 = firstLetter + address2.Substring(1);

        CityData addressData2 = ReadAddressDataFromFile(filePath, address2);
        CityData addressData1 = ReadAddressDataFromFile(filePath, address1);

        float[] coordinates1 = addressData1.Coordinates;
        float[] coordinates2 = addressData2.Coordinates;

        if (coordinates1 != null && coordinates2 != null)
        {
            // Compare the coordinates
            if (AreCoordinatesEqual(coordinates1, coordinates2))
            {
                return true;
            }
            else
            {
                // Calculate the distance between the coordinates
                float distance = CalculateDistance(coordinates1, coordinates2);
                //MessageBox.Show($"The coordinates of the addresses are not equal. Distance: {distance} kilometers.");
                if (distance <= 25) return true;
                return false;
            }
        }
        else
        {
            //MessageBox.Show("One or both addresses were not found.");
            return false;
        }
    }

    public static CityData ReadAddressDataFromFile(string filePath, string word)
    {
        CityData addressData = new CityData();
        List<string> matched = new List<string>();

        foreach (string line in File.ReadAllLines(filePath))
        {
            if (word == "Kyiv" || word == "Киев" || word == "Kиїв" || word == "Київ")
            {
                if (line.Contains("PPLC"))
                {
                    matched.Add(line); break;
                }
            }
            else if (line.Contains(word) && line.Contains("PPL"))
            {
                matched.Add(line);
            }

        }
        if (matched.Count > 0)
        {

            string pattern = $@"{word}.*?(\d+\.\d+)\s+(\d+\.\d+)";
            Match match = Regex.Match(matched[matched.Count - 1], pattern);


            if (match.Success)
            {

                string latitudeStr = match.Groups[1].Value.Replace('.', ',');
                string longtitudeStr = match.Groups[2].Value.Replace('.', ',');

                if (float.TryParse(latitudeStr, out float latitude) && float.TryParse(longtitudeStr, out float longtitude))
                {
                    addressData = new CityData
                    {
                        Coordinates = new float[2] { latitude, longtitude },
                    };
                }

            }

        }
        return addressData;
    }
    private static bool AreCoordinatesEqual(float[] coordinates1, float[] coordinates2)
    {
        return coordinates1[0] == coordinates2[0] && coordinates1[1] == coordinates2[1];
    }
    public static float CalculateDistance(float[] coordinates1, float[] coordinates2)
    {
        float lat1 = coordinates1[0];
        float lon1 = coordinates1[1];
        float lat2 = coordinates2[0];
        float lon2 = coordinates2[1];

        float theta = lon1 - lon2;
        float dist = (float)(
            Math.Sin(Deg2Rad(lat1)) * Math.Sin(Deg2Rad(lat2)) +
            Math.Cos(Deg2Rad(lat1)) * Math.Cos(Deg2Rad(lat2)) * Math.Cos(Deg2Rad(theta))
        );

        dist = (float)Rad2Deg((float)Math.Acos(dist));
        dist = dist * 60 * 1.1515f; // Convert to miles
        dist = dist * 1.609344f; // Convert to kilometers

        return dist;
    }

    private static float Deg2Rad(float deg)
    {
        return deg * ((float)Math.PI / 180f);
    }

    private static float Rad2Deg(float rad)
    {
        return rad * (180f / (float)Math.PI);
    }




}
