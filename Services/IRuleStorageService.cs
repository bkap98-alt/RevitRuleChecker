using RevitRuleChecker.Models;
using System.Collections.Generic;

namespace RevitRuleChecker.Services
{
    public interface IRuleStorageService
    {
        List<CheckRule> LoadRules();
        void SaveRules(List<CheckRule> rules);
    }
}