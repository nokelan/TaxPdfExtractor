using System.Text.RegularExpressions;
using TaxPdfExtractor.Models;

namespace TaxPdfExtractor.Parsers;

public static class JibangseeSingoParser
{
    public static JibangseeSingoRecord Parse(string pdfPath)
    {
        var lines = PdfTextExtractor.ExtractLines(pdfPath);
        var full  = string.Join("\n", lines);
        var rec   = new JibangseeSingoRecord { 원본파일 = Path.GetFileName(pdfPath) };

        rec.성명         = FindName(lines);
        rec.주민등록번호 = ParseHelper.FindJumin(lines);
        rec.전화번호     = ParseHelper.FindPhone(lines);
        rec.주소         = ParseHelper.FindAddress(lines);
        rec.신고유형     = ParseHelper.DetectChecked(full, new[] { "예정신고", "확정신고", "수정신고", "기한 후 신고" });
        rec.양도일자     = ParseHelper.FindValueAfter(lines, "양도일자");
        rec.과세표준     = ParseHelper.FindAmountAfter(lines, "과 세 표 준");
        rec.세율         = FindRate(lines);
        rec.산출세액     = ParseHelper.FindAmountAfter(lines, "산 출 세 액");
        rec.납부할세액   = ParseHelper.FindAmountAfter(lines, "납 부(환급) 할 총 세 액");
        rec.세무대리인   = FindTaxAgent(lines);

        return rec;
    }

    private static string FindName(List<string> lines)
    {
        foreach (var line in lines)
        {
            if (!line.Contains("성 명") && !line.Contains("성명")) continue;
            var m = ParseHelper.NameRx.Match(line);
            if (m.Success) return m.Groups[1].Value;
        }
        return "";
    }

    private static string FindRate(List<string> lines)
    {
        foreach (var line in lines)
        {
            if (!line.Contains("세 율") && !line.Contains("세율")) continue;
            var m = ParseHelper.PercentRx.Match(line);
            if (m.Success) return m.Value;
        }
        return "";
    }

    private static string FindTaxAgent(List<string> lines)
    {
        foreach (var line in lines)
        {
            if (!line.Contains("세무대리인")) continue;
            var m = Regex.Match(line, @"세무대리인\s+([가-힣A-Za-z()]+)");
            if (m.Success) return m.Groups[1].Value;
        }
        return "";
    }
}
