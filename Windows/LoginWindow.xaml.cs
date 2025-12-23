using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Insight.Services;

namespace Insight.Windows
{
    public partial class LoginWindow : Window
    {
        private readonly AuthRepository _authRepository;
        private bool _isFakeMaximized = false;
        private Rect _restoreBounds;
        public LoginWindow()
        {
            InitializeComponent();
            _authRepository = new AuthRepository();
            this.StateChanged += Window_StateChanged;
        }
        private void Window_StateChanged(object sender, EventArgs e)
        {
            if (this.WindowState == WindowState.Maximized && !_isFakeMaximized)
            {
                this.WindowState = WindowState.Normal;

                MaximizeRestoreWindow_Click(null, null);
            }
        }
        private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if(e.ChangedButton == MouseButton.Left)
            {
                if(e.ClickCount == 2)
                {
                    MaximizeRestoreWindow_Click(sender, e);
                } else
                {
                    this.DragMove();
                }
            }
        }
        private void MinimizeWindow_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }
        private void MaximizeRestoreWindow_Click(object sender, RoutedEventArgs e)
        {
            if (_isFakeMaximized)
            {
                this.WindowState = WindowState.Normal;
                this.Left = _restoreBounds.Left;
                this.Top = _restoreBounds.Top;
                this.Width = _restoreBounds.Width;
                this.Height = _restoreBounds.Height;
                _isFakeMaximized = false;
                MaximizeIcon.Data = Geometry.Parse("M 0 0 H 12 V 12 H 0 Z");
            }
            else
            {
                _restoreBounds = new Rect(this.Left, this.Top, this.Width, this.Height);
                var area = SystemParameters.WorkArea;
                this.Left = area.Left;
                this.Top = area.Top;
                this.Width = area.Width;
                this.Height = area.Height;
                _isFakeMaximized = true;
                MaximizeIcon.Data = Geometry.Parse("M 0 0 H 12 V 12 H 0 Z");
            }
        }
        private void CloseWindow_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameBox.Text;
            string password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter both username and password.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var authResult = _authRepository.Authenticate(username, password);

            if (authResult.IsSuccess)
            {
                HomeWindow homeWindow = new HomeWindow(authResult.StudentId.Value);
                homeWindow.Show();

                this.Close();
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}