using System.Windows;
using lab3_15_panel.Infrastructure;
using lab3_15_panel.Request;

namespace lab3_15_panel;

/// <summary>Вхід у панель за логіном і паролем (команда login на сервері).</summary>
public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
        Loaded += (_, _) => LoginBox.Focus();
    }

    private async void LoginClick(object sender, RoutedEventArgs e)
    {
        ErrorText.Text = "";
        var login = LoginBox.Text.Trim();
        var password = PasswordBox.Password;
        if (login.Length == 0 || password.Length == 0)
        {
            ErrorText.Text = "Введіть логін і пароль.";
            return;
        }

        LoginButton.IsEnabled = false;
        try
        {
            await LoginRequest.Send(login, password);
            Session.Login = login;

            var main = new MainWindow();
            Application.Current.MainWindow = main;
            main.Show();
            Close();
        }
        catch (ApiException ex)
        {
            ErrorText.Text = ex.Message;
        }
        catch (Exception ex)
        {
            ErrorHelper.Show(ex, "увійти", this);
        }
        finally
        {
            LoginButton.IsEnabled = true;
        }
    }
}
