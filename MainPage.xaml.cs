namespace Mini_HelpDesk
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            BindingContext = new ViewModels.TicketListViewModel(new Application.TicketApplication());
            LayoutGrid.SizeChanged += (_, _) => UpdateResponsiveLayout();
        }

        private void UpdateResponsiveLayout()
        {
            var isDesktopLayout = LayoutGrid.Width >= 900;
            LayoutGrid.ColumnDefinitions.Clear();
            LayoutGrid.RowDefinitions.Clear();

            if (isDesktopLayout)
            {
                LayoutGrid.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(360)));
                LayoutGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
                LayoutGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));
                Grid.SetRow(FormPane, 0);
                Grid.SetColumn(FormPane, 0);
                Grid.SetRow(TicketsPane, 0);
                Grid.SetColumn(TicketsPane, 1);
            }
            else
            {
                LayoutGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
                LayoutGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
                LayoutGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));
                Grid.SetRow(FormPane, 0);
                Grid.SetColumn(FormPane, 0);
                Grid.SetRow(TicketsPane, 1);
                Grid.SetColumn(TicketsPane, 0);
            }
        }
    }
}
