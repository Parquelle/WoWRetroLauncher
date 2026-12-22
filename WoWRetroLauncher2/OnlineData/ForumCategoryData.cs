using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WoWRetroLauncher2.OnlineData
{// Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class ForumCategory
    {
        public int id { get; set; }
        public string name { get; set; }
        public string color { get; set; }
        public string text_color { get; set; }
        public string style_type { get; set; }
        public string icon { get; set; }
        public object emoji { get; set; }
        public string slug { get; set; }
        public int topic_count { get; set; }
        public int post_count { get; set; }
        public int position { get; set; }
        public string description { get; set; }
        public string description_text { get; set; }
        public string description_excerpt { get; set; }
        public string topic_url { get; set; }
        public bool read_restricted { get; set; }
        public object permission { get; set; }
        public int notification_level { get; set; }
        public string topic_template { get; set; }
        public object topic_title_placeholder { get; set; }
        public bool has_children { get; set; }
        public int? subcategory_count { get; set; }
        public string sort_order { get; set; }
        public object sort_ascending { get; set; }
        public bool show_subcategory_list { get; set; }
        public int num_featured_topics { get; set; }
        public string default_view { get; set; }
        public string subcategory_list_style { get; set; }
        public string default_top_period { get; set; }
        public string default_list_filter { get; set; }
        public int minimum_required_tags { get; set; }
        public bool navigate_to_first_post_after_read { get; set; }
        public CustomFields custom_fields { get; set; }
        public int topics_day { get; set; }
        public int topics_week { get; set; }
        public int topics_month { get; set; }
        public int topics_year { get; set; }
        public int topics_all_time { get; set; }
        public List<int> subcategory_ids { get; set; }
        public CategoryMetadata category_metadata { get; set; }
        public UploadedLogo uploaded_logo { get; set; }
        public object uploaded_logo_dark { get; set; }
        public object uploaded_background { get; set; }
        public object uploaded_background_dark { get; set; }
        public List<CategoryTopic> topics { get; set; }
    }

    public class CategoryList
    {
        public bool can_create_category { get; set; }
        public bool can_create_topic { get; set; }
        public List<ForumCategory> categories { get; set; }
    }

    public class CategoryMetadata
    {
        public string is_realm { get; set; }
        public string long_name { get; set; }
    }

    public class CustomFields
    {
        public object has_chat_enabled { get; set; }
        public object enable_unassigned_filter { get; set; }
        public object additional_assign_allowed_on_groups { get; set; }
        public object sort_topics_by_event_start_date { get; set; }
        public object disable_topic_resorting { get; set; }
        public object create_as_post_voting_default { get; set; }
        public object only_post_voting_in_this_category { get; set; }
        public object enable_accepted_answers { get; set; }
        public object notify_on_staff_accept_solved { get; set; }
        public object empty_box_on_unsolved { get; set; }
        public object enable_shared_issues { get; set; }
        public object enable_topic_voting { get; set; }
    }

    public class LastPoster
    {
        public int id { get; set; }
        public string username { get; set; }
        public string name { get; set; }
        public string avatar_template { get; set; }
        public string animated_avatar { get; set; }
    }

    public class ForumsCategoryDataObject
    {
        public CategoryList category_list { get; set; }
    }

    public class CategoryTopic
    {
        public string fancy_title { get; set; }
        public int id { get; set; }
        public string title { get; set; }
        public string slug { get; set; }
        public int posts_count { get; set; }
        public int reply_count { get; set; }
        public int highest_post_number { get; set; }
        public object image_url { get; set; }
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
        public bool has_accepted_answer { get; set; }
        public LastPoster last_poster { get; set; }
        public int? visibility_reason_id { get; set; }
        public string unicode_title { get; set; }
    }

    public class UploadedLogo
    {
        public int id { get; set; }
        public string url { get; set; }
        public int width { get; set; }
        public int height { get; set; }
    }


}
