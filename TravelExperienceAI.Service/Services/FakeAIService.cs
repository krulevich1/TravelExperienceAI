using Microsoft.EntityFrameworkCore;
using TravelExperienceAI.Service.Data; 
using TravelExperienceAI.Service.Interfaces;

namespace TravelExperienceAI.Service.Services;

public class FakeAiService : IAiService
{
    private AppDbContext _dbContext;    

    public FakeAiService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // This method just mocks AI response
    public Task<string> GenerateSummaryAsync(string promptData)
    {
        return Task.FromResult($"AI-generated summary based on the following:{promptData}");
    }
    public async Task HandleAsync(int itineraryId)
    {
        var itinerary = await _dbContext.Itineraries
            .Include(i => i.Activities)!
                .ThenInclude(a => a.Destination)  
            .FirstOrDefaultAsync(i => i.Id == itineraryId);

        if (itinerary == null)
            throw new Exception($"No itinerary with ID {itineraryId}.");

         
        var activityDetails = itinerary.Activities?
            .Select(a => $"- {a.ActivityType} in {a.Destination?.Name}: {a.Description}")
            .ToList();

        var activitiesText = string.Join("\n", activityDetails ?? new List<string>());

        var prompt = $"""
        Summary for the following travel itinerary:           

        Itinerary: {itinerary.Title} from {itinerary.StartDate:MMM dd, yyyy} to {itinerary.EndDate:MMM dd, yyyy}

        Activities:
        {activitiesText}
        """;

        //Generate summary
        var summary = await GenerateSummaryAsync(prompt);

        //Save to DB
        itinerary.Summary = summary;
        await _dbContext.SaveChangesAsync();
    }
}