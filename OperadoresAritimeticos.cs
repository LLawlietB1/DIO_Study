namespace DIOStudy
{
    public class OperadoresAritimeticos : Limpar
    {
        public OperadoresAritimeticos()
        {
            int operacao = 1;
            while (operacao != 0)
            {
            Console.WriteLine("Escolha a operação que deseja realizar: ");
            Console.WriteLine("1 - Soma");
            Console.WriteLine("2 - Subtração");
            Console.WriteLine("3 - Multiplicação");
            Console.WriteLine("4 - Divisão");
            Console.WriteLine("5 - Potenciação");
            Console.WriteLine("6 - Seno");
            Console.WriteLine("7 - Coseno");
            Console.WriteLine("8 - Tangente");
            Console.WriteLine("9 - Raiz Quadrada\n");
            Console.WriteLine("0 - Sair\n"); //Uma alternativa para sair do programa é utilizar Environment.Exit(0), saindo definitivamente do programa;
                operacao = int.Parse(Console.ReadLine() ?? "0"); 

                switch (operacao)
                {
                    case 0:
                        Console.WriteLine("Saindo...");
                        break;
                    case 1:
                        Somar();
                        Clear();
                        break;
                    case 2:
                        Subtrair();
                        Clear();
                        break;
                    case 3:
                        Multiplicar();
                        Clear();
                        break;
                    case 4:
                        Dividir();
                        Clear();
                        break;
                    case 5:
                        Potencia();
                        Clear();
                        break;
                    case 6:
                        Seno();
                        Clear();
                        break;
                    case 7:
                        Coseno();
                        Clear();
                        break;
                    case 8:
                        Tangente();
                        Clear();
                        break;
                    case 9:
                        Raiz();
                        Clear();
                        break;
                    default:
                        Console.WriteLine("Operação inválida.");
                        break;
                }
            }

        }
        public void Somar()
        {
            Console.WriteLine("Digite o primeiro valor: ");
            decimal valor1 = decimal.Parse(Console.ReadLine() ?? "0");
            Console.WriteLine("Digite o segundo valor: ");
            decimal valor2 = decimal.Parse(Console.ReadLine() ?? "0");
            decimal resultado = valor1 + valor2;
            Console.WriteLine($"O resultado da soma entre {valor1} e {valor2} é: {resultado} \n");
        }

        public void Subtrair()
        {
            Console.WriteLine("Digite o primeiro valor: ");
            decimal valor1 = decimal.Parse(Console.ReadLine() ?? "0");
            Console.WriteLine("Digite o segundo valor: ");
            decimal valor2 = decimal.Parse(Console.ReadLine() ?? "0");
            decimal resultado = valor1 - valor2;
            Console.WriteLine($"O resultado da subtração entre {valor1} e {valor2} é: {resultado} \n");
        }

        public void Multiplicar()
        {
            Console.WriteLine("Digite o primeiro valor: ");
            decimal valor1 = decimal.Parse(Console.ReadLine() ?? "0");
            Console.WriteLine("Digite o segundo valor: ");
            decimal valor2 = decimal.Parse(Console.ReadLine() ?? "0");
            decimal resultado = valor1 * valor2;
            Console.WriteLine($"O resultado da multiplicação entre {valor1} e {valor2} é: {resultado}\n");
        }
        public void Dividir()
        {
            Console.WriteLine("Digite o primeiro valor: ");
            decimal valor1 = decimal.Parse(Console.ReadLine() ?? "0");
            Console.WriteLine("Digite o segundo valor: ");
            decimal valor2 = decimal.Parse(Console.ReadLine() ?? "0");
            if (valor2 == 0)
            {
                Console.WriteLine("Não é possível dividir por zero.");
                return;
            }
            decimal resultado = valor1 / valor2;
            decimal resto = valor1 % valor2;
            Console.WriteLine($"O resultado da divisão entre {valor1} e {valor2} é: {resultado}\n e o resto é {resto}");
        }
        public void Potencia()
        {
            Console.WriteLine("Digite a base: ");
            double baseNum = double.Parse(Console.ReadLine() ?? "0");
            Console.WriteLine("Digite o expoente: ");
            double expoente = double.Parse(Console.ReadLine() ?? "0");
            double resultado = Math.Pow(baseNum, expoente);
            Console.WriteLine($"O resultado de {baseNum} elevado a {expoente} é: {resultado}");
        }
        public void Seno()
        {
            Console.WriteLine("Digite o valor do ângulo: ");
            double angulo = double.Parse(Console.ReadLine() ?? "0");
            double radiano = angulo * Math.PI / 180; 
            double seno = Math.Sin(radiano);
            Console.WriteLine($"O seno de {angulo} graus é: {Math.Round(seno,2)}");
        }
        public void Coseno()
        {
            Console.WriteLine("Digite o valor do ângulo: ");
            double angulo = double.Parse(Console.ReadLine() ?? "0");
            double radiano = angulo * Math.PI / 180;
            double coseno = Math.Cos(radiano);
            Console.WriteLine($"O coseno de {angulo}° é: {Math.Round(coseno, 2)}");
        }
        public void Tangente()
        {
            Console.WriteLine("Digite o valor do ângulo: ");
            double angulo = double.Parse(Console.ReadLine() ?? "0");
            double radiano = angulo * Math.PI / 180;
            double tangente = Math.Tan(radiano);
            Console.WriteLine($"A tangente de {angulo}° é: {Math.Round(tangente, 2)}");
        }
        public void Raiz()
        {
            Console.WriteLine("Digite o valor: ");
            double valor = double.Parse(Console.ReadLine() ?? "0");
            if (valor < 0)
            {
                Console.WriteLine("Não é possível calcular a raiz quadrada de um número negativo.");
                return;
            }
            double resultado = Math.Sqrt(valor);
            Console.WriteLine($"A raiz quadrada de {valor} é: {Math.Round(resultado,2)}");
        }
        
    }
}
