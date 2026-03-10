using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Lab_25_RPM
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            SetupDynamicRgbBinding();
        }

        private void BtnTryChangeOneTime_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show($"Состояние: {txtBlockToEnable.IsEnabled}\n",
                            "Привязка", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void SetupDynamicRgbBinding()
        {
            var multiBinding = new MultiBinding();
            multiBinding.Converter = new RgbMultiValueConverter();

            multiBinding.Bindings.Add(new Binding("Value") { ElementName = "sldColorR" });
            multiBinding.Bindings.Add(new Binding("Value") { ElementName = "sldColorG" });
            multiBinding.Bindings.Add(new Binding("Value") { ElementName = "sldColorB" });

            borderDynamicColor.SetBinding(Border.BackgroundProperty, multiBinding);
        }
    }

    public class RgbMultiValueConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values?.Length == 3 &&
                values[0] is double r && values[1] is double g && values[2] is double b)
            {
                byte red = (byte)Math.Clamp(r, 0, 255);
                byte green = (byte)Math.Clamp(g, 0, 255);
                byte blue = (byte)Math.Clamp(b, 0, 255);
                return new SolidColorBrush(Color.FromRgb(red, green, blue));
            }
            return Brushes.White;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}