using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace Prakt10
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer;
        private int colorIndex = 0;
        private Brush[] colors;

        public MainWindow()
        {
            InitializeComponent();
            UpdateTitle();

            colors = new Brush[]
            {
                Brushes.Blue,
                Brushes.Red,
                Brushes.White
            };

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(3);
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            colorIndex = (colorIndex + 1) % colors.Length;
            ColorTextBlock.Background = colors[colorIndex];

            if (colorIndex == 2) 
            {
                ColorTextBlock.Foreground = Brushes.Black;
            }
            else
            {
                ColorTextBlock.Foreground = Brushes.White;
            }
        }

        private void BtnIncrease_Click(object sender, RoutedEventArgs e)
        {
            double newWidth = this.Width + 50;
            double newHeight = this.Height + 50;

            if (newWidth <= 1400 && newHeight <= 1400)
            {
                this.Width = newWidth;
                this.Height = newHeight;
                UpdateTitle();
            }
            else
            {
                MessageBox.Show("Достигнут максимальный размер 1400x1400!",
                              "Предупреждение",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
            }
        }

        private void BtnDecrease_Click(object sender, RoutedEventArgs e)
        {
            double newWidth = this.Width - 50;
            double newHeight = this.Height - 50;

            if (newWidth >= 600 && newHeight >= 600)
            {
                this.Width = newWidth;
                this.Height = newHeight;
                UpdateTitle();
            }
            else
            {
                MessageBox.Show("Достигнут минимальный размер 600x600!",
                              "Предупреждение",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
            }
        }

        private void UpdateTitle()
        {
            this.Title = $"Prakt10 - Текущий размер: {this.Width}x{this.Height}";
        }

        protected override void OnClosed(EventArgs e)
        {
            timer?.Stop();
            base.OnClosed(e);
        }
    }
}