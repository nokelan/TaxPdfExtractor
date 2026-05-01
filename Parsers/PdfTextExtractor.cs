using TaxPdfExtractor.Models;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

namespace TaxPdfExtractor.Parsers;

public static class PdfTextExtractor
{
    /// <summary>
    /// PDF 전체 텍스트를 줄 단위 리스트로 반환 (Y좌표 기준 정렬)
    /// </summary>
    public static List<string> ExtractLines(string pdfPath)
    {
        var words = new List<(double x, double y, string text)>();

        using var doc = PdfDocument.Open(pdfPath);
        foreach (var page in doc.GetPages())
        {
            foreach (var word in page.GetWords())
            {
                words.Add((word.BoundingBox.Left, word.BoundingBox.Bottom, word.Text));
            }
        }

        // Y 좌표 내림차순(위→아래), 같은 줄은 X 오름차순
        var grouped = words
            .GroupBy(w => Math.Round(w.y, 0))
            .OrderByDescending(g => g.Key)
            .Select(g => string.Join(" ", g.OrderBy(w => w.x).Select(w => w.text)))
            .ToList();

        return grouped;
    }

    /// <summary>
    /// PDF 전체 텍스트를 하나의 문자열로 반환
    /// </summary>
    public static string ExtractAll(string pdfPath)
        => string.Join("\n", ExtractLines(pdfPath));

    /// <summary>
    /// PDF 판독 가능 여부를 3단계로 반환한다.
    /// Digital    — 텍스트 추출 가능
    /// ImageBased — 열리지만 텍스트 없음 (스캔 이미지)
    /// Unreadable — 파일 손상 / 잠금 / 권한 없음 등 열기 자체 실패
    /// </summary>
    public static PdfReadResult CheckReadability(string pdfPath, int threshold = 50)
    {
        // IO 오류(파일 없음, 잠금, 권한)는 Unreadable로 분류
        if (!File.Exists(pdfPath))
            return PdfReadResult.Unreadable;

        try
        {
            using var doc = PdfDocument.Open(pdfPath);
            int charCount = 0;
            foreach (var page in doc.GetPages())
            {
                foreach (var word in page.GetWords())
                {
                    charCount += word.Text.Length;
                    if (charCount >= threshold) return PdfReadResult.Digital;
                }
            }
            return charCount < threshold ? PdfReadResult.ImageBased : PdfReadResult.Digital;
        }
        catch (IOException)
        {
            return PdfReadResult.Unreadable;
        }
        catch (UnauthorizedAccessException)
        {
            return PdfReadResult.Unreadable;
        }
        catch
        {
            // PdfPig 파싱 실패 — 손상되거나 지원하지 않는 PDF 형식
            return PdfReadResult.Unreadable;
        }
    }
}
