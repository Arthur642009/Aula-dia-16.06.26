using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
namespace Get_Set.models
{
    public class Produto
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
        private double _Preco;
        public double Preco
        {
            get
            {
                return _Preco;
            }
            set
            {
                if (value >= 0)
                {
                    _Preco = value;
                }
            } 
            }
            private int _Quantidade;
        public int Quantidade 
        {
            get
            {
               return _Quantidade; 
            }
            set
            {
                _Quantidade = value;
            } 
            }
    }
}