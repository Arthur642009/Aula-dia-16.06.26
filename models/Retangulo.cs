using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Get_Set.models
{
    public class Retangulo
    {
        private double _Base;
        public double Base 
        {
            get
            {
                return _Base;
            }
            set
            {
                _Base = value;
            } 
        }
        private double _Altura;
        public double Altura 
        {
            get
            {
                return _Altura;
            }
            set
            {
                _Altura = value;
            } 
        }

        public double MostrarArea()
        {
            return Altura * Base;
        }
    }
}