using System.Windows;

namespace RestoranWPF.Windows
{
    /// <summary>
    /// Логика взаимодействия для Ingredients.xaml
    /// </summary>
    public partial class Ingredients : Window
    {
        public Ingredients()
        {
            InitializeComponent();
            RefreshList();
        }

        private void RefreshList()
        {
            try
            {
                using (RestoranContext db = new RestoranContext())
                {
                    var ing = db.Ingredients;
                    ListTypes.ItemsSource = ing.ToList();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(TBName.Text)
                    || string.IsNullOrEmpty(TBPrice.Text))
                {
                    MessageBox.Show("Пожалуйста, заполните все поля.");
                    return;
                }
                else
                {
                    string name = TBName.Text;
                    decimal price = decimal.Parse(TBPrice.Text);
                    Ingredient ing = new Ingredient()
                    {
                        Name = name,
                        Price = price,
                        Weight = 0,
                        IngredientId = 0
                    };
                    using (RestoranContext db = new RestoranContext())
                    {
                        db.Ingredients.Add(ing);
                        db.SaveChanges();
                        RefreshList();
                        TBName.Text = string.Empty;
                        TBPrice.Text = string.Empty;
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selectedIng = ListTypes.SelectedItem as Ingredient;
                if (selectedIng != null)
                {
                    if (MessageBox.Show("Если вы удалите ингредиент, его нельзя будет восстановить. Удалить ингредиент?",
                    "Удаление ингредиента",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question) == MessageBoxResult.Yes)
                    {
                        using (RestoranContext db = new RestoranContext())
                        {
                            var ing = db.Ingredients
                                .FirstOrDefault(p => p.IngredientId == selectedIng.IngredientId);
                            if (ing != null)
                            {
                                db.Ingredients.Remove(ing);
                                db.SaveChanges();
                                RefreshList();
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Выберите ингредиент");
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnChange_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selectedIng = ListTypes.SelectedItem as Ingredient;
                if (selectedIng != null)
                {
                    ListTypes.IsEnabled = false;
                    BtnSave.Visibility = Visibility.Visible;
                    BtnReturn.Visibility = Visibility.Visible;
                    BtnDelete.Visibility = Visibility.Collapsed;
                    BtnCreate.Visibility = Visibility.Collapsed;
                    BtnChange.Visibility = Visibility.Collapsed;
                    TBName.Text = selectedIng?.Name;
                    TBPrice.Text = selectedIng?.Price.ToString();
                }
                else
                {
                    MessageBox.Show("Выберите ингредиент");
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ListTypes.SelectedItem != null)
                {
                    if (!string.IsNullOrEmpty(TBName.Text))
                    {
                        var selectedIng = ListTypes.SelectedItem as Ingredient;
                        using (RestoranContext db = new RestoranContext())
                        {
                            var ing = db.Ingredients
                                .FirstOrDefault(p => p.IngredientId == selectedIng.IngredientId);
                            if (ing != null)
                            {
                                ing.Name = TBName.Text;
                                ing.Price = decimal.Parse(TBPrice.Text);
                                db.SaveChanges();
                                RefreshList();
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Пожалуйста, заполните все поля.");
                        return;
                    }
                    CompleteChange();
                }
                else
                {
                    MessageBox.Show("Выберите тип");
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void CompleteChange()
        {
            ListTypes.IsEnabled = true;
            BtnSave.Visibility = Visibility.Collapsed;
            BtnReturn.Visibility = Visibility.Collapsed;
            BtnDelete.Visibility = Visibility.Visible;
            BtnCreate.Visibility = Visibility.Visible;
            BtnChange.Visibility = Visibility.Visible;
            TBName.Text = string.Empty;
            TBPrice.Text = string.Empty;
        }

        private void BtnReturn_Click(object sender, RoutedEventArgs e)
        {
            CompleteChange();
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (RestoranContext db = new RestoranContext())
                {
                    var ings = db.Ingredients
                        .Where(e => e.Name.ToLower().Contains(TBSearch.Text.ToLower()));
                    ListTypes.ItemsSource = ings.ToList();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            RefreshList();
            TBSearch.Text = string.Empty;
        }
    }
}
