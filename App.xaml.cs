using System.Windows;
using LibraryApp.Data;

namespace LibraryApp
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            using var context = new LibraryContext();
            context.Database.EnsureCreated();
        }
    }
}
