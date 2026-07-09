using System.Text.Json;

namespace Job_Posting_Platform.Models
{
    public class ResumeParserApiResponse
    {
        public string name { get; set; }
        public string email { get; set; }
        public List<string> skills { get; set; }
        public List<ResumeEducationItem> education { get; set; }
        public List<ResumeExperienceItem> experience { get; set; }
    }

    public class ResumeEducationItem
    {
        public string name { get; set; }
        public JsonElement dates { get; set; }
    }

    public class ResumeExperienceItem
    {
        public string title { get; set; }
        public JsonElement dates { get; set; }    // <-- FIX
        public string location { get; set; }
        public string organization { get; set; }
    }


    // What your JS will actually receive
    public class ParsedResumeDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string LinkedIn { get; set; }
        public List<string> Education { get; set; }
        public List<string> Skills { get; set; }
        public List<string> Experience { get; set; }

        public string RawJson { get; set; }
    }

}
