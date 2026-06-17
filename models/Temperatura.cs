using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Get_Set.models
{
    public class Temperatura
    {
        private double _Celsius;

        public double Celsius
        {
            get
            {
                return _Celsius;
            }

            set
            {
                _Celsius = value;
            }
        }

        public double Fahrenheit
        {
            get
            {
                return (_Celsius * 9 / 5) + 32;
            }
        }
    }
}