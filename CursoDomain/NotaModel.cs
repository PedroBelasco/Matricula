namespace CursoDomain
{
    public class NotaModel
    {
        internal NotaModel(string nomeAtividade, int valorNota)
        {
            NomeAtividade = nomeAtividade;
            ValorNota = valorNota;
        }

        public string NomeAtividade { get; set; }
        public int ValorNota { get; set; }
        
    }
   
        
}