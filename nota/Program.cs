using System;
namespace nota
{
    public static class Program
    {
        public static void Main(string[] args)
        {


            Console.WriteLine("Digite a nota do aluno: ");

            int nota = (Console.ReadLine());
            if (nota >= 7)
            {
                Console.WriteLine("Aprovado");
            }
            else if (nota >= 5)
            {
                Console.WriteLine("Recuperação");
            }
            else
            {
                Console.WriteLine("Reprovado");
            }

        }
    }
}