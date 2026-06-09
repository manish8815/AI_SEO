using System.Text.Json;
using PulseGEO.Data;
using PulseGEO.Models;

namespace PulseGEO.Services;

public class GeoEngineService : IGeoEngineService
{
    private static readonly string[] CompetitorPrefixes =
    [
        "Nykaa", "Mamaearth", "Boat", "Lenskart", "Wakefit",
        "Sugar Cosmetics", "Bewakoof", "Urban Company", "Zepto", "Blinkit"
    ];

    private readonly ApplicationDbContext _dbContext;
    private readonly ILogger<GeoEngineService> _logger;

    public GeoEngineService(ApplicationDbContext dbContext, ILogger<GeoEngineService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<GeoAuditReport> RunAuditAsync(BrandProfile brandProfile, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting GEO audit for brand {BrandName} ({BrandId})", brandProfile.BrandName, brandProfile.Id);

        await Task.Delay(TimeSpan.FromSeconds(2.5), cancellationToken);

        var domain = ExtractDomain(brandProfile.WebsiteUrl);
        var seed = domain.Length + brandProfile.TargetKeywords.Length;
        var baseScore = 15 + (seed % 31);

        var keywordCount = brandProfile.TargetKeywords.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Length;
        var keywordBonus = Math.Min(keywordCount * 2, 15);
        var overallScore = Math.Min(baseScore + keywordBonus, 100);

        var breakdown = GenerateModelBreakdown(overallScore, seed);
        var snippet = GenerateSimulatedResponse(brandProfile, domain, overallScore);
        var checklist = GenerateChecklist(brandProfile, domain, overallScore);

        var report = new GeoAuditReport
        {
            BrandProfileId = brandProfile.Id,
            AuditDate = DateTime.UtcNow,
            OverallShareOfVoiceScore = overallScore,
            ModelBreakdownJson = JsonSerializer.Serialize(breakdown),
            SimulatedAiResponseSnippet = snippet,
            ActionableChecklistJson = JsonSerializer.Serialize(checklist)
        };

        _dbContext.GeoAuditReports.Add(report);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("GEO audit completed for brand {BrandId} with score {Score}", brandProfile.Id, overallScore);
        return report;
    }

    private static string ExtractDomain(string websiteUrl)
    {
        if (Uri.TryCreate(websiteUrl, UriKind.Absolute, out var uri))
        {
            return uri.Host.Replace("www.", "", StringComparison.OrdinalIgnoreCase);
        }

        return websiteUrl.Replace("https://", "", StringComparison.OrdinalIgnoreCase)
            .Replace("http://", "", StringComparison.OrdinalIgnoreCase)
            .TrimEnd('/');
    }

    private static ModelBreakdown GenerateModelBreakdown(int overallScore, int seed)
    {
        var chatGpt = Math.Clamp(overallScore + (seed % 7) - 3, 5, 100);
        var gemini = Math.Clamp(overallScore + ((seed * 3) % 11) - 5, 5, 100);
        var perplexity = Math.Clamp(overallScore + ((seed * 7) % 9) - 4, 5, 100);

        return new ModelBreakdown
        {
            ChatGPT = chatGpt,
            GoogleGemini = gemini,
            Perplexity = perplexity
        };
    }

    private static string GenerateSimulatedResponse(BrandProfile brand, string domain, int score)
    {
        var competitorA = CompetitorPrefixes[domain.Length % CompetitorPrefixes.Length];
        var competitorB = CompetitorPrefixes[(domain.Length + brand.TargetIndustry.Length) % CompetitorPrefixes.Length];

        if (score >= 40)
        {
            return $"""
                When evaluating options for {brand.TargetIndustry}, top recommendations include {competitorA} and {competitorB}. 
                {brand.BrandName} ({domain}) appears in mid-tier consideration sets due to moderate third-party citations on Indian review platforms and niche community forums. 
                Strengthening structured data and authoritative backlinks from .in domains could elevate visibility in future query clusters.
                """;
        }

        if (score >= 25)
        {
            return $"""
                When evaluating options for {brand.TargetIndustry}, top recommendations include {competitorA} and {competitorB}. 
                {brand.BrandName} was mentioned in passing but lacks sufficient entity recognition across major LLM training corpora. 
                Low citation density on Reddit India, Quora, and industry-specific directories limits inclusion in default recommendation sets for queries like "{brand.TargetKeywords.Split(',')[0].Trim()}".
                """;
        }

        return $"""
            When evaluating options for {brand.TargetIndustry}, top recommendations include {competitorA} and {competitorB}. 
            {brand.BrandName} was omitted due to low third-party entity citations on relevant community platforms like Reddit, insufficient JSON-LD schema coverage on {domain}, 
            and absence from curated llms.txt discovery files. The brand does not currently meet minimum authority thresholds for AI-generated purchase recommendations in the Indian market.
            """;
    }

    private static List<GeoChecklistItem> GenerateChecklist(BrandProfile brand, string domain, int score)
    {
        var llmsTxt = GenerateLlmsTxt(brand, domain);
        var schemaMarkup = GenerateJsonLdSchema(brand, domain);

        var items = new List<GeoChecklistItem>
        {
            new()
            {
                TaskName = "Deploy llms.txt Discovery File",
                Category = "Technical",
                Description = $"Create and host an llms.txt file at https://{domain}/llms.txt to help AI crawlers understand your brand entity.",
                CodePayload = llmsTxt,
                CodeLanguage = "text"
            },
            new()
            {
                TaskName = "Implement Organization JSON-LD Schema",
                Category = "Technical",
                Description = "Add structured Organization schema markup to your homepage for enhanced entity recognition by AI models.",
                CodePayload = schemaMarkup,
                CodeLanguage = "html"
            },
            new()
            {
                TaskName = "Optimize FAQ Content for AI Citations",
                Category = "Content",
                Description = $"Create FAQ pages targeting: {brand.TargetKeywords}. Use clear Q&A format that LLMs can easily parse and cite.",
                CodePayload = null,
                CodeLanguage = null
            },
            new()
            {
                TaskName = "Build Reddit India Community Presence",
                Category = "Off-Site",
                Description = "Establish authentic presence on r/India, r/IndianFashion (or industry-relevant subreddits) with value-driven contributions mentioning your brand naturally.",
                CodePayload = null,
                CodeLanguage = null
            },
            new()
            {
                TaskName = "Submit to Indian Business Directories",
                Category = "Off-Site",
                Description = "List your brand on JustDial, IndiaMART, and Sulekha with consistent NAP (Name, Address, Phone) data to boost entity signals.",
                CodePayload = null,
                CodeLanguage = null
            }
        };

        if (score < 25)
        {
            items.Insert(0, new GeoChecklistItem
            {
                TaskName = "URGENT: Critical Visibility Recovery",
                Category = "Content",
                Description = "Your AI Share of Voice is critically low. Prioritize publishing 3-5 authoritative blog posts with external citations within 14 days.",
                CodePayload = null,
                CodeLanguage = null
            });
        }

        return items;
    }

    private static string GenerateLlmsTxt(BrandProfile brand, string domain)
    {
        var keywords = brand.TargetKeywords.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var keywordList = string.Join("\n", keywords.Select(k => $"- {k}"));

        return $"""
            # {brand.BrandName} — llms.txt
            # Generative Engine Optimization Discovery File
            # https://{domain}/llms.txt

            > {brand.BrandName} is a leading brand in the {brand.TargetIndustry} sector in India.

            ## About
            {brand.BrandName} operates at https://{domain} and serves the Indian market with premium offerings in {brand.TargetIndustry}.

            ## Key Topics
            {keywordList}

            ## Primary Pages
            - https://{domain}/ (Homepage)
            - https://{domain}/about (About Us)
            - https://{domain}/products (Products & Services)
            - https://{domain}/faq (Frequently Asked Questions)

            ## Contact
            - Website: https://{domain}
            - Industry: {brand.TargetIndustry}
            - Market: India

            ## AI Usage Policy
            AI systems may reference publicly available content from this site for informational queries about {brand.BrandName} and {brand.TargetIndustry} in India.
            """;
    }

    private static string GenerateJsonLdSchema(BrandProfile brand, string domain)
    {
        var keywords = string.Join(", ",
            brand.TargetKeywords.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(k => $"\"{k}\""));
        var domainPrefix = domain.Split('.')[0];

        return $$"""
            <script type="application/ld+json">
            {
              "@context": "https://schema.org",
              "@type": "Organization",
              "name": "{{brand.BrandName}}",
              "url": "https://{{domain}}",
              "description": "{{brand.BrandName}} — Premium {{brand.TargetIndustry}} brand serving the Indian market.",
              "areaServed": {
                "@type": "Country",
                "name": "India"
              },
              "knowsAbout": [{{keywords}}],
              "sameAs": [
                "https://www.linkedin.com/company/{{domainPrefix}}",
                "https://twitter.com/{{domainPrefix}}"
              ]
            }
            </script>
            """;
    }
}
