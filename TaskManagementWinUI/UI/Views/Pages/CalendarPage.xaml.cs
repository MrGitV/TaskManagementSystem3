using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Navigation;
using System.ComponentModel;
using TaskManagementWinUI.UI.ViewModels;

namespace TaskManagementWinUI.UI.Views.Pages
{
    // A page displaying the task calendar.
    public sealed partial class CalendarPage : Page
    {
        public CalendarViewModel ViewModel { get; }

        // Initializes the CalendarPage.
        public CalendarPage()
        {
            InitializeComponent();
            ViewModel = App.ServiceProvider!.GetRequiredService<CalendarViewModel>();
            DataContext = ViewModel;
            ViewModel.PropertyChanged += ViewModel_PropertyChanged;
            Unloaded += Page_Unloaded;
        }

        // Handles property changes in the ViewModel, specifically for the 'Days' collection.
        private void ViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ViewModel.Days))
            {
                DispatcherQueue.TryEnqueue(RenderCalendar);
            }
        }

        // Refreshes data when the user navigates to this page.
        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            await ViewModel.LoadCalendarAsync();
        }

        // Dynamically creates and places day cells into the CalendarGrid.
        private void RenderCalendar()
        {
            CalendarGrid.Children.Clear();
            if (ViewModel.Days == null) return;

            for (int i = 0; i < ViewModel.Days.Count; i++)
            {
                var dayVM = ViewModel.Days[i];
                var dayCell = new ContentControl
                {
                    DataContext = dayVM,
                    ContentTemplate = (DataTemplate)this.Resources["DayCellTemplate"],
                    HorizontalContentAlignment = HorizontalAlignment.Stretch,
                    VerticalContentAlignment = VerticalAlignment.Stretch
                };

                dayCell.Tapped += DayCell_Tapped;
                dayCell.PointerEntered += DayCell_PointerEntered;
                dayCell.PointerExited += DayCell_PointerExited;

                Grid.SetRow(dayCell, i / 7);
                Grid.SetColumn(dayCell, i % 7);
                CalendarGrid.Children.Add(dayCell);
            }
        }

        // Handles tap/click events on a day cell.
        private void DayCell_Tapped(object sender, TappedRoutedEventArgs e)
        {
            if (sender is FrameworkElement { DataContext: DayCellViewModel dayVM } && !dayVM.IsEmpty)
            {
                ViewModel.DaySelectedCommand.Execute(dayVM);
            }
        }

        // Handles the pointer entering a day cell to provide hover feedback.
        private void DayCell_PointerEntered(object sender, PointerRoutedEventArgs e)
        {
            if (sender is FrameworkElement { DataContext: DayCellViewModel dayVM } && !dayVM.IsEmpty)
            {
                dayVM.IsHovered = true;
            }
        }

        // Handles the pointer exiting a day cell to remove hover feedback.
        private void DayCell_PointerExited(object sender, PointerRoutedEventArgs e)
        {
            if (sender is FrameworkElement { DataContext: DayCellViewModel dayVM })
            {
                dayVM.IsHovered = false;
            }
        }

        // Unsubscribe from the event when the page is unloaded to prevent memory leaks.
        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            ViewModel.PropertyChanged -= ViewModel_PropertyChanged;
        }
    }
}