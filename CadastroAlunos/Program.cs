using System;
using System.Collections.Generic;

namespace CadastroAlunos
{
    class Program
    {
        static void Main()
        {
            List<Aluno> alunos = new List<Aluno>();
            int opcao;

            do
            {
                Console.WriteLine("\n--- Menu ---");
                Console.WriteLine("1. Cadastrar aluno");
                Console.WriteLine("2. Mostrar alunos");
                Console.WriteLine("3. Média geral das notas");
                Console.WriteLine("4. Melhor aluno");
                Console.WriteLine("0. Sair");
                Console.Write("Escolha uma opção: ");
                opcao = int.Parse(Console.ReadLine());

                switch (opcao)
                {
                    case 1:
                        Console.Write("Nome: ");
                        string nome = Console.ReadLine();

                        Console.Write("Idade: ");
                        int idade = int.Parse(Console.ReadLine());

                        Console.Write("Nota (0 a 10): ");
                        double nota = double.Parse(Console.ReadLine());

                        Aluno novoAluno = new Aluno(nome, idade, nota);
                        alunos.Add(novoAluno);
                        Console.WriteLine("Aluno cadastrado com sucesso!");
                        break;

                    case 2:
                        Console.WriteLine("\n--- Lista de Alunos ---");
                        foreach (var aluno in alunos)
                            aluno.MostrarDados();
                        break;

                    case 3:
                        double media = Estatisticas.CalcularMediaNotas(alunos);
                        Console.WriteLine($"Média geral das notas: {media:F2}");
                        break;

                    case 4:
                        var melhor = Estatisticas.BuscarMelhorAluno(alunos);
                        if (melhor != null)
                        {
                            Console.WriteLine("Melhor aluno:");
                            melhor.MostrarDados();
                        }
                        else
                            Console.WriteLine("Nenhum aluno cadastrado.");
                        break;
                }

            } while (opcao != 0);

            Console.WriteLine("Programa encerrado.");
        }
    }

}
