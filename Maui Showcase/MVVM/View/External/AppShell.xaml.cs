namespace Maui_Showcase.External
{
    public partial class AppShell : Shell
    {
        ShellContent ShellInicial = new();

        public AppShell(Type type)
        {
            ShellInicial.ContentTemplate = new DataTemplate(type);

            this.Items.Add(ShellInicial);

            InitializeComponent();
        }

        public void ChangeRootPage(Type type)
        {
            ShellContent NewShell;

            NewShell = new ShellContent { ContentTemplate = new DataTemplate(type) };

            this.Items.Add(NewShell);
            this.Items.Remove(ShellInicial);
            ShellInicial = NewShell;
        }
    }
}
