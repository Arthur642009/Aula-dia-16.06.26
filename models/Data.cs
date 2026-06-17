using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Get_Set.models
{
    public class Data
    {
         private int _Dia;

        public int Dia
        {
            get
            {
                return _Dia;
            }

            set
            {
                if(value >= 1 && value <= 31)
                {
                    _Dia = value;
                }
                else
                {
                    Console.WriteLine("Dia inválido");
                }
            }
        }

        private int _Mes;

        public int Mes
        {
            get
            {
                return _Mes;
            }

            set
            {
                _Mes = value;
            }
        }

        private int _Ano;

        public int Ano
        {
            get
            {
                return _Ano;
            }

            set
            {
                _Ano = value;
            }
        }
    }
}