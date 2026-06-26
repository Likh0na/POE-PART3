
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chatbot
{//start of namespace 
    public class Program
    {//start of class
        static void Main(string[] args)
        {//start of main method


            //creating an instance for the greet_voice class
            //class with a constructor
            new voice_greet();
           
            new show_logo();

            chat_logic chat = new chat_logic();

            //creating an instance for the class greet_and_name
            //with an object name greeting_and_name
            greet_and_name greeting_and_name = new greet_and_name();

            //calling the welcome method 
            greeting_and_name.welcome();

            greeting_and_name.ask_name();

            chat.ai_chat(greeting_and_name.username);


        }//end of main method
    }//end of class
}//end of namespace 
