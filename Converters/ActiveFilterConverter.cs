using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI;
using System;

namespace ViVe_3.Converters
{
    public class ActiveFilterConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is bool isActive && isActive)
            {
                if (App.Current.Resources.TryGetValue("AccentFillColorDefaultBrush", out var accent))
                {
                    return accent;
                }
                return new SolidColorBrush(Colors.RoyalBlue);
            }
            
            if (App.Current.Resources.TryGetValue("TextFillColorPrimaryBrush", out var primary))
            {
                return primary;
            }
            return new SolidColorBrush(Colors.Gray);
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}
