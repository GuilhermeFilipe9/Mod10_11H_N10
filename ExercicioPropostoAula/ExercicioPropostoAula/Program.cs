using System.Security.Cryptography.X509Certificates;

namespace ExercicioPropostoAula
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(Empregado.DevolverDiretor());
            //Empregado empregado = new Empregado("Empregado", "+351123456789");
            Empregado empregado = new Empregado();

            Empregado.MudarDiretor("Novo Diretor");
            Console.WriteLine(Empregado.DevolverDiretor());
            Console.WriteLine(empregado.Nome);
            Console.WriteLine(empregado.NumTelefone);


        }
    }
}