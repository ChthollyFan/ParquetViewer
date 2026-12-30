using Microsoft.Win32;
using ParquetViewer.Controls;
using ParquetViewer.Helpers;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace ParquetViewer
{
    public static class AppSettings
    {
        private const string RegistrySubKey = "ParquetViewer";
        private const string AlwaysSelectAllFieldsKey = "AlwaysSelectAllFields";
        private const string DateTimeDisplayFormatKey = "DateTimeDisplayFormat";
        private const string ConsentLastAskedOnVersionKey = "ConsentLastAskedOnVersion";
        private const string AnalyticsDeviceIdKey = "AnalyticsDeviceId";
        private const string AnalyticsDataGatheringConsentKey = "AnalyticsDataGatheringConsent";
        private const string AlwaysLoadAllRecordsKey = "AlwaysLoadAllRecords";
        private const string OpenedFileCountKey = "OpenedFileCount";
        private const string CustomDateFormatKey = "CustomDateFormat";
        private const string DarkModeKey = "DarkMode";
        private const string UserSelectedCultureKey = "UserSelectedCulture";
        private const string QueryEditorZoomLevelKey = "QueryEditorZoomLevel";
        private const string SkippedUpdateVersionKey = "SkippedUpdateVersion";

        public static DateFormat DateTimeDisplayFormat
        {
            get => ReadRegistryValue(DateTimeDisplayFormatKey, out int value) ? value.ToEnum(DateFormat.Default) : DateFormat.Default;
            set => SetRegistryValue(DateTimeDisplayFormatKey, (int)value);
        }

        public static bool AlwaysSelectAllFields
        {
            get => ReadRegistryValue(AlwaysSelectAllFieldsKey, out string? temp) && bool.TryParse(temp, out var value) ? value : false;
            set => SetRegistryValue(AlwaysSelectAllFieldsKey, value.ToString());
        }

        public static bool AlwaysLoadAllRecords
        {
            get => ReadRegistryValue(AlwaysLoadAllRecordsKey, out string? temp) && bool.TryParse(temp, out var value) ? value : false;
            set => SetRegistryValue(AlwaysLoadAllRecordsKey, value.ToString());
        }

        /// <summary>
        /// 清理旧版本遗留的遥测设置项。本仓库不再收集任何使用数据，启动时删除一次即可；
        /// 键值不存在时删除是无操作，因此不需要额外的一次性标记。
        /// </summary>
        public static void RemoveLegacyAnalyticsSettings()
        {
            try
            {
                using var registryKey = Registry.CurrentUser.CreateSubKey(RegistrySubKey);
                if (registryKey is null)
                    return;

                registryKey.DeleteValue(ConsentLastAskedOnVersionKey, throwOnMissingValue: false);
                registryKey.DeleteValue(AnalyticsDeviceIdKey, throwOnMissingValue: false);
                registryKey.DeleteValue(AnalyticsDataGatheringConsentKey, throwOnMissingValue: false);
            }
            catch
            {
                //清理失败不影响程序运行，直接忽略
            }
        }

        private static int? _openedFileCount;
        public static int OpenedFileCount
        {
            get => _openedFileCount ??= ReadRegistryValue(OpenedFileCountKey, out int value) ? value : 0;
            set
            {
                _openedFileCount = value;
                SetRegistryValue(OpenedFileCountKey, value);
            }
        }

        private static string? _customDateFormat;
        public static string? CustomDateFormat
        {
            get => _customDateFormat ??= ReadRegistryValue(CustomDateFormatKey, out string? value) && UtilityMethods.IsValidDateFormat(value) ? value : null;
            set
            {
                _customDateFormat = value;
                SetRegistryValue(CustomDateFormatKey, value ?? string.Empty);
            }
        }

        public static bool DarkMode
        {
            get => ReadRegistryValue(DarkModeKey, out string? temp) && bool.TryParse(temp, out var value) ? value : false;
            set
            {
                SetRegistryValue(DarkModeKey, value.ToString());
                // 直接用传入值决定主题，避免写入注册表失败后回读到旧值导致 UI 不切换
                Theme theme = value ? Theme.DarkModeTheme : Theme.LightModeTheme;
                foreach (var form in FormBase.OpenForms)
                {
                    form.SetTheme(theme);
                }
            }
        }

        public static Theme GetTheme() => DarkMode ? Theme.DarkModeTheme : Theme.LightModeTheme;

        public static CultureInfo? UserSelectedCulture
        {
            get => ReadRegistryValue(UserSelectedCultureKey, out string? value) ?
                (UtilityMethods.TryParseCultureInfo(value, out CultureInfo? cultureInfo) ? cultureInfo : null)
                : null;
            set => SetRegistryValue(UserSelectedCultureKey, value?.ToString() ?? string.Empty);
        }

        public static int? QueryEditorZoomLevel
        {
            get => ReadRegistryValue(QueryEditorZoomLevelKey, out int value) ? value : null;
            set => SetRegistryValue(QueryEditorZoomLevelKey, value);
        }

        /// <summary>
        /// 用户勾选「记住我的选择」并取消更新时记下的版本号，该版本不再提示更新。
        /// </summary>
        /// <remarks>
        /// 远端出现更新的版本时提示逻辑会再次弹窗，因此不需要"每次更新后重置"的额外清理。
        /// </remarks>
        public static string? SkippedUpdateVersion
        {
            get => ReadRegistryValue(SkippedUpdateVersionKey, out string? value) && !string.IsNullOrWhiteSpace(value) ? value : null;
            set => SetRegistryValue(SkippedUpdateVersionKey, value ?? string.Empty);
        }

        private static bool ReadRegistryValue<T>(string key, [NotNullWhen(true)] out T? value)
        {
            try
            {
                using var registryKey = Registry.CurrentUser.CreateSubKey(RegistrySubKey);
                if (registryKey.GetValue(key) is T castValue)
                {
                    value = castValue;
                    return true;
                }
                else
                {
                    value = default;
                    return false;
                }
            }
            catch
            {
                value = default;
                return false;
            }
        }

        private static void SetRegistryValue<T>(string key, T value)
        {
            if (value is null) //registry can't store null values
                throw new ArgumentNullException(nameof(value));

            try
            {
                using var registryKey = Registry.CurrentUser.CreateSubKey(RegistrySubKey);
                registryKey.SetValue(key, value);
            }
            catch
            {
                // 注册表写入失败时静默忽略，与读取失败保持一致；下次启动会使用默认值
            }
        }
    }
}