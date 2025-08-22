using System.Windows;

namespace RestoranWPF.Windows
{
    /// <summary>
    /// Логика взаимодействия для CreateDelivery.xaml
    /// </summary>
    public partial class CreateDelivery : Window
    {
        int? _orderID;
        public CreateDelivery(int? orderID)
        {
            InitializeComponent();
            _orderID = orderID;

            using(RestoranContext db = new RestoranContext())
            {
                var areas = db.Areas;
                CBArea.ItemsSource = areas.ToList();
            }
        }

        private void BtnReturn_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var city = TBCity.Text.Trim();
                var street = TBStreet.Text.Trim();
                var home = TBHome.Text.Trim();
                var area = CBArea.SelectedItem as Area;
                if (string.IsNullOrEmpty(city)
                    || string.IsNullOrEmpty(street)
                    || string.IsNullOrEmpty(home)
                    || area == null) MessageBox.Show("Заполните все поля корректно");
                else
                {
                    using (RestoranContext db = new RestoranContext())
                    {
                        Delivery delivery = new Delivery {
                            DeliveryId = 0,
                            OrderId = _orderID,
                            AreaId = area.AreaId,
                            City = city,
                            Street = street,
                            Home = home
                        };
                        db.Deliveries.Add(delivery);
                        db.SaveChanges();
                        Close();
                    }
                }                
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            SPStart.Visibility = Visibility.Collapsed;
            SPMain.Visibility = Visibility.Visible;
        }

        private void CBArea_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            var area = CBArea.SelectedItem as Area;
            TBPrice.Text = area.Price.ToString() + " Руб.";
        }
    }
}
