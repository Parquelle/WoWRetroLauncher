using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media.Imaging;
using System.Xml.Serialization;

namespace WoWRetroLauncher2
{
    public struct NewsDataCollection
    {
        private NewsDataType sourceType;
        private string title;
        private BitmapImage icon;
        private NewsDataElement[] newsElements;

        public NewsDataCollection(NewsDataType sourceType, string title, string iconPath)
        {
            this.sourceType = sourceType;
            this.title = title;
            this.icon = new BitmapImage(new Uri($"Resources/{iconPath}.png", UriKind.Relative));
        }

        public async void DownloadNewsData(Dictionary<NewsDataType, string> newsMap)
        {
            HttpClient client = new HttpClient();
            try
            {
                HttpResponseMessage response = await client.GetAsync(newsMap[sourceType]);
                response.EnsureSuccessStatusCode();
                string responseBody = await response.Content.ReadAsStringAsync();

                switch(sourceType)
                {
                    case NewsDataType.Official:
                        DeserializeOfficialNews(responseBody);
                        break;
                    case NewsDataType.BlizzTracker:
                        DeserializeBlizzardTracker(responseBody);
                        break;
                    case NewsDataType.Forums:
                        break;
                    case NewsDataType.Wowhead:
                        DeserializeWowheadNews(responseBody);
                        break;
                }
            }
            catch
            {
                //((TextBlock)FindName("News1")).Text = "Error loading news";
            }
        }

        private void DeserializeOfficialNews(string responseData)
        {
            BlizzardNewsObject data = JsonSerializer.Deserialize<BlizzardNewsObject>(responseData);

            newsElements = new NewsDataElement[data.feed.contentItems.Count];
            for (int i = 0; i < data.feed.contentItems.Count; i++)
            {
                newsElements[i].title = data.feed.contentItems[i].properties.title;
                newsElements[i].link = data.feed.contentItems[i].properties.newsUrl;
                /*
                Hyperlink hyperLink = new Hyperlink();
                hyperLink.NavigateUri = new Uri(data.feed.contentItems[i - 1].properties.newsUrl);
                hyperLink.Inlines.Add(data.feed.contentItems[i - 1].properties.title);
                hyperLink.RequestNavigate += OnHyperlinkClick;
                ((TextBlock)FindName($"News{i}")).Text = "";
                ((TextBlock)FindName($"News{i}")).Inlines.Add(hyperLink);
                */
            }
        }

        private void DeserializeBlizzardTracker(string responseData)
        {
            BlizzardTrackerObject data = JsonSerializer.Deserialize<BlizzardTrackerObject>(responseData);

            int _postIndex = 0;
            newsElements = new NewsDataElement[data.posts.Count];
            for (int i = 1; i < data.posts.Count; i++)
            {
                if (data.posts[_postIndex].user_title.Equals("Blizzard News") || data.posts[_postIndex].topic_title.Contains("Hotfixes"))
                {
                    i--;
                    _postIndex++;
                    continue;
                }
                newsElements[i].title = data.posts[i].topic_title;
                newsElements[i].link = data.posts[i].url;
                /*
                Hyperlink hyperLink = new Hyperlink();
                hyperLink.NavigateUri = new Uri($"https://eu.forums.blizzard.com/en/wow/{data.posts[_postIndex].url}");
                hyperLink.Inlines.Add(data.posts[_postIndex].topic_title);
                hyperLink.RequestNavigate += OnHyperlinkClick;
                hyperLink.Style = FindResource("BlizzLink") as Style;
                ((TextBlock)FindName($"News{i + 4}")).Text = "";
                ((TextBlock)FindName($"News{i + 4}")).Inlines.Add(hyperLink);*/
                _postIndex++;
            }
        }

        private void DeserializeWowheadNews(string responseData)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(WowheadNewsObject));
            using (StringReader reader = new StringReader(responseData))
            {
                WowheadNewsObject data = (WowheadNewsObject)serializer.Deserialize(reader);

                newsElements = new NewsDataElement[data.Channel.Item.Count];
                for (int i = 0; i < data.Channel.Item.Count; i++)
                {
                    newsElements[i].title = data.Channel.Item[i].Title;
                    newsElements[i].link = data.Channel.Item[i].Link;
                    /*
                    Hyperlink hyperLink = new Hyperlink();
                    hyperLink.NavigateUri = new Uri(data.Channel.Item[i - 1].Link);
                    hyperLink.Inlines.Add(data.Channel.Item[i - 1].Title);
                    hyperLink.RequestNavigate += OnHyperlinkClick;
                    //hyperLink.Style = FindResource("WotlkLink") as Style;                       // Only for WOTLK
                    ((TextBlock)FindName($"News{i + 8}")).Text = "";
                    ((TextBlock)FindName($"News{i + 8}")).Inlines.Add(hyperLink);
                    */
                }
            }
        }
    }


    public struct NewsDataElement
    {
        public string title;
        public string link;
        public string date;
    }

    public enum NewsDataType
    {
        Official,
        BlizzTracker,
        Forums,
        Wowhead
    }
}
