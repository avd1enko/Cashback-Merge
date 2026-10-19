using CashBackMerge.App.Configuration;
using CashBackMerge.App.Service;
using CashBackMerge.App.Simulation;
using CashBackMerge.App.Simulation.Strategies;
using CashBackMerge.App.UI;

var loader = new RulesLoader();
var rules = loader.Load("Configuration/CampaignRules.json");

var config = new CampaignConfig(rules.MovesLimit, rules.SpawnRules, rules.RewardRules, rules.MaxRewardCashback, rules.MaxRewardAllowedRate);

// parse from console later
int players = 1000;
int seed = 8;
var strategy = new RandomStrategy(new Random(seed));

var batchSimulation = new BatchSimulation(strategy, config, seed);
var simulationResults = batchSimulation.RunSimulation(players);

var simulationStats = new SimulationStats(config, simulationResults);
var simulationReport = simulationStats.CreateSimulationReport(seed, strategy.Name);


