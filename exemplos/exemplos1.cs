using System;
namespace projeto.exemplos;

public static class ConvertorTemperatura
{
    public static void Executar()
    {
        Console.WriteLine("Digite a temperatura: ");
        int temp = int.Parse(Console.ReadLine()!);
        
        Console.WriteLine("Digite a escala termométrica do valor digitado: ");
        Console.WriteLine("1 = Celsius, 2 = Fahrenheit, 3 = Kelvin");
        int escal = int.Parse(Console.ReadLine()!);

        if(escal == 1)//Celsius
        {
            Console.WriteLine("Kelvin: " + (temp + 273));
            Console.WriteLine("Fahrenheit: " + (temp * 1.8 + 32));
        }else if(escal == 2)//Fahrenheit 
        {
            Console.WriteLine("Celsius: " + ((temp - 32) / 1.8));
            Console.WriteLine("Kelvin: " + ((temp - 32) * 5.0 / 9.0 + 273));
        }
        else//Kelvin
        {
            Console.WriteLine("Celsius: " + (temp - 273));
            Console.WriteLine("Fahrenheit: " + ((temp - 273) * 1.8 + 32));
        }

    }
}

public static class AreaRetangulo
{
    public static void Executar()
    {
        Console.WriteLine("Digite a medida do lado X: ");
        int ladox = int.Parse(Console.ReadLine()!);
        
        Console.WriteLine("Digite a medida do lado Y: ");
        int ladoy = int.Parse(Console.ReadLine()!);

        Console.WriteLine("A Área do retângulo é: " + ladox * ladoy);

    }
}

public static class Media
{
    public static void Executar()
    {
        Console.WriteLine("Digite a 1°nota: ");
        int nota1 = int.Parse(Console.ReadLine()!);

        Console.WriteLine("Digite a 2°nota: ");
        int nota2 = int.Parse(Console.ReadLine()!);

        Console.WriteLine("Digite a 3°nota: ");
        int nota3 = int.Parse(Console.ReadLine()!);

        Console.WriteLine("Digite a 4°nota: ");
        int nota4 = int.Parse(Console.ReadLine()!);

        if (nota2 == 0)
        {
            Console.WriteLine(nota1 / 1);

        }else if(nota3 == 0)
        {
            Console.WriteLine((nota1 + nota2) / 2);
        }else if(nota4 == 0)
        {
            Console.WriteLine((nota1 + nota2 + nota3) / 3);
        }
        else
        {
            Console.WriteLine((nota1 + nota2 + nota3 + nota4) / 4);
        }
    }
}

public static class Desconto
{
    public static void Executar()
    {
        Console.WriteLine("Digite o valor do produto: ");
        int valor = int.Parse(Console.ReadLine()!);

        Console.WriteLine("Digite o desconto do produto(em %):");
        double desconto = double.Parse(Console.ReadLine()!);

        Console.WriteLine("Valor original: " + valor);

        Console.WriteLine("Desconto do produto: " + desconto + " %");

        double valor_desconto = valor - (desconto / 100 * valor);

        Console.WriteLine("Valor com desconto: " + valor_desconto);
        
    }
}

public static class ContagemRegressiva
{
    public static void Executar()
    {
        Console.WriteLine("Digite Iniciar para começar a contagem regressiva: ");
        string iniciar = Console.ReadLine()!;

        if(iniciar == "Iniciar")
        {
            for (int i = 10; i >= 0; i--)
            {
                Console.WriteLine(i);
                Thread.Sleep(1000);
            }
        }
        
    }
}