using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursos_MVC.Model
{
    internal class Disciplina
    {
        private int _id;
        private string? _descricao;
        private Aluno[] _alunos;

        public int Id { get => _id;}
        public string? Descricao { get => _descricao; set => _descricao = value; }
        public Aluno[] Alunos { get => _alunos; set => _alunos = value; }

        public bool matricularAluno(Aluno aluno)
        {
            return true;
        }

        public bool desmatricularAluno(Aluno aluno)
        {
            return true;
        }
    }
}
