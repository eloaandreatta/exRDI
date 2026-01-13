string opcao;

        do
        {
            Console.Write("Digite um número inteiro: ");
            int numero = int.Parse(Console.ReadLine());

            // Verifica se é positivo, negativo ou zero
            if (numero > 0)
            {
                Console.WriteLine("O número é positivo.");
            }
            else if (numero < 0)
            {
                Console.WriteLine("O número é negativo.");
            }
            else
            {
                Console.WriteLine("O número é zero.");
            }

            // Verifica se é par ou ímpar
            if (numero % 2 == 0)
            {
                Console.WriteLine("O número é par.");
            }
            else
            {
                Console.WriteLine("O número é ímpar.");
            }

            // Tabuada
            Console.WriteLine("\nTabuada:");
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{numero} x {i} = {numero * i}");
            }

            // Pergunta se deseja continuar
            Console.Write("\nDeseja digitar outro número? (s/n): ");
            opcao = Console.ReadLine();

        } while (opcao == "s");

        Console.WriteLine("\nPrograma finalizado.");