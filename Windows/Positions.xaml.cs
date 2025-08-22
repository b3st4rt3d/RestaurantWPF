using System.Windows;

namespace RestoranWPF.Windows
{
    /// <summary>
    /// Логика взаимодействия для Positions.xaml
    /// </summary>
    public partial class Positions : Window
    {
        public Positions()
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
                    var positions = db.Positions;
                    ListPositions.ItemsSource = positions.ToList();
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
                    Position position = new Position()
                    {
                        Position1 = name,
                        PositionId = 0,
                    };
                    using (RestoranContext db = new RestoranContext())
                    {
                        db.Positions.Add(position);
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
                var selectedPosition = ListPositions.SelectedItem as Position;
                if (selectedPosition != null)
                {
                    if (MessageBox.Show("Если вы удалите тип, его нельзя будет восстановить. Удалить должность?",
                    "Удаление должности",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question) == MessageBoxResult.Yes)
                    {
                        using (RestoranContext db = new RestoranContext())
                        {
                            var position = db.Positions
                                .FirstOrDefault(p => p.PositionId == selectedPosition.PositionId);
                            if (position != null)
                            {
                                db.Positions.Remove(position);
                                db.SaveChanges();
                                RefreshList();
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Выберите должность");
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnChange_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selectedPosition = ListPositions.SelectedItem as Position;
                if (selectedPosition != null)
                {
                    ListPositions.IsEnabled = false;
                    BtnSave.Visibility = Visibility.Visible;
                    BtnReturn.Visibility = Visibility.Visible;
                    BtnDelete.Visibility = Visibility.Collapsed;
                    BtnCreate.Visibility = Visibility.Collapsed;
                    BtnChange.Visibility = Visibility.Collapsed;
                    TBName.Text = selectedPosition?.Position1;
                }
                else
                {
                    MessageBox.Show("Выберите должность");
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ListPositions.SelectedItem != null)
                {
                    if (!string.IsNullOrEmpty(TBName.Text))
                    {
                        var selectedPosition = ListPositions.SelectedItem as Position;
                        using (RestoranContext db = new RestoranContext())
                        {
                            var position = db.Positions
                                .FirstOrDefault(p => p.PositionId == selectedPosition.PositionId);
                            if (position != null)
                            {
                                position.Position1 = TBName.Text;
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
                    MessageBox.Show("Выберите должность");
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void CompleteChange()
        {
            ListPositions.IsEnabled = true;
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
                    var positions = db.Positions
                        .Where(e => e.Position1.ToLower().Contains(TBSearch.Text.ToLower()));
                    ListPositions.ItemsSource = positions.ToList();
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