using OmnipongUtil.ViewModels;
using System.Collections.Specialized;

namespace OmnipongUtil
{
    public partial class MainPage : ContentPage
    {
        private readonly MainViewModel _viewModel;

        public MainPage(MainViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = viewModel;

            // Subscribe to collection changed event to auto-scroll
            _viewModel.LogMessages.CollectionChanged += OnLogMessagesChanged;
        }

        private async void OnLogMessagesChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Add && _viewModel.LogMessages.Count > 0)
            {
                // Wait a bit for the UI to update
                await Task.Delay(100);
                
                // Scroll to the bottom by scrolling to a large value
                await LogScrollView.ScrollToAsync(0, double.MaxValue, false);
            }
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            // Unsubscribe to prevent memory leaks
            _viewModel.LogMessages.CollectionChanged -= OnLogMessagesChanged;
        }
    }
}
