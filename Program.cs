using Velopack;
using Velopack.Sources;

namespace PersonelBildirimiHazirlama
{
    internal static class Program
    {
        // GitHub deponuzun adresi (Public repo olmalıdır)
        private const string GitHubRepoUrl = "https://github.com/emredemir225/PersonelBildirimiHazirlama";

        [STAThread]
        static void Main()
        {
            // Velopack kurulum/güncelleme yaşam döngüsü kancalarını başlat (En başta olmalı!)
            VelopackApp.Build().Run();

            ApplicationConfiguration.Initialize();

            // Uygulama açıldığında arka planda GitHub güncellemesini kontrol et
            CheckForUpdatesOnStartup();

            Application.Run(new Form1());
        }

        private static void CheckForUpdatesOnStartup()
        {
            try
            {
                var mgr = new UpdateManager(new GithubSource(GitHubRepoUrl, null, false));
                if (!mgr.IsInstalled)
                    return; // Visual Studio'dan debug yaparken güncelleme kontrolünü atla

                var newVersion = mgr.CheckForUpdatesAsync().GetAwaiter().GetResult();
                if (newVersion != null)
                {
                    var result = MessageBox.Show(
                        $"Yeni sürüm ({newVersion.TargetFullRelease.Version}) bulundu!\n" +
                        "Güncelleme indirilip uygulama yeniden başlatılsın mı?",
                        "Güncelleme Mevcut - Personel Bildirimi Hazırlama",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Information);

                    if (result == DialogResult.Yes)
                    {
                        mgr.DownloadUpdatesAsync(newVersion).GetAwaiter().GetResult();
                        mgr.ApplyUpdatesAndRestart(newVersion);
                    }
                }
            }
            catch
            {
                // İnternet yoksa veya GitHub'a ulaşılamazsa programın açılışını engelleme
            }
        }
    }
}
