namespace Kortbunken
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            //declaring the array or cards, one row for values [i,0] and one for suits [i,1]
            string[,] cards = new string[52,2];
                        
            //Filling up the first row with numbers up until 36
            int counter = 2;
            string s = "2";
            for(int i =0;i<36;i++)                  
            {                
                cards[i,0] = s;
                counter += 1;
                s = counter.ToString();
                if (counter > 9)
                {
                    counter = 1;
                }
            }

            //Filling the last 16 cards with the values Ace, Jack, Queen, King. 
            for(int i =0; i < 16; i+=4)
            {
                cards[36 + i, 0] = "Ace";
                cards[37 + i, 0] = "Jack";
                cards[38 + i, 0] = "Queen";
                cards[39 + i, 0] = "King";
            }

            /*//Controlling that the array is filled correctly
            for (int i=0;i<cards.GetLength(0);i++)           
            { Console.WriteLine(cards[i,0]); }*/

            //filling the other row with Suits
            for (int i=0;i<36;i++)     
            {
                cards[i,1] = "Hearts";
                if (i > 8 && i < 18)
                {
                    cards[i, 1] = "Spades";
                }
                else if (i > 17 && i < 27)
                {
                    cards[i, 1] = "Clubs";
                }
                else if (i > 26 && i < 37)
                {
                    cards[i, 1] = "Diamonds";
                }

            }

            for(int i=0; i<16; i++)
            {
                cards[36 + i, 1] = "Hearts";
                if(i>3 && i < 8)
                {
                    cards[36 + i, 1] = "Spades";
                }
                if (i > 7 && i < 12)
                {
                    cards[36 + i, 1] = "Clubs";
                }
                if (i > 11 && i < 16)
                {
                    cards[36 + i, 1] = "Diamonds";
                }
            }

            /*//Controlling that the array is filled correctly
            for (int i = 0; i < cards.GetLength(0); i++)      
            { Console.WriteLine(cards[i,1]); }*/


            Deck deckofCards = new Deck(cards);
            deckofCards.Display();
            Console.WriteLine(deckofCards.RandomCard());

            Card card = new Card(cards,6); 
            Console.WriteLine(card.ToString());

            

        }
    }
}
