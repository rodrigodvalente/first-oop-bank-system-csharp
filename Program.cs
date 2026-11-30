
using ConsoleApp1;

namespace ConsoleApp1;

class Program
{
    static void Main()
    {
        ContaBancaria contaBancaria;

        Console.WriteLine("Entre no número da conta:");
        int numeroConta = int.Parse(Console.ReadLine());

        Console.WriteLine("Entre o titular da conta: ");
        string titular = Console.ReadLine();

        Console.WriteLine("Haverá depósito inicial? 1 - sim, 2 - não");
        int opcao = int.Parse(Console.ReadLine());

        if (opcao == 1)
        {
            Console.WriteLine("Digite o valor do depósito inicial: ");
            double depositoInicial = double.Parse(Console.ReadLine());
            contaBancaria = new ContaBancaria(titular, numeroConta, depositoInicial);
        }
        else
        {
            contaBancaria = new ContaBancaria(titular, numeroConta);
        }

        Console.WriteLine(contaBancaria.ToString());

        Console.WriteLine("Entre um valor para depósito: ");
        double deposito = double.Parse(Console.ReadLine());
        contaBancaria.Depositar(deposito);

        Console.WriteLine(contaBancaria.ToString());

        Console.WriteLine("Digite um valor para saque: ");
        double saque = double.Parse(Console.ReadLine());

        contaBancaria.Sacar(saque);

        Console.WriteLine(contaBancaria.ToString());

    }
}

