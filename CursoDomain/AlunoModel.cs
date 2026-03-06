namespace CursoDomain
{
    public class AlunoModel
    {
        public AlunoModel(string nomeAluno, int idade)
        {
            NomeAluno = nomeAluno;
            Idade = idade;
        }

        public string NomeAluno { get; set; }
        public int Idade { get; set; }
        private List<NotaModel> _notas { get; set; } = [];
        public IReadOnlyList<NotaModel> Notas { get; set; }

        public void ValorNotas(string NomeAtividade, int valorNota) 
        { 
            if(valorNota < 0 || valorNota > 100)
            {
                throw new ArgumentException("A nota deve estar entre 0 e 100.");
            }
            NotaModel dados = new NotaModel(NomeAtividade, valorNota);
            _notas.Add(dados);
            Console.WriteLine("A nota do aluno " + NomeAluno + " é " + valorNota);
        }
    }


    
}