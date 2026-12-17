using Velopack;
using Velopack.Sources;

namespace PersonelBildirimiHazirlama
{
    internal static class Program
    {
        private const string GitHubRepoUrl = "https://github.com/emredemir225-code/PersonelBildirimiHazirlama";

        [STAThread]
        static void Main()
        {
            VelopackApp.Build().Run();

            ApplicationConfiguration.Initialize();

            CheckForUpdatesOnStartup();

            Application.Run(new Form1());
        }

        private static void CheckForUpdatesOnStartup()
        {
            try
            {
                var mgr = new UpdateManager(new GithubSource(GitHubRepoUrl, null, false));
                if (!mgr.IsInstalled)
                    return;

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
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Güncelleme kontrolü sırasında hata oluştu:\n{ex.Message}",
                    "Güncelleme Uyarısı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }
}
