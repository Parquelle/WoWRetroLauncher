// Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class FirstTrackedPost
    {
        public string group { get; set; }
        public int post_number { get; set; }
        public int jump_target { get; set; }
    }

    public class FlairGroup
    {
        public int id { get; set; }
        public string name { get; set; }
        public object flair_url { get; set; }
        public string flair_bg_color { get; set; }
        public string flair_color { get; set; }
    }

    public class ForumPoster
    {
        public string extras { get; set; }
        public string description { get; set; }
        public int user_id { get; set; }
        public int? primary_group_id { get; set; }
        public int? flair_group_id { get; set; }
    }

    public class PrimaryGroup
    {
        public int id { get; set; }
        public string name { get; set; }
    }

    public class ForumsDataObject
    {
        public List<ForumUser> users { get; set; }
        public List<PrimaryGroup> primary_groups { get; set; }
        public List<FlairGroup> flair_groups { get; set; }
        public TopicList topic_list { get; set; }
    }

    public class TagsDescriptions
    {
    }

    public class ForumTopic
    {
        public string fancy_title { get; set; }
        public int id { get; set; }
        public string title { get; set; }
        public string slug { get; set; }
        public int posts_count { get; set; }
        public int reply_count { get; set; }
        public int highest_post_number { get; set; }
        public string image_url { get; set; }
        public DateTime created_at { get; set; }
        public DateTime last_posted_at { get; set; }
        public bool bumped { get; set; }
        public DateTime bumped_at { get; set; }
        public string archetype { get; set; }
        public bool unseen { get; set; }
        public bool pinned { get; set; }
        public object unpinned { get; set; }
        public string excerpt { get; set; }
        public bool visible { get; set; }
        public bool closed { get; set; }
        public bool archived { get; set; }
        public object bookmarked { get; set; }
        public object liked { get; set; }
        public List<object> tags { get; set; }
        public TagsDescriptions tags_descriptions { get; set; }
        public int views { get; set; }
        public int like_count { get; set; }
        public bool has_summary { get; set; }
        public string last_poster_username { get; set; }
        public int category_id { get; set; }
        public int op_like_count { get; set; }
        public bool pinned_globally { get; set; }
        public object featured_link { get; set; }
        public TopicCreator topic_creator { get; set; }
        public FirstTrackedPost first_tracked_post { get; set; }
        public bool has_accepted_answer { get; set; }
        public bool can_vote { get; set; }
        public List<ForumPoster> posters { get; set; }
    }

    public class TopicCreator
    {
        public string alias_name { get; set; }
        public int? alias_id { get; set; }
    }

    public class TopicList
    {
        public bool can_create_topic { get; set; }
        public string more_topics_url { get; set; }
        public int per_page { get; set; }
        public List<object> top_tags { get; set; }
        public List<ForumTopic> topics { get; set; }
    }

    public class ForumUser
    {
        public int id { get; set; }
        public string username { get; set; }
        public string name { get; set; }
        public string avatar_template { get; set; }
        public string primary_group_name { get; set; }
        public string flair_name { get; set; }
        public int flair_group_id { get; set; }
        public bool moderator { get; set; }
        public int trust_level { get; set; }
        public string animated_avatar { get; set; }
        public bool? admin { get; set; }
    }

