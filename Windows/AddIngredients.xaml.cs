using System.Windows;
using System.Windows.Controls;

namespace RestoranWPF.Windows
{
    /// <summary>
    /// Логика взаимодействия для AddIngredients.xaml
    /// </summary>
    public partial class AddIngredients : Window
    {
        ViewDish? _dish;
        public AddIngredients(ViewDish dish)
        {
            InitializeComponent();
            _dish = dish;
            Refresh();
        }
        private void Refresh()
        {
            try
            {
                using (RestoranContext db = new RestoranContext())
                {
                    var ings = db.Ingredients;
                    ListIngredients.ItemsSource = ings.ToList();
                    if (_dish != null)
                    {
                        var ingsInDish = db.ViewCompositions
                            .Where(e => e.DishId == _dish.DishId);
                        ListIngredientsInDish.ItemsSource = ingsInDish.ToList();
                    }
                }
            }
            catch(Exception ex) { MessageBox.Show(ex.Message); }         
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (RestoranContext db = new RestoranContext())
                {
                    var searchString = TBSearch.Text;
                    var ings = db.Ingredients
                        .Where(e => e.Name.ToLower().Contains(searchString.ToLower()));
                    ListIngredients.ItemsSource = ings.ToList();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            Refresh();
            TBSearch.Clear();
        }

        private void ListIngredients_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                var ing = ListIngredients.SelectedItem as Ingredient;
                if (ing != null && _dish != null)
                {
                    Composition composition = new Composition();
                    composition.CompositionId = 0;
                    composition.DishId = _dish.DishId;
                    composition.Ingredient = ing.IngredientId;
                    using (RestoranContext db = new RestoranContext())
                    {
                        var unique = db.Compositions
                            .FirstOrDefault(e => e.DishId == composition.DishId
                            && e.Ingredient == composition.Ingredient);
                        if (unique == null)
                        {
                            db.Compositions.Add(composition);
                            db.SaveChanges();
                            Refresh();
                        }
                        else MessageBox.Show("Этот ингредиент уже добавлен");
                    }
                }
            }
            catch(Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void ListIngredientsInDish_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                var composition = ListIngredientsInDish.SelectedItem as ViewComposition;
                if (composition != null && _dish != null)
                {
                    using(RestoranContext db = new RestoranContext())
                    {
                        var cmp = db.Compositions
                            .FirstOrDefault(e => e.CompositionId == composition.CompositionId);
                        if(cmp != null)
                        {
                            db.Compositions.Remove(cmp);
                            db.SaveChanges();
                            Refresh();
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}
