using System.Windows;
using System.Windows.Controls;

namespace RestoranWPF.Windows
{
    /// <summary>
    /// Логика взаимодействия для CreateOrder.xaml
    /// </summary>
    public partial class CreateOrder : Window
    {
        ViewOrder? _order;
        public CreateOrder(ViewOrder order)
        {
            InitializeComponent();
            _order = order;
            Refresh();
        }

        private void Refresh()
        {
            try
            {
                using (RestoranContext db = new RestoranContext()) {
                    if (_order != null)
                    {
                        var types = db.DishTypes;
                        CBDishType.ItemsSource = types.ToList();

                        var dishes = db.ViewDishes;
                        ListDishes.ItemsSource = dishes.ToList();

                        var orderDish = db.ViewOrderDishes
                            .Where(e => e.OrderId == _order.OrderId);
                        ListInOrder.ItemsSource = orderDish.ToList();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string search = TBSearch.Text;
                using(RestoranContext db = new RestoranContext())
                {
                    var dishes = db.ViewDishes
                        .Where(e => e.Name.ToLower().Contains(search.ToLower()));
                    ListDishes.ItemsSource = dishes.ToList();
                }
            }
            catch(Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            Refresh();
            TBSearch.Clear();
            CBDishType.SelectedIndex = -1;
        }

        private void CBDishType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                var type = CBDishType.SelectedItem as DishType;
                if (type != null)
                {
                    using (RestoranContext db = new RestoranContext())
                    {
                        var dishes = db.ViewDishes
                            .Where(e => e.DishTypeId == type.DishTypeId);
                        ListDishes.ItemsSource = dishes.ToList();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnReturnChange_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void ListDishes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                var selectedDish = ListDishes.SelectedItem as ViewDish;
                if (selectedDish != null && _order != null)
                {
                    using(RestoranContext db = new RestoranContext())
                    {
                        var unique = db.OrderDishes
                            .FirstOrDefault(e => e.DishId == selectedDish.DishId
                            && e.OrderId == _order.OrderId);

                        if(unique != null)
                        {
                            unique.Count = unique.Count + 1;
                        }
                        else
                        {
                            OrderDish orderDish = new OrderDish {
                                OrderDishId = 0,
                                DishId = selectedDish.DishId,
                                OrderId = _order.OrderId,
                                Count = 1
                            };
                            db.OrderDishes.Add(orderDish);
                        }
                        db.SaveChanges();
                        Refresh();
                        CalculateTotal();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void ListInOrder_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                var selectedOrderdish = ListInOrder.SelectedItem as ViewOrderDish;
                if(selectedOrderdish != null)
                {
                    using(RestoranContext db = new RestoranContext())
                    {
                        if (_order != null)
                        {
                            var orderDish = db.OrderDishes
                            .FirstOrDefault(e => e.DishId == selectedOrderdish.DishId
                            && e.OrderId == _order.OrderId);
                            if (orderDish != null)
                            {
                                if (selectedOrderdish.Count == 1)
                                {
                                    db.OrderDishes.Remove(orderDish);
                                }
                                else
                                {
                                    orderDish.Count = orderDish.Count - 1;
                                }
                                db.SaveChanges();
                                Refresh();
                                CalculateTotal();
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void CalculateTotal()
        {
            try
            {
                using(RestoranContext db = new RestoranContext())
                {
                    if (_order != null)
                    {
                        var orderDish = db.ViewOrderDishes
                            .Where(e => e.OrderId == _order.OrderId);

                        var order = db.Orders
                            .FirstOrDefault(e => e.OrderId == _order.OrderId);

                        if(order != null)
                        {
                            decimal total = 0;
                            decimal disc = 0.8m;
                            foreach (var item in orderDish)
                            {
                                total += item.Count * item.Price;
                            }
                            var now = DateTime.Now;
                            if (now.Hour < 20 || now.Hour >= 19) order.Total = total * disc;
                            else order.Total = total;
                            db.SaveChanges();
                        }
                    }    
                }
            }
            catch(Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}
