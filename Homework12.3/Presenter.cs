using System.Windows.Threading;

namespace Homework12._3
{
    class Presenter
    {
        private readonly Model model;
        private readonly MainWindow view;
        private readonly DispatcherTimer timer;

        public Presenter(MainWindow view)
        {
            this.view = view;
            this.model = new Model();

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;

            this.view.StartClicked += OnStartClicked;
            this.view.StopClicked += OnStopClicked;
            this.view.ResetClicked += OnResetClicked;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            model.Increment();
            view.UpdateDisplay(model.GetTime());
        }

        private void OnStartClicked(object sender, EventArgs e)
        {
            timer.Start();
        }

        private void OnStopClicked(object sender, EventArgs e)
        {
            timer.Stop();
        }

        private void OnResetClicked(object sender, EventArgs e)
        {
            timer.Stop();
            model.Reset();
            view.UpdateDisplay("00:00:00");
        }
    }
}
