using System;
using System.Globalization;
using System.Windows.Data;

namespace ImageLearning.UI.Converters   // đổi theo namespace của mày
{
    public class HalfWidthConverter : IValueConverter
    {
        public object Convert(object value, Type targetType,
                              object parameter, CultureInfo culture)
        {
            if (value is double width && width > 0)
            {
                return width / 2 - 10; // trừ margin/padding
            }

            return value;
        }

        public object ConvertBack(object value, Type targetType,
                                  object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}