using Fila;

FilaClass f = new FilaClass();
f.CriarFila();

int Escolha;
Pessoa pessoa;

Console.WriteLine("-------------------------------  Fila de Pessoas ---------------------------------");

do
{
    Console.WriteLine("\n1-Inserir Pessoa   2-Remover Pessoa   3-Tamanho da Fila   4-Exibir   5-Sair");

    Console.Write("\nDigite o número de sua escolha: ");
    Escolha = int.Parse(Console.ReadLine());

    switch (Escolha)
    {
        case 1:
            pessoa = new Pessoa();
            Console.Write("\nInforme o nome da pessoa: ");
            pessoa.Nome = Console.ReadLine();
            f.InserirPessoa(pessoa);
            break;
        case 2:
            f.RemoverPessoa();
            Console.WriteLine("\nPessoa Removida!");
            break;
        case 3:
            Console.Write("Quantidade de pessoas: ");
            Console.WriteLine(f.TamanhoFila());
            break;
        case 4:
            f.ImprimirFila();
            break;
        case 5:
            break;
        default:
            Console.WriteLine("\nOpção inválida!");
            break;
    }

} while (Escolha != 5);

