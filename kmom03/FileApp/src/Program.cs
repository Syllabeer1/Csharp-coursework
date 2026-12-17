using FileApp.src;

Simple shoppingList = new Simple("simpleList.txt");
shoppingList.Present();
bool continue_shop = true;
bool checkQuantity = true;

while (continue_shop)
{
    string? product;
    string quantity = string.Empty;

    Console.Write("\n Ange produktnamn (eller ENTER för att sluta): ");
    product = Console.ReadLine() ?? "";

    if (product == "")
    {
        continue_shop = false;

    }

    else
    {
        while (checkQuantity)
        {
        
        Console.Write("\n Ange antal: ");
        try
            {
                quantity = Console.ReadLine() ?? "";
                shoppingList.CheckQuantity(quantity);
                checkQuantity = false; // Allt är ok, inga fler kontroller behövs

                
            }
        catch (QuantityException exQ)
            {
                Console.WriteLine(exQ.Message);
                
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                
            }
    }
    string saveInput = $"{product} {quantity}";
    shoppingList.Save(saveInput);
    checkQuantity = true;
    }
}    

shoppingList.Present();


