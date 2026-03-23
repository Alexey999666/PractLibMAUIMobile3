using PractLibMAUIMobile3.DTO;
using PractLibMAUIMobile3.Services;
using PractLibMAUIMobile3;


namespace PractLibMAUIMobile3;

public partial class EditBookCopyPage : ContentPage
{
    private BookCopyDTO _bookCopy;
    private bool _isEditing;

    public event EventHandler BookCopySaved;

    public EditBookCopyPage()
    {
        InitializeComponent();
        _bookCopy = new BookCopyDTO();
        _isEditing = false;

        swIsAvailable.Toggled += (s, e) =>
        {
            lblStatus.Text = swIsAvailable.IsToggled ? "Доступна" : "Выдана";
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Убедимся, что страница готова к работе с UI
        if (Handler == null)
        {
            // Если ещё не готова, откладываем выполнение
            Dispatcher.Dispatch(async () => await LoadDataForEditing());
            return;
        }
        await LoadDataForEditing();
    }

    private async Task LoadDataForEditing()
    {
        if (Data.CurrentBookCopy == null)
        {
            Title = "Добавление экземпляра";
            btnSave.Text = "Добавить";
            _isEditing = false;
            txtCopyId.Text = "";
            txtBookId.Text = "";
            swIsAvailable.IsToggled = true;
        }
        else
        {
            Title = "Изменение экземпляра";
            btnSave.Text = "Изменить";
            _isEditing = true;

            try
            {
                _bookCopy = await APIMethods.GetById<BookCopyDTO>(
                    Data.CurrentBookCopy.CopyId,
                    "api/v1/BookCopies");

                txtCopyId.Text = _bookCopy.CopyId.ToString();
                txtBookId.Text = _bookCopy.BookId.ToString();
                swIsAvailable.IsToggled = _bookCopy.IsAvailable;
            }
            catch (HttpRequestException ex)
            {
                // Здесь страница уже точно готова (или мы отложили)
                await DisplayAlert("Ошибка", ex.Message, "OK");
            }
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        // Проверка полей
        if (string.IsNullOrWhiteSpace(txtCopyId.Text))
        {
            await DisplayAlert("Ошибка", "Введите код экземпляра", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtBookId.Text))
        {
            await DisplayAlert("Ошибка", "Введите ID книги", "OK");
            return;
        }

        if (!int.TryParse(txtCopyId.Text, out int copyId))
        {
            await DisplayAlert("Ошибка", "Код экземпляра должен быть числом", "OK");
            return;
        }

        if (!int.TryParse(txtBookId.Text, out int bookId))
        {
            await DisplayAlert("Ошибка", "ID книги должен быть числом", "OK");
            return;
        }

        _bookCopy.CopyId = copyId;
        _bookCopy.BookId = bookId;
        _bookCopy.IsAvailable = swIsAvailable.IsToggled;

        try
        {
            if (!_isEditing)
            {
                // Добавляем в БД (как в лекции)
                await APIMethods.Post(_bookCopy, "api/v1/BookCopies");
                await DisplayAlert("Успех", "Экземпляр книги добавлен", "OK");
            }
            else
            {
                // Обновляем в БД (как в лекции)
                await APIMethods.Put(_bookCopy, _bookCopy.CopyId, "api/v1/BookCopies");
                await DisplayAlert("Успех", "Экземпляр книги обновлен", "OK");
            }

            BookCopySaved?.Invoke(this, EventArgs.Empty);
            await Navigation.PopModalAsync();
        }
        catch (HttpRequestException ex)
        {
            await DisplayAlert("Ошибка", ex.Message, "OK");
        }
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }
}