using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection.PortableExecutable;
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
    public class NewsDataCollection
    {
        public NewsDataType sourceType;
        public string title;
        public string iconPath;
        public string iconPathSquare;
        public string source;
        public NewsDataElement[] newsElements;

        public bool downloaded;

        public NewsDataCollection(NewsDataType sourceType, string title, string iconPath, string source)
        {
            this.sourceType = sourceType;
            this.title = title;
            this.iconPath = $"Resources/NewsIcons/{iconPath}.png";
            this.iconPathSquare = $"Resources/NewsIcons/{iconPath}_sq.png";
            this.source = source;


            this.newsElements = new NewsDataElement[0];
        }

        public async Task<bool> DownloadNewsData()
        {
            HttpClient client = new HttpClient();
            try
            {
                HttpResponseMessage response = await client.GetAsync(source);
                response.EnsureSuccessStatusCode();
                string responseBody = await response.Content.ReadAsStringAsync();

                switch (sourceType)
                {
                    case NewsDataType.Official:
                        DeserializeOfficialNews(responseBody);
                        break;
                    case NewsDataType.BlizzTracker:
                        DeserializeBlizzardTracker(responseBody);
                        break;
                    case NewsDataType.Forums:
                        DeserializeForumData(responseBody);
                        break;
                    case NewsDataType.Wowhead:
                        DeserializeWowheadNews(responseBody);
                        break;
                    default:
                        return false;
                }
                downloaded = true;
                return true;
            }
            catch
            {
                Debug.Print("FAILED TO GET NEWS FROM " + title);
                return false;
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
            }
        }

        private void DeserializeBlizzardTracker(string responseData)
        {
            BlizzardTrackerObject data = JsonSerializer.Deserialize<BlizzardTrackerObject>(responseData);

            int _postIndex = 0;
            newsElements = new NewsDataElement[data.posts.Count];
            for (int i = 0; i < data.posts.Count; i++)
            {
                if (i < 0)
                    i = 0;
                if (_postIndex >= data.posts.Count)
                    _postIndex = data.posts.Count - 1;

                if (data.posts[_postIndex].user_title.Equals("Blizzard News") || ((bool) LauncherUtils.GetInstance().GetSetting("IgnoreHotfixesInBlizzardTracker") && data.posts[_postIndex].topic_title.Contains("Hotfixes")))
                {
                    i--;
                    _postIndex++;
                    if (_postIndex >= data.posts.Count)
                        break;
                    continue;
                }

                newsElements[i].title = data.posts[_postIndex].topic_title;
                newsElements[i].link = $"https://eu.forums.blizzard.com/en/wow/{data.posts[_postIndex].url}";
                _postIndex++;
            }
        }

        private void DeserializeWowheadNews(string responseData)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(WowheadNewsObject));
            using (StringReader reader = new StringReader(responseData))
            {
                WowheadNewsObject data = (WowheadNewsObject)serializer.Deserialize(reader);

                Debug.Print("WOWHEAD: " + data.Channel.Item.Count);
                newsElements = new NewsDataElement[data.Channel.Item.Count];
                for (int i = 0; i < data.Channel.Item.Count; i++)
                {
                    newsElements[i].title = data.Channel.Item[i].Title;
                    newsElements[i].link = data.Channel.Item[i].Link;
                }
            }
        }

        private void DeserializeForumData(string responseData)
        {
            try
            {
                ForumsDataObject data = JsonSerializer.Deserialize<ForumsDataObject>(responseData);

                newsElements = new NewsDataElement[data.topic_list.topics.Count];
                for (int i = 0; i < data.topic_list.topics.Count; i++)
                {
                    newsElements[i].title = data.topic_list.topics[i].title;
                    newsElements[i].link = "https://eu.forums.blizzard.com/en/wow/t/" + data.topic_list.topics[i].slug;
                    newsElements[i].datetime = data.topic_list.topics[i].last_posted_at;
                }
            } catch(Exception e)
            {
                Debug.Print(e.StackTrace);
            }
        }
    }


    public struct NewsDataElement
    {
        public string title;
        public string link;
        public DateTime datetime;
    }

    public enum NewsDataType
    {
        Official,
        BlizzTracker,
        Forums,
        Wowhead
    }
}
