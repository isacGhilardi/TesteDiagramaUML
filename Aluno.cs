using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TesteDiagramaUML
{
    public class Aluno
    {
        private int Id;
        private string Nome;
        private string Turma;
        private string Curso;
        private int idLocalizacao;

        public int Id1 { get => Id; set => Id = value; }
        public string Nome1 { get => Nome; set => Nome = value; }
        public string Turma1 { get => Turma; set => Turma = value; }
        public string Curso1 { get => Curso; set => Curso = value; }
        public int idLocalizacao1 { get => idLocalizacao; set => idLocalizacao = value; }

        public void addAluno()
        {
            Console.WriteLine("Digite o id");
            Id1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Digite o nome do aluno : ");
            Nome1 = Console.ReadLine();
            Console.WriteLine("Digite a Turma:");
            Turma1 = Console.ReadLine();
            Console.WriteLine("Digite o curso");
            Curso1 = Console.ReadLine();
            Console.WriteLine("Digite a localização :");
            idLocalizacao1 = int.Parse(Console.ReadLine());

            Console.WriteLine($" Aluno '{Nome1}' cadastrado com sucesso! (ID: {Id1})");
        }
        public void buscarAluno(int id)
        {

        }

        public void AtualizarAluno(string aluno)
        {
        }
        public void excluirAluno(int id)
        {

        }

    }
}
