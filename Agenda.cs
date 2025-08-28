namespace DIOStudy
{
    public class Agenda
    {
        DateTime DataAgedada { get; set; } = DateTime.Now;

        public void Agendar()
        {
            Console.WriteLine("Digite em quantos dias quer agendar:");
            int dias = int.Parse(Console.ReadLine() ?? "0");
            Console.WriteLine("Digite em quantas horas quer agendar:");
            int horas = int.Parse(Console.ReadLine() ?? "0");

            DataAgedada = DataAgedada.AddDays(dias).AddHours(horas);

            Console.WriteLine($"Data agendada: {DataAgedada.ToString("dd/MM/yyyy HH:mm")}");
        }
    }
}
