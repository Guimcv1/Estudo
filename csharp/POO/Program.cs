using System;
using System.ComponentModel;

namespace Classes;

class Program
{
    static void Main(string[] args){

        Console.WriteLine($"{new string('-',15)} RPG {new string('-',15)}");
        string lista = "1 | Criar Personagem\n2 | Lutar\n3 | Usar Habilidade\n4 | Sair";
        Console.WriteLine(lista);
        var input = Console.ReadLine();

        while (true)
        {
            switch (input)
            {
                case "1":
                    break;
                case "2":
                    break;
                case "3":
                    break;
                case "4":
                    break;
                default:
                    Console.WriteLine("Digite um caracter Valido");
                    break;
            }
                
            
        }

    }
}