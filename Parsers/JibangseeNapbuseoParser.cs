using System.Text.RegularExpressions;
using TaxPdfExtractor.Models;

namespace TaxPdfExtractor.Parsers;

public static class JibangseeNapbuseoParser
{
    public static JibangseeNapbuseoRecord Parse(string pdfPath)
    {
        var lines = PdfTextExtractor.ExtractLines(pdfPath);
        var rec   = new JibangseeNapbuseoRecord { 원본파일 = Path.GetFileName(pdfPath) };

        rec.성명         = FindName(lines);
        rec.주민등록번호 = ParseHelper.FindJumin(lines);
        rec.주소         = ParseHelper.FindAddress(lines);
        rec.납부금액     = ParseHelper.FindAmountAfter(lines, "납부세액");
        rec.납부기한     = ParseHelper.FindDueDate(lines);
        rec.전자납부번호 = FindElecNo(lines);
        rec.과세기관     = FindTaxOffice(lines);

        return rec;
    }

    private static string FindName(List<string> lines)
    {
        foreach (var line in lines)
        {
            if (line.Contains("납 세 자") || line.Contains("납세자"))
            {
                var m = Regex.Match(line, @"납\s*세\s*자[:\s]+([가-힣]{2,5})");
                if (m.Success) return m.Groups[1].Value;
            }
            if (line.Contains("성 명") || line.Contains("성명"))
            {
                var m = ParseHelper.NameRx.Match(line);
                if (m.Success) return m.Groups[1].Value;
            }
        }
        return "";
    }

    private static readonly Regex JibElecRx =
        new(@"\d{5}-\d-\d{2}-\d{2}-\d-\d{7}-\d", RegexOptions.Compiled);

    private static string FindElecNo(List<string> lines)
    {
        for (int i = 0; i < lines.Count; i++)
        {
            string line = lines[i];

            // 1순위: 한 줄에 전체 패턴 (11680-1-75-26-2-0010291-8)
            var m = JibElecRx.Match(line);
            if (m.Success) return m.Value;

            // 2순위: PDF 줄바꿈으로 잘린 경우 — 현재+다음 줄 합쳐서 재시도
            if (i + 1 < lines.Count)
            {
                string joined = line.Trim() + lines[i + 1].Trim();
                m = JibElecRx.Match(joined);
                if (m.Success) return m.Value;
            }

            // 3순위: 홈택스 형식 (전자납부번호:XXXX-...)
            m = ParseHelper.ElecNoDashRx.Match(line);
            if (m.Success) return m.Groups[1].Value;

            // 4순위: 텍스트 기반 ("전자납부번호" 뒤 숫자)
            m = Regex.Match(line, @"전자납부번호[:\s]*([\d\-]+)");
            if (m.Success) return m.Groups[1].Value;
        }
        return "";
    }

    private static string FindTaxOffice(List<string> lines)
    {
        foreach (var line in lines)
        {
            var m = Regex.Match(line, @"([가-힣]+구청장)");
            if (m.Success) return m.Value;
        }
        return "";
    }
}
