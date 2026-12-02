using System;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Globalization;
using System.Text.Json.Serialization.Metadata;
using System.Xml.Serialization;
namespace lab_5
{
    /// <summary>
    /// главный класс программы содержит вход программы main
    /// </summary>
    class Program
    {
        /// <summary>
        /// точка входа в программу. создает экземпляр класса меню и запускает 
        /// главное меню
        /// </summary>
        static void Main()
        {
            Menu myMenu = new Menu();
            myMenu.MainMenu();
        }
    }
}


