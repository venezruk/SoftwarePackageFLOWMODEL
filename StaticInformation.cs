using System;
using System.Collections.Generic;
using System.Text;

namespace SoftwarePackageFLOWMODEL
{
    static class Information
    {
        public static string? Name = null;

        public static void SetName(string Name)
        {
            Information.Name = Name;
        }
    }

    public class InformationMethods
    {
        public string GetGreetingText()
        {
            int CurrentTime = int.Parse(DateTime.Now.ToString("HH"));

            string GreetingText = "";

            if ((CurrentTime >= 0) && (CurrentTime < 4))
            {
                GreetingText = $"Доброй ночи, {Information.Name}!";
            }
            else if ((CurrentTime >= 4) && (CurrentTime < 12))
            {
                GreetingText = $"Доброе утро, {Information.Name}!";
            }
            else if ((CurrentTime >= 12) && (CurrentTime < 18))
            {
                GreetingText = $"Добрый день, {Information.Name}!";
            }
            else if ((CurrentTime >= 18) && (CurrentTime < 23))
            {
                GreetingText = $"Добрый вечер, {Information.Name}!";
            }

            return GreetingText;
        }
    }

}
