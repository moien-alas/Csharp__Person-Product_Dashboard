using System.Windows.Forms;

namespace View
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.Run(NavigationManager.Instance);
        }
    }
}