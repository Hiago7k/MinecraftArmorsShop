using System.Xml.Linq;
using static System.Reflection.Metadata.BlobBuilder;
namespace MinecraftArmorsShop;


public class Program 
{
    public static void Main()

    {
        bool isRunning = true;


        while(isRunning == true)
        { 
        Armors armors = new Armors("material", "Material Diamante", "Elmo de Diamante", "Peitoral de Diamante", "Calca de Dimante", "Bota de Diamante");

        Console.WriteLine("-------Seja Bem vindo Ao Ferreiro--------");

        Console.WriteLine("Qual voce deseja comprar?");
        Console.WriteLine("(1) para ELMO");
        Console.WriteLine("(2) para PEITORAL");
        Console.WriteLine("(3) para CALCA");
        Console.WriteLine("(4) para BOTA");
        Console.WriteLine("(5) para sair");
        string option = Console.ReadLine();

        switch (option)
        {
            case "1":
                Console.WriteLine($"Voce Comprou: {armors.Helmet}");
             break;

            case "2":
                Console.WriteLine($"Voce Comprou: {armors.Chestplate}");
            break;
            case "3":
                Console.WriteLine($"Voce Comprou: {armors.Leggings}");
                break;
            case "4":
                Console.WriteLine($"Voce Comprou: {armors.Boots}");
                break;
                case "5":
                isRunning = false;
                 break;
                default:
                Console.WriteLine("Essa opcao que voce digitou nao existe");
                break;
        }
    }
}

}