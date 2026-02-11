using System;
					
public class Program
{

//Dictionary
//look up word
//get a definition

//Key / Value pairs
// Key:word ____ are like index[0]
//value:definition

public static void Main()
	{
		Console.WriteLine("Hello World");
	
        Dictionary<string, string> keyValuePairs = new Dictionary<string, string>();
        keyValuePairs["Cat"] = "fluffy devil";
        keyValuePairs["Dog"] = "slobbery friend";
        keyValuePairs["fish"] = "fish are friends not food";

        //in add. we will add if it isnt there. If it is there then the
        // value will be changed 
        keyValuePairs["cat"] = "OtherThing";

//keyValuePairs.add("cat", "OtherThing")
//add works when key not used only

// supposed to be real code, wrote quickly too terribly
Foreach (var item in keyValuePairs){
Console.WriteLine(item) 
Console.WriteLine(item.Key)
Console.WriteLine(item.value + "\n" );

}

//_______________________



//student grade piece


Dictionary<string, int> inventory = new Dictionary<String, int>();
inventory["Potion" ] = 1;
inventory["Sword"] = 3;
inventory["Sword"] = 5;
}

//a dictionary of dictionaries is unlikely but not crazy, any more than would be crazy
//going any farther than that will make your coworkers not like you

	
}