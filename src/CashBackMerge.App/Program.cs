using CashBackMerge.App.Configuration;
using CashBackMerge.App.Service;
using CashBackMerge.App.UI;

var loader = new RulesLoader();
var rules = loader.Load("Configuration/CampaignRules.json");
var config = new CampaignConfig(rules.MovesLimit, rules.SpawnRules, rules.RewardRules, rules.MaxRewardCashback, rules.MaxRewardAllowedRate);
var gameRunner = new GameRunner();
var gameSession = gameRunner.StartGame(config);
BoardDisplay.Display(gameSession.Board);