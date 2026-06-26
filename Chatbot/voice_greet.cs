using System;
using System.Media;

namespace Chatbot
{
    public class voice_greet
    {

        //auto path

        string path = AppDomain.CurrentDomain.BaseDirectory;


        public voice_greet()
        {
            //call the voice
            voice();




        }//end of constructor

        //method to voice greet user
        private void voice()
        {//start of method

            //get the full path replace of debug\bin\
            string fullpath = path.Replace(@"bin\Debug\", "");

            //plqay the sound
            string joined_path = fullpath + "greet.wav";

            //create an instance for the soundPlayer class
            SoundPlayer voice_play = new SoundPlayer(joined_path);

            //load the audio 
            voice_play.Load();

            //play till the end
            voice_play.Play();

        }//end of method


    }
}