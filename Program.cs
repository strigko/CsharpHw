namespace CSLesson
{

    public class AppConfig
    {
        private static AppConfig instance;
        private Dictionary<string, string> settings;

        private AppConfig()
        {
            settings = new Dictionary<string, string>();
        }

        public static AppConfig Instance
        {
            get
            {
                if (instance == null)
                    instance = new AppConfig();

                return instance;
            }
        }

        public void SetSetting(string key, string value)
        {
            settings[key] = value;
        }

        public string? GetSetting(string key)
        {
            return settings.ContainsKey(key) ? settings[key] : null;
        }
        static void Main(string[] args)
        {
            AppConfig config = AppConfig.Instance;

            config.SetSetting("Theme", "Dark");
            config.SetSetting("Language", "English");

            Console.WriteLine(config.GetSetting("Theme"));
            Console.WriteLine(config.GetSetting("Language"));
        }
    }
}
