// See https://aka.ms/new-console-template for more information
using projeto.exemplos;

namespace projeto;
class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Digite 1 para convertor de temperatura;");
        Console.WriteLine("Digite 2 para cálculo de área de retângulo;");
        Console.WriteLine("Digite 3 para média de aluno");
        Console.WriteLine("Digite 4 para desconto em produto");
        Console.WriteLine("Digite 5 para contagem regressiva");
        int num = int.Parse(Console.ReadLine()!);


        if (num == 1)
        {
            ConvertorTemperatura.Executar();
        }else if (num == 2)
        {
            AreaRetangulo.Executar();
        }else if (num == 3)
        {
            Media.Executar();
        }else if(num == 4)
        {
            Desconto.Executar();
        }else if (num == 5)
        {
            ContagemRegressiva.Executar();
        }
        else
        {
            Console.WriteLine("Digite um valor válido.");
        }
    }
}
