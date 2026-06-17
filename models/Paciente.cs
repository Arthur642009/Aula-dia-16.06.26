using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Get_Set.models
{
    public class Paciente
    {
                private string _Nome;

        public string Nome
        {
            get
            {
                return _Nome;
            }

            set
            {
                _Nome = value;
            }
        }

        private double _Peso;

        public double Peso
        {
            get
            {
                return _Peso;
            }

            set
            {
                if(value > 0)
                {
                    _Peso = value;
                }
                else
                {
                    Console.WriteLine("Peso inválido");
                }
            }
        }
    }
}