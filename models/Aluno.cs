using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Get_Set.models
{
    public class Aluno
    {
        private string _nome;
        public string Nome 
        {
            get
            {
                return _nome;
            }
            set
            {
               _nome = value;
            }
        }
        private int _matricula;
        public int Matricula
        {
            get
            {
                return _matricula;
            }
             set
            {
                _matricula = value;
            }
        }
        private double _nota;
        public double Nota 
        {
            get
            {
                return _nota;
            }
            set
            {
                if(_nota >= 10 && _nota <= 0)
                {
                _nota = value;
                }
            }
        }
    }
}