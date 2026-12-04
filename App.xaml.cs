using Insight.Windows;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace Insight
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            const string connectionStringVariable = "INSIGHT_DB_CONNECTION_STRING";
            var environmentFilePath = Path.Combine(Environment.CurrentDirectory, ".env");

            if (File.Exists(environmentFilePath))
            {
                DotNetEnv.Env.NoClobber().Load(environmentFilePath);
            }

            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(connectionStringVariable)))
            {
                MessageBox.Show(
                    $"Create a .env file from .env.example and set {connectionStringVariable}, or set it in the process environment.",
                    "Database configuration required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                Shutdown(-1);
                return;
            }

            base.OnStartup(e);
        }
    }

    public class IconDefaultConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var paths = value?.ToString().Split('|');
            if (paths == null || paths.Length == 0) return null;
            var relativePath = paths[0];
            return new BitmapImage(new Uri($"/{relativePath}", UriKind.Relative));
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => null;
    }

    public class IconHoverConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var paths = value.ToString().Split('|');
            return paths[1];
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => null;
    }

    public class IconSelectedConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var paths = value.ToString().Split('|');
            return paths[1];
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => null;
    }
}
