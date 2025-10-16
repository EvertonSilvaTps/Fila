using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace AtendimentoBanco
{
    public class Fila
    {
        private Cliente Head;
        private Cliente Tail;

        public void Enfileirar(Cliente elemento)  // Inserir cliente
        {
            elemento.Proximo = null;

            if (Vazia())
            {
                Head = elemento;
                Tail = elemento;
            }
            else
            {
                Tail.Proximo = elemento;
                Tail = elemento;
            }
        }

        public Cliente Desenfileirar()  // remove e retorna o primeiro cliente
        {
            if (Vazia())
            {
                return null;
            }
            else
            {
                Cliente removido = Head;
                Head = Head.Proximo;
                if (Head == null)
                    Tail = null;
                return removido;
            }
        }

        public bool Vazia()  // Retornar true se a fila estiver vazia
        {
            if (Head == null)
                return true;
            else
                return false;
        }

        public void MostrarFila()  // exibir todos os clientes da fila
        {
            if (Vazia())
                Console.WriteLine("Fila Vazia");
            else
            {
                Cliente aux = Head;
                while (aux != null)
                {
                    Console.WriteLine(aux.Nome);
                    aux = aux.Proximo;
                }
            }
        }

    }
}
