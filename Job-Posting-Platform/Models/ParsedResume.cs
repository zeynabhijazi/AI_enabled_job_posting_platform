using System.Text.Json.Serialization;

namespace Job_Posting_Platform.Models
{
    public class ParsedResume
    {

        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string LinkedIn { get; set; }
        public string Portfolio { get; set; }
        public List<string> Education { get; set; }
        public List<string> Skills { get; set; }
        public List<ExperienceItem> Experience { get; set; }
    }

    public class ExperienceItem
    {
        public string Position { get; set; }
        public string Company { get; set; }
        public string Location { get; set; }
        public string Period { get; set; }
        public string Summary { get; set; }
    }
}
