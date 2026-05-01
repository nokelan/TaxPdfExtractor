# TaxPdfExtractor 프로젝트 컨텍스트

## 프로젝트 개요
- 세금계산서 PDF 파싱 및 Excel 출력 WinForms 앱 (.NET 8.0, C#)
- PdfPig로 PDF 텍스트 추출, Google Vision API로 스캔 PDF fallback
- ClosedXML로 Excel 출력

## 핵심 클래스 구조
- `Services/ExcelExporter.cs` — Excel 파일 생성 (SafeSave 패턴)
- `Services/PdfParser.cs` — PDF 파싱 (PdfPig 우선, Vision API fallback)
- `ErrorLogger.cs` — 오류 로그 기록

## 코딩 규칙
- PDF 파싱: Google Vision API 우선 (스캔 PDF에만 수동 fallback)
- SafeSave: 임시 파일 → rename 패턴 (기존 파일 보호)
- 빈 catch 금지 → `Debug.WriteLine` 필수 (파일 I/O 경로)
- SQLite DB 변경 시 반드시 백업 먼저
- 로그: `ErrorLogger.Log(errorType, page, row, customer, ex, selector)`

## /review 스킬
코드 리뷰가 필요하면 `/review` 를 입력하세요.
