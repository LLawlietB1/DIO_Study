namespace DIOStudy
{
    public class Repetidor
    {
        //Estudo de estruturas de repetição. Começando pelo For.
        public void Tabuada()
        {
            Console.WriteLine("Digite um número para ver sua tabuada:");
            int numero = int.Parse(Console.ReadLine()?? "0");
            for (int valorMult = 1; valorMult <= 10; valorMult++)
            {
                Console.WriteLine($"{numero} X {valorMult} = {numero * valorMult}");
            }
        }
        //Estudo de estruturas de repetição. Agora o While.
        public void Somador()
        {
            Console.WriteLine("Digite um número para ser somado de 10 em 10 até 100: ");
            int numero = int.Parse(Console.ReadLine() ?? "0");
            int resultado = 0;
            while (resultado <= 100) 
            {
                Console.WriteLine($"O número {numero} somado a {resultado} é igual a: {numero + resultado}");
                resultado = resultado+10;
            }
        }

        //Estudo de estruturas de repetição. Agora o Do While.
        public void SuperSomador()
        {
            int soma =0 , numero = 0;
            do
            {
                Console.WriteLine($"O valor atual da soma é: {soma}\n");
                Console.WriteLine("Digite um número para ser somado. Digite 0 para sair:");
                numero = Convert.ToInt32(Console.ReadLine());
                Limpar limpar = new Limpar();
                limpar.Clear();

                soma += numero;
            } while (numero != 0);
            Console.WriteLine($"O valor total da soma é: {soma}");
        }
    }
}
