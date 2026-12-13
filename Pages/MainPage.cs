using SpendNote.Interfaces;
using SpendNote.Models;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Maui.Storage;

namespace SpendNote.Pages
{
    public class MainPage : ContentPage
    {
        bool isDarkMode = false;

         Entry UsernameInputField = new() { Placeholder = "Имя пользователя", WidthRequest = 300 };
         Entry PasswordInputField = new() { IsPassword = true, Placeholder = "Пароль", WidthRequest = 260 };
         Entry RegUsernameInputField = new() { Placeholder = "Имя пользователя", WidthRequest = 300 };
         Entry RegPassword = new() { IsPassword = true, Placeholder = "Пароль", WidthRequest = 260 };
         Entry RegConfirmPassword = new() { IsPassword = true, Placeholder = "Повторный пароль", WidthRequest = 260 };

        private readonly IScreenshotProtectionService _screenService;
        public MainPage(IScreenshotProtectionService screenshotProtect)
        { 
            NavigationPage.SetHasNavigationBar(this, false);
            Loaded += async (_, _) => await CheckLogin();
            isDarkMode = Application.Current?.RequestedTheme == AppTheme.Dark;

            var HaventAccount = new Button { Text = "Нет аккаунта", BackgroundColor = Colors.Transparent };

            var SignInButton = new Button { Text = "Войти", TextColor = Colors.White };

            var LoginInButton = new Button { Text = "Создать аккаунта", TextColor = Colors.White };

            HaventAccount.TextColor = isDarkMode ? Colors.White : Colors.Black;

            var HaveAccount = new Button { Text = "Есть аккаунта", BackgroundColor = Colors.Transparent };

            HaveAccount.TextColor = isDarkMode ? Colors.White : Colors.Black;

            var passwordGrid = new Grid() { 
                ColumnDefinitions =
                {
                    new ColumnDefinition{Width = GridLength.Star},
                    new ColumnDefinition{Width = GridLength.Star},
                }
            };

            var RegpasswordGrid = new Grid() { 
                ColumnDefinitions =
                {
                    new ColumnDefinition{Width = GridLength.Star},
                    new ColumnDefinition{Width = GridLength.Star},
                }
            };

            var ShowPasswordButton = new ImageButton { Source = isDarkMode ? "eyes_open_white.png" : "eyes_open.png", WidthRequest = 24, HeightRequest = 24, BackgroundColor = Colors.Transparent };
            var RegShowPasswordButton = new ImageButton { Source = isDarkMode ? "eyes_open_white.png" : "eyes_open.png", WidthRequest = 24, HeightRequest = 24, BackgroundColor = Colors.Transparent };
            var RegShowConfirmPasswordButton = new ImageButton { Source = isDarkMode ? "eyes_open_white.png" : "eyes_open.png", WidthRequest = 24, HeightRequest = 24, BackgroundColor = Colors.Transparent };

            passwordGrid.Add(PasswordInputField, 0, 0);
            passwordGrid.Add(ShowPasswordButton, 1, 0);

            var regPasswordHorizontal = new HorizontalStackLayout { Children = { RegPassword, RegShowPasswordButton } };
            var regConfirmPasswordHorizontal = new HorizontalStackLayout { Children = { RegConfirmPassword, RegShowConfirmPasswordButton } };


            ShowPasswordButton.Clicked += async (_, _) => { PasswordInputField.IsPassword = !PasswordInputField.IsPassword; ShowPasswordButton.Source = PasswordInputField.IsPassword ? isDarkMode ? "eyes_open_white.png" : "eyes_open.png" : isDarkMode ? "eyes_close_white" : "eyes_close"; };
            RegShowPasswordButton.Clicked += async (_, _) => { RegPassword.IsPassword = !RegPassword.IsPassword; RegShowPasswordButton.Source = RegPassword.IsPassword ? isDarkMode ? "eyes_open_white.png" : "eyes_open.png" : isDarkMode ? "eyes_close_white" : "eyes_close"; };
            RegShowConfirmPasswordButton.Clicked += async (_, _) => { RegConfirmPassword.IsPassword = !RegConfirmPassword.IsPassword; RegShowConfirmPasswordButton.Source = RegConfirmPassword.IsPassword ? isDarkMode ? "eyes_open_white.png" : "eyes_open.png" : isDarkMode ? "eyes_close_white" : "eyes_close"; };

            _screenService = screenshotProtect;

            var navGUI = new HorizontalStackLayout
            {
                HorizontalOptions = LayoutOptions.Center,
                Children = {HaventAccount }
            };

            var registretionNavGUI = new HorizontalStackLayout
            {
                HorizontalOptions = LayoutOptions.Center,
                Children = { HaveAccount }
            };


            var mainPanel = new VerticalStackLayout
            {
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
                Children = { 
                    new Label { Text = "Вход в аккаунт", 
                        FontAttributes = FontAttributes.Bold, 
                        FontSize = 20, TextColor = isDarkMode ? Colors.White : Colors.Black, 
                        HorizontalTextAlignment = TextAlignment.Center }, 

                    UsernameInputField, 
                    passwordGrid, 
                    navGUI, 
                    SignInButton 
                }
            };

            var registritionPanel = new VerticalStackLayout
            {
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
                Children = { new Label { Text = "Создание аккаунта", FontAttributes = FontAttributes.Bold, FontSize = 20, TextColor = isDarkMode ? Colors.White : Colors.Black, HorizontalTextAlignment = TextAlignment.Center }, RegUsernameInputField, regPasswordHorizontal, regConfirmPasswordHorizontal, registretionNavGUI, LoginInButton }
            };


            HaveAccount.Clicked += async (_, _) => Content = mainPanel;
            HaventAccount.Clicked += async (_, _) => Content = registritionPanel;
            SignInButton.Clicked += async (_, _) => await SignIn();
            LoginInButton.Clicked += async (_, _) => await Register();

            UsernameInputField.Completed += (_, _) => PasswordInputField.Focus();
            PasswordInputField.Completed += async (_, _) => await SignIn();
            RegUsernameInputField.Completed += (_, _) => RegPassword.Focus();
            RegPassword.Completed += (_, _) => RegConfirmPassword.Focus();
            RegConfirmPassword.Completed += async (_, _) => await Register();

            Content = mainPanel;
        }

        private async Task CheckLogin()
        {
            var Id = await SecureStorage.Default.GetAsync("Id");
            var UserName = await SecureStorage.Default.GetAsync("Username");
            var Remains = await SecureStorage.Default.GetAsync("Remains");

            if (Id != null)
            {
                Session.SessionId = Id;
            }

            if (UserName != null)
            {
                Session.SessionName = UserName;
            }

            if (Remains != null)
            {
                Session.Remains = int.TryParse(Remains, out var result) ? result : 0;
            }    
            await Navigation.PushAsync(new HomePage(_screenService));
        }

        private async Task SignIn()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(UsernameInputField.Text) || string.IsNullOrWhiteSpace(PasswordInputField.Text))
                {
                    await DisplayAlertAsync("Ошибка", $"Есть пустые поля", "Ok");
                    return;
                }

                string hashPassword = Convert.ToHexString(SHA512.HashData(Encoding.UTF8.GetBytes(PasswordInputField.Text)));

                var firebaseService = new FirebaseService();

                var user = await firebaseService.LoginUser(UsernameInputField.Text, hashPassword);
                if (user == null)
                {
                    await DisplayAlertAsync("Ошибка", "Такого пользователя не существует", "Ok");
                    return;
                }
                await SecureStorage.Default.SetAsync(nameof(user.Id), user.Id);
                await SecureStorage.Default.SetAsync(nameof(user.Username), user.Username);
                await SecureStorage.Default.SetAsync(nameof(user.Remains), user.Remains.ToString());
                await SecureStorage.Default.SetAsync("SignInAt", DateTime.Now.ToString("HH:mm:ss dd.MM.yyyy"));
                Session.SessionName = user.Username;
                Session.SessionId = user.Id;
                await Navigation.PushAsync(new ExpensesPage(_screenService));

            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Ошибка", $"Ошибка: {ex.InnerException?.Message ?? ex.Message}", "Ok");
            }
        }

        private async Task Register()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(RegUsernameInputField.Text) || string.IsNullOrWhiteSpace(RegPassword.Text) || string.IsNullOrWhiteSpace(RegConfirmPassword.Text))
                {
                    await DisplayAlertAsync("Ошибка", $"Есть пустые поля", "Ok");
                    return;
                }

                if (RegPassword.Text != RegConfirmPassword.Text)
                {
                    await DisplayAlertAsync("Ошибка", $"Пароль не совпадает", "Ok");
                    return;
                }

                string cryptoPassword = Convert.ToHexString(SHA512.HashData(Encoding.UTF8.GetBytes(RegPassword.Text)));

                var firebaseService = new FirebaseService();
                var user = new Users
                {
                    Username = RegUsernameInputField.Text,
                    Password = cryptoPassword,
                    CreatedAt = DateTime.Now.ToString("HH:mm:ss dd.MM.yyyy"),
                    Remains = 0
                };
                await SecureStorage.Default.SetAsync(nameof(user.Id), user.Id);
                await SecureStorage.Default.SetAsync(nameof(user.Username), user.Username);
                await SecureStorage.Default.SetAsync("SignInAt", DateTime.Now.ToString("HH:mm:ss dd.MM.yyyy"));
                await SecureStorage.Default.SetAsync(nameof(user.Remains), user.Remains.ToString());
                await firebaseService.RegisterUser(user);
                Session.SessionName = user.Username;
                Session.SessionId = user.Id;
                await Navigation.PushAsync(new HomePage(_screenService));
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Ошибка", $"Ошибка: {ex.InnerException?.Message ?? ex.Message}", "Ok");
            }
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            _screenService?.Enable();
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            _screenService?.Disable();
        }
    }
}