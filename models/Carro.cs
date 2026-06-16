using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Get_Set.models
{
    public class Carro
    {
        private string _Marca;
        public string Marca 
        {
            get
            {
                return _Marca;
            }
            set
            {
                _Marca = value;
            } 
        }
        private string _Modelo;
        public string Modelo 
        {
            get
            {
                return _Modelo;
            }
            set
            {
                _Modelo = value;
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
                if(_Ano > 1886)
                {
                   Console.WriteLine("Carro Novo, pode passar");
                }
                else
                {
                    Console.WriteLine("Carro Muito Antigo, não existe");
                }
            } 
        }
    }
}