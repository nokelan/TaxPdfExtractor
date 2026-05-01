using System.Text.RegularExpressions;
using TaxPdfExtractor.Models;

namespace TaxPdfExtractor.Parsers;

/// <summary>
/// 주식등 양도소득금액 계산명세서 파서.
/// 서식: 소득세법 시행규칙 [별지 제84호서식 부표 2]
///
/// ─── 좌표 기반 추출 설계 ────────────────────────────────────────
/// 이 서식은 행×열 테이블. Y 좌표로 행을 식별, CENTER X로 열을 구분.
///   - 행 식별: 원형 번호 ①~⑱ 또는 키워드 → Y 앵커
///   - 열 판별: CENTER X 기준 (word.X + word.Width/2)
///       label  area : centerX <  LabelMaxX
///       합계   col  : centerX ∈ [LabelMaxX,           LabelMaxX + ColWidth)
///       보유1  col  : centerX ∈ [LabelMaxX + ColWidth, LabelMaxX + 2*ColWidth)
///       보유N  col  : offset N 적용
///
/// ─── 기준값 실측 결과 ────────────────────────────────────────────
/// PdfCoordDumper.DumpToTsv() → .coords.tsv 로 확인
///   LabelMaxX = 160   (레이블 마지막 문자 X+폭 ≈ 158)
///   ColWidth  =  60   (합계 center ≈ 192, 보유1 center ≈ 242 → 간격 50 → 여유 60)
///
/// ─── 다행 텍스트 처리 ────────────────────────────────────────────
/// 셀 내 줄바꿈(예: "국외주식등-중" / "소기업외")은 Y 기준으로 묶어 공백 없이 합침.
/// </summary>
public static class GyesanJusiksParser
{
    // ── 좌표 기준값 ────────────────────────────────────────────────
    private const double LabelMaxX   = 160.0;
    private const double ColWidth    = 60.0;
    private const double YTolerance  = 6.0;   // 행 레이블 Y 탐색 오차
    private const double YDataTol    = 12.0;  // 데이터 추출 Y 오차 (다행 셀 대응)

    // ── 원형 번호 행 정의 ──────────────────────────────────────────
    // PDF에서 ①~⑱ 숫자가 행 레이블 역할 → StartsWith("①") 등으로 Y 앵커 탐색
    private static readonly (string Num, string Field)[] RowDefs =
    {
        ("③", "국내외구분"),
        ("④", "주식종류코드"),
        ("⑤", "양도유형"),
        ("⑥", "취득유형"),
        ("⑦", "양도주식수"),
        ("⑧", "양도일"),
        ("⑨", "주당양도가액"),
        ("⑩", "양도가액"),
        ("⑪", "취득일"),
        ("⑫", "주당취득가액"),
        ("⑬", "취득가액"),
        ("⑭", "필요경비"),
        ("⑮", "과세대상양도소득금액"),
        ("⑯", "감면소득금액"),
        ("⑱", "과세이연여부"),
    };

    // ── 키워드 행 정의 (원형 번호 없는 행) ──────────────────────────
    // ② 국가명: "국가명)" 레이블이 ② 최하단 → Y가 데이터("미국")에 가장 가까움
    // 전체/비과세: 별도 하위 셀 구조
    private static readonly (string Keyword, string Field)[] KeywordRowDefs =
    {
        ("국가명",   "국가명"),
        ("전 체",    "전체양도소득금액"),
        ("비 과 세", "비과세양도소득금액"),
    };

    private static readonly Regex AmountRx =
        new(@"[\d,]{4,}", RegexOptions.Compiled);
    private static readonly Regex DateRx =
        new(@"\d{4}[.\-]\d{2}[.\-]\d{2}", RegexOptions.Compiled);

    // ─────────────────────────────────────────────────────────────
    // 공개 API
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// 보유 종목 수만큼 레코드를 반환 (단일 종목이면 1건).
    /// 합계 열은 중복이므로 제외하고 개별 보유 열만 생성.
    /// </summary>
    public static List<GyesanJusiksRecord> Parse(string pdfPath)
    {
        var words    = PdfCoordDumper.Extract(pdfPath);
        var mgmtNo   = ExtractManagementNo(words);
        int colCount = DetectDataColumnCount(words);

        // 단일 보유: 합계 = 개별이므로 합계 열(offset 0) 사용
        // 다중 보유: 개별 열(offset 1..N) 사용
        int holdings   = colCount <= 1 ? 1 : colCount - 1;
        var result     = new List<GyesanJusiksRecord>();

        for (int i = 0; i < holdings; i++)
        {
            int offset = colCount <= 1 ? 0 : i + 1;
            result.Add(BuildRecord(pdfPath, words, mgmtNo, offset, i + 1));
        }

        return result;
    }

    /// <summary>
    /// 디버그: 이 PDF 좌표 전체를 TSV로 저장.
    /// 결과가 이상할 때 outputTsvPath를 Excel로 열어 실제 X/Y 확인 후
    /// LabelMaxX / ColWidth 를 수정한다.
    /// </summary>
    public static void DumpCoords(string pdfPath, string outputTsvPath)
        => PdfCoordDumper.DumpToTsv(pdfPath, outputTsvPath);

    // ─────────────────────────────────────────────────────────────
    // 레코드 빌드
    // ─────────────────────────────────────────────────────────────

    private static GyesanJusiksRecord BuildRecord(
        string pdfPath, List<PdfWord> words,
        string mgmtNo, int colOffset, int holdingNo)
    {
        var rec = new GyesanJusiksRecord
        {
            원본파일 = Path.GetFileName(pdfPath),
            관리번호 = mgmtNo,
            보유번호 = holdingNo.ToString(),
        };

        foreach (var (num, field) in RowDefs)
        {
            double? y = FindYByCircledNum(words, num);
            if (y == null) continue;
            string val = GetValueAtColumn(words, y.Value, colOffset);
            AssignField(rec, field, val);
        }

        foreach (var (kw, field) in KeywordRowDefs)
        {
            double? y = FindYByLabelKeyword(words, kw);
            if (y == null) continue;
            string val = GetValueAtColumn(words, y.Value, colOffset);
            if (!string.IsNullOrWhiteSpace(val))
                AssignField(rec, field, val);
        }

        return rec;
    }

    private static void AssignField(GyesanJusiksRecord rec, string field, string raw)
    {
        switch (field)
        {
            case "국내외구분":           rec.국내외구분           = raw.Trim(); break;
            case "주식종류코드":         rec.주식종류코드         = raw.Trim(); break;
            case "양도유형":             rec.양도유형             = raw.Trim(); break;
            case "취득유형":             rec.취득유형             = raw.Trim(); break;
            case "양도주식수":           rec.양도주식수           = raw.Trim(); break;
            case "양도일":               rec.양도일               = ExtractDate(raw); break;
            case "주당양도가액":          rec.주당양도가액         = ExtractAmount(raw); break;
            case "양도가액":             rec.양도가액             = ExtractAmount(raw); break;
            case "취득일":               rec.취득일               = ExtractDate(raw); break;
            case "주당취득가액":          rec.주당취득가액         = ExtractAmount(raw); break;
            case "취득가액":             rec.취득가액             = ExtractAmount(raw); break;
            case "필요경비":             rec.필요경비             = ExtractAmount(raw); break;
            case "전체양도소득금액":      rec.전체양도소득금액     = ExtractAmount(raw); break;
            case "비과세양도소득금액":    rec.비과세양도소득금액   = ExtractAmount(raw); break;
            case "과세대상양도소득금액":  rec.과세대상양도소득금액 = ExtractAmount(raw); break;
            case "감면소득금액":         rec.감면소득금액         = ExtractAmount(raw); break;
            case "과세이연여부":         rec.과세이연여부         = raw.Trim(); break;
            case "국가명":
                if (string.IsNullOrEmpty(rec.국가명)) rec.국가명 = raw.Trim();
                break;
        }
    }

    // ─────────────────────────────────────────────────────────────
    // 열 개수 감지
    // ─────────────────────────────────────────────────────────────

    // ⑩ 양도가액 행의 데이터 열 수 = 합계(1) + 보유N 개수
    private static int DetectDataColumnCount(List<PdfWord> words)
    {
        double? y = FindYByCircledNum(words, "⑩");
        if (y == null) return 1;

        var cols = GetDataWords(words, y.Value)
            .Where(w => AmountRx.IsMatch(w.Text))
            .GroupBy(w => (int)(((w.X + w.Width / 2.0) - LabelMaxX) / ColWidth))
            .Count();

        return cols > 0 ? cols : 1;
    }

    // ─────────────────────────────────────────────────────────────
    // 특정 열의 값 가져오기
    // ─────────────────────────────────────────────────────────────

    // colOffset 0 = 합계, 1 = 보유1, 2 = 보유2 ...
    // CENTER X 기준으로 열 판별 (폭 넓은 단어가 경계에 걸려도 정확히 처리)
    private static string GetValueAtColumn(List<PdfWord> words, double rowY, int colOffset)
    {
        double xMin = LabelMaxX + ColWidth * colOffset;
        double xMax = xMin + ColWidth;

        // 다행 셀 대응: YDataTol(12pt)로 넓게 수집
        var inCol = words
            .Where(w =>
                Math.Abs(w.Y - rowY) <= YDataTol &&
                (w.X + w.Width / 2.0) >= xMin &&
                (w.X + w.Width / 2.0) <  xMax)
            .ToList();

        if (inCol.Count == 0) return "";

        // 같은 열 내 다행 텍스트: Y 내림차순(화면 위→아래)으로 줄 구분 후 공백 없이 합침
        var text = inCol
            .GroupBy(w => Math.Round(w.Y, 0))
            .OrderByDescending(g => g.Key)
            .Select(g => string.Join("", g.OrderBy(w => w.X).Select(w => w.Text)));

        return string.Join("", text);
    }

    // ─────────────────────────────────────────────────────────────
    // Y 탐색 헬퍼
    // ─────────────────────────────────────────────────────────────

    // 원형 번호("③", "⑩" 등)가 단독이거나 단어에 내장된 경우 모두 처리
    private static double? FindYByCircledNum(List<PdfWord> words, string num)
    {
        var w = words.FirstOrDefault(w =>
            w.Text.Equals(num, StringComparison.Ordinal) ||
            w.Text.StartsWith(num, StringComparison.Ordinal));
        return w?.Y;
    }

    // 레이블 영역(X < LabelMaxX) 단어들을 Y 기준으로 묶어 키워드 탐색
    // 공백 분산 텍스트("전 체", "비 과 세")를 정규화 후 매칭
    private static double? FindYByLabelKeyword(List<PdfWord> words, string keyword)
    {
        string kwNorm = keyword.Replace(" ", "");

        var rows = words
            .Where(w => w.X < LabelMaxX)
            .GroupBy(w => Math.Round(w.Y / 6.0) * 6.0)
            .Select(g => (
                Y:    g.Average(w => w.Y),
                Norm: string.Join("", g.OrderBy(w => w.X).Select(w => w.Text))
            ));

        foreach (var row in rows)
        {
            if (row.Norm.Contains(kwNorm, StringComparison.OrdinalIgnoreCase))
                return row.Y;
        }
        return null;
    }

    // 레이블 우측 데이터 단어 (CENTER X > LabelMaxX)
    private static List<PdfWord> GetDataWords(List<PdfWord> words, double y)
        => words
            .Where(w => Math.Abs(w.Y - y) <= YTolerance &&
                        (w.X + w.Width / 2.0) > LabelMaxX)
            .OrderBy(w => w.X)
            .ToList();

    // ─────────────────────────────────────────────────────────────
    // 관리번호 / 금액 / 날짜
    // ─────────────────────────────────────────────────────────────

    private static string ExtractManagementNo(List<PdfWord> words)
    {
        foreach (var w in words)
        {
            var m = ParseHelper.ManagementNoRx.Match(w.Text);
            if (m.Success) return m.Value;
        }
        return "";
    }

    private static string ExtractAmount(string raw)
    {
        var m = AmountRx.Match(raw.Replace(" ", ""));
        return m.Success ? m.Value : "";
    }

    private static string ExtractDate(string raw)
    {
        var m = DateRx.Match(raw.Replace(" ", ""));
        return m.Success ? m.Value : "";
    }
}
