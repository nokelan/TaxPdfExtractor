using UglyToad.PdfPig;
using System.Text;

namespace TaxPdfExtractor.Parsers;

// 좌표 포함 단어 단위 데이터
public record PdfWord(int Page, string Text, double X, double Y, double Width, double Height);

/// <summary>
/// PDF 내 모든 단어의 좌표를 추출하는 디버그 유틸리티.
/// 새 파서를 설계하거나 좌표 오류를 디버깅할 때 사용.
///
/// 사용법:
///   PdfCoordDumper.DumpToTsv("파일.pdf", "output.tsv");
///   → TSV 파일을 Excel로 열면 각 단어의 정확한 위치 확인 가능
///
/// 좌표계: PDF 좌하단이 원점 (Y 위로 증가)
///   - X: 왼쪽 엣지
///   - Y: 아래쪽 엣지
/// </summary>
public static class PdfCoordDumper
{
    /// <summary>
    /// PDF 전체 단어 목록을 좌표 포함해 반환.
    /// 파서 내부에서 직접 호출용.
    /// </summary>
    public static List<PdfWord> Extract(string pdfPath)
    {
        var result = new List<PdfWord>();
        using var doc = PdfDocument.Open(pdfPath);

        int pageNum = 0;
        foreach (var page in doc.GetPages())
        {
            pageNum++;
            foreach (var word in page.GetWords())
            {
                result.Add(new PdfWord(
                    pageNum,
                    word.Text,
                    Math.Round(word.BoundingBox.Left,   2),
                    Math.Round(word.BoundingBox.Bottom, 2),
                    Math.Round(word.BoundingBox.Width,  2),
                    Math.Round(word.BoundingBox.Height, 2)));
            }
        }

        return result;
    }

    /// <summary>
    /// 좌표 정보를 TSV 파일로 저장 (Excel에서 열어 확인).
    /// 파서 설계 시 이 파일을 먼저 열어 X/Y 기준값을 잡는다.
    /// </summary>
    public static void DumpToTsv(string pdfPath, string outputPath)
    {
        var words = Extract(pdfPath);
        var sb    = new StringBuilder();
        sb.AppendLine("페이지\t텍스트\tX좌표\tY좌표\t폭\t높이");

        foreach (var w in words.OrderBy(w => w.Page).ThenByDescending(w => w.Y).ThenBy(w => w.X))
            sb.AppendLine($"{w.Page}\t{w.Text}\t{w.X}\t{w.Y}\t{w.Width}\t{w.Height}");

        File.WriteAllText(outputPath, sb.ToString(), System.Text.Encoding.UTF8);
    }

    /// <summary>
    /// 특정 Y 범위의 단어만 필터링 (행 단위 디버그용).
    /// </summary>
    public static List<PdfWord> FilterByYRange(List<PdfWord> words, double yMin, double yMax)
        => words.Where(w => w.Y >= yMin && w.Y <= yMax).OrderBy(w => w.X).ToList();

    /// <summary>
    /// 특정 키워드를 포함하는 단어들의 Y 좌표 목록 반환 (행 찾기용).
    /// </summary>
    public static List<double> FindYsOf(List<PdfWord> words, string keyword)
        => words
            .Where(w => w.Text.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            .Select(w => w.Y)
            .Distinct()
            .OrderDescending()
            .ToList();
}
