using System;
using Windows.Storage;

namespace TaskManagementWinUI.Services
{
    // Defines the contract for a settings service.
    public interface ISettingsService
    {
        DateTime? LastCheckedNotifications { get; set; }
    }

    // Service to manage application settings stored locally.
    public class SettingsService : ISettingsService
    {
        private readonly ApplicationDataContainer _localSettings = ApplicationData.Current.LocalSettings;

        // Gets or sets the timestamp of the last notification check.
        public DateTime? LastCheckedNotifications
        {
            get
            {
                object? value = _localSettings.Values["LastCheckedNotifications"];
                return value is string dtString ? DateTime.Parse(dtString, null, System.Globalization.DateTimeStyles.RoundtripKind) : null;
            }
            set
            {
                _localSettings.Values["LastCheckedNotifications"] = value?.ToUniversalTime().ToString("o");
            }
        }
    }
}