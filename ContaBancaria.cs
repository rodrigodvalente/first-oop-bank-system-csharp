using System;

namespace ConsoleApp1;

public class ContaBancaria
{
    private string _nomeTitular;
    private int _numeroConta;
    public double Saldo { get; private set; } = 0.0;

    public ContaBancaria(string nomeTitular, int numeroConta)
    {
        NomeTitular = nomeTitular;
        NumeroConta = numeroConta;
    }

    public ContaBancaria(string nomeTitular, int numeroConta, double depositoInicial) : this(nomeTitular, numeroConta)
    {
        Depositar(depositoInicial);
    }

    public string NomeTitular
    {
        get { return _nomeTitular; }
        set { _nomeTitular = ValidarNome(value); }
    }

    public int NumeroConta
    {
        get { return _numeroConta; }
        init { _numeroConta = int.IsPositive(value) ? value : throw new Exception("Digite apenas números!"); }
    }

    public void AlterarNome(string novoNome)
    {
        NomeTitular = novoNome;
    }

    public void Depositar(double valor)
    {
        Saldo += ValidarQuantiaPositivo(valor);
    }

    public void Sacar(double valor)
    {
        Saldo -= ValidarQuantiaPositivo(valor) + 5;
    }

    public override string ToString()
    {
        return $"Dados da conta atualizados:\nConta: {NumeroConta}, Titular: {NomeTitular}, Saldo: $ {Saldo:F2}";
    }

    public string ValidarNome(string nome)
    {
        return string.IsNullOrWhiteSpace(nome) ? throw new Exception("Nome não pode ser nulo ou em branco!") : nome;
    }

    public double ValidarQuantiaPositivo(double quantia)
    {
        return double.IsPositive(quantia) ? quantia : throw new Exception("O valor deve ser positivo!");
    }
}
