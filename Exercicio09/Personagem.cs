using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lista_Exercicios.Exercicio09
{
    internal class Personagem
    {
        namespace JogoRPG
    {
        public class Personagem
        {
            // Atributos privados
            private string nome;
            private string categoria;
            private int nivel;
            private int forca;
            private int agilidade;
            private int inteligencia;
            private int vida;

            // Construtor
            public Personagem(string nome, string categoria, int nivel, int forca, int agilidade, int inteligencia, int vida)
            {
                this.Nome = nome;
                this.Categoria = categoria;
                this.Nivel = nivel;
                this.Forca = forca;
                this.Agilidade = agilidade;
                this.Inteligencia = inteligencia;
                this.Vida = vida;
            }

            // Propriedades com encapsulamento
            public string Nome
            {
                get { return nome; }
                set { nome = value; }
            }

            public string Categoria
            {
                get { return categoria; }
                set { categoria = value; }
            }

            public int Nivel
            {
                get { return nivel; }
                set
                {
                    if (value >= 1)
                        nivel = value;
                    else
                        Console.WriteLine("Nível inválido.");
                }
            }

            public int Forca
            {
                get { return forca; }
                set
                {
                    if (value >= 0)
                        forca = value;
                    else
                        Console.WriteLine("Força inválida.");
                }
            }

            public int Agilidade
            {
                get { return agilidade; }
                set
                {
                    if (value >= 0)
                        agilidade = value;
                    else
                        Console.WriteLine("Agilidade inválida.");
                }
            }

            public int Inteligencia
            {
                get { return inteligencia; }
                set
                {
                    if (value >= 0)
                        inteligencia = value;
                    else
                        Console.WriteLine("Inteligência inválida.");
                }
            }

            public int Vida
            {
                get { return vida; }
                set
                {
                    if (value >= 0)
                        vida = value;
                    else
                        Console.WriteLine("Vida inválida.");
                }
            }

            // Método para exibir status
            public void ExibirStatus()
            {
                Console.WriteLine("===== Personagem =====");
                Console.WriteLine($"Nome: {Nome}");
                Console.WriteLine($"Categoria: {Categoria}");
                Console.WriteLine($"Nível: {Nivel}");
                Console.WriteLine($"Força: {Forca}");
                Console.WriteLine($"Agilidade: {Agilidade}");
                Console.WriteLine($"Inteligência: {Inteligencia}");
                Console.WriteLine($"Vida: {Vida}");
                Console.WriteLine("======================\n");
            }
        }
    }
}
}
