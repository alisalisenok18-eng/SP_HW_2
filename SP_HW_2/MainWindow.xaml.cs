using System;
using System.Diagnostics;
using System.Windows;

namespace SP_HW_2
{
    public partial class MainWindow : Window
    {
        private Process? _childProcess;
        private bool _isChildProcessRunning;

        public MainWindow()
        {
            InitializeComponent();
            DisplayCurrentProcessId();
        }

        private void DisplayCurrentProcessId()
        {
            int currentProcessId = Process.GetCurrentProcess().Id;
            ParentProcessIdText.Text = $"ID родительского процесса: {currentProcessId}";
        }

        private void StartChildProcess_Click(object sender, RoutedEventArgs e)
        {
            if (_isChildProcessRunning)
            {
                MessageBox.Show("Дочерний процесс уже запущен!",
                              "Предупреждение",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
                return;
            }

            try
            {
                _childProcess = Process.Start("E:\\S_P\\SP_HW_2\\SP_HW_2_1\\bin\\Debug\\net10.0-windows\\SP_HW_2_1.exe");

                if (_childProcess != null)
                {
                    _isChildProcessRunning = true;

                    ChildProcessIdText.Text = $"ID дочернего процесса: {_childProcess.Id}";

                    _childProcess.EnableRaisingEvents = true;
                    _childProcess.Exited += ChildProcess_Exited;

                    StartChildProcessButton.IsEnabled = false;
                    KillChildProcessButton.IsEnabled = true;

                    MessageBox.Show($"Дочерний процесс запущен.\nID процесса: {_childProcess.Id}",
                                  "Информация",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при запуске дочернего процесса: {ex.Message}",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
                _isChildProcessRunning = false;
            }
        }

        private void KillChildProcess_Click(object sender, RoutedEventArgs e)
        {
            if (_childProcess != null && _isChildProcessRunning)
            {
                try
                {
                    _childProcess.Kill();

                    _childProcess.WaitForExit(3000);

                    _childProcess.Close();
                    _childProcess = null;
                    _isChildProcessRunning = false;

                    StartChildProcessButton.IsEnabled = true;
                    KillChildProcessButton.IsEnabled = false;

                    ChildProcessIdText.Text = "ID дочернего процесса: не запущен";

                    MessageBox.Show("Дочерний процесс завершен",
                                  "Информация",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при завершении дочернего процесса: {ex.Message}",
                                  "Ошибка",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Error);
                }
            }
        }

        private void ChildProcess_Exited(object sender, EventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                if (_isChildProcessRunning)
                {
                    _isChildProcessRunning = false;

                    if (_childProcess != null)
                    {
                        _childProcess.Close();
                        _childProcess = null;
                    }

                    StartChildProcessButton.IsEnabled = true;
                    KillChildProcessButton.IsEnabled = false;

                    ChildProcessIdText.Text = "ID дочернего процесса: не запущен";

                    MessageBox.Show("Дочерний процесс был завершен",
                                  "Информация",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Information);
                }
            });
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            if (_childProcess != null && _isChildProcessRunning)
            {
                try
                {
                    _childProcess.Kill();
                    _childProcess.Close();
                }
                catch { }
            }
            base.OnClosing(e);
        }
    }
}