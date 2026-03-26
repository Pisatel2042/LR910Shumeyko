using LR910Shumeyko.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LR910Shumeyko.Classes
{
    public class ComplexWeatherInfo
    {
        private string _time;
        public string Time  { get { return _time; } set { _time = value ?? throw new ArgumentException(nameof(_time)); }}

        private Type_of_weather _WeatherType;
        public Type_of_weather WeatherType { get { return _WeatherType; } set { _WeatherType = value ?? throw new ArgumentException(nameof(_WeatherType)); } }

        public double Temperature { get; set; }
        public double Humidity { get; set; }

        public ComplexWeatherInfo() { }

        public ComplexWeatherInfo( string time, Type_of_weather weatherType,  double temperature, double humidity)
        {
            Time = time;
            WeatherType = weatherType;
            WeatherType = weatherType;
            Temperature = temperature;
            Humidity = humidity;
        }
    }


}
