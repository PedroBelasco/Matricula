namespace CursoDomain;

public class CursoModel
{
    public CursoModel(string nomeCurso, int idadeMinima)
    {
        NomeCurso = nomeCurso;
        IdadeMinima = idadeMinima;
    }

    public string NomeCurso { get; set; }
    public int IdadeMinima { get; set; }
    private List<AlunoModel> _alunos { get; set; } = [];
    public IReadOnlyList<AlunoModel> Alunos => _alunos;

    public void Matricula(AlunoModel aluno) 
    { 
        if(aluno.Idade < IdadeMinima) 
        { 
            throw new ArgumentException("Não podera ser matriculado sem ter a idade minima.");
        }

        _alunos.Add(aluno);
        Console.WriteLine(aluno.NomeAluno + " matriculado no " + NomeCurso);
    }
}
