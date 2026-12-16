using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using OrdersApp.Classes;
using OrdersApp.Models;

namespace OrdersApp.Views
{
    public partial class MainWindow : Window
    {
        OrderRepository orderRepository = new OrderRepository();

        List<Order> allOrders = new List<Order>();    // все заказы из базы
        List<Order> shownOrders = new List<Order>();  // заказы, которые сейчас в таблице
        Customer? filterCustomer = null;              // null - фильтр выключен

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        // Читает данные из базы и показывает все заказы
        private void LoadData()
        {
            try
            {
                List<Customer> customers = orderRepository.GetCustomers();
                allOrders = orderRepository.GetOrders();

                cmbCustomer.ItemsSource = customers;
                filterCustomer = null;
                ShowOrders();
            }
            catch (Exception error)
            {
                MessageBox.Show(
                    "Не удалось загрузить данные из базы.\n\n" +
                    "1. Проверьте, что SQL Server запущен.\n" +
                    "2. Проверьте имя сервера и базы в файле OrderRepository.cs.\n" +
                    "3. Нажмите «Показать все», чтобы повторить загрузку.\n\n" +
                    "Подробности: " + error.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Применяет фильтр и сортировку, обновляет таблицу и итоги
        private void ShowOrders()
        {
            HighlightCells(""); // убираем выделение прошлого поиска

            IEnumerable<Order> orders = allOrders;

            if (filterCustomer != null)
            {
                orders = orders.Where(order => order.CustomerId == filterCustomer.Id);
            }

            if (listBoxSortField.SelectedItem is ListBoxItem sortItem)
            {
                // По какому полю заказа сортировать
                Func<Order, object?> sortField = sortItem.Content switch
                {
                    "Дата заказа" => order => order.OrderDate,
                    "Сумма заказа" => order => order.Total,
                    "Город" => order => order.City,
                    "Телефон" => order => order.Phone,
                    _ => order => order.CustomerName
                };

                if (rbAscending.IsChecked == true)
                {
                    orders = orders.OrderBy(sortField);
                }
                else if (rbDescending.IsChecked == true)
                {
                    orders = orders.OrderByDescending(sortField);
                }
            }

            shownOrders = orders.ToList();
            dgOrders.ItemsSource = shownOrders;

            txtOrdersCount.Text = $"Всего заказов: {shownOrders.Count}";
            txtOrdersSum.Text = $"Общая сумма: {shownOrders.Sum(order => order.Total):F2}";
        }

        private void btnFilter_Click(object sender, RoutedEventArgs e)
        {
            if (cmbCustomer.SelectedItem is not Customer customer)
            {
                MessageBox.Show("Заказчик не выбран. Выберите заказчика из списка и снова нажмите «Фильтровать».",
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            filterCustomer = customer;
            ShowOrders();

            if (shownOrders.Count == 0)
            {
                MessageBox.Show($"У заказчика {customer.Name} нет заказов. Выберите другого заказчика или нажмите «Показать все».",
                    "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnShowAll_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        // Общий обработчик для обоих переключателей
        private void rbSort_Click(object sender, RoutedEventArgs e)
        {
            if (listBoxSortField.SelectedItem == null)
            {
                rbAscending.IsChecked = false;
                rbDescending.IsChecked = false;
                MessageBox.Show("Поле для сортировки не выбрано. Выберите поле в списке, затем порядок сортировки.",
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ShowOrders();
        }

        private void listBoxSortField_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ShowOrders();
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            string searchText = txtBoxSearch.Text.Trim();

            if (searchText == "")
            {
                MessageBox.Show("Строка поиска пуста. Введите текст, например часть названия или телефона, и нажмите «Найти».",
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int foundCount = HighlightCells(searchText);

            if (foundCount == 0)
            {
                MessageBox.Show($"По запросу «{searchText}» ничего не найдено. Измените запрос или нажмите «Показать все», если включён фильтр.",
                    "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void txtBoxSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            HighlightCells(""); // текст изменился, старое выделение уже не подходит
        }

        // Выделяет ячейки, в которых есть searchText, и возвращает их количество.
        // Пустая строка снимает выделение со всех ячеек
        private int HighlightCells(string searchText)
        {
            int foundCount = 0;

            foreach (Order order in shownOrders)
            {
                foreach (DataGridColumn column in dgOrders.Columns)
                {
                    // Внутри каждой ячейки лежит TextBlock с текстом
                    if (column.GetCellContent(order) is TextBlock textBlock && textBlock.Parent is DataGridCell cell)
                    {
                        if (searchText != "" && textBlock.Text.Contains(searchText, StringComparison.OrdinalIgnoreCase))
                        {
                            cell.Background = Brushes.Gold;
                            cell.Foreground = Brushes.Black;
                            foundCount++;
                        }
                        else
                        {
                            // Возвращаем обычный цвет
                            cell.ClearValue(BackgroundProperty);
                            cell.ClearValue(ForegroundProperty);
                        }
                    }
                }
            }

            return foundCount;
        }
    }
}
