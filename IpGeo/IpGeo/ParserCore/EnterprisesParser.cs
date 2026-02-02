using System;
using System.IO;
using System.Net.Http;
using System.Windows.Forms;
using HtmlAgilityPack;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;

public class EnterprisesParser
{
    public static void WriteAllEnterprises_File() 
    {
        

        string path = "D:\\C#\\2022\\IpGeo\\enterprisesAll.txt";

        foreach(string line in File.ReadAllLines(path))
        {
            string[] parts = line.Split(new string[] { "||" }, StringSplitOptions.None);

            string link = parts[1];
            string adres = parts[0];

            EnterReady data = new EnterReady();
            data.link = link;
            data.adress = adres;

            if (data.link != null && data.adress != "")
            {
                DatabaseHandler.UpsertData<EnterReady>("EnterReady", data, "link");


            }
        }
    }

    public static void UpdateEnterprisesContinue(string lastValue) 
    {
        string[] valuesTable = lastValue.Split(new string[] { "||" }, StringSplitOptions.None);

        string enterLinkNew = valuesTable[0];
        string typeNew = valuesTable[1];
        int iNew = int.Parse(valuesTable[valuesTable.Length - 1].Trim());


        List<string> typeList = DatabaseHandler.ReadData("TypeList", "type");

        string url = "https://www.ua-region.com.ua";

        if (typeList.Contains(typeNew))
        {
            int startTypeIndex = typeList.IndexOf(typeNew);

            for (int i = startTypeIndex; i <= typeList.Count; i++)
            {
                string fullUrl = url + typeList[i];
                int count = GetCountPages(fullUrl);

                if (count == -1) { continue; } // Skip this URL if the count couldn't be retrieved

                count = (count % 20 != 0) ? count / 20 + 1 : count / 20;

                for (int j = 1; j <= count; j++)
                {
                    if (typeList[i] == typeNew) { if (j < iNew) continue; }
                    string pageUrl = fullUrl + "?start_page=" + j;
                    List<(string, string)> data = null;

                    try
                    {
                        data = ExtractAddressAndSiteLinks(pageUrl);

                    }
                    catch (AggregateException ae)
                    {
                        foreach (var ex in ae.InnerExceptions)
                        {
                            // Handle or log each individual exception
                            //MessageBox.Show("Exception details " + link + " > " + pageUrl + ": " + ex.Message);
                            Debug.WriteLine("AggregateException details: " + ex.Message);
                            File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", "Exception details " + fullUrl + " > " + pageUrl + ": " + ex.Message + "\n");
                        }
                        continue;
                    }

                    if (data != null || data.Count == 0)
                    {
                        // Write the unique data to db
                        foreach (var el in data)
                        {
                            EnterReady enterReady = new EnterReady();
                            enterReady.link = el.Item2;
                            enterReady.adress = el.Item1.Replace("&nbsp;", " ");

                            DatabaseHandler.UpsertData<EnterReady>("EnterReady", enterReady, "link");
                            DatabaseHandler.UpdateRecord("EnterReady", enterReady.link + "||" + typeList[i] + "||" + i);

                        }
                    }
                }

            }
            
            DatabaseHandler.FinishRecord("EnterReady");
        }


    }
    public static void UpdateEnterprises() // Парсинг та запис початкових даних
    {
        List<string> typeList = DatabaseHandler.ReadData("TypeList", "type");

        string url = "https://www.ua-region.com.ua";
        DatabaseHandler.InsertNewRecord("EnterReady");

        foreach (string link in typeList)
        {

            string fullUrl = url + link;
            int count = GetCountPages(fullUrl);

            if (count == -1) { continue; } // Skip this URL if the count couldn't be retrieved

            count = (count % 20 != 0) ? count / 20 + 1 : count / 20;

            for (int i = 1; i <= count; i++)
            {
                
                string pageUrl = fullUrl + "?start_page=" + i;
                List<(string, string)> data = null;

                try
                {
                     data = ExtractAddressAndSiteLinks(pageUrl);

                }
                catch (AggregateException ae)
                {
                    foreach (var ex in ae.InnerExceptions)
                    {
                        // Handle or log each individual exception
                        //MessageBox.Show("Exception details " + link + " > " + pageUrl + ": " + ex.Message);
                        Debug.WriteLine("AggregateException details: " + ex.Message);
                        File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", "Exception details " + link+" > "+pageUrl + ": " + ex.Message + "\n");
                    }
                }

                if (data != null)
                {
                    // Write the unique data to db
                    foreach (var el in data)
                    {
                        EnterReady enterReady = new EnterReady();
                        enterReady.link = el.Item2;
                        enterReady.adress = el.Item1.Replace("&nbsp;", " ");

                        DatabaseHandler.UpsertData<EnterReady>("EnterReady", enterReady, "link");
                        DatabaseHandler.UpdateRecord("EnterReady", enterReady.link +"||"+link+"||" + i);

                    }
                }
            }
        }

        DatabaseHandler.FinishRecord("EnterReady");

    }

    private static List<(string, string)> ExtractAddressAndSiteLinks(string url)
    {
        List<(string, string)> addressAndSiteLinks = new List<(string, string)>();
        HashSet<string> addedAddresses = new HashSet<string>();

        using (var httpClient = new HttpClient())
        {
            string htmlContent = null;

            try
            {
                htmlContent = httpClient.GetStringAsync(url).Result;
            }
            catch (HttpRequestException ex)
            {
                File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", url + "\n");
                Debug.WriteLine("Failed to retrieve the HTML content from the URL: " + url);
                Debug.WriteLine("Exception details: " + ex.Message);

                // Rethrow the exception to include it in the AggregateException
                throw;
            }

            if (htmlContent != null)
            {
                HtmlAgilityPack.HtmlDocument doc = new HtmlAgilityPack.HtmlDocument();
                doc.LoadHtml(htmlContent);

                // Select all elements with the class "cart-company-lg"
                HtmlNodeCollection elements = doc.DocumentNode.SelectNodes("//div[contains(@class, 'cart-company-lg')]");

                if (elements != null)
                {
                    foreach (HtmlNode element in elements)
                    {
                        // Find the first list item (li) within the element
                        HtmlNode addressNode = element.SelectSingleNode(".//ul/li[1]");
                        if (addressNode != null)
                        {
                            string address = addressNode.InnerText.Trim();

                            // Check if the address has already been added
                            if (!addedAddresses.Contains(address))
                            {
                                addedAddresses.Add(address);

                                string siteLink = null; // Initialize site link as null

                                // Find the site link within the element
                                HtmlNode siteLinkNode = element.SelectSingleNode(".//a[contains(@href, 'http://') or contains(@href, 'https://') or contains(@href, 'www.')]");
                                if (siteLinkNode != null)
                                {
                                    siteLink = siteLinkNode.GetAttributeValue("href", "");
                                }

                                if (siteLink != null)
                                {
                                    addressAndSiteLinks.Add((address, siteLink));
                                }
                            }
                        }
                    }
                }
            }

        }

        return addressAndSiteLinks;
    }
    private static int GetCountPages(string url)
    {
        var httpClient = new HttpClient();
        HtmlAgilityPack.HtmlDocument doc = new HtmlAgilityPack.HtmlDocument();
        string htmlContent = null;
        try
        {
            htmlContent = httpClient.GetStringAsync(url).GetAwaiter().GetResult();
        }
        catch (HttpRequestException ex)
        {
            File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", "Exception details " + url + ": " + ex.Message + "\n");
            Debug.WriteLine("Failed to retrieve the HTML content from the URL: " + url);
            Debug.WriteLine("Exception details " + url + ": " + ex.Message);
            //MessageBox.Show("Exception details " + url + ": " + ex.Message);
        }

        if (htmlContent != null)
        {
            doc.LoadHtml(htmlContent);

            // You can use XPath to select the last child element inside .row.mt-3
            HtmlNode lastChild = doc.DocumentNode.SelectSingleNode(".//div[@class='row mt-3']/*[last()]");

            if (lastChild != null)
            {
                string innerText = lastChild.InnerText;

                Match match = Regex.Match(innerText, @"\d+");

                if (match.Success)
                {
                    int totalCompanies = int.Parse(match.Value);
                    return totalCompanies;
                }
                return -1;
            }
            else
            {
                return -1;
            }
        }
        return -1;
    }


}