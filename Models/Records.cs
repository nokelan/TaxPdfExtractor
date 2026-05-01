namespace TaxPdfExtractor.Models;

// 공통 베이스
// 고객키는 FolderScanner에서 폴더명 기준으로 단일 결정 — 파서에서 세팅 금지
public abstract class BaseRecord
{
    public string 고객키  { get; set; } = "";
    public string 원본파일 { get; set; } = "";
}

// 양도소득세 신고 및 납부계산서
public class SingoNapbuRecord : BaseRecord
{
    public string 관리번호      { get; set; } = "";
    public string 신고유형      { get; set; } = "";  // 예정/확정/수정/기한후
    public string 성명          { get; set; } = "";
    public string 주민등록번호  { get; set; } = "";
    public string 전화번호      { get; set; } = "";
    public string 주소          { get; set; } = "";
    public string 양도소득금액  { get; set; } = "";  // ④
    public string 양도소득기본공제 { get; set; } = ""; // ⑦
    public string 과세표준      { get; set; } = "";  // ⑧
    public string 세율          { get; set; } = "";  // ⑨
    public string 산출세액      { get; set; } = "";  // ⑩
    public string 납부할세액    { get; set; } = "";  // ⑱
    public string 분납할세액    { get; set; } = "";  // ⑲
    public string 납부세액      { get; set; } = "";  // ⑳
    public string 세무대리인    { get; set; } = "";
}

// 주식등 양도소득금액 계산명세서 (별지 제84호서식 부표 2)
// 보유 종목 1건당 레코드 1개 생성 (다중 보유 시 여러 행)
public class GyesanJusiksRecord : BaseRecord
{
    public string 관리번호             { get; set; } = "";
    public string 보유번호             { get; set; } = "";  // 종목 순번 (1, 2 ...)
    public string 국가명               { get; set; } = "";  // ② 해외주식 국가
    public string 국내외구분           { get; set; } = "";  // ③ 국내/국외
    public string 주식종류코드         { get; set; } = "";  // ④
    public string 양도유형             { get; set; } = "";  // ⑤
    public string 취득유형             { get; set; } = "";  // ⑥
    public string 양도주식수           { get; set; } = "";  // ⑦
    public string 양도일               { get; set; } = "";  // ⑧
    public string 주당양도가액         { get; set; } = "";  // ⑨
    public string 양도가액             { get; set; } = "";  // ⑩
    public string 취득일               { get; set; } = "";  // ⑪
    public string 주당취득가액         { get; set; } = "";  // ⑫
    public string 취득가액             { get; set; } = "";  // ⑬
    public string 필요경비             { get; set; } = "";  // ⑭
    public string 전체양도소득금액     { get; set; } = "";  // 전체
    public string 비과세양도소득금액   { get; set; } = "";  // 비과세
    public string 과세대상양도소득금액 { get; set; } = "";  // ⑮
    public string 감면소득금액         { get; set; } = "";  // ⑯
    public string 과세이연여부         { get; set; } = "";  // ⑱
}

// 양도소득세 신고서 접수증
public class JeopsujungRecord : BaseRecord
{
    public string 사용자ID    { get; set; } = "";
    public string 사용자명    { get; set; } = "";
    public string 접수번호    { get; set; } = "";
    public string 접수일시    { get; set; } = "";
    public string 접수결과    { get; set; } = "";
    public string 성명        { get; set; } = "";
    public string 주민등록번호 { get; set; } = "";
    public string 신고서종류  { get; set; } = "";
    public string 신고구분    { get; set; } = "";
    public string 양도연월    { get; set; } = "";
    public string 과세표준    { get; set; } = "";
    public string 납부할세액  { get; set; } = "";
    public string 분납할세액  { get; set; } = "";
    public string 납부세액    { get; set; } = "";
}

// 양도소득세 납부서 (납부서1, 납부서2 공통)
public class NapbuseoRecord : BaseRecord
{
    public string 전자납부번호  { get; set; } = "";
    public string 성명          { get; set; } = "";
    public string 주민등록번호  { get; set; } = "";
    public string 주소          { get; set; } = "";
    public string 연도기분      { get; set; } = "";
    public string 양도소득세    { get; set; } = "";
    public string 합계          { get; set; } = "";
    public string 납부기한      { get; set; } = "";
    public string 세무서명      { get; set; } = "";
    public string 납부구분      { get; set; } = "";  // 1차 or 분납
}

// 지방세 신고 및 납부계산서
public class JibangseeSingoRecord : BaseRecord
{
    public string 성명          { get; set; } = "";
    public string 주민등록번호  { get; set; } = "";
    public string 전화번호      { get; set; } = "";
    public string 주소          { get; set; } = "";
    public string 신고유형      { get; set; } = "";
    public string 양도일자      { get; set; } = "";
    public string 과세표준      { get; set; } = "";  // ⑤
    public string 세율          { get; set; } = "";  // ⑥
    public string 산출세액      { get; set; } = "";  // ⑦
    public string 납부할세액    { get; set; } = "";  // ⑮
    public string 세무대리인    { get; set; } = "";
}

// 지방세 납부서
public class JibangseeNapbuseoRecord : BaseRecord
{
    public string 성명          { get; set; } = "";
    public string 주민등록번호  { get; set; } = "";
    public string 주소          { get; set; } = "";
    public string 납부금액      { get; set; } = "";
    public string 납부기한      { get; set; } = "";
    public string 전자납부번호  { get; set; } = "";
    public string 과세기관      { get; set; } = "";
}
