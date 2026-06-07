using System;
using System.Runtime.Serialization;

namespace RevitRuleChecker.Models
{
    [DataContract]
    public class Condition
    {
        [DataMember]
        public string ParameterName { get; set; } = string.Empty;

        [DataMember]
        public OperatorType Operator { get; set; } = OperatorType.Equal;

        [DataMember]
        public string ExpectedValue { get; set; } = string.Empty;

        [DataMember]
        public bool IsCaseSensitive { get; set; } = false;
    }

    public enum OperatorType
    {
        Equal,
        NotEqual,
        GreaterThan,
        LessThan,
        GreaterOrEqual,
        LessOrEqual,
        Contains,
        NotContains,
        StartsWith,
        EndsWith,
        IsEmpty,
        IsNotEmpty
    }
}