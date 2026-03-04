using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TesteDiagramaUML
{
    public class Localizacao : Aluno
    {
        private int id;
        private string Latitude;
        private string Longitude;
        private string nome;
        private int raio;

        public int Id { get => id; set => id = value; }
        public string Latitude1 { get => Latitude; set => Latitude = value; }
        public string Longitude1 { get => Longitude; set => Longitude = value; }
        public string Nome { get => nome; set => nome = value; }
        public int Raio { get => raio; set => raio = value; }

        public void NovaLocalização(string localizacao)
        {

        }
        public void AtualizarLocalizacao(string localizacao)
        {
        }

        public void BuscarLocalizacao(string localizacao)
        {

        }

        public void deletarLocalizacao(string localizacao)
        {

        }
    }
}
