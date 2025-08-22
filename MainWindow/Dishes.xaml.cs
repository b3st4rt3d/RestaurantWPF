using RestoranWPF.Windows;
using System.Windows;
using System.Windows.Controls;

namespace RestoranWPF.MainWindow
{
    /// <summary>
    /// Логика взаимодействия для Dishes.xaml
    /// </summary>
    public partial class Dishes : Page
    {
        ViewComposition? _composition;
        ViewDish? _selectedDish;
        public Dishes()
        {
            InitializeComponent();
            RefreshList();
        }

        public void RefreshList()
        {
            using (RestoranContext db = new RestoranContext())
            {
                var dishes = db.ViewDishes;
                ListDishes.ItemsSource = dishes.ToList();
                var types = db.DishTypes;
                CBTypes.ItemsSource = types.ToList();
                CBDishType.ItemsSource = types.ToList();

                if(_selectedDish != null)
                {
                    var ingedients = db.ViewCompositions
                        .Where(e => e.DishId == _selectedDish.DishId);
                    ListEngridients.ItemsSource = ingedients.ToList();
                }
            }
        }

        private void ClearTB()
        {
            TBName.Clear();
            TBPrice.Clear();
            TBWeight.Clear();
            CBDishType.SelectedIndex = -1;
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            var searchString = TBSearch.Text;
            using(RestoranContext db = new RestoranContext())
            {
                var dishes = db.ViewDishes
                    .Where(e => e.Name.ToLower().Contains(searchString.ToLower()));
                ListDishes.ItemsSource = dishes.ToList();
                StatusBar.Content = $"Найдено {dishes.Count()} записей.";
            }
        }

        private void BtnClearSearch_Click(object sender, RoutedEventArgs e)
        {
            TBSearch.Clear();
            RefreshList();
            StatusBar.Content = "Очищены фильтры.";
        }

        private void BtnDishTypes_Click(object sender, RoutedEventArgs e)
        {
            DishTypes dishTypes = new DishTypes();
            dishTypes.ShowDialog();
        }

        private void CBTypes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var type = CBTypes.SelectedItem as DishType;
            if (type != null)
            {
                using (RestoranContext db = new RestoranContext())
                {
                    var dishes = db.ViewDishes
                        .Where(e => e.DishTypeId == type.DishTypeId);
                    ListDishes.ItemsSource = dishes.ToList();
                    StatusBar.Content = $"Найдено {dishes.Count()} записей.";
                }
            } 
        }

        private void BtnChange_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedDish != null)
            {
                TBName.Text = _selectedDish.Name;
                TBPrice.Text = _selectedDish.Price.ToString();
                TBWeight.Text = _selectedDish.Weight.ToString();
                SPChangeBtn.Visibility = Visibility.Visible;
                SPMainBtn.Visibility = Visibility.Collapsed;
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_selectedDish != null)
                {
                    if (MessageBox.Show("Подтвердите удаление блюда?",
                        "Удаление блюда",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question) == MessageBoxResult.Yes)
                    {
                        using (RestoranContext db = new RestoranContext())
                        {
                            var dish = db.Dishes
                                .FirstOrDefault(e => e.DishId == _selectedDish.DishId);
                            if (dish != null)
                            {
                                db.Dishes.Remove(dish);
                                db.SaveChanges();
                                RefreshList();
                                StatusBar.Content = $"Удалено блюдо {dish.Name}";
                            }
                        }
                    }
                        
                }
            }
            catch(Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnCreate_Click(object sender, RoutedEventArgs e)
        {           
            try
            {
                var name = TBName.Text.Trim();
                var price = decimal.Parse(TBPrice.Text.Trim());
                var weight = int.Parse(TBWeight.Text.Trim());
                var type = CBDishType.SelectedItem as DishType;
                if (string.IsNullOrEmpty(name)
                    || price < 0
                    || weight < 0
                    || type == null) MessageBox.Show("Заполните все поля корректно.");
                else
                {
                    var newDish = new Dish();
                    newDish.DishId = 0;
                    newDish.Name = name;
                    newDish.Price = price;
                    newDish.Weight = weight;
                    newDish.DishTypeId = type.DishTypeId;
                    using (RestoranContext db = new RestoranContext())
                    {
                        var uniqueDish = db.Dishes
                            .FirstOrDefault(e => e.Name == name);
                        if (uniqueDish == null)
                        {
                            db.Dishes.Add(newDish);
                            db.SaveChanges();
                            RefreshList();
                            ClearTB();
                            StatusBar.Content = $"Блюдо {name} было добавлено";
                        }
                        else MessageBox.Show("Блюдо с таким названием уже существует");
                    }
                }
                
            }
            catch(Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnSaveChange_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var name = TBName.Text.Trim();
                var price = decimal.Parse(TBPrice.Text.Trim());
                var weight = int.Parse(TBWeight.Text.Trim());
                var type = CBDishType.SelectedItem as DishType;
                if (string.IsNullOrEmpty(name)
                    || price < 0
                    || weight < 0
                    || type == null
                    || _selectedDish == null) MessageBox.Show("Заполните все поля корректно.");
                else
                {                   
                    using (RestoranContext db = new RestoranContext())
                    {
                        
                        var changedDish = db.Dishes
                            .FirstOrDefault(e => e.DishId == _selectedDish.DishId);
                        if (changedDish != null)
                        {
                            changedDish.Name = name;
                            changedDish.Price = price;
                            changedDish.Weight = weight;
                            changedDish.DishTypeId = type.DishTypeId;
                            db.SaveChanges();
                            RefreshList();
                            SPMainBtn.Visibility = Visibility.Visible;
                            SPChangeBtn.Visibility = Visibility.Collapsed;
                            ClearTB();
                            StatusBar.Content = $"Блюдо {name} было изменено";
                        }
                        else MessageBox.Show("Ошибка при изменении блюда");
                    }
                }

            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnReturnChange_Click(object sender, RoutedEventArgs e)
        {
            SPMainBtn.Visibility = Visibility.Visible;
            SPChangeBtn.Visibility = Visibility.Collapsed;
            ClearTB();
        }

        private void ListDishes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedDish = ListDishes.SelectedItem as ViewDish;
            SPIngredients.IsEnabled = _selectedDish != null;
            BtnChange.IsEnabled = true;
            BtnDelete.IsEnabled = true;

            using(RestoranContext db = new RestoranContext())
            {
                if (_selectedDish != null)
                {
                    var ingedients = db.ViewCompositions
                        .Where(e => e.DishId == _selectedDish.DishId);
                    ListEngridients.ItemsSource = ingedients.ToList();
                }
            }
        }

        private void BtnAddEngredient_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedDish != null)
            {
                AddIngredients addIngredients = new AddIngredients(_selectedDish);
                addIngredients.ShowDialog();
            }
        }

        private void BtnRemoveEngredient_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_composition != null)
                {
                    using (RestoranContext db = new RestoranContext())
                    {
                        if (MessageBox.Show("Подтвердите удаление типа?",
                        "Удаление типа",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question) == MessageBoxResult.Yes)
                        {
                            var composition = db.Compositions
                                .FirstOrDefault(e => e.CompositionId == _composition.CompositionId);
                            if (composition != null)
                            {
                                db.Compositions.Remove(composition);
                                db.SaveChanges();
                                StatusBar.Content = $"Удален ингредиент {composition.Ingredient} в блюде {composition.Dish}";
                                RefreshList();
                            }
                        }
                    }
                }
                else MessageBox.Show("Выберите ингредиент");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnIngredients_Click(object sender, RoutedEventArgs e)
        {
            Ingredients ingredients = new Ingredients();
            ingredients.ShowDialog();
        }

        private void ListEngridients_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _composition = ListEngridients.SelectedItem as ViewComposition;
            BtnRemoveEngredient.IsEnabled = true;
        }
    }
}
