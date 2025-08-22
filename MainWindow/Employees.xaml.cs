using RestoranWPF.Windows;
using System.Windows;
using System.Windows.Controls;

namespace RestoranWPF.MainWindow
{
    /// <summary>
    /// Логика взаимодействия для Employees.xaml
    /// </summary>
    public partial class Employees : Page
    {
        ViewEmployee? _selectedEmployee;
        public Employees()
        {
            InitializeComponent();
            Refresh();
        }

        private void Refresh()
        {
            try
            {
                using (RestoranContext db = new RestoranContext())
                {
                    var empls = db.ViewEmployees;
                    ListEmployees.ItemsSource = empls.ToList();
                    var positions = db.Positions;
                    CBPosition.ItemsSource = positions.ToList();
                    CBPositionFilter.ItemsSource = positions.ToList();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void ClearTB()
        {
            TBFirstName.Clear();
            TBLastName.Clear();
            CBPosition.SelectedIndex = -1;
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            var searchString = TBSearch.Text;
            using (RestoranContext db = new RestoranContext())
            {
                var empls = db.ViewEmployees
                    .Where(e => e.FirstName.ToLower().Contains(searchString.ToLower())
                    || e.LastName.ToLower().Contains(searchString.ToLower()));
                ListEmployees.ItemsSource = empls.ToList();
                StatusBar.Content = $"Найдено {empls.Count()} записей.";
            }
        }

        private void BtnClearSearch_Click(object sender, RoutedEventArgs e)
        {
            TBSearch.Clear();
            Refresh();
            StatusBar.Content = "Очищены фильтры.";
        }

        private void CBPositionFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var position = CBPositionFilter.SelectedItem as Position;
            if (position != null)
            {
                using (RestoranContext db = new RestoranContext())
                {
                    var empls = db.ViewEmployees
                        .Where(e => e.PositionId == position.PositionId);
                    ListEmployees.ItemsSource = empls.ToList();
                    StatusBar.Content = $"Найдено {empls.Count()} записей.";
                }
            }
        }

        private void ListUsers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedEmployee = ListEmployees.SelectedItem as ViewEmployee;
            BtnChange.IsEnabled = true;
            BtnDelete.IsEnabled = true;
        }

        private void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var firstName = TBFirstName.Text.Trim();
                var lastName = TBLastName.Text.Trim();
                var position = CBPosition.SelectedItem as Position;
                if (string.IsNullOrEmpty(firstName)
                    || string.IsNullOrEmpty(lastName)
                    || position == null) MessageBox.Show("Заполните все поля");
                else
                {
                    Employee newEmployee = new Employee
                    {
                        FirstName = firstName,
                        LastName = lastName,
                        PositionId = position.PositionId,
                        EmployeeId = 0
                    };
                    using (RestoranContext db = new RestoranContext())
                    {
                        var unique = db.Employees
                            .FirstOrDefault(e => e.FirstName.Contains(firstName)
                            && e.LastName.Contains(lastName)
                            && e.PositionId == position.PositionId);
                        if (unique != null)
                        {
                            MessageBox.Show("Сотрудник с таким именнем, фамилией и должностью уже существует");
                            return;
                        }
                        db.Employees.Add(newEmployee);
                        db.SaveChanges();
                        Refresh();
                        ClearTB();
                        StatusBar.Content = $"Добавлен сотрудник {firstName} {lastName}";
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnChange_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedEmployee != null)
            {
                TBFirstName.Text = _selectedEmployee.FirstName;
                TBLastName.Text = _selectedEmployee.LastName;
                SPChangeBtn.Visibility = Visibility.Visible;
                SPMainBtn.Visibility = Visibility.Collapsed;
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_selectedEmployee != null)
                {
                    if (MessageBox.Show("Подтвердите удаление сотрудника?",
                        "Удаление сотрудника",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question) == MessageBoxResult.Yes)
                    {
                        using (RestoranContext db = new RestoranContext())
                        {
                            var employee = db.Employees
                                .FirstOrDefault(e => e.EmployeeId == _selectedEmployee.EmployeeId);
                            if (employee != null)
                            {
                                db.Employees.Remove(employee);
                                db.SaveChanges();
                                Refresh();
                                StatusBar.Content = $"Удален сотрудник {employee.FirstName} {employee.LastName}";
                            }
                        }
                    }

                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnSaveChange_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var firstName = TBFirstName.Text.Trim();
                var lastName = TBLastName.Text.Trim();
                var position = CBPosition.SelectedItem as Position;
                if (string.IsNullOrEmpty(firstName)
                    || string.IsNullOrEmpty(lastName)
                    || position == null
                    || _selectedEmployee == null) MessageBox.Show("Заполните все поля");
                else
                {
                    using (RestoranContext db = new RestoranContext())
                    {
                        var employee = db.Employees
                            .FirstOrDefault(e => e.EmployeeId == _selectedEmployee.EmployeeId);
                        if (employee != null)
                        {
                            employee.LastName = firstName;
                            employee.LastName = lastName;
                            employee.PositionId = position.PositionId;
                            db.SaveChanges();
                            Refresh();
                            CompleteChange();
                            StatusBar.Content = $"Изменен сотрудник {firstName} {lastName}";
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        private void CompleteChange()
        {
            SPMainBtn.Visibility = Visibility.Visible;
            SPChangeBtn.Visibility = Visibility.Collapsed;
            ClearTB();
        }

        private void BtnReturnChange_Click(object sender, RoutedEventArgs e)
        {
            CompleteChange();
        }

        private void BtnPositions_Click(object sender, RoutedEventArgs e)
        {
            Positions positions = new Positions();
            positions.ShowDialog();
        }
    }
}
