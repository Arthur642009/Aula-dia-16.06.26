using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Get_Set.models
{
    public class Pessoa
    {
        public String Nome { get; set; }
        private int _Idade;
        public int Idade 
        {
            get
            {
                return _Idade;
            }
            set
            {
                _Idade = value;
                if(_Idade > 18)
                {
                    Console.WriteLine("Você é maior de idade");
                }
                else
                {
                    Console.WriteLine("Você é menor de idade");
                }
            } }
    }
}