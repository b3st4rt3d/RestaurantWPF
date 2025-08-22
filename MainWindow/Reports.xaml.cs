using ScottPlot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace RestoranWPF.MainWindow
{
    /// <summary>
    /// Логика взаимодействия для Reports.xaml
    /// </summary>
    public partial class Reports : Page
    {
        public Reports()
        {
            InitializeComponent();
        }

        private void BtnCreateReport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (DpStartDate.SelectedDate != null
                    && DPEndDate.SelectedDate != null)
                {
                    DateTime start = (DateTime)DpStartDate.SelectedDate;
                    DateTime end = (DateTime)DPEndDate.SelectedDate;
                    DateOnly startDate = new DateOnly(start.Year, start.Month, start.Day);
                    DateOnly endDate = new DateOnly(end.Year, end.Month, end.Day);
                    var plot = PlotReports.Plot;
                    List<Tick> labels = new List<Tick>();
                    double index = 1;
                    using (RestoranContext db = new RestoranContext())
                    {
                        var totalInDays = db.ViewTotalInDays
                            .Where(p =>
                            p.Date > startDate
                            && p.Date < endDate);

                        foreach (var item in totalInDays)
                        {
                            if (item.Total != null
                                && item.Date != null)
                            {
                                var _date = (DateOnly)item.Date;
                                DateTime date = new DateTime(_date.Year, _date.Month, _date.Day);
                                plot.Add.Bar(position: index, value: (double)item.Total);
                                labels.Add(new(index, date.ToLongDateString()));
                                index++;
                            }

                        }
                    }
                    plot.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(labels.ToArray());
                    plot.Axes.Bottom.MajorTickStyle.Length = 0;
                    plot.Axes.Bottom.Label.Text = "Дата";
                    plot.Axes.Left.Label.Text = "Обороты";
                    plot.Axes.Margins(bottom: 0);
                    plot.Axes.AutoScale();
                    PlotReports.Refresh();
                }
                else MessageBox.Show("Выберите период отчета.");
            }
            catch(Exception ex) { MessageBox.Show(ex.Message); }             
        }
    }
}
