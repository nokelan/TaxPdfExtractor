using TaxPdfExtractor.Models;
using TaxPdfExtractor.Services;

namespace TaxPdfExtractor;

public partial class Form1 : Form
{
    private ExtractionOptions _options = new();

    public Form1()
    {
        InitializeComponent();
    }

    private void btnSelectFolder_Click(object sender, EventArgs e)
    {
        using var dlg = new FolderBrowserDialog
        {
            Description          = "PDF 파일이 있는 폴더를 선택하세요 (하위 폴더 포함 처리)",
            UseDescriptionForTitle = true
        };
        if (dlg.ShowDialog() != DialogResult.OK) return;
        txtFolder.Text = dlg.SelectedPath;
    }

    private void btnOptions_Click(object sender, EventArgs e)
    {
        using var dlg = new FormOptions(_options);
        if (dlg.ShowDialog(this) == DialogResult.OK)
            _options = dlg.Options;
    }

    private async void btnExtract_Click(object sender, EventArgs e)
    {
        string folder = txtFolder.Text.Trim();
        if (!Directory.Exists(folder))
        {
            MessageBox.Show("폴더를 먼저 선택하세요.", "알림");
            return;
        }

        var    now          = DateTime.Now;
        string suffix       = now.ToString("_yyyyMMddHHmmss");
        string outputFolder = Path.Combine(folder, $"엑셀출력_{now:yyyyMMdd_HHmmss}");

        SetControlsEnabled(false);
        lstLog.Items.Clear();
        Log("===== 추출 시작 =====");

        var modes = new List<string>();
        if (_options.ExportAll)        modes.Add("전체 추출");
        if (_options.ExportByCustomer) modes.Add("고객명별");
        if (_options.ExportMerged)     modes.Add("통합 1파일");
        string modeLabel = string.Join(" + ", modes);
        Log($"추출 방식: {modeLabel}");

        try
        {
            var result = await Task.Run(() =>
                FolderScanner.Scan(folder, msg => BeginInvoke(() => Log(msg))));

            Log($"신고납부계산서 {result.SingoNapbu.Count}건");
            Log($"주식등 계산명세서 {result.GyesanJusiks.Count}건");
            Log($"접수증 {result.Jeopsujung.Count}건");
            Log($"납부서 {result.Napbuseo.Count}건");
            Log($"지방세 신고납부 {result.JibangseeSingo.Count}건");
            Log($"지방세 납부서 {result.JibangseeNapbuseo.Count}건");

            var imageErrors     = result.Errors.Where(e => e.StartsWith("[이미지PDF]")).ToList();
            var unreadableErrors = result.Errors.Where(e => e.StartsWith("[읽기오류]")).ToList();
            var otherErrors     = result.Errors.Where(e =>
                !e.StartsWith("[이미지PDF]") && !e.StartsWith("[읽기오류]")).ToList();

            if (imageErrors.Count > 0)
            {
                Log($"⛔ 이미지 PDF {imageErrors.Count}건 (처리 불가):");
                imageErrors.ForEach(Log);

                string fileList = string.Join("\n", imageErrors.Select(e => "  • " + e.Replace("[이미지PDF] ", "")));
                MessageBox.Show(
                    $"아래 파일은 이미지 기반 PDF로 텍스트 추출이 불가능합니다.\n" +
                    $"TaxPdfExtractor는 홈택스에서 직접 다운로드한 디지털 PDF만 지원합니다.\n\n" +
                    $"{fileList}\n\n해당 파일은 건너뜁니다.",
                    "이미지 PDF — 처리 불가",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            if (unreadableErrors.Count > 0)
            {
                Log($"⛔ 읽기 오류 {unreadableErrors.Count}건 (파일 손상 또는 접근 불가):");
                unreadableErrors.ForEach(Log);

                string fileList = string.Join("\n", unreadableErrors.Select(e => "  • " + e.Replace("[읽기오류] ", "")));
                MessageBox.Show(
                    $"아래 파일을 열 수 없습니다.\n파일이 손상되었거나, 암호화되었거나, 접근 권한이 없습니다.\n\n" +
                    $"{fileList}\n\n해당 파일은 건너뜁니다.",
                    "파일 읽기 오류",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            if (otherErrors.Count > 0)
            {
                Log($"⚠ 오류 {otherErrors.Count}건:");
                otherErrors.ForEach(Log);
            }

            int parsedTotal = result.SingoNapbu.Count + result.GyesanJusiks.Count
                            + result.Jeopsujung.Count + result.Napbuseo.Count
                            + result.JibangseeSingo.Count + result.JibangseeNapbuseo.Count;

            if (parsedTotal == 0)
            {
                Log("처리 가능한 PDF가 없습니다.");
                MessageBox.Show(
                    "처리 가능한 PDF가 없습니다.\n" +
                    "TaxPdfExtractor는 홈택스에서 직접 다운로드한 디지털 PDF만 지원합니다.",
                    "처리 불가",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Log("엑셀 파일 생성 중...");

            var created = new List<string>();

            if (_options.ExportAll)
            {
                var files = await Task.Run(() => ExcelExporter.Export(result, outputFolder, suffix));
                created.AddRange(files);
            }

            if (_options.ExportByCustomer)
            {
                var files = await Task.Run(() => ExcelExporter.ExportByCustomer(result, outputFolder, suffix));
                created.AddRange(files);
            }

            if (_options.ExportMerged)
            {
                string? file = await Task.Run(() => ExcelExporter.ExportMerged(result, outputFolder, suffix));
                if (file != null) created.Add(file);
            }

            Log("===== 완료 =====");
            created.ForEach(p => Log($"  ✔ {Path.GetFileName(p)}"));
            Log($"저장 위치: {outputFolder}");

            if (MessageBox.Show("완료! 출력 폴더를 열까요?", "완료",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                System.Diagnostics.Process.Start("explorer.exe", outputFolder);
        }
        catch (Exception ex)
        {
            Log($"[오류] {ex.Message}");
            MessageBox.Show(ex.Message, "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetControlsEnabled(true);
        }
    }

    private void SetControlsEnabled(bool enabled)
    {
        btnSelectFolder.Enabled = enabled;
        btnExtract.Enabled      = enabled;
        btnOptions.Enabled      = enabled;
    }

    // ── Ctrl+T: 자체 테스트 ───────────────────────────────────────
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == (Keys.Control | Keys.T))
        {
            RunSelfTest();
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    private async void RunSelfTest()
    {
        SetControlsEnabled(false);
        lstLog.Items.Clear();
        Log("===== 자체 테스트 시작 (더미 50명) =====");

        try
        {
            var (ok, report) = await Task.Run(() => ExcelExporter.RunSelfTest(50));
            foreach (var line in report.Split('\n', StringSplitOptions.RemoveEmptyEntries))
                Log(line.TrimEnd());

            MessageBox.Show(report, ok ? "테스트 통과" : "테스트 실패",
                MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            Log($"[테스트 예외] {ex.Message}");
        }
        finally
        {
            SetControlsEnabled(true);
        }
    }

    private void Log(string msg)
    {
        lstLog.Items.Add($"[{DateTime.Now:HH:mm:ss}] {msg}");
        if (lstLog.Items.Count > 0)
            lstLog.TopIndex = lstLog.Items.Count - 1;
    }
}
