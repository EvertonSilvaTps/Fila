using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Fila
{


    public class FilaClass
    {
        public Pessoa Head;
        public Pessoa Tail;

        public void CriarFila()
        {
            Pessoa Head = null;
            Pessoa Tail = Head;
        }
        
        public bool FilaVazia()
        {
            if (Head == null)
                return true;
            else
                return false;
        }

        public void InserirPessoa(Pessoa elemento)
        {
            if (FilaVazia())
            {
                Head = elemento;
                Tail = elemento;
            }
            else
            {
                Tail.Proximo = elemento;
                Head = elemento;
            }
        }

        public void RemoverPessoa()
        {
            if (FilaVazia())
            {
                Console.WriteLine("Fila Vazia");
            }
            else
            {
                Head = Head.Proximo;
                if (Head == null)
                    Tail = null;

            }
        }

        public int TamanhoFila()
        {

            if (!FilaVazia())
                return 0;
            else
            {
                Pessoa aux = Head;
                int contador = 0;
                do
                {
                    contador++;
                    aux = aux.Proximo;

                } while (aux != null);
                return contador;
            }
        }

        public void ImprimirFila()
        {
            if (FilaVazia())
                Console.WriteLine("Fila Vazia");
            else
            {
                Pessoa aux = Head;
                while (aux != null)
                {
                    Console.WriteLine(aux.Nome);
                    aux = aux.Proximo;
                }
            }

        }
    }
}
