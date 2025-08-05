using System.Windows;

namespace Homework12._3
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public event EventHandler StartClicked;
        public event EventHandler StopClicked;
        public event EventHandler ResetClicked;

        private Presenter presenter;

        public MainWindow()
        {
            InitializeComponent();
            presenter = new Presenter(this);
        }

        private void Start_Click(object sender, RoutedEventArgs e)
        {
            StartClicked?.Invoke(this, EventArgs.Empty);
        }

        private void Stop_Click(object sender, RoutedEventArgs e)
        {
            StopClicked?.Invoke(this, EventArgs.Empty);
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            ResetClicked?.Invoke(this, EventArgs.Empty);
        }

        public void UpdateDisplay(string time)
        {
            TimeDisplay.Text = time;
        }
    }
}