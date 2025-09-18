namespace eDevletPdfCreator._Classes._Storage
{
    internal sealed class AppSettings
    {
        // Login ile ilgili ayarlar
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public bool RememberMe { get; set; }

        // Gelecekte başka ayarlar ekleyebilirsin
        public string? Theme { get; set; }          // örn: "Light" / "Dark"
        public string? Language { get; set; }       // örn: "tr-TR"
        public int WindowWidth { get; set; } = 1024;
        public int WindowHeight { get; set; } = 768;
    }
}