using Job_Posting_Platform.Models;

namespace Job_Posting_Platform.ResumeParser
{
    public interface IResumeParserService
    {
        Task<ParsedResumeDto> ParseAsync(IFormFile file);
    }
}
