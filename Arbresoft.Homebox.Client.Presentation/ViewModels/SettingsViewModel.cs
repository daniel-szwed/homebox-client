using Arbresoft.Homebox.Client.Application.Specifications;
using Arbresoft.Homebox.Client.Domain;
using Arbresoft.Homebox.Client.Domain.Repositories;
using Arbresoft.Homebox.Client.Presentation.Toolkit;
using Setting = Arbresoft.Homebox.Client.Presentation.Models.Setting;

namespace Arbresoft.Homebox.Client.Presentation.ViewModels;

public class SettingsViewModel : ViewModelBase
{
    private readonly IUnitOfWork _unitOfWork;
    private Setting _settings;

    public SettingsViewModel(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        Settings = new();
        var apiUrl = GetSettingValue(SettingKeyNames.ApiUrl);

        if (!string.IsNullOrEmpty(apiUrl))
        {
            Settings.ApiUrl = apiUrl;
        }

        var userName = GetSettingValue(SettingKeyNames.UserName);

        if (!string.IsNullOrEmpty(userName))
        {
            Settings.UserName = userName;
        }

        var password = GetSettingValue(SettingKeyNames.Password);

        if (!string.IsNullOrEmpty(password))
        {
            Settings.Password = password;
        }
    }
    
    public Setting Settings
    {
        get => _settings;
        set
        {
            if (_settings == value) return;
            _settings = value;
            OnPropertyChanged();
        }
    }
    
    public Command SaveChangesCommand
    {
        get
        {
            return new Command(async () =>
            {
                using var transaction = await _unitOfWork.BeginTransactionAsync();
                AddOrUpdateSettingKey(SettingKeyNames.ApiUrl, Settings.ApiUrl);
                AddOrUpdateSettingKey(SettingKeyNames.UserName, Settings.UserName);
                AddOrUpdateSettingKey(SettingKeyNames.Password, Settings.Password);
                await transaction.CommitAsync(default);
                await _unitOfWork.SaveChangesAsync();
                await SnackbarHelper.SuccessAsync("Changes have been saved");
            });
        }
    }

    private void AddOrUpdateSettingKey(string key, string value)
    {
        var settingRepository = _unitOfWork.GetRepository<Domain.Setting>();
        var setting = settingRepository
            .GetMany(new GetSettingByKeySpecification(key))
            .FirstOrDefault();
        
        if (setting != null)
        {
            setting.Value = value;
        }
        else
        {
            setting = new Domain.Setting { Key = key, Value = value };
            settingRepository.Add(setting);
        }
    }

    private string GetSettingValue(string key)
    {
        return _unitOfWork
            .GetRepository<Domain.Setting>()
            .GetMany(new GetSettingByKeySpecification(key))
            .FirstOrDefault()
            ?.Value ?? string.Empty;
    }
}