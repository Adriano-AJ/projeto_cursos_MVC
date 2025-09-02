using Cursos_MVC.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursos_MVC.Controller
{
    internal class Escola
    {
        private Curso[] cursos;

        public Escola()
        {
            this.cursos = new Curso[5];
        }
        public bool adicionarCursos(Curso curso)
        {
            return true;
        }
        public Curso pesquisarCursos(Curso curso)
        {
            return curso;
        }

        public bool removerCurso(Curso curso)
        {
            return true;
        }
    }
}
