using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.IO;

namespace WindowsFormsApp4
{
    public static class LogClass
    {
        public static void WritingTheLog(string messgeLog)
        {
            Console.WriteLine(messgeLog);
            string loggingPath = ConfigurationManager.AppSettings["loggingPath"];
            using (StreamWriter writer = new StreamWriter(loggingPath, true))
            {
                writer.WriteLine($"{DateTime.Now}:{messgeLog}");
            }

         /*   try
            {


            }

            catch(Exception e)
            {

                Console.WriteLine(e.Message);
            }*/
        }
    }
}
