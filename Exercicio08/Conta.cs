using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lista_Exercicios.Exercicio08
{
    public class Conta
    {
        {
    // Atributos privados
    private string banco;
        private string agencia;
        private string numero;
        private double saldo;

        // Construtor
        public Conta(string banco, string agencia, string numero, double saldo = 0)
        {
            this.banco = banco;
            this.agencia = agencia;
            this.numero = numero;
            this.saldo = saldo;
        }

        // Propriedades públicas (getters e setters)
        public string Banco
        {
            get { return banco; }
            set { banco = value; }
        }

        public string Agencia
        {
            get { return agencia; }
            set { agencia = value; }
        }

        public string Numero
        {
            get { return numero; }
            set { numero = value; }
        }

        public double Saldo
        {
            get { return saldo; }
            protected set { saldo = value; } // protegido para permitir acesso pela classe filha
        }

        // Métodos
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
    public class ContaCorrente : Conta
    {
        // Atributo privado
        private double limite;

        // Construtor
        public ContaCorrente(string banco, string agencia, string numero, double saldo, double limite)
            : base(banco, agencia, numero, saldo)
        {
            this.limite = limite;
        }

        // Propriedade pública
        public double Limite
        {
            get { return limite; }
            set { limite = value; }
        }

        // Método sobrescrito
        public override void Sacar(double valor)
        {
            if (valor > 0 && valor <= (Saldo + Limite))
            {
                Saldo -= valor;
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
