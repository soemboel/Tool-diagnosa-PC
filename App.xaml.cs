using System.Windows;
using System.Windows.Threading;

namespace ToolDiagnosaPC
{
    public partial class App : Application
    {
        private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            MessageBox.Show(
                "Terjadi kesalahan yang tidak terduga.\n\n" + e.Exception.Message,
                "Diagnosa PC",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            e.Handled = true;
        }
    }
}
