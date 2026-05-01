namespace TaxPdfExtractor.Models;

public enum DocumentType
{
    Unknown,
    SingoNapbu,         // 양도소득세 신고 및 납부계산서
    GyesanJusiks,       // 주식등 양도소득금액 계산명세서 (별지 제84호서식 부표 2)
    Jeopsujung,         // 양도소득세 신고서 접수증
    Napbuseo,           // 양도소득세 납부서
    JibangseeSingo,     // 지방세 신고 및 납부계산서
    JibangseeNapbuseo   // 지방세 납부서
}

public enum PdfReadResult
{
    Digital,     // 텍스트 추출 가능한 정상 PDF
    ImageBased,  // 열리지만 텍스트 없음 (스캔 이미지 PDF)
    Unreadable   // 파일 손상 / 권한 없음 / 암호화 등 열기 자체 실패
}
