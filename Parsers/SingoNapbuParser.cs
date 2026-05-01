using System.Text.RegularExpressions;
using TaxPdfExtractor.Models;

namespace TaxPdfExtractor.Parsers;

public static class SingoNapbuParser
{
    public static SingoNapbuRecord Parse(string pdfPath)
    {
        var lines = PdfTextExtractor.ExtractLines(pdfPath);
        var full  = string.Join("\n", lines);
        var rec   = new SingoNapbuRecord { 원본파일 = Path.GetFileName(pdfPath) };

        rec.관리번호     = FindManagementNo(lines);
        rec.신고유형     = ParseHelper.DetectChecked(full, new[] { "예정신고", "확정신고", "수정신고", "기한 후 신고" });
        rec.성명         = FindName(lines);
        rec.주민등록번호 = ParseHelper.FindJumin(lines);
        rec.전화번호     = ParseHelper.FindPhone(lines);
        rec.주소         = ParseHelper.FindAddress(lines);

        rec.양도소득금액     = ParseHelper.FindAmountAfter(lines, "양 도 소 득 금 액");
        rec.양도소득기본공제 = ParseHelper.FindAmountAfter(lines, "양 도 소 득 기 본 공 제");
        rec.과세표준         = ParseHelper.FindAmountAfter(lines, "과 세 표 준");
        rec.세율             = FindRate(lines);
        rec.산출세액         = ParseHelper.FindAmountAfter(lines, "산 출 세 액");
        rec.납부할세액       = ParseHelper.FindAmountAfter(lines, "납 부 할 세 액");
        rec.분납할세액       = ParseHelper.FindAmountAfter(lines, "분 납");
        rec.납부세액         = ParseHelper.FindAmountAfter(lines, "납 부 세 액");
        rec.세무대리인       = FindTaxAgent(lines);

        return rec;
    }

    private static string FindManagementNo(List<string> lines)
    {
        foreach (var line in lines)
        {
            var m = ParseHelper.ManagementNoRx.Match(line);
            if (m.Success) return m.Value;
        }
        return "";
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
            if (!line.Contains("세무대리인") && !line.Contains("세 무 대 리 인")) continue;
            var m = Regex.Match(line, @"([가-힣A-Za-z()（）]+세무법인|[가-힣]{2,5})\s*\(");
            if (m.Success) return m.Groups[1].Value.Trim();
        }
        return "";
    }
}
