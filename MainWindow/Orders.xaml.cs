using RestoranWPF.Windows;
using System.Windows;
using System.Windows.Controls;

namespace RestoranWPF.MainWindow
{
    /// <summary>
    /// Логика взаимодействия для Orders.xaml
    /// </summary>
    public partial class Orders : Page
    {
        ViewOrder? _selectedOrder;
        bool showClosed = false;
        public Orders(string access)
        {
            InitializeComponent();
            Refresh();
            if (access.Trim() == "cook")
            {
                BtnCreateOrder.Visibility = Visibility.Collapsed;
                BtnChangeOrder.Visibility = Visibility.Collapsed;
                BtnDeleteOrder.Visibility = Visibility.Collapsed;
                BtnShowClosed.Visibility = Visibility.Collapsed;

            }
            else if(access.Trim() == "cashier")
            {
                BtnAcceptOrder.Visibility = Visibility.Collapsed;
                BtnCompleteOrder.Visibility = Visibility.Collapsed;
            }
        }

        private void Refresh()
        {
            try
            {
                using(RestoranContext db = new RestoranContext())
                {
                    if (showClosed)
                    {
                        var orders = db.ViewOrders;
                        ListOrders.ItemsSource = orders.ToList();
                    }
                    else
                    {
                        var orders = db.ViewOrders
                            .Where(e => e.StateId != 3);
                        ListOrders.ItemsSource = orders.ToList();
                    }
                }
            }
            catch(Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnCreateOrder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using(RestoranContext db = new RestoranContext())
                {                   
                    var now = DateTime.Now;
                    if (now.Hour < 8 || now.Hour > 20)
                    {
                        MessageBox.Show("Ресторан работает с 8:00 до 20:00");
                        return;
                    }
                    Order newOrder = new Order { 
                        OrderId = 1,
                        Date = new DateOnly(now.Year, now.Month, now.Day),
                        Total = 0,
                    };
                    db.Orders.Add(newOrder);
                    db.SaveChanges();
                    Refresh();
                    StatusBar.Content = $"Создан новый заказ";
                    var maxOrderID = db.Orders.Max(p => p.OrderId);
                    CreateDelivery createDelivery = new CreateDelivery(maxOrderID);
                    createDelivery.ShowDialog();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnChangeOrder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_selectedOrder != null)
                {
                    CreateOrder createOrder = new CreateOrder(_selectedOrder);
                    StatusBar.Content = $"Изменен заказ №{_selectedOrder.OrderId}";
                    createOrder.ShowDialog();
                    Refresh();
                }                 
            }
            catch(Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnDeleteOrder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_selectedOrder != null)
                {
                    using(RestoranContext db = new RestoranContext())
                    {
                        if (MessageBox.Show("Подтвердите удаление блюда?",
                        "Удаление блюда",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question) == MessageBoxResult.Yes)
                        {
                            var order = db.Orders
                            .FirstOrDefault(e => e.OrderId == _selectedOrder.OrderId);
                            if (order != null)
                            {
                                db.Orders.Remove(order);
                                db.SaveChanges();
                                Refresh();
                                StatusBar.Content = $"удален заказ №{order.OrderId}";
                            }
                        }                            
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnAcceptOrder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ChangeState(1);
                Refresh();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnCompleteOrder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ChangeState(2);
                Refresh();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnCloseOrder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ChangeState(3);
                Refresh();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnShowClosed_Click(object sender, RoutedEventArgs e)
        {
            showClosed = true;
            Refresh();
            BtnShowClosed.Visibility = Visibility.Collapsed;
            BtnHideClosed.Visibility = Visibility.Visible;
        }

        private void BtnHideClosed_Click(object sender, RoutedEventArgs e)
        {
            showClosed = false;
            Refresh();
            BtnShowClosed.Visibility = Visibility.Visible;
            BtnHideClosed.Visibility = Visibility.Collapsed;
        }

        private void ListOrders_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SPDelivery.Visibility = Visibility.Collapsed;
            _selectedOrder = ListOrders.SelectedItem as ViewOrder;
            if (_selectedOrder != null)
            {
                int deliveryPrice = 0;
                using (RestoranContext db = new RestoranContext())
                {
                    var dishes = db.ViewOrderDishes
                        .Where(e => e.OrderId == _selectedOrder.OrderId);
                    ListDishes.ItemsSource = dishes.ToList();

                    var deliveryOrder = db.Deliveries
                        .FirstOrDefault(p => p.OrderId == _selectedOrder.OrderId);
                    if (deliveryOrder != null) 
                    {
                        var area = db.Areas
                            .FirstOrDefault(p => p.AreaId == deliveryOrder.AreaId);
                        if (area.Price != null)
                        {
                            deliveryPrice = (int)area.Price;
                        }
                        SPDelivery.Visibility = Visibility.Visible;
                        TBDelivery.Text = $"{deliveryOrder.City.Trim()}, {deliveryOrder.Street.Trim()}, {deliveryOrder.Home.Trim()}, {area.Area1}.";
                    }
                }
                TBOrderDate.Text = _selectedOrder.Date.ToString();
                TBOrderID.Text = _selectedOrder.OrderId.ToString();
                TBOrderState.Text = _selectedOrder.State.ToString();
                TBDeliveyPrice.Text = deliveryPrice.ToString() + " Руб.";
                TBOrderTotal.Text = (_selectedOrder.Total + deliveryPrice).ToString() + " Руб.";

               
                BtnChangeOrder.IsEnabled = true;                                
                BtnDeleteOrder.IsEnabled = true;

                BtnAcceptOrder.IsEnabled = false;
                BtnCompleteOrder.IsEnabled = false;
                BtnCloseOrder.IsEnabled = false;

                if (_selectedOrder.StateId == 0) BtnAcceptOrder.IsEnabled = true;
                else if(_selectedOrder.StateId == 1) BtnCompleteOrder.IsEnabled = true;
                else if(_selectedOrder.StateId == 2) BtnCloseOrder.IsEnabled = true;
            }
        }

        private void ChangeState(int stateId)
        {
            if (_selectedOrder != null)
            {
                using (RestoranContext db = new RestoranContext())
                {
                    var order = db.Orders
                        .FirstOrDefault(e => e.OrderId == _selectedOrder.OrderId);
                    if (order != null)
                    {
                        order.StateId = stateId;                       
                        db.SaveChanges();
                        Refresh();
                        StatusBar.Content = $"Изменен статус заказа #{order.OrderId}";
                    }
                }
            }
        }
    }
}
