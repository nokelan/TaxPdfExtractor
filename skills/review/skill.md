---
name: review
description: TaxPdfExtractor 코드 리뷰 — PDF 파싱, SafeSave 패턴, 예외 처리, Excel 출력 품질 점검
---

# TaxPdfExtractor 코드 리뷰

지정된 파일 또는 최근 변경 파일을 아래 기준으로 점검하고 문제점과 개선안을 보고한다.

## 점검 항목

### 1. 예외 처리
- 빈 catch 블록 존재 여부 (`catch { }` 또는 `catch (Exception) { }`)
- 파일 I/O 경로 (SafeSave 임시 파일 삭제 등): `Debug.WriteLine` 로그 존재 여부
- 파싱 실패 시 Vision API fallback 정상 동작 여부

### 2. SafeSave 패턴
- Excel 파일을 직접 덮어쓰지 않고 임시파일 → rename 방식 사용 여부
- 임시 파일 삭제 실패 시 `Debug.WriteLine` 처리 여부
- rename 실패 시 원본 파일 보호 여부

### 3. PDF 파싱 우선순위
- PdfPig 우선 처리 → 스캔 PDF에만 Vision API 적용 여부
- Vision API 호출 전 스캔 여부 판별 로직 존재 여부

### 4. 일반 C# 품질
- SRP 위반: 한 메서드에서 파싱 + 저장 + UI 처리 동시 수행 여부
- Designer.cs 내 람다식 사용 여부 (`=>` 연산자)
- `async void` 남용 (이벤트 핸들러 외 사용 금지)

## 출력 형식

```
## 리뷰 결과: [파일명]

### 위험 (즉시 수정)
- [줄번호] 문제 설명 → 수정 방법

### 경고 (권장 수정)
- [줄번호] 문제 설명 → 수정 방법

### 통과
- 항목명: OK
```
