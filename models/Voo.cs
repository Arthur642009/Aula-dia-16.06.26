using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Get_Set.models
{
    public class Voo
    {
        private string _NumeroVoo;

        public string NumeroVoo
        {
            get
            {
                return _NumeroVoo;
            }

            set
            {
                _NumeroVoo = value;
            }
        }

        private string _Origem;

        public string Origem
        {
            get
            {
                return _Origem;
            }

            set
            {
                if(value != _Destino)
                {
                    _Origem = value;
                }
                else
                {
                    Console.WriteLine("Origem e destino não podem ser iguais");
                }
            }
        }

        private string _Destino;

        public string Destino
        {
            get
            {
                return _Destino;
            }

            set
            {
                _Destino = value;
            }
        }
    }
}