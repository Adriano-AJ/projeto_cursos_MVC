using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursos_MVC.Model
{
    internal class Curso
    {   
        private int _id;
        private string _descricao;
        private Disciplina[] _disciplinas;

        public int Id { get => _id;}
        public string Descricao { get => _descricao; set => _descricao = value; }
        public Disciplina[] Disciplinas { get => _disciplinas; set => _disciplinas = value; }

        public Curso()
        {

        }

        public bool adicionarDiscplina(Disciplina disciplina)
        {
            return true;
        }
        public Disciplina pesquisarDiscplina(Disciplina disciplina)
        {
            return disciplina;
        }
        public bool removerDiscplina(Disciplina disciplina)
        {
            return true;
        }
    }
}
