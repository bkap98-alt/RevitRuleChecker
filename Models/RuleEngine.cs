using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using RevitRuleChecker.Models;

namespace RevitRuleChecker.Models
{
    public class RuleEngine
    {
        private readonly Document _doc;

        public RuleEngine(Document doc)
        {
            _doc = doc;
        }

        public CheckResult ExecuteRule(CheckRule rule)
        {
            var result = new CheckResult { Rule = rule };

            // Сбор элементов по категориям
            var elements = new List<Element>();
            var collector = new FilteredElementCollector(_doc);

            foreach (var category in rule.TargetCategories)
            {
                var categoryFilter = new ElementCategoryFilter((BuiltInCategory)category);
                var elementsInCategory = collector
                    .WherePasses(categoryFilter)
                    .WhereElementIsNotElementType()
                    .ToList();
                elements.AddRange(elementsInCategory);
                collector = new FilteredElementCollector(_doc); // Сброс
            }

            result.TotalElementsChecked = elements.Count;

            // Проверка каждого элемента
            foreach (var element in elements)
            {
                if (CheckElement(element, rule))
                    result.PassedElements.Add(element);
                else
                    result.FailedElements.Add(element);
            }

            return result;
        }

        private bool CheckElement(Element element, CheckRule rule)
        {
            foreach (var condition in rule.Conditions)
            {
                var param = element.LookupParameter(condition.ParameterName);
                if (param == null)
                {
                    // Параметр не найден
                    return condition.Operator == OperatorType.IsEmpty;
                }

                string actualValue = GetParameterValueAsString(param);

                if (!EvaluateCondition(actualValue, condition))
                    return false;
            }

            return true;
        }

        private string GetParameterValueAsString(Parameter param)
        {
            switch (param.StorageType)
            {
                case StorageType.Integer:
                    return param.AsInteger().ToString();
                case StorageType.Double:
                    return param.AsDouble().ToString();
                case StorageType.String:
                    return param.AsString() ?? string.Empty;
                case StorageType.ElementId:
                    var element = param.Element;
                    return element?.Name ?? element?.Id.ToString() ?? string.Empty;
                default:
                    return param.AsValueString() ?? string.Empty;
            }
        }

        private bool EvaluateCondition(string actualValue, Condition condition)
        {
            string expected = condition.ExpectedValue;
            if (!condition.IsCaseSensitive)
            {
                actualValue = actualValue.ToLowerInvariant();
                expected = expected.ToLowerInvariant();
            }

            switch (condition.Operator)
            {
                case OperatorType.Equal:
                    return actualValue == expected;
                case OperatorType.NotEqual:
                    return actualValue != expected;
                case OperatorType.GreaterThan:
                    return double.TryParse(actualValue, out double a) &&
                           double.TryParse(expected, out double b) && a > b;
                case OperatorType.LessThan:
                    return double.TryParse(actualValue, out double a2) &&
                           double.TryParse(expected, out double b2) && a2 < b2;
                case OperatorType.GreaterOrEqual:
                    return double.TryParse(actualValue, out double a3) &&
                           double.TryParse(expected, out double b3) && a3 >= b3;
                case OperatorType.LessOrEqual:
                    return double.TryParse(actualValue, out double a4) &&
                           double.TryParse(expected, out double b4) && a4 <= b4;
                case OperatorType.Contains:
                    return actualValue.Contains(expected);
                case OperatorType.NotContains:
                    return !actualValue.Contains(expected);
                case OperatorType.StartsWith:
                    return actualValue.StartsWith(expected);
                case OperatorType.EndsWith:
                    return actualValue.EndsWith(expected);
                case OperatorType.IsEmpty:
                    return string.IsNullOrWhiteSpace(actualValue);
                case OperatorType.IsNotEmpty:
                    return !string.IsNullOrWhiteSpace(actualValue);
                default:
                    return false;
            }
        }
    }
}