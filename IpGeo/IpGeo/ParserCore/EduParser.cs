using AngleSharp;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.IO;
using System.Windows.Forms;

public class DataParser
{
    public static EduReady ParseEducationData(string url)
    {
        var data = new EduReady();

        // Fetch the HTML content from the URL
        var config = Configuration.Default.WithDefaultLoader();
        var context = BrowsingContext.New(config);
        var document = context.OpenAsync(url).Result;

        // Find the <li> element with itemprop="address"
        var addressLi = document.QuerySelector("ul.list-links-base>li");

        if (addressLi != null)
        {
            // Find the <span> with itemprop="addressLocality" within the <li>
            var localitySpan = addressLi.QuerySelector("span[itemprop='addressLocality']");

            // Find the <span> with itemprop="streetAddress" within the <li>
            var streetAddressSpan = addressLi.QuerySelector("span[itemprop='streetAddress']");

            if (localitySpan != null && streetAddressSpan != null)
            {
                // Get the address locality and street address
                string locality = localitySpan.TextContent.Trim();
                string streetAddress = streetAddressSpan.TextContent.Trim();

                // Combine the address components
                data.fullAdress = $"{locality}, {streetAddress}";

                
            }
        }


        // Find the collapse element with id="showMap"
        var showMapCollapse = document.QuerySelector("div.collapse#showMap");

        if (showMapCollapse != null)
        {
            // Find the iframe element within the collapse element
            var mapIframe = showMapCollapse.QuerySelector("iframe");

            if (mapIframe != null)
            {
                // Get the src attribute of the iframe
                var src = mapIframe.GetAttribute("src");

                // Extract the x and y coordinates from the src URL
                var match = Regex.Match(src, @"q=([\d.]+),\s*([\d.]+)");
                if (match.Success)
                {
                    data.x = float.Parse(match.Groups[1].Value.Trim().Replace('.', ','));
                    data.y = float.Parse(match.Groups[2].Value.Trim().Replace('.', ','));
                }
            }
        }

        // Parse URL
        var urlElement = document.QuerySelector("a[itemprop=url]");
        if (urlElement != null)
        {
            data.url = urlElement.GetAttribute("href");
        }

        return data;
    }

    public Dictionary<string, string> GetCardTitlesAndLinks(string url)
    {
        var cardData = new Dictionary<string, string>();
        var config = Configuration.Default.WithDefaultLoader();

        try
        {
            var context = BrowsingContext.New(config);
            var document = context.OpenAsync(url).Result;

            var pageItems = document.QuerySelectorAll(".pagination .page-item");
            int pageCount = 1;

            foreach (var pageItem in pageItems)
            {
                var pageLink = pageItem.QuerySelector(".page-link");
                if (pageLink != null)
                {
                    var pageText = pageLink.TextContent.Trim();
                    if (int.TryParse(pageText, out int pageNumber))
                    {
                        pageCount = Math.Max(pageNumber, pageCount);
                    }
                }
            }

            for (int page = 1; page <= pageCount; page++)
            {
                string pageUrl = $"{url}?page={page}";
                var pageCardData = RetrieveCardTitlesAndLinksOnPage(pageUrl);

                foreach (var kvp in pageCardData)
                {
                    cardData[kvp.Key] = kvp.Value;
                }
            }
        }
        catch (Exception ex)
        {
            cardData = null;
        }

        return cardData;
    }

    public List<string> GetAllSities(string url)
    {
        var links = new List<string>();
        var config = Configuration.Default.WithDefaultLoader();

        try
        {
            var document = BrowsingContext.New(config).OpenAsync(url).Result;
            var elements = document.QuerySelectorAll("ul.list-circle > li > a[href]");
            
            
            foreach (var element in elements)
            {
                var link = element.GetAttribute("href");
                if (!string.IsNullOrEmpty(link))
                {
                    links.Add(link);
                }
            }
            return links;
        }
        catch (Exception ex)
        {
            //MessageBox.Show("Error: " + ex.Message);
            return null;
        }

    }

    private Dictionary<string, string> RetrieveCardTitlesAndLinksOnPage(string url)
    {
        var pageCardData = new Dictionary<string, string>();

        try
        {
            var context = BrowsingContext.New(Configuration.Default.WithDefaultLoader());
            var document = context.OpenAsync(url).Result;

            // Select all elements with class "card"
            var cardNodes = document.QuerySelectorAll(".card");

            if (cardNodes != null)
            {
                foreach (var cardNode in cardNodes)
                {
                    var titleNode = cardNode.QuerySelector(".card-title");
                    var linkNode = titleNode?.QuerySelector("a");

                    if (linkNode != null)
                    {
                        string link = linkNode.GetAttribute("href");
                        string title = titleNode.TextContent.Trim();

                        if (!string.IsNullOrEmpty(title) && !string.IsNullOrEmpty(link))
                        {
                            pageCardData[title] = link;
                        }
                    }
                }

                if (pageCardData.Count == 0)
                {
                    pageCardData = null;
                    File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", "No card links found on the page. " + url +"\n");
                }
            }
            else
            {
                pageCardData = null;
                File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", "No card nodes found on the page. " + url + "\n");
            }
        }
        catch (Exception ex)
        {
            pageCardData = null;
            File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", "Error: " + ex.Message + "\n");
        }

        return pageCardData;
    }

}
