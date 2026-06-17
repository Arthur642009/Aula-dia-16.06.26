using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Get_Set.models
{
    public class Circulo
    {
        private double _Raio;

        public double Raio
        {
            get
            {
                return _Raio;
            }

            set
            {
                _Raio = value;
            }
        }

        public double Diametro
        {
            get
            {
                return 2 * _Raio;
            }
        }

        public double Area
        {
            get
            {
                return Math.PI * _Raio * _Raio;
            }
        }
    }
}