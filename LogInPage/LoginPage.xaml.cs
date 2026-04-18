using System.Text.RegularExpressions;

namespace LogInPage;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        string username = UsernameEntry.Text;
        string password = PasswordEntry.Text;

        if (!await ValidateUsername(username)) return;
        if (!await ValidatePassword(password)) return;
        await DisplayAlert("הצלחה", "התחברת בהצלחה.", "אישור");
    }

    private async Task<bool> ValidateUsername(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            await DisplayAlert("שגיאה", "שדה המשתמש לא יכול להיות ריק.", "אישור");
            return false;
        }

        if (username.Length < 3)
        {
            await DisplayAlert("שגיאה", "שם המשתמש חייב להכיל לפחות 3 תווים.", "אישור");
            return false;
        }

        bool isEmail = username.Contains("@");

        if (isEmail)
        {
            int atIndex = username.IndexOf("@");

            bool validEmail =
                atIndex > 0 &&
                username.IndexOf(".", atIndex) > atIndex + 1;

            if (!validEmail)
            {
                await DisplayAlert("שגיאה", "אימייל לא תקין. חייב לכלול @ ונקודה אחרי.", "אישור");
                return false;
            }
        }
        else
        {
            if (username.Contains(" "))
            {
                await DisplayAlert("שגיאה", "שם משתמש לא יכול להכיל רווחים.", "אישור");
                return false;
            }
        }

        return true;
    }

    private async Task<bool> ValidatePassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            await DisplayAlert("שגיאה", "שדה הסיסמה לא יכול להיות ריק.", "אישור");
            return false;
        }

        if (!Regex.IsMatch(password, @"^.{6,}$"))
        {
            await DisplayAlert("שגיאה", "סיסמה חייבת להיות לפחות 6 תווים.", "אישור");
            return false;
        }

        return true;
    }
}