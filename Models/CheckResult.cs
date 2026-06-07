using System.Collections.Generic;
using System.Xml.Linq;
using Autodesk.Revit.DB;

namespace RevitRuleChecker.Models
{
    public class CheckResult
    {
        public CheckRule Rule { get; set; }
        public List<Element> FailedElements { get; set; } = new();
        public List<Element> PassedElements { get; set; } = new();
        public int TotalElementsChecked { get; set; }
        public int FailedCount => FailedElements.Count;
        public int PassedCount => PassedElements.Count;
        public double PassPercentage => TotalElementsChecked > 0
            ? (double)PassedCount / TotalElementsChecked * 100
            : 0;
        public DateTime CheckedAt { get; set; } = DateTime.Now;
    }
}