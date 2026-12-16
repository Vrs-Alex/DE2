using System.Windows;
using System.Windows.Threading;

namespace OrdersApp
{
    public partial class App : Application
    {
        // Если где-то возникла непредвиденная ошибка, показываем её, а приложение не закрывается
        private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            MessageBox.Show(
                "Произошла непредвиденная ошибка. Повторите действие или перезапустите приложение.\n\n" + e.Exception.Message,
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = true;
        }
    }
}
