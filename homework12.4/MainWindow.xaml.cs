using System.Windows;
using System.Windows.Controls;

namespace homework12._4
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            presenter = new Presenter(this);
        }
        public double FirstNumber
        {
            get
            {
                if (double.TryParse(Op1Text.Text, out double val))
                    return val;
                else
                    MessageBox.Show("Це не є числом");
                return double.NaN;
            }
        }

        public double SecondNumber
        {
            get
            {
                if (double.TryParse(Op2Text.Text, out double val))
                    return val;
                else
                    MessageBox.Show("Це не є числом");
                return double.NaN;
            }
        }

        public void SetResult(string result)
        {
            ResText.Text = result;
        }

        public event EventHandler SumClicked;
        public event EventHandler DiffClicked;
        public event EventHandler ProClicked;
        public event EventHandler DivClicked;


        private Presenter presenter;

        private void SumButton_Click(object sender, RoutedEventArgs e)
        {
            SumClicked?.Invoke(this, EventArgs.Empty);
        }

        private void DiffButton_Click_1(object sender, RoutedEventArgs e)
        {
            DiffClicked?.Invoke(this, EventArgs.Empty);
        }

        private void ProButton_Click_2(object sender, RoutedEventArgs e)
        {
            ProClicked?.Invoke(this, EventArgs.Empty);
        }

        private void DivButton_Click_3(object sender, RoutedEventArgs e)
        {
            DivClicked?.Invoke(this, EventArgs.Empty);
        }



        private void Op1TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void Op2TextBox_TextChanged_1(object sender, TextChangedEventArgs e)
        {

        }


    }
}