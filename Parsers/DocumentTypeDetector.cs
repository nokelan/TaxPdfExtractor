using TaxPdfExtractor.Models;

namespace TaxPdfExtractor.Parsers;

public static class DocumentTypeDetector
{
    private record Score(DocumentType Type, int Points);

    public static DocumentType Detect(string pdfText)
    {
        var scores = new[]
        {
            Evaluate(pdfText, DocumentType.SingoNapbu, new[]
            {
                ("신고및납부계산서",    3),
                ("소득세법시행규칙",    2),
                ("양도소득세",          1),
                ("개인지방소득세",      -5),  // 지방세 문서 배제
            }),
            Evaluate(pdfText, DocumentType.GyesanJusiks, new[]
            {
                // PdfPig는 붙어있는 한글을 단일 단어로 추출 → 공백 없는 형태로 매칭
                ("주식등양도소득금액계산명세서",  8),
                ("별지제84호서식부표",             4),
                ("양도주식취득유형별내용",          3),
            }),
            Evaluate(pdfText, DocumentType.Jeopsujung, new[]
            {
                ("신고서 접수증",    5),
                ("접수되었습니다",   3),
                ("접수번호",         2),
                ("사용자 ID",        1),
            }),
            Evaluate(pdfText, DocumentType.Napbuseo, new[]
            {
                ("영수증서(납세자용)", 5),
                ("납부서(수납기관용)", 3),
                ("전자납부번호",       2),
                ("양도소득세",         1),
                ("개인지방소득세",    -5),  // 지방세 문서 배제
            }),
            Evaluate(pdfText, DocumentType.JibangseeSingo, new[]
            {
                ("개인지방소득세",              5),
                ("과세표준 신고 및 납부계산서", 4),
                ("지방세법 시행규칙",           2),
            }),
            Evaluate(pdfText, DocumentType.JibangseeNapbuseo, new[]
            {
                ("개인지방소득세 납부서",    6),
                ("지방소득세",               3),
                ("구청장",                   2),
                ("과세표준 신고 및 납부계산서", -4),  // SingoNapbu 배제
            }),
        };

        var best = scores.OrderByDescending(s => s.Points).First();
        return best.Points >= 3 ? best.Type : DocumentType.Unknown;
    }

    private static Score Evaluate(string text, DocumentType type, (string keyword, int weight)[] rules)
    {
        int total = rules.Sum(r => text.Contains(r.keyword) ? r.weight : 0);
        return new Score(type, total);
    }
}
