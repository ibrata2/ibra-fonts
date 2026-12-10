using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using IbraCare.Core;
using IbraCare.Core.Fonts;
using IbraCare.Core.Repair;

namespace IbraCare.App;

/// <summary>IbraSystemCare.exe --snapshot &lt;folder&gt; [--theme dark|light] [--lang ar|en]: renders every page to PNG after
/// real read-only scans, so each build can be looked at. Uses a temporary data folder; never deletes or repairs anything.</summary>
public static class Snapshots
{
    public static void Run(string dir)
    {
        Directory.CreateDirectory(dir);
        try
        {
            AppState.LastFonts = FontInventory.Scan();
            AppState.LastPhotoshop = PhotoshopDoctor.Diagnose(AppState.LastFonts);
            Journal.Add("fonts", EntryStatus.Partial, "fix.dup.journal", ["sample"], null, "2");
        }
        catch (Exception e) { File.WriteAllText(Path.Combine(dir, "scan-error.txt"), e.ToString()); }

        var w = new MainWindow("fonts") { Width = 1280, Height = 820 };
        foreach (var page in new[] { "fonts", "repair", "settings", "about" })
        {
            try
            {
                w.Navigate(page);
                Save(w, Path.Combine(dir, $"{L.Language}-{page}.png"));
            }
            catch (Exception e) { File.WriteAllText(Path.Combine(dir, $"{L.Language}-{page}.error.txt"), e.ToString()); }
        }
    }

    private static void Save(Window w, string file)
    {
        var content = (FrameworkElement)w.Content;
        w.Content = null;
        try
        {
            var size = new Size(w.Width, w.Height);
            var frame = new Border { Background = w.Background, Child = content, FlowDirection = w.FlowDirection, Width = size.Width, Height = size.Height };
            TextElement.SetFontFamily(frame, w.FontFamily);
            TextElement.SetFontSize(frame, w.FontSize);
            TextElement.SetForeground(frame, w.Foreground);
            frame.Language = w.Language;
            frame.Measure(size);
            frame.Arrange(new Rect(size));
            frame.UpdateLayout();
            // Let deferred work (Loaded handlers, bindings) run once before drawing.
            frame.Dispatcher.Invoke(() => { }, System.Windows.Threading.DispatcherPriority.Loaded);
            frame.UpdateLayout();
            var bmp = new RenderTargetBitmap((int)size.Width, (int)size.Height, 96, 96, PixelFormats.Pbgra32);
            bmp.Render(frame);
            var enc = new PngBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(bmp));
            using var f = File.Create(file);
            enc.Save(f);
            frame.Child = null;
            Console.WriteLine($"snapshot {file}");
        }
        finally { w.Content = content; }
    }
}

/// <summary>IbraSystemCare.exe --selftest &lt;file&gt;: checks the engine against the real Windows it runs on. Reads only, except a
/// test folder it creates in %TEMP% and removes again. Writes what it found; exit code 1 when a check fails.</summary>
public static class SelfTest
{
    public static int Run(string reportFile)
    {
        var lines = new List<string>();
        var failed = 0;
        void Check(bool ok, string what) { lines.Add($"{(ok ? "ok  " : "FAIL")} {what}"); if (!ok) failed++; }
        Paths.AppDataOverride = Path.Combine(Path.GetTempPath(), "IBRA Font Doctor selftest " + Guid.NewGuid().ToString("N")[..6]);
        try
        {
            lines.Add($"IBRA FONT DOCTOR {Program.Version} on {Environment.OSVersion} admin={Platform.IsAdmin}");

            // Fonts: the real Windows fonts and registry.
            var fonts = FontInventory.Scan();
            lines.Add($"     fonts={fonts.Files.Count} faces={fonts.Faces.Count} corrupt={fonts.CorruptCount} dupGroups={fonts.DuplicateGroups} broken={fonts.BrokenRegistrations.Count} arabicReady={fonts.ArabicReady.Count()}");
            Check(fonts.Files.Count > 50, "Windows fonts are listed");
            Check(fonts.Faces.Any(f => f.Face.Family == "Arial" && f.Latin), "Arial reads as a Latin font");
            var tahoma = fonts.Faces.FirstOrDefault(f => f.Face.Family == "Tahoma");
            Check(tahoma is { Arabic: ArabicSupport.Full }, $"Tahoma's Arabic joins ({tahoma?.Arabic})");
            Check(fonts.ArabicReady.Count() >= 3, "several Arabic fonts that join are found");
            foreach (var i in fonts.Issues.Take(40)) lines.Add($"     issue {i.Severity} {i.Code} {i.FontName} — {i.Path}");
            var ps = PhotoshopDoctor.Diagnose(fonts);
            lines.Add($"     photoshop installs={ps.Installs.Count} findings={ps.Findings.Count}");
            // Font pack: export two Windows fonts and run the pack's own installer into a test folder (no registry).
            var packDir = Path.Combine(Path.GetTempPath(), "IBRA-pack-" + Guid.NewGuid().ToString("N")[..6]);
            Directory.CreateDirectory(packDir);
            var packScan = new FontScan();
            foreach (var name in new[] { "arial.ttf", "tahoma.ttf" })
            {
                var src = Path.Combine(FontInventory.SystemFontsDir!, name);
                var copy = Path.Combine(packDir, name);
                File.Copy(src, copy);
                var fi = new FontFileInfo { Path = copy, Location = FontLocation.User };
                FontInventory.Read(fi);
                packScan.Files.Add(fi);
            }
            var zipPath = Path.Combine(packDir, "pack.zip");
            var packed = FontPack.Export(packScan, new FontPack.Options(), zipPath);
            Check(packed.Fonts == 2, "a font pack is written");
            var unpacked = Path.Combine(packDir, "unpacked");
            System.IO.Compression.ZipFile.ExtractToDirectory(zipPath, unpacked);
            var installTo = Path.Combine(packDir, "installed");
            var ps1 = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("powershell.exe",
                $"-NoProfile -ExecutionPolicy Bypass -File \"{Path.Combine(unpacked, "Install-Fonts.ps1")}\" -FontsDir \"{installTo}\" -NoRegistry")
                { UseShellExecute = false, RedirectStandardOutput = true, CreateNoWindow = true })!;
            var psOut = ps1.StandardOutput.ReadToEnd();
            ps1.WaitForExit(60000);
            lines.Add("     pack installer: " + psOut.Replace("\r", " ").Replace("\n", " | "));
            Check(ps1.ExitCode == 0 && File.Exists(Path.Combine(installTo, "arial.ttf")) && File.Exists(Path.Combine(installTo, "tahoma.ttf")), "the pack's installer copies the fonts");
            Directory.Delete(packDir, true);

            var file = Reports.Write(fonts, ps, Path.GetTempPath());
            Check(File.Exists(file), "an HTML report is written");
            File.Delete(file);
        }
        catch (Exception e)
        {
            failed++;
            lines.Add("CRASH " + e.ToString().Replace("\r", " ").Replace("\n", " | "));
        }
        finally
        {
            try { Directory.Delete(Paths.AppDataOverride!, true); } catch (Exception) { }
        }
        lines.Add(failed == 0 ? "ALL OK" : $"{failed} FAILED");
        File.WriteAllLines(reportFile, lines);
        return failed == 0 ? 0 : 1;
    }
}
