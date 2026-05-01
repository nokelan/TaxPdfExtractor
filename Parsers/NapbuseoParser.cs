using System.Text.RegularExpressions;
using TaxPdfExtractor.Models;

namespace TaxPdfExtractor.Parsers;

public static class NapbuseoParser
{
    public static NapbuseoRecord Parse(string pdfPath)
    {
        var lines = PdfTextExtractor.ExtractLines(pdfPath);
        var full  = string.Join("\n", lines);
        var rec   = new NapbuseoRecord { 원본파일 = Path.GetFileName(pdfPath) };

        rec.전자납부번호 = FindElecNo(lines);
        rec.성명         = FindName(lines);
        rec.주민등록번호 = ParseHelper.FindJumin(lines);
        rec.주소         = ParseHelper.FindAddress(lines, "사업장");
        rec.연도기분     = ParseHelper.FindValueAfter(lines, "연도/기분");
        rec.양도소득세   = ParseHelper.FindAmountAfter(lines, "양도소득세");
        rec.합계         = ParseHelper.FindAmountAfter(lines, "계");
        rec.납부기한     = ParseHelper.FindDueDate(lines);
        rec.세무서명     = FindTaxOffice(lines);
        rec.납부구분     = DetermineType(full);

        return rec;
    }

    private static string FindElecNo(List<string> lines)
    {
        foreach (var line in lines)
        {
            var m = ParseHelper.ElecNoDashRx.Match(line);
            if (m.Success) return m.Groups[1].Value;
            m = Regex.Match(line, @"전자납부번호[:\s]*([0-9\-]+)");
            if (m.Success) return m.Groups[1].Value;
        }
        return "";
    }

    private static string FindName(List<string> lines)
    {
        foreach (var line in lines)
        {
            if (!line.Contains("상호") && !line.Contains("성명")) continue;
            var m = Regex.Match(line, @"(?:상호|성명)[^가-힣]*([가-힣]{2,5})");
            if (m.Success) return m.Groups[1].Value;
        }
        return "";
    }

    private static string FindTaxOffice(List<string> lines)
    {
        foreach (var line in lines)
        {
            if (!line.Contains("세무서")) continue;
            var m = Regex.Match(line, @"([가-힣]+)\s*세무서");
            if (m.Success) return m.Value;
        }
        return "";
    }

    private static string DetermineType(string text)
    {
        // 납부기한 월로 구분: 8월 마감 = 분납, 6월 마감 = 1차
        if ((text.Contains("08월") || text.Contains("8월")) && text.Contains("분납"))
            return "분납";
        return "1차";
    }
}
