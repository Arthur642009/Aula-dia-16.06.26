using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Get_Set.models
{
    public class Livro
    {
        private string _Titulo;
        public string Titulo 
        {
            get
            {
                return _Titulo;
            }
            set
            {
                _Titulo = value;
            } 
        }
        private string _Autor;
        public string Autor 
        {
            get
            {
                return _Autor;
            }
            set
            {
                _Autor = value;
            } 
        }
        private int _NumeroPaginas;
        public int NumeroPaginas 
        {
            get
            {
                return _NumeroPaginas;
            }
            set
            {
                _NumeroPaginas = value;
            }
        }
        
    }
}