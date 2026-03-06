using CursoDomain;

AlunoModel aluno1 = new("felipe", 19);
//AlunoModel aluno2 = new("felipe", 15); 

CursoModel curso = new("Desenvolvimento de Sistemas", 18);

//curso.Matricula(aluno2);
curso.Matricula(aluno1);

aluno1.ValorNotas("Atividade Ler", 10);
//aluno2.ValorNotas("Atividade Ler", 109);

foreach (var aluno in curso.Alunos) 
{
    Console.WriteLine("Aluno " + aluno.NomeAluno);
    Console.WriteLine("Idade " + aluno.Idade);
    Console.WriteLine("Curso " + curso.NomeCurso);
    Console.WriteLine("Idade Minima " + curso.IdadeMinima);
}