using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Get_Set.models
{
    public class Imovel
    {
                private string _Endereco;

        public string Endereco
        {
            get
            {
                return _Endereco;
            }

            set
            {
                _Endereco = value;
            }
        }

        private double _Valor;

        public double Valor
        {
            get
            {
                return _Valor;
            }

            set
            {
                _Valor = value;
            }
        }

        public void AplicarDesconto(double porcentagem)
        {
            _Valor = _Valor - (_Valor * porcentagem / 100);
        }
    }
}