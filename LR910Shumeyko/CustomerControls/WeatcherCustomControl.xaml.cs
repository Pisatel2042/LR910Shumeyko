using LR910Shumeyko.Classes;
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

namespace LR910Shumeyko.CustomerControls
{
    
    public partial class WeatcherCustomControl : UserControl
    {
        private ComplexWeatherInfo _weathcer;
        public WeatcherCustomControl()
        {
            InitializeComponent();
        }

        public WeatcherCustomControl(ComplexWeatherInfo complex)
        {
            InitializeComponent();
            Fill(complex);
        }
        public void Fill(ComplexWeatherInfo complex)
        {
            _weathcer = complex ?? throw new ArgumentNullException(nameof(_weathcer));

            label_Humidity.Content = _weathcer.Humidity;
            label_Temperature.Content = _weathcer.Temperature;
            label_Time.Content = _weathcer.Time;
            label_Type.Content = _weathcer.WeatherType.Name;
        }

      
    }

}
