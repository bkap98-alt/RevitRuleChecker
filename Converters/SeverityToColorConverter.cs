using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using RevitRuleChecker.Models;

namespace RevitRuleChecker.Converters
{
    public class SeverityToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is SeverityLevel severity)
            {
                return severity switch
                {
                    SeverityLevel.Info => new SolidColorBrush(Colors.LightBlue),
                    SeverityLevel.Warning => new SolidColorBrush(Colors.Orange),
                    SeverityLevel.Error => new SolidColorBrush(Colors.Red),
                    _ => new SolidColorBrush(Colors.Gray)
                };
            }
            return new SolidColorBrush(Colors.Gray);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}