using System; // 1. Namespace do sistema (bibliotecas padrão)

// 2. Namespace: Organiza seu projeto e evita conflitos de nomes
namespace PrimeiroPrograma
{
    // 2. Class: A estrutura que contém o código (Dados + Comportamentos)
    class Program
    {
        // 2. Método Main: O ponto de entrada. Onde tudo começa.
        static void Main(string[] args)
        {
            // 3. Hello World: O primeiro passo clássico
            Console.WriteLine("Hello, World! Bem-vindo ao sistema de notas.");
            Console.WriteLine("-------------------------------------------");

            bool continuar = true;

            // 7. Estruturas de Controle (Loop): Mantém o programa rodando
            while (continuar)
            {
                // 8. Tratamento de Exceções: 'try' tenta executar o código perigoso
                try
                {
                    // 2. Variáveis e Tipos (string)
                    Console.Write("\nDigite o nome do aluno: ");
                    string nomeAluno = Console.ReadLine();

                    // 2. Variáveis e Tipos (double para números decimais)
                    Console.Write("Digite a Nota 1: ");
                    double nota1 = double.Parse(Console.ReadLine());

                    Console.Write("Digite a Nota 2: ");
                    double nota2 = double.Parse(Console.ReadLine());

                    // 7. Operadores Aritméticos (Soma e Divisão)
                    double media = (nota1 + nota2) / 2;

                    Console.WriteLine($"\nA média de {nomeAluno} é: {media}");

                    // 7. Estruturas de Controle (If-Else) e Operadores de Comparação (>=)
                    if (media >= 7.0)
                    {
                        Console.WriteLine("Resultado: APROVADO");
                    }
                    else
                    {
                        Console.WriteLine("Resultado: REPROVADO");
                    }
                }
                // 8. Catch: Captura o erro se o usuário digitar texto em vez de número
                catch (FormatException)
                {
                    Console.WriteLine("ERRO: Você digitou um valor inválido. Por favor, digite apenas números nas notas.");
                }
                // 8. Finally: Executa sempre, com ou sem erro (opcional, mas didático)
                finally
                {
                    Console.WriteLine("Processamento da tentativa finalizado.");
                }

                // Controle para sair do loop
                Console.WriteLine("\nDeseja calcular outra nota? (S/N)");
                string resposta = Console.ReadLine().ToUpper();

                // 7. Operadores Lógicos (!= verifica se é diferente)
                if (resposta != "S")
                {
                    continuar = false;
                }
            }

            Console.WriteLine("\nObrigado por usar o sistema. Pressione qualquer tecla para sair.");
            Console.ReadKey();
        }
    }
}