using Leave_Management_System.Admin;
using Leave_Management_System.Controller.Admin;

namespace Leave_Management_System
{
    internal static class Program
    {

        [STAThread]
        static void Main()
        {

            ApplicationConfiguration.Initialize();
            Application.Run(new EmployeeLogin());
        }
    }
}