using System.ComponentModel;
using System.Diagnostics;

namespace SchuecoFrame.App;

/// <summary>Opens web links in the user's default browser.</summary>
internal static class ExternalLinks
{
    public const string AuthorName = "Cristian Lopes";
    public const string AuthorUrl = "https://cristianlopes.net";

    public static void Open(IWin32Window owner, string url)
    {
        try
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch (Exception ex) when (ex is Win32Exception or InvalidOperationException)
        {
            MessageBox.Show(owner, $"Could not open {url}.\n\n{ex.Message}", Application.ProductName,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
