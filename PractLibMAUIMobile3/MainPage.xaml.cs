using PractLibMAUIMobile3.DTO;
using PractLibMAUIMobile3.Services;
using System.Collections.ObjectModel;

namespace PractLibMAUIMobile3
{
    public partial class MainPage : ContentPage
    {
        private ObservableCollection<BookCopyInfoDTO> _bookCopies;
        private BookCopyInfoDTO _selectedBookCopy;

        public MainPage()
        {
            InitializeComponent();
            _bookCopies = new ObservableCollection<BookCopyInfoDTO>();
        }

        protected override void OnHandlerChanged()
        {
            base.OnHandlerChanged();
            if (BooksCollectionView != null)
            {
                BooksCollectionView.ItemsSource = _bookCopies;
            }
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            try
            {
                var data = await APIMethods.Get<List<BookCopyInfoDTO>>("api/v1/BookCopies/Info");

                _bookCopies.Clear();
                foreach (var item in data)
                {
                    _bookCopies.Add(item);
                }
            }
            catch (HttpRequestException ex)
            {
                if (Handler != null) // Страница готова
                    await DisplayAlert("Error", ex.Message, "OK");
                else
                    Dispatcher.Dispatch(async () => await DisplayAlert("Error", ex.Message, "OK"));
            }
            catch (Exception ex)
            {
                if (Handler != null)
                    await DisplayAlert("Connection Error", ex.Message, "OK");
                else
                    Dispatcher.Dispatch(async () => await DisplayAlert("Connection Error", ex.Message, "OK"));
            }
        }

        private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedBookCopy = e.CurrentSelection.FirstOrDefault() as BookCopyInfoDTO;
        }

        private async void OnAddClicked(object sender, EventArgs e)
        {
            Data.CurrentBookCopy = null;
            var editPage = new EditBookCopyPage();
            editPage.BookCopySaved += async (s, ev) => await LoadDataAsync();
            await Navigation.PushModalAsync(editPage);
        }

        private async void OnEditClicked(object sender, EventArgs e)
        {
            if (_selectedBookCopy == null)
            {
                await DisplayAlert("Warning", "Select a record to edit", "OK");
                return;
            }

            Data.CurrentBookCopy = _selectedBookCopy;
            var editPage = new EditBookCopyPage();
            editPage.BookCopySaved += async (s, ev) => await LoadDataAsync();
            await Navigation.PushModalAsync(editPage);
        }

        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (_selectedBookCopy == null)
            {
                await DisplayAlert("Warning", "Select a record to delete", "OK");
                return;
            }

            bool answer = await DisplayAlert("Confirm",
                $"Delete book copy #{_selectedBookCopy.CopyId}?",
                "Yes", "No");

            if (answer)
            {
                try
                {
                    await APIMethods.Delete(_selectedBookCopy.CopyId, "api/v1/BookCopies");
                    await LoadDataAsync();
                    _selectedBookCopy = null;
                }
                catch (HttpRequestException ex)
                {
                    await DisplayAlert("Error", ex.Message, "OK");
                }
            }
        }

        private async void OnRefreshClicked(object sender, EventArgs e)
        {
            await LoadDataAsync();
        }
    }
}