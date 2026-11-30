using System;
using System.Collections.Generic;
using System.IO;

namespace ConfigurationApp
{
    public sealed class ConfigurationManager
    {
        private static ConfigurationManager _instance;
        private static readonly object _instanceLock = new object();
        private readonly object _settingsLock = new object();
        private readonly Dictionary<string, string> _settings =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private readonly string _filePath;

        private ConfigurationManager()
        {
            _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                "settings.txt");
            LoadSettings();
        }

        public static ConfigurationManager GetInstance()
        {
            lock (_instanceLock)
            {
                if (_instance == null)
                    _instance = new ConfigurationManager();

                return _instance;
            }
        }

        private void LoadSettings()
        {
            foreach (string line in File.ReadAllLines(_filePath))
            {
                if (string.IsNullOrWhiteSpace(line) ||
                    line.TrimStart().StartsWith("#"))
                    continue;

                int separator = line.IndexOf('=');
                if (separator <= 0)
                    continue;

                string key = line.Substring(0, separator).Trim();
                if (key.Length == 0)
                    continue;

                string value = line.Substring(separator + 1).Trim();
                _settings[key] = value;
            }

        }
        public string GetSetting(string key)
        {
            lock (_settingsLock)
            {
                string value;
                if (_settings.TryGetValue(key, out value))
                    return value;

                return null;
            }
        }
        public void SetSetting(string key, string value)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("Ключ не может быть пустым.", "key");

            if (value == null)
                throw new ArgumentNullException("value");

            lock (_settingsLock)
            {
                _settings[key.Trim()] = value;
            }
        }
    }
}
