using System;

namespace Classes
{
    class Mago : Personagem
    {
        public int Mana{get;set;}
        public int Defesa{get;set;}
        public int Vigor{get;set;}

        public Mago(string nome ){
            Mana = 150;
            Defesa = 15;
            Vigor = 30;
            Nome = nome;
            Vida = 100;
        }
    }

}
