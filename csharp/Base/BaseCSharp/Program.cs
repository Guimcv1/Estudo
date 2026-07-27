using System;
using System.Data;
namespace BaseCSharp; // Ele é meio que a sua Área de Trabalho 

// Ele é necessario quando você importa uma classe

class Program
{
    static void Main(string[] args)
    {
        // imprimir no terminal

        Console.WriteLine("Hello World");

        // Ler uma linha no terminal

        var linha = Console.ReadLine();
        Console.WriteLine($"A sua palavra é: {linha}");

        // tipos de variaveis

        var variavel = 0;           // Ele indentifica altomaticamente qual é o tipo de vaiavel
        int inteiro = 1;
        double decima = 1.5;
        string palavra = "string";

        // conversão de dados

        string nome = "9";

        int numero = Convert.ToInt16(nome);

        if (numero == 1){
            Console.WriteLine("Certo");
        }else if(nome == "1")
        {
            Console.WriteLine("Ele é uma string");
        }
        else
        {
            Console.WriteLine("Erro");
        }

        // while

        while (numero>7)
        {
            Console.WriteLine("123");
            numero -= 1;
        }

        // switch

        switch (numero)
        {
            case 1:
                Console.WriteLine("numero 1");
                break;
            case 2:
                Console.WriteLine("numero 2");
                break;
            default:
                Console.WriteLine("nenhum dos numeros cadastrados");
                break;
        }

        
    }
}