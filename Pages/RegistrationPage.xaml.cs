using SpendNote.Interfaces;
using SpendNote.ViewModels;

namespace SpendNote.Pages;

public partial class RegistrationPage : ContentPage
{
    private readonly IScreenshotProtectionService _screenService;
    public RegistrationPage(IScreenshotProtectionService screenshotProtect)
	{
		InitializeComponent();
		_screenService = screenshotProtect;
		BindingContext = new RegistrationViewModel();
	}
}