namespace DIOStudy;

public class OperadorLogico
{
    //Estudo sobre o operador lógico(OR)
    public OperadorLogico()
    {
        bool possuiAutorizacao = false;
        Console.WriteLine("Digite sua idade:");
        int idade = int.Parse(Console.ReadLine() ?? "0");
        bool maiorDeIdade = idade >= 18;

        if (maiorDeIdade || possuiAutorizacao)
        {
            Console.WriteLine("Entrada liberada");
        }
        else
        {
            Console.WriteLine("Entrada não liberada");
        }
    }
    // Estudo sobre o operador lógico (AND)
    public void PassouDeAno()
    {
        Console.WriteLine("Digite sua primeira nota: ");
        int nota1 = int.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine("Digite sua segunda nota: ");
        int nota2 = int.Parse(Console.ReadLine() ?? "0");
        int media = (nota1 + nota2) / 2;

        Console.WriteLine("Quantas faltas você teve?");
        int faltas = int.Parse(Console.ReadLine() ?? "0");

        bool passouPorNota = media > 5;
        bool Recuperacao = media == 5;
        bool passouPorFalta = faltas <= 12;

        if (passouPorNota && passouPorFalta)
        {
            Console.WriteLine($"Parabéns, você foi aprovado com média {media}e sua quantidade de faltas foi {faltas} ");
        }
        else if (Recuperacao && passouPorFalta)
        {
            Console.WriteLine($"Você está de recuperação. Sua média foi {media} e sua quantidade de faltas foi {faltas}");
        }
        else
        {
            Console.WriteLine($"Infelizmente você não foi aprovado. Sua média foi {media} e sua quantidade de faltas foi {faltas}");
        }
    }

    // Estudo sobre o operador lógico (NOT)
    public void Choveu()
    {
        bool choveu = false;
        bool estaTarde = false;

        if(!choveu && !estaTarde)
        {
            Console.WriteLine("Vou sair de casa");
        }
        else
        {
            Console.WriteLine("Não vou sair de casa");
        }
    }
}
