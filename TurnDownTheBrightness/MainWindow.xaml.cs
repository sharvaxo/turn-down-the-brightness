using System.Windows;

namespace TurnDownTheBrightness
{
    public partial class MainWindow : Window
    {
        private OverlayWindow overlay;

        public MainWindow()
        {
            InitializeComponent();

            overlay = new OverlayWindow();
            overlay.Show();
        }

        private void DimSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (overlay != null)
                overlay.SetOpacity(DimSlider.Value);
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            overlay.Close();
            Application.Current.Shutdown();
        }
    }
}
