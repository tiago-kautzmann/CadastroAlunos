using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroAlunos
{
    public static class Estatisticas
    {
        public static double CalcularMediaNotas(List<Aluno> alunos)
        {
            if (alunos.Count == 0)
                return 0;

            return alunos.Average(aluno => aluno.Nota);
        }

        public static Aluno BuscarMelhorAluno(List<Aluno> alunos)
        {
            return alunos.OrderByDescending(a => a.Nota).FirstOrDefault();
        }
    }

}
