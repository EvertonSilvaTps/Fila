using AtendimentoBanco;

Console.WriteLine("=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-");
Console.WriteLine("                           Bem vindo ao Banco Central City                            ");
Console.WriteLine("=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-\n\n");

int op = 0;
Banco banco = new Banco();


void MostrarFila()
{
    Console.WriteLine("\nFila normal:");
    banco.filaNormal.MostrarFila();
    Console.WriteLine("\nFila prioritária:");
    banco.filaPrioritaria.MostrarFila();
}


while (op != 4)
{
    Console.WriteLine(" -=-=-=-=-=-=-=-=-=-=-=-=-=-=  Menu  -=-=-=-=-=-=-=-=-=-=-=-=-=-= \n");
    Console.WriteLine("   [ 1 ] Adicionar cliente    |    [ 2 ] Atender próximo cliente");
    Console.WriteLine("   [ 3 ] Mostrar filas        |    [ 4 ] Sair");
    Console.Write("\nInforme uma opção: ");
    op = int.Parse(Console.ReadLine()!);

    switch (op)
    {
        case 1:
            Console.Write("\nNome: ");
            string nome = Console.ReadLine();
            Console.Write("\nIdade: ");
            int idade = int.Parse(Console.ReadLine());
            Cliente AdicionandoCliente = new Cliente();
            AdicionandoCliente.Nome = nome;
            AdicionandoCliente.Idade = idade;

            MostrarFila();

            if (AdicionandoCliente.EhPrioritario())
            {
                banco.filaPrioritaria.Enfileirar(AdicionandoCliente);
                Console.WriteLine($"\nCliente: {AdicionandoCliente.Nome} foi adicionado a fila prioritária.");
            }
            else
            {
                banco.filaNormal.Enfileirar(AdicionandoCliente);
                Console.WriteLine($"\nCliente: {AdicionandoCliente.Nome} foi adicionado a fila normal.");
            }
            MostrarFila();
            break;
        case 2:
            banco.AtenderCliente();
            MostrarFila();
            break;
        case 3:
            MostrarFila();
            break;
        case 4:
            Console.WriteLine("\nSaindo do programa...");
            break;
        default:
            Console.Clear();
            Console.WriteLine("Opção inválida!\n");
            break;
    }
}