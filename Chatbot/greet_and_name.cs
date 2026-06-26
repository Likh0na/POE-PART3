using System;

namespace Chatbot
{
    public class greet_and_name
    {


        //global variable
        public string username { get; set; }

        //void method to welcome user
        public void welcome()
        {//start of method

            //display the welcome message with text color
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("===============");
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("[  Welcome to CHATBOT  ]");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("===============");

            //reset the color to default
            Console.ResetColor();

        }//end of method

        //creating a new method
        public void ask_name()
        {//start of method

            //ai chat message and name
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.Write("The GODFATHER: ");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Hey, Please enter your name.");
            //reset color
            Console.ResetColor();


            //do while to re-prompt the user
            do
            {//start of do while

                //user prompting with text color
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("User: ");
                //now set the color for when they enter name
                Console.ForegroundColor = ConsoleColor.DarkMagenta;
                username = Console.ReadLine();
                //reset the color 
                Console.ResetColor();

            } while (!isEmpty()); //end of do while

        }//end of method

        //the boolean method to check if the user input 
        private Boolean isEmpty()
        {
            //if statement to check if the username if empty 
            if (username != "")
            {//start of if statement 

                //return success message if not empty
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("The GODFATHER ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("Hey " + username);
                //return true as they said
                return true;

            }//end of if statement
            else
            {//start of else

                //error message
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write("The GODFATHER ");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Please enter your name");
                //return false
                return false;

            }//end of start

        }

    }
}