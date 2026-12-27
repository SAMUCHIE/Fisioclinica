namespace Modelo
{
    public class Fisioterapeuta : Pessoa
    {
        public int FisioterapeutaID { get; set; }
        public int EspecialidadeID { get; set; }

        public override string ObterIdentificacao()
        {
            return "Fisioterapeuta: " + Nome;
        }
    }
}
