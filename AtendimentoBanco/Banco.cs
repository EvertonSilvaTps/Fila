using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace AtendimentoBanco
{
    public class Banco
    {
        public Fila filaNormal;
        public Fila filaPrioritaria;
        private int contador;

        public Banco()
        {
            this.filaNormal = new Fila();
            this.filaPrioritaria = new Fila();
            this.contador = 0;
        }


        public void AtenderCliente()
        {
            
            if (this.contador % 3 == 0 || this.contador % 3 == 1)
            {
                if (filaNormal.Vazia() && filaPrioritaria.Vazia())
                {
                    Console.WriteLine("As filas estão vazias!");
                    return;
                }
                else if (filaNormal.Vazia() && !filaPrioritaria.Vazia())
                {
                    Cliente atendido = filaPrioritaria.Desenfileirar();
                    Console.WriteLine($"Fila normal vazia! Atendido prioritário: {atendido.Nome}");
                    contador++;
                }
                else
                {
                    Cliente atendido = filaNormal.Desenfileirar();
                    Console.WriteLine($"Atendimento normal: {atendido.Nome}");
                    contador++;
                }
            }
            else if (this.contador % 3  == 2)
            {
                if (filaPrioritaria.Vazia() && filaNormal.Vazia())
                {
                    Console.WriteLine("As filas estão vazias!");
                    return;
                }
                else if (filaPrioritaria.Vazia() && !filaNormal.Vazia())
                {
                    Cliente atendido = filaNormal.Desenfileirar();
                    Console.WriteLine($"Fila prioritária vazia! Atendido normal: {atendido.Nome}");
                    contador++;
                }
                else
                {
                    Cliente atendido = filaPrioritaria.Desenfileirar();
                    Console.WriteLine($"Atendimento prioritário: {atendido.Nome}");
                    contador++;
                }
            }

        }

    }
}
