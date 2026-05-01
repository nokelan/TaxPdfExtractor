using System.Text.RegularExpressions;
using TaxPdfExtractor.Models;

namespace TaxPdfExtractor.Parsers;

public static class JeopsujungParser
{
    private static readonly Regex AmountRx = new(@"\d{1,3}(?:,\d{3})+|\d{5,}", RegexOptions.Compiled);
    private static readonly Regex KorNameRx = new(@"^[가-힣]{2,5}$", RegexOptions.Compiled);

    public static JeopsujungRecord Parse(string pdfPath)
    {
        var words = PdfCoordDumper.Extract(pdfPath);
        var lines = PdfTextExtractor.ExtractLines(pdfPath);
        var rec   = new JeopsujungRecord { 원본파일 = Path.GetFileName(pdfPath) };

        rec.사용자ID     = NextWord(words, "사용자ID");
        rec.사용자명     = NextWord(words, "사용자명");
        rec.접수번호     = FindReceiptNo(lines);
        rec.접수일시     = FindReceiptDate(lines);
        rec.접수결과     = NextWord(words, "접수결과");
        rec.성명         = FindName(words);
        rec.주민등록번호 = ParseHelper.FindJumin(lines);
        rec.신고서종류   = NextWord(words, "신고서종류");
        rec.신고구분     = NextWord(words, "신고구분");
        rec.양도연월     = NextWord(words, "양도연월");
        rec.과세표준     = FindAmountAtRow(words, "양도소득세과세표준");
        rec.납부할세액   = FindAmountAboveLabel(words, "납부(환급)할세액");
        rec.분납할세액   = FindAmountAboveLabel(words, "분납할세액");
        rec.납부세액     = FindAmountAboveLabel(words, "납부세액");

        return rec;
    }

    // ── 라벨과 같은 Y에서 오른쪽 첫 번째 단어 반환 ─────────────────
    private static string NextWord(List<PdfWord> words, string label)
    {
        var lw = words.FirstOrDefault(w => w.Text == label);
        if (lw == null) return "";
        return words
            .Where(w => Math.Abs(w.Y - lw.Y) < 3 && w.X > lw.X + lw.Width - 1)
            .OrderBy(w => w.X)
            .FirstOrDefault()?.Text ?? "";
    }

    // ── 라벨과 같은 Y에서 금액 패턴 단어 반환 ──────────────────────
    private static string FindAmountAtRow(List<PdfWord> words, string label)
    {
        var lw = words.FirstOrDefault(w => w.Text == label);
        if (lw == null) return "";
        return words
            .Where(w => Math.Abs(w.Y - lw.Y) < 3 && AmountRx.IsMatch(w.Text))
            .OrderBy(w => w.X)
            .FirstOrDefault()?.Text ?? "";
    }

    // ── 라벨 위(Y+delta)에 있는 첫 번째(좌측) 금액 반환 ───────────
    // 접수증 상세내역 테이블은 라벨이 아래, 금액이 위에 있는 구조
    private static string FindAmountAboveLabel(List<PdfWord> words, string label, double yDelta = 12)
    {
        // 동일 라벨이 여러 열에 있을 경우 가장 왼쪽 기준
        var lw = words.Where(w => w.Text == label).OrderBy(w => w.X).FirstOrDefault();
        if (lw == null) return "";

        return words
            .Where(w => w.Y > lw.Y && w.Y <= lw.Y + yDelta && AmountRx.IsMatch(w.Text))
            .OrderBy(w => w.X)
            .FirstOrDefault()?.Text ?? "";
    }

    // ── 성명: 상호(성명) 라벨 오른쪽 첫 번째 한글 이름 ─────────────
    private static string FindName(List<PdfWord> words)
    {
        var lw = words.FirstOrDefault(w => w.Text.Contains("성명"));
        if (lw == null) return "";
        return words
            .Where(w => Math.Abs(w.Y - lw.Y) < 3 && w.X > lw.X && KorNameRx.IsMatch(w.Text))
            .OrderBy(w => w.X)
            .FirstOrDefault()?.Text ?? "";
    }

    // ── 접수번호: 정규식 매칭 ────────────────────────────────────────
    private static string FindReceiptNo(List<string> lines)
    {
        foreach (var line in lines)
        {
            var m = ParseHelper.ReceiptNoRx.Match(line);
            if (m.Success) return m.Value;
        }
        return "";
    }

    // ── 접수일시: "접수일시" 포함 라인에서 날짜+시간 추출 ───────────
    private static string FindReceiptDate(List<string> lines)
    {
        foreach (var line in lines)
        {
            if (!line.Contains("접수일시")) continue;
            var m = Regex.Match(line, @"\d{4}-\d{2}-\d{2}\s+\d{2}:\d{2}:\d{2}");
            if (m.Success) return m.Value;
        }
        return "";
    }
}
