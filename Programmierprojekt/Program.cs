using System;
using Programmierprojekt.Datenbank;
using Programmierprojekt.Homepage;
using Programmierprojekt.AI;
using Programmierprojekt.Übersicht;
using Programmierprojekt.DiagramManagement;

namespace Programmierprojekt
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            FormManager.StartFormCheck();
            Application.Run(new LogIn()); //Login: Username: Login1,Login2, Login3, UserTest Passwort: 1234 

            Application.EnableVisualStyles();
        }
    }
}