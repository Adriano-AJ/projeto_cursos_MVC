using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursos_MVC.Model
{
    internal class Aluno
    {
        private int _id;
        private string? _nome;

        public int Id { get => _id;}
        public string? Nome { get => _nome; set => _nome = value; }

        public bool podeMatricular(Curso curso)
        {
            return true;
        }
    }
}
