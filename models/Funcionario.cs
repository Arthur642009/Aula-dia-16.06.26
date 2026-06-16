using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Get_Set.models
{
    public class Funcionario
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

        private double _Salario;

        public double Salario
        {
            get
            {
                return _Salario;
            }

            set
            {
                if (value >= _Salario)
                {
                    _Salario = value;
                }
            }
        }
    }
}