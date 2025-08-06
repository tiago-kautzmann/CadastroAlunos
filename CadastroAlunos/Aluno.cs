using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroAlunos
{
    public class Aluno
    {
        // Atributos privados (encapsulados)
        private string nome;
        private int idade;
        private double nota;

        // Construtor
        public Aluno(string nome, int idade, double nota)
        {
            this.Nome = nome;
            this.Idade = idade;
            this.Nota = nota;
        }

        // Propriedades com validação
        public string Nome
        {
            get { return nome; }
            set { nome = value.Trim(); }
        }

        public int Idade
        {
            get { return idade; }
            set
            {
                if (value >= 0)
                    idade = value;
            }
        }

        public double Nota
        {
            get { return nota; }
            set
            {
                if (value >= 0 && value <= 10)
                    nota = value;
            }
        }

        // Método
        public void MostrarDados()
        {
            Console.WriteLine($"Nome: {Nome}, Idade: {Idade}, Nota: {Nota}");
        }
    }

}
