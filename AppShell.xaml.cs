namespace PokeNotebook
{
    public partial class AppShell : Shell
    {
        public const string MainRoute = "Main";
        public const string EggPlannerRoute = "EggPlanner";
        public const string LoreNotebookRoute = "LoreNotebook";

        public AppShell(MainPage mainPage, Views.LoreNotebookPage loreNotebookPage, Views.EggPlannerPage eggPlannerPage)
        {
            InitializeComponent();
            // The first item is the launch page. Flyout + nav bar are disabled, so the
            // remaining pages are reached only through the Pokédex home menu.
            Items.Add(new ShellContent { Title = "Pokédex", Route = MainRoute, Content = mainPage });
            Items.Add(new ShellContent { Title = "Egg Incubator", Route = EggPlannerRoute, Content = eggPlannerPage });
            Items.Add(new ShellContent { Title = "Pokédex Notebook", Route = LoreNotebookRoute, Content = loreNotebookPage });
        }

        public static Task GoHomeAsync() => Current.GoToAsync($"//{MainRoute}");
    }
}
