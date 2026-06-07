using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

 
    namespace RevitRuleChecker.Models
    {
        [DataContract]
        public class CheckRule
        {
            [DataMember]
            public Guid Id { get; set; } = Guid.NewGuid();

            [DataMember]
            public string Name { get; set; } = string.Empty;

            [DataMember]
            public string Description { get; set; } = string.Empty;

            [DataMember]
            public bool IsEnabled { get; set; } = true;

            [DataMember]
            public List<BuiltInCategory> TargetCategories { get; set; } = new();

            [DataMember]
            public List<Condition> Conditions { get; set; } = new();

            [DataMember]
            public string ErrorMessage { get; set; } = "Элемент не соответствует условию";

            [DataMember]
            public SeverityLevel Severity { get; set; } = SeverityLevel.Warning;

            [DataMember]
            public DateTime CreatedAt { get; set; } = DateTime.Now;

            [DataMember]
            public DateTime? ModifiedAt { get; set; }
        }

        public enum SeverityLevel
        {
            Info,
            Warning,
            Error
        }

        public enum BuiltInCategory
        {
            OST_Walls,
            OST_Doors,
            OST_Windows,
            OST_Floors,
            OST_Roofs,
            OST_StructuralColumns,
            OST_StructuralFraming,
            OST_MechanicalEquipment,
            OST_LightingFixtures
        }
     
}
