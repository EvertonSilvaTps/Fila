using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtendimentoBanco
{
    public class Cliente
    {
        public string Nome { get; set; }
        public int Idade { get; set; }
        public Cliente Proximo { get; set; }


        public bool EhPrioritario()
        {
            if (this.Idade >= 60)
            {
                return true;
            }
            else
                return false;
        }
    }
}
