// See https://aka.ms/new-console-template for more information
using DIOStudy;


////Trecho de estudo relacionado a classes e objetos.
//Pessoa criatura = new Pessoa();
//Console.WriteLine("Digite seu nome:");
//string nome = Console.ReadLine();
//Console.WriteLine("Digite sua idade:");
//int idade = int.Parse(Console.ReadLine() ?? "0");
//Console.WriteLine("Digite seu curso:");
//string curso = Console.ReadLine();

//criatura.Nome = nome;
//criatura.Idade = idade;
//criatura.Curso = curso;
//criatura.Apresentar();

//// trecho de estudo relacionado a datas.
//DateTime dataAtual = DateTime.Now;

//Console.WriteLine($"Data atual: {dataAtual.ToString("dd/MM/yyyy HH:mm")}");

//Agenda compromisso = new Agenda();
//compromisso.Agendar();

////Trecho de estudo relacionado a conversão de tipos.

//int a = Convert.ToInt32("2"); // Trecho usado para treinar e estudar o convert.
//double b = 3;

//double c = a + b;
////Outro método é usar .ToString() para converter valores e variáveis para string.


//Convert.ToString(1); //Trecho usado para demonstrar a conversão para string. Outro ponto é que convert aceita valores nulos.
//while (c <= 100)
//{
//    Console.WriteLine($"Seu número ainda está baixo: {c}");
//    c += 5; // funciona da mesma forma que c = c + 5

//    if (c == 100)
//    {
//        Console.WriteLine($"Parabéns, você chegou em: {c}");
//        break;
//    }
//    else if (c > 100)
//    {
//        Console.WriteLine("Seu número ultrapassou 100");
//        break;
//    }
//}

//string x = "10="; // Nesse exemplo, o valor não consegue ser convertido para int. Portanto y permanecerá 0.
//int y = 0;

//int.TryParse(x, out y); //Tenta converter x para int, se conseguir, armazena em y, se não conseguir, y permanece 0.
//Console.WriteLine($"O valor de y é: {y}");

//// Trecho de estudo relacionado a estruturas condicionais.
//int estoque = 10;

//Console.WriteLine("Digite a quantidade que deseja comprar:");
//int Compra = int.Parse(Console.ReadLine() ?? "0");


//bool validaCompra = Compra > estoque; //Criar uma variavel booleana tem o mesmo sentido de usar o if direto.


//if (validaCompra)
//{
//    Console.WriteLine($"Não temos {Compra} em estoque. Só temos {estoque} unidades");
//}
//else if (Compra == 0)
//{
//    Console.WriteLine("Compra inválida.");
//}
//else
//{
//    Console.WriteLine("Compra realizada com sucesso.");
//    estoque -= Compra; // Mesma coisa que estoque = estoque - Compra
//    Console.WriteLine($"Quantidade restante em estoque: {estoque}");
//}

////Trecho de estudo relacionado a switch case.
//Console.WriteLine("Digite uma letra: ");
//char letra = char.Parse(Console.ReadLine() ?? "0");

//switch (letra)
//{
//    case 'a':
//    case 'e':
//    case 'i':
//    case 'o':
//    case 'u':
//        Console.WriteLine("Você digitou uma vogal");
//        break;
//    default:
//        Console.WriteLine("Você digitou uma consoante");
//        break;
//}


//OperadorLogico operador = new OperadorLogico();
//operador.Choveu();

//OperadoresAritimeticos operador = new OperadoresAritimeticos();

Repetidor repete = new Repetidor();
repete.SuperSomador(); 