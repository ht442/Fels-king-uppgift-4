//Case 1

int number = 2;

 if (number > 3)
 {
  Console.WriteLine("Talet är större än tre");
//Anledningen till att koden genererade ett fel 
//var pågrund av att raden inte avslutats med ett semikolon
//NU har jag fixat de
 }
    else if(number < 3)
    {
     Console.WriteLine("Talet är mindre än tre");
    }


    //Case 2
    //Anledningen till att koden retunerade endast fram till 99 är eftersom
    //det stod i<100 vilket betyder kör så länge i är mindre än 100, nu har jag
    //ändrat de till i<=100 vilket betyder kör till i är lika med 100 
    //därmed avslutas loopen efter att 100 skrivits ut.
    for (int i  = 1; i <= 100; i++)
    {
    Console.WriteLine(i);
    }

    /////CASE 3
    //Problemet med koden var att variabeln i inte ökade i iteration i den yttre for-loopen
    //Den inre variabeln j ökade inte heller iteration
    for (int i = 1; i <= 5; i++)
    {

    for (int j = 1; j <= i; j++)
    {
     Console.Write(j + " ");
    }
    Console.WriteLine();
    }

    //CASE 4
    int i = 1;
    while (i <= 5)
    {
    for (int j = 1; j <= i; j++)
    {
    //Console.Write(j +" "); // Här saknades det ett argument vilket gjorde att
    // konsolen inte fick något output, jag fixade det 
    // genom att ge (console.write) ett argument.
    }

    Console.WriteLine();
    i++;
    }

    //CASE 5
    //Anledningen till att programmet rutunerar "two" är eftersom case 1 inte har något break   
    //så hoppar den vidare till case 2 därefter rutunerar den "two".
    //För att fixa det så la jag in break i case 1.

    int i = 1;

    switch (i)
    {
    case 1:
     break;
    case 2:
    Console.WriteLine("Two");
    break;
     default:
    Console.WriteLine("Other");
    break;
    }


    //CASE 6
    //Anledningen till att de blir ett felmeddelande är för det står "i=5" istället för "i==5" 
    //Nu har jag ändrat det och 
    int i = 10;

    if (i == 5)
    {
        Console.WriteLine("i är 5");
    }
}
