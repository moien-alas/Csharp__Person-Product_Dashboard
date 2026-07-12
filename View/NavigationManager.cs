using System;
using System.Windows.Forms;

namespace View
{
    public sealed class NavigationManager : ApplicationContext
    {
        public static NavigationManager Instance { get; } = new();

        private Form? _currentForm;

        private NavigationManager()
        {
            Navigate<frmMain>();
        }

        public void Navigate<T>() where T : Form, new()
        {
            Form next = new T();

            next.FormClosed += CurrentFormClosed;

            MainForm = next;

            next.Show();

            if (_currentForm != null)
            {
                _currentForm.FormClosed -= CurrentFormClosed;
                _currentForm.Close();
                _currentForm.Dispose();
            }

            _currentForm = next;
        }

        private void CurrentFormClosed(object? sender, FormClosedEventArgs e)
        {
            ExitThread();
        }
    }
}