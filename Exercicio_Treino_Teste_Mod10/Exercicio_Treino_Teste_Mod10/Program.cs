namespace Exercicio_Treino_Teste_Mod10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Livro
            /*Livro livro = new Livro("111", "Tokyo Ghoul");

            livro.RequesiarLivro();

            livro.DevolverLivro(3);

            if (livro.Estado) { Console.WriteLine("Livro Disponível."); }
            else { Console.WriteLine("Livro Indisponível."); } */

            Animal[] animais = { new Cao(), new Cao(), new Gato()};
            foreach (Animal animal in animais)
            {
                animal.Som();
            }                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               
        }
    }
}
