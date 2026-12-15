using Smart_Recruitment.Models;

namespace SmartRecruitment.Services;

public class SmartMatchingService
{
    // 70% compétences + 30% expérience
    public decimal CalculateScore(Candidate candidate, Job job)
    {
        var required = Tokenize(job.RequiredSkills);
        var owned = Tokenize(candidate.Skills);

        decimal skillScore = required.Count == 0
            ? 70m
            : 70m * required.Count(r => owned.Contains(r)) / required.Count;

        decimal expScore = job.MinExperience <= 0
            ? 30m
            : 30m * Math.Min(1m, (decimal)candidate.Experience / job.MinExperience);

        return Math.Round(skillScore + expScore, 2);
    }

    public string GetLevel(decimal score) => score switch
    {
        >= 80 => "Excellent",
        >= 60 => "Bon",
        >= 40 => "Moyen",
        _ => "Faible"
    };

    private static HashSet<string> Tokenize(string? text) =>
        (text ?? string.Empty)
            .Split(new[] { ',', ';', '/', '\n' },
                   StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(s => s.ToLowerInvariant())
            .ToHashSet();
}