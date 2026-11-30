using System;
using System.IO;
using System.Text;

namespace ConfigurationApp
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            try
            {
                ConfigurationManager config =
                    ConfigurationManager.GetInstance();
                ConfigurationManager secondConfig =
                    ConfigurationManager.GetInstance();

                Console.WriteLine("Настройки загружены:");
                Console.WriteLine("Название: " + config.GetSetting("AppName"));
                Console.WriteLine("Язык: " + config.GetSetting("Language"));
                Console.WriteLine("Тема: " + config.GetSetting("Theme"));


                config.SetSetting("Theme", "Dark");
                Console.WriteLine("Новая тема через второй объект: " +
                    secondConfig.GetSetting("Theme"));
            }
            catch (IOException ex)
            {
                Console.WriteLine("Ошибка загрузки настроек: " + ex.Message);
            }

            Console.WriteLine("Нажмите любую клавишу для выхода.");
            Console.ReadKey();
        }
    }
}
