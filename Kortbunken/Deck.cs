using System;
using System.Collections.Generic;
using System.Net.Security;
using System.Text;

namespace Kortbunken
{
    //creating a class for the entire deck of cards
    public class Deck
    {
        private string[,] _data;
       
        public Deck(string[,] input)
        {
            _data = input;
        }

        public void Display()
        {
            for(int i=0; i<_data.GetLength(0);i++)
            {
                for(int j=0; j <_data.GetLength(1); j++)
                {
                    Console.Write(_data[i, j].PadRight(10));
                }
                Console.WriteLine();
            }
        }
        public string RandomCard()
        {
            Random random = new Random();
            int randomCard = random.Next(1, 53);
                        
            return $"{_data[randomCard,0]} of {_data[randomCard,1]}";
        }
    }

    //creating a class for the individual cards
    public class Card
    {
        public string Value { get; }
        public string Suit { get; }

        public Card(string[,] input, int cardindex)
        {
            Value = input[cardindex,0];
            Suit = input[cardindex,1];
            
        }
       
        public override string ToString()
        {
            return $"{Value} of {Suit}";

        }

    }
        

    
}
