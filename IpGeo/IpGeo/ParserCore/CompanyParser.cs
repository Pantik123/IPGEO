using AngleSharp;
using AngleSharp.Io;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

public class CompanyParser
{
    private static int GetCountPages(string url)
    {
        try
        {
            var config = Configuration.Default.WithDefaultLoader();
            var document = BrowsingContext.New(config).OpenAsync(url).Result;
            var elements = document.QuerySelectorAll("a[href].featured-link.company-item-more");

            var pageItems = document.QuerySelectorAll(".pagination__links .pagination__link");
            int pageCount = 1;

            foreach (var pageItem in pageItems)
            {
                
                if (pageItem != null)
                {
                    var pageText = pageItem.TextContent.Trim();

                    
                    if (int.TryParse(pageText, out int pageNumber))
                    {
                        pageCount = Math.Max(pageNumber, pageCount);
                    }
                }
            }
            return pageCount;
        }
        catch (Exception ex) { 
            //MessageBox.Show(ex.Message); 
            return 0; 
        }
    }
    public static Dictionary<string, string> GetLinkAndAdress(string url)
    {
        var links = new Dictionary<string, string>();
        var config = Configuration.Default.WithDefaultLoader(new LoaderOptions { IsResourceLoadingEnabled = false }); ;
        try
        {
            var document = BrowsingContext.New(config).OpenAsync(url).Result;
            string link = document.QuerySelector("a[href].sidebar__company-link").TextContent.Trim();
            var adressAll = document.QuerySelectorAll(".sidebar__contact-row>a");

            string adress = adressAll[adressAll.Length - 1].TextContent.Trim();

            links[link] = adress;
            return links;
        }
        catch (Exception ex) { 
            //MessageBox.Show(ex.Message); 
            return null; 
        }

    }

    public static void UpdateCompaniesRawContinue(string iNew) // Парсинг та запис початкових даних(1)
    {
        int pageNew = int.Parse(iNew);
        string url = "https://it-rating.ua/katalog-kompanij/";
        var config = Configuration.Default.WithDefaultLoader();

        try
        {
            int pageCount = GetCountPages(url);

            if (pageCount == -1)
            {
                File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", "Cannot get count of pages!\n");
                return;
            }

            for (int page = pageNew; page <= pageCount; page++)
            {
                string pageUrl = $"{url}?page={page}";

                var document = BrowsingContext.New(config).OpenAsync(pageUrl).Result;
                var elements = document.QuerySelectorAll("a[href].featured-link.company-item-more");
                var cities = document.QuerySelectorAll(".company-item-right-bottom>.company-item-bottom-items>.company-item-bottom-item");

                int j = 2;

                foreach (var element in elements)
                {
                    CompRaw compRaw = new CompRaw();

                    var link = element.GetAttribute("href");

                    string cityParse = cities[j].TextContent.Trim();

                    compRaw.city = cityParse;
                    compRaw.link = link;

                    j += 4;

                    DatabaseHandler.UpsertData<CompRaw>("CompRaw", compRaw, "link");
                    DatabaseHandler.UpdateRecord("CompRaw", page.ToString());

                }
            }
            DatabaseHandler.FinishRecord("CompRaw");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error: " + ex.Message);
        }
    }

    public static void UpdateCompaniesRaw() // Парсинг та запис початкових даних(1)
    {
        string url = "https://it-rating.ua/katalog-kompanij/";
        var config = Configuration.Default.WithDefaultLoader();

        DatabaseHandler.InsertNewRecord("CompRaw");

        try
        {
            int pageCount = GetCountPages(url);

            if (pageCount == -1) 
            {
                File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", "Cannot get count of pages!\n");
                return;
            }

            for (int page = 1; page <= pageCount; page++)
            {
                string pageUrl = $"{url}?page={page}";
                
                var document = BrowsingContext.New(config).OpenAsync(pageUrl).Result;
                var elements = document.QuerySelectorAll("a[href].featured-link.company-item-more");
                var cities = document.QuerySelectorAll(".company-item-right-bottom>.company-item-bottom-items>.company-item-bottom-item");

                int j = 2;

                foreach (var element in elements)
                {
                    CompRaw compRaw = new CompRaw();

                    var link = element.GetAttribute("href");

                    string cityParse = cities[j].TextContent.Trim();

                    compRaw.city = cityParse;
                    compRaw.link = link;
                    
                    j += 4;

                    DatabaseHandler.UpsertData<CompRaw>("CompRaw", compRaw, "link");
                    DatabaseHandler.UpdateRecord("CompRaw", page.ToString());

                }
            }
            DatabaseHandler.FinishRecord("CompRaw");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error: " + ex.Message);
        }
    }

    public static void WriteAllCompanies_File()
    {
        DatabaseHandler.ClearTable("CompRaw");

        string inputFile = "D:\\C#\\2022\\IpGeo\\companies.txt";

        foreach(string line in File.ReadAllLines(inputFile))
        {
            string[] parts = line.Split(new string[] { "||" }, StringSplitOptions.None);
            string link = parts[0];
            string city = parts[1];

            CompRaw compRaw = new CompRaw();
            compRaw.city = city;
            compRaw.link = link;

            if (compRaw.link != null)
            {
                DatabaseHandler.UpsertData<CompRaw>("CompRaw", compRaw, "link");

            }

        }

        
    }
}
