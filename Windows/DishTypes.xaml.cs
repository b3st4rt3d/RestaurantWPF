using System.Windows;

namespace RestoranWPF.Windows
{
    /// <summary>
    /// Логика взаимодействия для DishTypes.xaml
    /// </summary>
    public partial class DishTypes : Window
    {
        public DishTypes()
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
                    var types = db.DishTypes;
                    ListTypes.ItemsSource = types.ToList();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(TBName.Text))
                {
                    MessageBox.Show("Пожалуйста, заполните все поля.");
                    return;
                }
                else
                {
                    string name = TBName.Text;
                    DishType type = new DishType()
                    {
                        Type = name,
                        DishTypeId = 0,
                    };
                    using (RestoranContext db = new RestoranContext())
                    {
                        db.DishTypes.Add(type);
                        db.SaveChanges();
                        RefreshList();
                        TBName.Text = string.Empty;
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selectedType = ListTypes.SelectedItem as DishType;
                if (selectedType != null)
                {
                    if (MessageBox.Show("Если вы удалите тип, его нельзя будет восстановить. Удалить тип?",
                    "Удаление типа",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question) == MessageBoxResult.Yes)
                    {
                        using (RestoranContext db = new RestoranContext())
                        {
                            var type = db.DishTypes
                                .FirstOrDefault(p => p.DishTypeId == selectedType.DishTypeId);
                            if (type != null)
                            {
                                db.DishTypes.Remove(type);
                                db.SaveChanges();
                                RefreshList();
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Выберите тип");
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnChange_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selectedType = ListTypes.SelectedItem as DishType;
                if (selectedType != null)
                {
                    ListTypes.IsEnabled = false;
                    BtnSave.Visibility = Visibility.Visible;
                    BtnReturn.Visibility = Visibility.Visible;
                    BtnDelete.Visibility = Visibility.Collapsed;
                    BtnCreate.Visibility = Visibility.Collapsed;
                    BtnChange.Visibility = Visibility.Collapsed;
                    TBName.Text = selectedType?.Type;
                }
                else
                {
                    MessageBox.Show("Выберите тип");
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
                        var selectedType = ListTypes.SelectedItem as DishType;
                        using (RestoranContext db = new RestoranContext())
                        {
                            var type = db.DishTypes
                                .FirstOrDefault(p => p.DishTypeId == selectedType.DishTypeId);
                            if (type != null)
                            {
                                type.Type = TBName.Text;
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
                    var types = db.DishTypes
                        .Where(e => e.Type.ToLower().Contains(TBSearch.Text.ToLower()));
                    ListTypes.ItemsSource = types.ToList();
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
