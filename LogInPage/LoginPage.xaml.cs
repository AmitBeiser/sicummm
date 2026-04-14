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

        if (string.IsNullOrWhiteSpace(username))
        {
            await DisplayAlert("שגיאה", "שדה אימייל או שם משתמש לא יכול להיות ריק.", "אישור");
            return;
        }

        if (username.Length < 3)
        {
            await DisplayAlert("שגיאה", "אימייל או שם משתמש חייב להכיל לפחות 3 תווים.", "אישור");
            return;
        }

        if (username.Contains("@"))
        {
            int atIndex = username.IndexOf("@");
            if (username.IndexOf(".", atIndex) == -1)
            {
                await DisplayAlert("שגיאה", "האימייל אינו תקין (חסרה נקודה לאחר ה-@).", "אישור");
                return;
            }
        }
        else
        {
            if (username.Contains(" "))
            {
                await DisplayAlert("שגיאה", "שם משתמש לא יכול להכיל רווחים.", "אישור");
                return;
            }
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            await DisplayAlert("שגיאה", "שדה סיסמה לא יכול להיות ריק.", "אישור");
            return;
        }

        if (!Regex.IsMatch(password, @"^.{6,}$"))
        {
            await DisplayAlert("שגיאה", "הסיסמה חייבת להיות באורך של 6 תווים ומעלה.", "אישור");
            return;
        }

        await DisplayAlert("הצלחה", "הנתונים תקינים, מתחבר למערכת...", "המשך");
    }
}