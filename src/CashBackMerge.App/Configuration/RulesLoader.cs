using System.Text.Json;
using System.Text.Json.Serialization;
using CashBackMerge.App.Configuration.DTO;

namespace CashBackMerge.App.Configuration;

public class RulesLoader
{
    public CampaignRules Load(string path)
    {
        var json = File.ReadAllText(path);

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true, NumberHandling = JsonNumberHandling.AllowReadingFromString };
        var rules = JsonSerializer.Deserialize<CampaignRules>(json, options);
        return rules ?? throw new InvalidOperationException();

    }
}