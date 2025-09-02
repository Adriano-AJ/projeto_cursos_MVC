# 🎓 Sistema de Gestão Acadêmica

<p align="center">
  <img src="https://img.shields.io/badge/Status-Concluído-green?style=for-the-badge" alt="Status do Projeto"/>
  <img src="https://img.shields.io/badge/Linguagem-C%23-blueviolet?style=for-the-badge" alt="Linguagem"/>
  <img src="https://img.shields.io/badge/Plataforma-.NET-blue?style=for-the-badge" alt="Plataforma"/>
</p>

> **Resumo:** Aplicação de console desenvolvida em C# para simular o gerenciamento de cursos, disciplinas e matrículas de alunos em uma instituição de ensino, seguindo regras de negócio e um diagrama de classes pré-definido.

---

## 📋 Índice

* [📜 Regras de Negócio](#-regras-de-negócio)
* [ UML Diagrama de Classes](#-diagrama-de-classes)
* [✨ Funcionalidades](#-funcionalidades)

---

## 📜 Regras de Negócio

O sistema foi modelado para respeitar estritamente as seguintes restrições, garantindo a integridade dos dados acadêmicos:

* 🏫 **Escola:** A escola pode ter no máximo **5 cursos**.
* 📚 **Curso:** Cada curso pode conter no máximo **12 disciplinas**.
* 📖 **Disciplina:** Cada disciplina pode ter no máximo **15 alunos** inscritos.
* 🧑‍🎓 **Aluno:**
    * Um aluno só pode estar matriculado em **um único curso**.
    * Um aluno pode estar inscrito em, no máximo, **6 disciplinas** simultaneamente.
* 🗑️ **Remoção:**
    * Um curso só pode ser removido se **não tiver nenhuma disciplina** associada.
    * Uma disciplina só pode ser removida de um curso se **não tiver nenhum aluno** matriculado.

---

##  UML Diagrama de Classes

A implementação seguiu fielmente o diagrama de classes proposto, que define a estrutura e os relacionamentos entre as entidades do sistema.

```text
----------------------------------------
Aluno
----------------------------------------
id: int
nome: string
----------------------------------------
+ podeMatricular(Cursos cursos): bool
----------------------------------------

----------------------------------------
Disciplina
----------------------------------------
- id: int
- descricao: string
- alunos: Aluno[15]
----------------------------------------
+ matricularAluno(Aluno aluno): bool
+ desmatricularAluno(Aluno aluno): bool
----------------------------------------

----------------------------------------------------------
Curso
----------------------------------------------------------
id: int
descricao: string
disciplinas: disciplina[12]
----------------------------------------------------------
+ adicionarDisciplina(Disciplina disciplina): bool
+ pesquisarDisciplina(Disciplina disciplina): Disciplina
+ removerDisciplina(Disciplina disciplina): bool
----------------------------------------------------------

------------------------------------
Escola
------------------------------------
cursos: Curso[5]
------------------------------------
+ adicionarCurso(Curso curso): bool
+ pesquisarCurso(Curso curso): Curso
+ removerCurso(Curso curso): bool
------------------------------------

