using System;
using System.Diagnostics;
using System.Windows;

namespace SP_HW_2_1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DisplayProcessId();
        }

        private void DisplayProcessId()
        {
            try
            {
                int currentProcessId = Process.GetCurrentProcess().Id;
                ProcessIdText.Text = $"ID дочернего процесса: {currentProcessId}";

                ProcessNameText.Text = $"Имя процесса: {Process.GetCurrentProcess().ProcessName}";

                var startTime = Process.GetCurrentProcess().StartTime;
                StartTimeText.Text = $"Время запуска: {startTime:dd.MM.yyyy HH:mm:ss}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при получении информации о процессе: {ex.Message}",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            DisplayProcessId();
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
        }
    }
}