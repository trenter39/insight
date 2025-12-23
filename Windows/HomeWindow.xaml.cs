using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Insight.Pages;

namespace Insight.Windows
{
    public partial class HomeWindow : Window
    {
        private int _currentStudentId;
        private bool _isFakeMaximized = false;
        private Rect _restoreBounds;

        private bool _isProgrammatic = false;
        public HomeWindow(int studentId)
        {
            InitializeComponent();
            _currentStudentId = studentId;
            this.Loaded += (s,e) => NavMenu.SelectedIndex = 0;
            this.StateChanged += Window_StateChanged;
        }
        public void NavigateToPage(UserControl newPage, string menuTagToSelect)
        {
            _isProgrammatic = true;
            MainContent.Content = newPage;
            foreach(ListBoxItem item in NavMenu.Items)
            {
                if (item.Content.ToString() == menuTagToSelect)
                {
                    NavMenu.SelectedItem = item;
                    break;
                }
            }
            _isProgrammatic = false;
        }
        public void SilentNavigate(string menuTagToSelect)
        {
            _isProgrammatic = true;
            foreach (ListBoxItem item in NavMenu.Items)
            {
                if (item.Content.ToString() == menuTagToSelect)
                {
                    NavMenu.SelectedItem = item;
                    break;
                }
            }
            _isProgrammatic = false;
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
            if (e.ChangedButton == MouseButton.Left)
            {
                if (e.ClickCount == 2)
                {
                    MaximizeRestoreWindow_Click(sender, e);
                }
                else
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
        private void NavItem_Click(object sender, MouseButtonEventArgs e)
        {
            if (NavMenu.SelectedItem is ListBoxItem item)
            {
                string tag = item.Content.ToString();
                switch (tag)
                {
                    case "Home":
                        MainContent.Content = new HomePage(_currentStudentId);
                        break;
                    case "Profile":
                        MainContent.Content = new ProfilePage(_currentStudentId);
                        break;
                    case "Courses":
                        MainContent.Content = new CoursesPage(_currentStudentId);
                        break;
                    case "Grades":
                        MainContent.Content = new GradesPage(_currentStudentId);
                        break;
                    case "Attendance":
                        MainContent.Content = new AttendancePage(_currentStudentId);
                        break;
                    case "Schedule":
                        MainContent.Content = new SchedulePage(_currentStudentId);
                        break;
                }
            }
        }
        private void NavMenu_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isProgrammatic) return;
            if (MainContent == null) return;
            if (NavMenu.SelectedItem is ListBoxItem item)
            {
                string tag = item.Content.ToString();
                switch (tag)
                {
                    case "Home":
                        MainContent.Content = new HomePage(_currentStudentId);
                        break;
                    case "Profile":
                        MainContent.Content = new ProfilePage(_currentStudentId);
                        break;
                    case "Courses":
                        MainContent.Content = new CoursesPage(_currentStudentId);
                        break;
                    case "Grades":
                        MainContent.Content = new GradesPage(_currentStudentId);
                        break;
                    case "Attendance":
                        MainContent.Content = new AttendancePage(_currentStudentId);
                        break;
                    case "Schedule":
                        MainContent.Content = new SchedulePage(_currentStudentId);
                        break;
                }
            }
        }
    }
}