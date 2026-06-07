using RevitRuleChecker.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Json;

namespace RevitRuleChecker.Services
{
    public class RuleStorageService : IRuleStorageService
    {
        private readonly string _rulesPath;

        public RuleStorageService()
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var appFolder = Path.Combine(appData, "RevitRuleChecker");
            if (!Directory.Exists(appFolder))
                Directory.CreateDirectory(appFolder);
            _rulesPath = Path.Combine(appFolder, "rules.json");
        }

        public List<CheckRule> LoadRules()
        {
            if (!File.Exists(_rulesPath))
                return new List<CheckRule>();

            try
            {
                using var stream = File.OpenRead(_rulesPath);
                var serializer = new DataContractJsonSerializer(typeof(List<CheckRule>));
                return (List<CheckRule>)serializer.ReadObject(stream);
            }
            catch
            {
                return new List<CheckRule>();
            }
        }

        public void SaveRules(List<CheckRule> rules)
        {
            try
            {
                using var stream = File.OpenWrite(_rulesPath);
                var serializer = new DataContractJsonSerializer(typeof(List<CheckRule>));
                serializer.WriteObject(stream, rules);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка сохранения правил: {ex.Message}");
            }
        }
    }
}