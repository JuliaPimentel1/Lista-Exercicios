using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace Lista_Exercicios.Exercicio07

{
    internal class ContaGenerica
    {
        sing System;

namespace BancoApp
    {
        // Classe base
        public class Conta
        {
            public string Banco { get; set; }
            public string Agencia { get; set; }
            public string Numero { get; set; }
            public double Saldo { get; set; }

            public Conta(string banco, string agencia, string numero, double saldo = 0)
            {
                Banco = banco;
                Agencia = agencia;
                Numero = numero;
                Saldo = saldo;
            }

            public virtual void Depositar(double valor)
            {
                if (valor > 0)
                {
                    Saldo += valor;
                    Console.WriteLine($"[Conta {Numero}] Depósito de R${valor:F2} realizado.");
                }
                else
                {
                    Console.WriteLine("Valor inválido para depósito.");
                }
            }

            public virtual void Sacar(double valor)
            {
                if (valor > 0 && valor <= Saldo)
                {
                    Saldo -= valor;
                    Console.WriteLine($"[Conta {Numero}] Saque de R${valor:F2} realizado.");
                }
                else
                {
                    Console.WriteLine($"[Conta {Numero}] Saldo insuficiente ou valor inválido.");
                }
            }

            public override string ToString()
            {
                return $"Banco: {Banco} | Agência: {Agencia} | Conta: {Numero} | Saldo: R${Saldo:F2}";
            }
        }

        // Classe derivada
        public class ContaCorrente : Conta
        {
            public double Limite { get; set; }

            public ContaCorrente(string banco, string agencia, string numero, double saldo, double limite)
                : base(banco, agencia, numero, saldo)
            {
                Limite = limite;
            }

            public override void Sacar(double valor)
            {
                if (valor > 0 && valor <= (Saldo + Limite))
                {
                    Saldo = valor;
                    Console.WriteLine($"[Conta {Numero}] Saque de R${valor:F2} realizado (com limite).");
                }
                else
                {
                    Console.WriteLine($"[Conta {Numero}] Saque excede limite permitido.");
                }
            }

            public override string ToString()
            {
                return base.ToString() + $" | Limite: R${Limite:F2}";
            }
        }
    }
}
