using RestoranWPF.MainWindow;
using System.Windows;
using System.Windows.Media;
using System.Linq;

namespace RestoranWPF
{
    /// <summary>
    /// Логика взаимодействия для Autorization.xaml
    /// </summary>
    public partial class Autorization : Window
    {
        public Autorization()
        {
            InitializeComponent();
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            var login = Login.Text.Trim();
            var password = Password.Password.Trim();

            if (string.IsNullOrEmpty(login) )
            {
                Login.BorderBrush = new SolidColorBrush(Colors.Red);
                return;
            }
            if (string.IsNullOrEmpty(password) )
            {
                Password.BorderBrush = new SolidColorBrush(Colors.Red);
                return;
            }

            using (RestoranContext db = new RestoranContext())
            {
                var user = db.Users
                    .FirstOrDefault(e => e.Password == password
                    && e.Login == login);

                if (user != null && user.Access != null)
                {
                    Main main = new Main(user.Access);
                    main.Show();
                    Close();
                }
                else
                {
                    MessageBox.Show("Не правильный логин или пароль.");
                }
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
