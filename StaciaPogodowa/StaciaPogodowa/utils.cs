using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StaciaPogodowa
{
    internal class Weather
    {
        weather ChangerWeather(Weather weather);
        {
            var objectToChange = new Weather();
            Console.WriteLine($"Weather muesy bycz: {weather.MeasuredBy}");
            objectToChange.MeasuredBy = "Station A";
            return objectToChange;
        }
    }
}
