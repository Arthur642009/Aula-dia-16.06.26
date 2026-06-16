using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Get_Set.models
{
    public class ContaBancaria
    {
        private double _Saldo;
        public double Saldo 
        {
            get
            {
                return _Saldo;
            }
            set
            {
                _Saldo = value;
            } 
        }
        private double _NumberConta;
        public double NumberConta 
        {
            get
            {
             return _NumberConta;   
            }
            set
            {
                _NumberConta = value;
            }
        }
        public double Sacar 
        {
            get
            {
                return _Saldo;
            }
            set
            {
                _Saldo = _Saldo - value;
            } 
        }
        public double Depoistar 
        {
            get
            {
                return _Saldo;
            }
            set
            {
                _Saldo = _Saldo + value;
            }
        }
    }
}