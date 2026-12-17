namespace Dice100.src;

public class AsciiArt
{

   public static void PrintDie(int diceRoll)
{
    switch (diceRoll)
    {
        case 1:
            Console.Write(@"
     _____________
    |             |
    |             |
    |      *      |
    |             |
    |             |
     -------------");
            break;

        case 2:
            Console.Write(@"
     _____________
    |             |
    |             |
    | *         * |
    |             |
    |             |
     -------------");
            break;

        case 3:
            Console.Write(@"
     _____________
    |             |
    |             |
    | *     *     |
    |      *      |
    |             |
     -------------");
            break;

        case 4:
            Console.Write(@"
     _____________
    |             |
    | *         * |
    |             |
    | *         * |
    |             |
     -------------");
            break;

        case 5:
            Console.Write(@"
     _____________
    |             |
    | *         * |
    |      *      |
    | *         * |
    |             |
     -------------");
            break;

        case 6:
            Console.Write(@"
     _____________
    |             |
    | *         * |
    | *         * |
    | *         * |
    |             |
     -------------");
            break;

        case 7:
            Console.Write(@"
     _____________
    |             |
    | *         * |
    | *    *    * |
    | *         * |
    |             |
     -------------");
            break;

        case 8:
            Console.Write(@"
     _____________
    |             |
    | *    *    * |
    | *         * |
    | *    *    * |
    |             |
     -------------");
            break;

        case 9:
            Console.Write(@"
     _____________
    |             |
    | *    *    * |
    | *    *    * |
    | *    *    * |
    |             |
     -------------");
            break;

        case 10:
            Console.Write(@"
     _____________
    | *         * |
    | *    *    * |
    | *         * |
    | *    *    * |
    |             |
     -------------");
            break;

        case 11:
            Console.Write(@"
     _____________
    | *         * |
    | *    *    * |
    | *    *    * |
    | *    *    * |
    |             |
     -------------");
            break;

        case 12:
            Console.Write(@"
     _____________
    | *    *    * |
    | *    *    * |
    | *         * |
    | *    *    * |
    |             |
     -------------");
            break;

        case 13:
            Console.Write(@"
     _____________
    | *    *    * |
    | *    *    * |
    | *    *    * |
    | *    *    * |
    |             |
     -------------");
            break;

        case 14:
            Console.Write(@"
     _____________
    | *    *    * |
    | *    *    * |
    | *    *    * |
    | *    *    * |
    |      *      |
     -------------");
            break;

        case 15:
            Console.Write(@"
     _____________
    | *    *    * |
    | *    *    * |
    | *    *    * |
    | *    *    * |
    | *    *    * |
     -------------");
            break;

        case 16:
            Console.Write(@"
     _____________
    | *  *  *  *  |
    | *  *  *  *  |
    | *  *  *  *  |
    | *  *  *  *  |
    |             |
     -------------");
            break;

        case 17:
            Console.Write(@"
     _____________
    | *  *  *  *  |
    | *  *  *  *  |
    | *  *  *  *  |
    | *  *  *  *  |
    |      *      |
     -------------");
            break;

        case 18:
            Console.Write(@"
     _____________
    | *  *  *  *  |
    | *  *  *  *  |
    | *  *  *  *  |
    | *  *  *  *  |
    | *         * |
     -------------");
            break;

        case 19:
            Console.Write(@"
     _____________
    | *  *  *  *  |
    | *  *  *  *  |
    | *  *  *  *  |
    | *  *  *  *  |
    | *    *    * |
     -------------");
            break;

        case 20:
            Console.Write(@"
     _____________
    | *  *  *  *  |
    | *  *  *  *  |
    | *  *  *  *  |
    | *  *  *  *  |
    | *  *  *  *  |
     -------------");
            break;

        default:
            Console.WriteLine("Ogiltigt tärningskast!");
            break;
    }
}
}

