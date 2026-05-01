using System.Text.RegularExpressions;

namespace TaxPdfExtractor.Parsers;

public static class ParseHelper
{
    // ── 공통 정규식 (Compiled — 파서들이 공유) ─────────────────────
    public static readonly Regex ManagementNoRx  = new(@"\d{3}-\d{4}-\d{7}", RegexOptions.Compiled);
    public static readonly Regex JuminFullRx     = new(@"\d{6}-\d{7}", RegexOptions.Compiled);
    public static readonly Regex JuminMaskedRx   = new(@"\d{6}-[\*\d]{6,7}", RegexOptions.Compiled);
    public static readonly Regex PhoneRx         = new(@"0\d{1,2}[-–]\d{3,4}[-–]\d{4}", RegexOptions.Compiled);
    public static readonly Regex NameRx          = new(@"성\s*명\s+([가-힣]{2,5})", RegexOptions.Compiled);
    public static readonly Regex PercentRx       = new(@"[\d.]+%", RegexOptions.Compiled);
    public static readonly Regex DateDotRx       = new(@"\d{4}\.\d{2}\.\d{2}", RegexOptions.Compiled);
    public static readonly Regex DateDashRx      = new(@"\d{4}-\d{2}-\d{2}", RegexOptions.Compiled);
    public static readonly Regex DateKorRx       = new(@"\d{4}년\s*\d{1,2}월\s*\d{1,2}일", RegexOptions.Compiled);
    public static readonly Regex ReceiptNoRx     = new(@"\d{3}-\d{4}-\d{1,2}-\d{12,}", RegexOptions.Compiled);
    public static readonly Regex ElecNoDashRx    = new(@"\(전자납부번호:([0-9\-]+)\)", RegexOptions.Compiled);
    public static readonly Regex AddressPrefixRx = new(@"(서울|부산|대구|인천|광주|대전|울산|세종|경기|강원|충|전|경|제주).+", RegexOptions.Compiled);

    // 쉼표 구분 금액(1,000 이상) 또는 5자리 이상 순수 숫자
    private static readonly Regex AmountRx = new(@"\d{1,3}(?:,\d{3})+|\d{5,}", RegexOptions.Compiled);

    // ── 금액 추출 ──────────────────────────────────────────────────
    public static string FindAmountAfter(List<string> lines, string keyword, int searchRange = 3)
    {
        for (int i = 0; i < lines.Count; i++)
        {
            if (!lines[i].Contains(keyword)) continue;
            for (int j = i; j < Math.Min(i + searchRange + 1, lines.Count); j++)
            {
                var m = AmountRx.Match(lines[j]);
                if (m.Success) return m.Value;
            }
        }
        return "";
    }

    // ── 키워드 뒤 텍스트 ──────────────────────────────────────────
    public static string FindValueAfter(List<string> lines, string keyword, int maxLen = 100)
    {
        foreach (var line in lines)
        {
            int idx = line.IndexOf(keyword, StringComparison.Ordinal);
            if (idx < 0) continue;
            string val = line[(idx + keyword.Length)..].Trim();
            return val.Length > maxLen ? val[..maxLen] : val;
        }
        return "";
    }

    // ── 체크박스 감지 ─────────────────────────────────────────────
    public static string DetectChecked(string text, string[] options)
    {
        foreach (var opt in options)
        {
            if (Regex.IsMatch(text,
                $@"([☑✓√\[]\s*[√✓]?\s*\]?\s*{Regex.Escape(opt)}|{Regex.Escape(opt)}\s*[☑✓√])"))
                return opt;
        }
        return "";
    }

    // ── 날짜 추출 ─────────────────────────────────────────────────
    public static string ExtractDate(string line)
    {
        var m = DateDotRx.Match(line);
        if (m.Success) return m.Value;
        m = DateDashRx.Match(line);
        if (m.Success) return m.Value;
        m = DateKorRx.Match(line);
        return m.Success ? m.Value.Trim() : "";
    }

    // ── 납부기한 추출 ────────────────────────────────────────────
    public static string FindDueDate(List<string> lines, string keyword = "납부기한")
    {
        foreach (var line in lines)
        {
            if (!line.Contains(keyword)) continue;
            string date = ExtractDate(line);
            if (!string.IsNullOrEmpty(date)) return date;
        }
        return "";
    }

    // ── 주민등록번호 추출 (전체 or 마스킹) ───────────────────────
    public static string FindJumin(List<string> lines)
    {
        foreach (var line in lines)
        {
            var m = JuminFullRx.Match(line);
            if (m.Success) return m.Value;
            m = JuminMaskedRx.Match(line);
            if (m.Success) return m.Value;
        }
        return "";
    }

    // ── 전화번호 추출 ─────────────────────────────────────────────
    public static string FindPhone(List<string> lines)
    {
        foreach (var line in lines)
        {
            if (!line.Contains("전 화") && !line.Contains("전화")) continue;
            var m = PhoneRx.Match(line);
            if (m.Success) return m.Value;
        }
        return "";
    }

    // ── 주소 추출 ─────────────────────────────────────────────────
    // 라벨과 주소가 같은 줄에 있거나, 라벨 이후 3줄 이내에 있는 경우 모두 처리
    public static string FindAddress(List<string> lines, string addressKeyword = "주 소")
    {
        for (int i = 0; i < lines.Count; i++)
        {
            if (!lines[i].Contains(addressKeyword) && !lines[i].Contains("주소")) continue;
            for (int j = i; j < Math.Min(i + 4, lines.Count); j++)
            {
                var m = AddressPrefixRx.Match(lines[j]);
                if (m.Success) return m.Value.Trim();
            }
        }
        return "";
    }
}
