using Translator.Forms;

namespace Translator
{
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın giriş noktası.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Beklenmeyen bir hata olursa uygulama kapanmasın, kullanıcıya mesaj gösterilsin.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) =>
                MessageBox.Show("Beklenmeyen bir hata oluştu:\n" + e.Exception.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

            Application.Run(new AnaForm());
        }
    }
}
