using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TesteDiagramaUML
{
    public  class Presenca : Aluno
    {
        private int id;
        private int id_aluno;
        private DateTime data_hora;

        public int Id { get => id; set => id = value; }
        public int Id_aluno { get => id_aluno; set => id_aluno = value; }
        public DateTime Data_hora { get => data_hora; set => data_hora = value; }

        public void RegistrarPresença(Boolean presença)
        {

        }
        public void ChecarPresença(int id_aluno)
        {

        }


    }
}

