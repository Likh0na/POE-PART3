using System;
using System.Collections;
using System.Threading;

namespace Chatbot
{
    public class chat_logic
    {

        ArrayList answers = new ArrayList();
        ArrayList ignoring = new ArrayList();

        //method to chat

        public void ai_chat(string username)
        {
            answers.Add("password must be 8 characters long with symbols and numbers.");
            answers.Add("Password should strong and not one that someone can guess. ");
            answers.Add("Phishing is when hackers send fake emails to steal your data.");
            answers.Add("Always check for 'HTTPS' in the URL bar for safe browsing.");


            ignoring.Add("What");
            ignoring.Add("is");
            ignoring.Add("about");

            string userinput = string.Empty;

            do
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n{username}:");
                Console.ForegroundColor = ConsoleColor.Cyan;
                userinput = Console.ReadLine();

            } while (process_response(userinput));
        }//end of method 

        //method to check 
        private Boolean process_response(string question)
        {
            {
                //Handle empty entries
                if (string.IsNullOrWhiteSpace(question)) return true;

                
                if (question.Trim().ToLower() == "exit")
                {
                    Speak("The GODFATHER: Stay safe. Goodbye.");
                    return false;
                }

                string[] find_words = question.Split(' ');
                bool found = false;

                foreach (string word in find_words)
                {
                    string cleanWord = word.ToLower(); 

                    // Skip ignored words
                    if (ignoring.Contains(cleanWord)) continue;

                    foreach (string find_answer in answers)
                    {
                        if (find_answer.ToLower().Contains(cleanWord))
                        {
                            // Use the typing effect!
                            Speak("The GODFATHER: " + find_answer);
                            found = true;
                            break; // Stop looking for this specific word
                        }
                    }
                    if (found) break; // If we found an answer, stop looking at other words
                }

                //Default response for unsupported queries
                if (!found)
                {
                    Speak("The GODFATHER: I didn't quite understand that. Could you ask about 'passwords' or 'phishing'?");
                }

                return true;
            }
        }

        //Typing effect
        private void Speak(string message)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            foreach (char c in message)
            {
                Console.Write(c);
                Thread.Sleep(25); // 25ms delay per letter
            }
            Console.WriteLine();
            Console.ResetColor();
        }

    }
}

 

