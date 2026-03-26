using LR910Shumeyko.DataModel;
using LR910Shumeyko.Windows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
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

namespace LR910Shumeyko.CustomerControls
{
    /// <summary>
    /// Логика взаимодействия для PrognosisWeatcher.xaml
    /// </summary>
    public partial class PrognosisWeatcher : UserControl
    {

        private Prognosis _thisprognisis;
        public Prognosis prognosis
        {
            get { return _thisprognisis; }
            set { _thisprognisis = value ?? throw new ArgumentNullException(nameof(_thisprognisis)); }
        }
        public PrognosisWeatcher(Prognosis prognosis)
        {
            InitializeComponent();
            this.prognosis = prognosis;
            Fill();
        }

        public void Fill()
        {
            label_ID.Content = prognosis.ID;
            label_Date.Content = prognosis.Date.Value.ToShortDateString();
        }

        private void buttonShowWeather_Click(object sender, RoutedEventArgs e)
        {
            ShowWeatherAtTimeWindow winodw = new ShowWeatherAtTimeWindow(prognosis);
            winodw.ShowDialog();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult messageBox = MessageBox.Show(
                $"Вы действительно хотите удалить запись в ID  -{prognosis.ID}", "Сообщение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (MessageBoxResult.Yes == messageBox)
            {
                Model1 model = new Model1();
                model.Prognosis.Remove(model.Prognosis.First(x => _thisprognisis.ID == x.ID));

                try
                {
                    model.SaveChanges();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    return;
                }
                this.Visibility = Visibility.Hidden;
            }
        }

        private void PrognosisWeatherControl_MouseLeave(object sender, RoutedEventArgs e)
        {
            Button_Delete.Visibility = Visibility.Hidden;
        }
        private void Grid_MouseRightButtonDown(object sender, RoutedEventArgs e)
        {
            Button_Delete.Visibility = Visibility.Visible;
        }
        
    }
}
