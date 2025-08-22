using System.Data;
using System.Windows;
using System.Windows.Controls;

namespace RestoranWPF.MainWindow
{
    /// <summary>
    /// Логика взаимодействия для Users.xaml
    /// </summary>
    public partial class Users : Page
    {
        User? _selectedUser;
        public Users()
        {
            InitializeComponent();
            Refresh();
        }

        private void Refresh()
        {
            try
            {
                using(RestoranContext db = new RestoranContext())
                {
                    var users = db.Users;
                    ListUsers.ItemsSource = users.ToList();
                }
            }
            catch(Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void ClearTB()
        {
            TBLogin.Clear();
            TBPassword.Clear();
            CBAccess.SelectedIndex = -1;
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            var searchString = TBSearch.Text;
            using (RestoranContext db = new RestoranContext())
            {
                var users = db.Users
                    .Where(e => e.Login.ToLower().Contains(searchString.ToLower()));
                ListUsers.ItemsSource = users.ToList();
                StatusBar.Content = $"Найдено {users.Count()} записей.";
            }
        }

        private void BtnClearSearch_Click(object sender, RoutedEventArgs e)
        {
            TBSearch.Clear();
            Refresh();
            StatusBar.Content = "Очищены фильтры.";
        }      

        private void CBAccessFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var access = CBAccessFilter.SelectedItem as TextBlock;
            if (access != null)
            {
                using (RestoranContext db = new RestoranContext())
                {
                    var users = db.Users
                        .Where(e => e.Access.ToLower().Contains(access.Text.ToLower()));
                    ListUsers.ItemsSource = users.ToList();
                    StatusBar.Content = $"Найдено {users.Count()} записей.";
                }
            }
        }

        private void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var login = TBLogin.Text.Trim();
                var password = TBPassword.Text.Trim();
                var access = CBAccess.SelectedItem as TextBlock;
                if (string.IsNullOrEmpty(login)
                    || string.IsNullOrEmpty(password)
                    || access == null) MessageBox.Show("Заполните все поля");
                else
                {
                    User newUser = new User {
                        Login = login,
                        Password = password,
                        Access = access.Text,
                        UserId = 0
                    };
                    using(RestoranContext db = new RestoranContext())
                    {
                        var unique = db.Users
                            .FirstOrDefault(e => e.Login == login);
                        if (unique != null)
                        {
                            MessageBox.Show("Пользователь с таким логином уже существует");
                            return;
                        }
                        db.Users.Add(newUser);
                        db.SaveChanges();
                        Refresh();
                        ClearTB();
                        StatusBar.Content = $"Добавлен пользователь {login}";
                    }
                }
            }
            catch(Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnChange_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedUser != null)
            {
                TBPassword.Text = _selectedUser.Password;
                TBLogin.Text = _selectedUser.Login;
                SPChangeBtn.Visibility = Visibility.Visible;
                SPMainBtn.Visibility = Visibility.Collapsed;
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_selectedUser != null)
                {
                    if (MessageBox.Show("Подтвердите удаление пользователя?",
                        "Удаление пользователя",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question) == MessageBoxResult.Yes)
                    {
                        using (RestoranContext db = new RestoranContext())
                        {
                            var user = db.Users
                                .FirstOrDefault(e => e.UserId == _selectedUser.UserId);
                            if (user != null)
                            {
                                db.Users.Remove(user);
                                db.SaveChanges();
                                Refresh();
                                StatusBar.Content = $"Удален пользователь {user.Login}";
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
                var login = TBLogin.Text.Trim();
                var password = TBPassword.Text.Trim();
                var access = CBAccess.SelectedItem as TextBlock;
                if (string.IsNullOrEmpty(login)
                    || string.IsNullOrEmpty(password)
                    || access == null
                    || _selectedUser == null) MessageBox.Show("Заполните все поля");
                else
                {                  
                    using (RestoranContext db = new RestoranContext())
                    {
                        var user = db.Users
                            .FirstOrDefault(e => e.UserId == _selectedUser.UserId);
                        if(user != null)
                        {
                            user.Password = password;
                            user.Login = login;
                            user.Access = access.Text.Trim();
                            db.SaveChanges();
                            Refresh();
                            CompleteChange();
                            StatusBar.Content = $"Изменен пользователь {login}";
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

        private void ListUsers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedUser = ListUsers.SelectedItem as User;
            BtnChange.IsEnabled = true;
            BtnDelete.IsEnabled = true;
        }
    }
}
