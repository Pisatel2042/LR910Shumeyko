using LR910Shumeyko.CustomerControls;
using LR910Shumeyko.DataModel;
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
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace LR910Shumeyko.Windows
{
    /// <summary>
    /// Логика взаимодействия для ShowWeatherWinodw.xaml
    /// </summary>
    public partial class ShowWeatherWinodw : Window
    {
        public ShowWeatherWinodw()
        {
            InitializeComponent();
        }
        private void LoadData() =>
            new Model1().Prognosis.ToList().ForEach(item => wrapPanelWeather.Children.Add(new PrognosisWeatcher(item)));

        private void buttonBack_Click(Object sender, RoutedEventArgs e)  => Close();
    }
}
