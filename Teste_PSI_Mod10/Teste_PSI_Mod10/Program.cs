namespace Teste_PSI_Mod10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Exercicio das classes Animal, Cao e Gato
            Animal[] animais = { new Cao(), new Cao(), new Gato()};
            int total_Caes = 0;

            foreach (Animal animal in animais)
            {
                animal.Som();
                if (animal is Cao) { total_Caes++; }
            }
            Console.WriteLine($"Total de Cães: {total_Caes}");

            // Estatistica, dois metodos com o mesmo nome mas com parametros de entrada diferentes
            int[] vetor = { 10, 12, 17,14 };
            Console.WriteLine(Estatisticas.Media(vetor)); // 13
            Console.WriteLine(Estatisticas.Media(12, 13)); // 12
        }
    }
}
