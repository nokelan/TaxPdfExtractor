using ClosedXML.Excel;
using TaxPdfExtractor.Models;

namespace TaxPdfExtractor.Services;

public static class ExcelExporter
{
    // ═══════════════════════════════════════════════════════════════
    // 컬럼 정의 — 단일 진실의 원천 (Single Source of Truth)
    // 컬럼 추가/삭제/이름 변경은 여기서만 한다.
    // Export / ExportByCustomer / ExportMerged 모두 이 정의를 참조.
    // ═══════════════════════════════════════════════════════════════
    private static class Schema
    {
        // 첫 번째 열은 항상 "고객키". ExportByCustomer는 DropKey()로 제거.
        public static readonly string[] SingoNapbu =
            { "고객키", "관리번호", "신고유형", "성명", "주민등록번호", "전화번호", "주소",
              "양도소득금액", "양도소득기본공제", "과세표준", "세율",
              "산출세액", "납부할세액", "분납할세액", "납부세액", "세무대리인", "원본파일" };
        public static string[] SingoNapbuRow(SingoNapbuRecord r) =>
            new[] { r.고객키, r.관리번호, r.신고유형, r.성명, r.주민등록번호, r.전화번호, r.주소,
                    r.양도소득금액, r.양도소득기본공제, r.과세표준, r.세율,
                    r.산출세액, r.납부할세액, r.분납할세액, r.납부세액, r.세무대리인, r.원본파일 };

        public static readonly string[] GyesanJusiks =
            { "고객키", "관리번호", "보유번호", "국가명", "국내외구분", "주식종류코드",
              "양도유형", "취득유형", "양도주식수",
              "양도일", "주당양도가액", "양도가액",
              "취득일", "주당취득가액", "취득가액", "필요경비",
              "전체양도소득금액", "비과세양도소득금액", "과세대상양도소득금액",
              "감면소득금액", "과세이연여부", "원본파일" };
        public static string[] GyesanJusiksRow(GyesanJusiksRecord r) =>
            new[] { r.고객키, r.관리번호, r.보유번호, r.국가명, r.국내외구분, r.주식종류코드,
                    r.양도유형, r.취득유형, r.양도주식수,
                    r.양도일, r.주당양도가액, r.양도가액,
                    r.취득일, r.주당취득가액, r.취득가액, r.필요경비,
                    r.전체양도소득금액, r.비과세양도소득금액, r.과세대상양도소득금액,
                    r.감면소득금액, r.과세이연여부, r.원본파일 };

        public static readonly string[] Jeopsujung =
            { "고객키", "사용자ID", "사용자명", "접수번호", "접수일시", "접수결과",
              "성명", "주민등록번호", "신고서종류", "신고구분", "양도연월",
              "과세표준", "납부할세액", "분납할세액", "납부세액", "원본파일" };
        public static string[] JeopsujungRow(JeopsujungRecord r) =>
            new[] { r.고객키, r.사용자ID, r.사용자명, r.접수번호, r.접수일시, r.접수결과,
                    r.성명, r.주민등록번호, r.신고서종류, r.신고구분, r.양도연월,
                    r.과세표준, r.납부할세액, r.분납할세액, r.납부세액, r.원본파일 };

        public static readonly string[] Napbuseo =
            { "고객키", "전자납부번호", "성명", "주민등록번호", "주소",
              "연도기분", "양도소득세", "합계", "납부기한", "세무서명", "납부구분", "원본파일" };
        public static string[] NapbuseoRow(NapbuseoRecord r) =>
            new[] { r.고객키, r.전자납부번호, r.성명, r.주민등록번호, r.주소,
                    r.연도기분, r.양도소득세, r.합계, r.납부기한, r.세무서명, r.납부구분, r.원본파일 };

        public static readonly string[] JibangseeSingo =
            { "고객키", "성명", "주민등록번호", "전화번호", "주소", "신고유형",
              "양도일자", "과세표준", "세율", "산출세액", "납부할세액", "세무대리인", "원본파일" };
        public static string[] JibangseeSingoRow(JibangseeSingoRecord r) =>
            new[] { r.고객키, r.성명, r.주민등록번호, r.전화번호, r.주소, r.신고유형,
                    r.양도일자, r.과세표준, r.세율, r.산출세액, r.납부할세액, r.세무대리인, r.원본파일 };

        public static readonly string[] JibangseeNapbuseo =
            { "고객키", "성명", "주민등록번호", "주소", "납부금액", "납부기한", "전자납부번호", "과세기관", "원본파일" };
        public static string[] JibangseeNapbuseoRow(JibangseeNapbuseoRecord r) =>
            new[] { r.고객키, r.성명, r.주민등록번호, r.주소, r.납부금액, r.납부기한, r.전자납부번호, r.과세기관, r.원본파일 };

        // 고객키 열 제거 (ExportByCustomer: 파일 자체가 고객별이므로 불필요)
        public static string[]   DropKey(string[] cols) => cols[1..];
        public static string[]   DropKey(string[] row,  bool _) => row[1..];
    }

    // ── 오류목록 시트 생성 ────────────────────────────────────────
    private static void AddErrorSheet(XLWorkbook wb, List<string> errors)
    {
        var ws = wb.Worksheets.Add("오류목록");
        ws.Cell(1, 1).Value                      = "오류 내용";
        ws.Cell(1, 1).Style.Font.Bold            = true;
        ws.Cell(1, 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#C62828");
        ws.Cell(1, 1).Style.Font.FontColor       = XLColor.White;
        for (int i = 0; i < errors.Count; i++)
            ws.Cell(i + 2, 1).Value = errors[i];
        ws.Column(1).AdjustToContents();
        if (ws.Column(1).Width > 100) ws.Column(1).Width = 100;
        ws.SheetView.FreezeRows(1);
    }

    // ── 유형별 내보내기: PDF종류 1종 = 파일 1개 ───────────────────
    public static List<string> Export(FolderScanner.ScanResult result, string outputFolder, string suffix = "",
        List<string>? errors = null)
    {
        Directory.CreateDirectory(outputFolder);
        var created = new List<string>();

        if (result.SingoNapbu.Count > 0)
            created.Add(ExportList(result.SingoNapbu, outputFolder, $"신고납부계산서{suffix}",
                Schema.SingoNapbu, r => Schema.SingoNapbuRow(r)));

        if (result.GyesanJusiks.Count > 0)
            created.Add(ExportList(result.GyesanJusiks, outputFolder, $"주식계산명세서{suffix}",
                Schema.GyesanJusiks, r => Schema.GyesanJusiksRow(r)));

        if (result.Jeopsujung.Count > 0)
            created.Add(ExportList(result.Jeopsujung, outputFolder, $"신고서접수증{suffix}",
                Schema.Jeopsujung, r => Schema.JeopsujungRow(r)));

        if (result.Napbuseo.Count > 0)
            created.Add(ExportList(result.Napbuseo, outputFolder, $"납부서{suffix}",
                Schema.Napbuseo, r => Schema.NapbuseoRow(r)));

        if (result.JibangseeSingo.Count > 0)
            created.Add(ExportList(result.JibangseeSingo, outputFolder, $"지방세_신고납부계산서{suffix}",
                Schema.JibangseeSingo, r => Schema.JibangseeSingoRow(r)));

        if (result.JibangseeNapbuseo.Count > 0)
            created.Add(ExportList(result.JibangseeNapbuseo, outputFolder, $"지방세_납부서{suffix}",
                Schema.JibangseeNapbuseo, r => Schema.JibangseeNapbuseoRow(r)));

        if (errors != null && errors.Count > 0)
        {
            string errPath = Path.Combine(outputFolder, $"오류목록{suffix}.xlsx");
            using var ewb = new XLWorkbook();
            AddErrorSheet(ewb, errors);
            SafeSave(ewb, errPath);
            created.Add(errPath);
        }

        return created;
    }

    // ── 고객명별 내보내기: 고객 1명 = 파일 1개, 시트=PDF종류 ──────
    public static List<string> ExportByCustomer(FolderScanner.ScanResult result, string outputFolder, string suffix = "",
        List<string>? errors = null)
    {
        Directory.CreateDirectory(outputFolder);
        var created = new List<string>();

        var customers = result.SingoNapbu.Select(r => r.고객키)
            .Concat(result.GyesanJusiks.Select(r => r.고객키))
            .Concat(result.Jeopsujung.Select(r => r.고객키))
            .Concat(result.Napbuseo.Select(r => r.고객키))
            .Concat(result.JibangseeSingo.Select(r => r.고객키))
            .Concat(result.JibangseeNapbuseo.Select(r => r.고객키))
            .ToHashSet();

        foreach (var customer in customers.OrderBy(c => c))
        {
            using var wb = new XLWorkbook();
            bool hasSheet = false;

            void TryAdd<T>(List<T> all, string sheetName,
                string[] headers, Func<T, string[]> getRow) where T : BaseRecord
            {
                var rows = all.Where(r => r.고객키 == customer).ToList();
                if (rows.Count == 0) return;
                // 고객별 파일이므로 고객키 열 제거
                AddSheet(wb, sheetName, rows,
                    Schema.DropKey(headers),
                    r => Schema.DropKey(getRow(r), false));
                hasSheet = true;
            }

            TryAdd(result.SingoNapbu,       "신고납부계산서",  Schema.SingoNapbu,       r => Schema.SingoNapbuRow(r));
            TryAdd(result.GyesanJusiks,      "주식계산명세서",  Schema.GyesanJusiks,      r => Schema.GyesanJusiksRow(r));
            TryAdd(result.Jeopsujung,        "신고서접수증",    Schema.Jeopsujung,        r => Schema.JeopsujungRow(r));
            TryAdd(result.Napbuseo,          "납부서",          Schema.Napbuseo,          r => Schema.NapbuseoRow(r));
            TryAdd(result.JibangseeSingo,    "지방세_신고납부", Schema.JibangseeSingo,    r => Schema.JibangseeSingoRow(r));
            TryAdd(result.JibangseeNapbuseo, "지방세_납부서",   Schema.JibangseeNapbuseo, r => Schema.JibangseeNapbuseoRow(r));

            if (hasSheet)
            {
                string path = Path.Combine(outputFolder, $"{customer}{suffix}.xlsx");
                SafeSave(wb, path);
                created.Add(path);
            }
        }

        if (errors != null && errors.Count > 0)
        {
            string errPath = Path.Combine(outputFolder, $"오류목록{suffix}.xlsx");
            using var ewb = new XLWorkbook();
            AddErrorSheet(ewb, errors);
            SafeSave(ewb, errPath);
            created.Add(errPath);
        }

        return created;
    }

    // ── 통합 1파일: 시트=PDF종류, 행=전체 고객 ───────────────────
    public static string? ExportMerged(FolderScanner.ScanResult result, string outputFolder, string suffix = "",
        List<string>? errors = null)
    {
        bool hasData = result.SingoNapbu.Count > 0 || result.GyesanJusiks.Count > 0 ||
                       result.Jeopsujung.Count > 0  || result.Napbuseo.Count > 0 ||
                       result.JibangseeSingo.Count > 0 || result.JibangseeNapbuseo.Count > 0;
        if (!hasData) return null;

        Directory.CreateDirectory(outputFolder);
        using var wb = new XLWorkbook();

        if (result.SingoNapbu.Count > 0)
            AddSheet(wb, "신고납부계산서",  result.SingoNapbu,       Schema.SingoNapbu,       r => Schema.SingoNapbuRow(r));
        if (result.GyesanJusiks.Count > 0)
            AddSheet(wb, "주식계산명세서",  result.GyesanJusiks,      Schema.GyesanJusiks,      r => Schema.GyesanJusiksRow(r));
        if (result.Jeopsujung.Count > 0)
            AddSheet(wb, "신고서접수증",    result.Jeopsujung,        Schema.Jeopsujung,        r => Schema.JeopsujungRow(r));
        if (result.Napbuseo.Count > 0)
            AddSheet(wb, "납부서",          result.Napbuseo,          Schema.Napbuseo,          r => Schema.NapbuseoRow(r));
        if (result.JibangseeSingo.Count > 0)
            AddSheet(wb, "지방세_신고납부", result.JibangseeSingo,    Schema.JibangseeSingo,    r => Schema.JibangseeSingoRow(r));
        if (result.JibangseeNapbuseo.Count > 0)
            AddSheet(wb, "지방세_납부서",   result.JibangseeNapbuseo, Schema.JibangseeNapbuseo, r => Schema.JibangseeNapbuseoRow(r));

        if (errors != null && errors.Count > 0)
            AddErrorSheet(wb, errors);

        string path = Path.Combine(outputFolder, $"통합{suffix}.xlsx");
        SafeSave(wb, path);
        return path;
    }

    // ── 시트 생성 ─────────────────────────────────────────────────
    private static void AddSheet<T>(XLWorkbook wb, string sheetName, List<T> records,
        string[] headers, Func<T, string[]> getRow)
    {
        var ws = wb.Worksheets.Add(sheetName);

        for (int c = 0; c < headers.Length; c++)
        {
            var cell = ws.Cell(1, c + 1);
            cell.Value                      = headers[c];
            cell.Style.Font.Bold            = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1565C0");
            cell.Style.Font.FontColor       = XLColor.White;
        }

        for (int r = 0; r < records.Count; r++)
        {
            var values = getRow(records[r]);
            for (int c = 0; c < values.Length; c++)
                ws.Cell(r + 2, c + 1).Value = values[c];
        }

        int lastRow = ws.LastRowUsed()?.RowNumber() ?? 1;
        if (lastRow > 1)
            ws.Columns().AdjustToContents(2, lastRow);
        else
            ws.Columns().AdjustToContents();
        foreach (var col in ws.Columns())
            if (col.Width > 50) col.Width = 50;
        ws.SheetView.FreezeRows(1);
    }

    // ── 단일 시트 파일 생성 (유형별 내보내기용) ───────────────────
    private static string ExportList<T>(List<T> records, string outputFolder,
        string fileName, string[] headers, Func<T, string[]> getRow)
    {
        string path = Path.Combine(outputFolder, $"{fileName}.xlsx");

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add(fileName);

        for (int c = 0; c < headers.Length; c++)
        {
            var cell = ws.Cell(1, c + 1);
            cell.Value                      = headers[c];
            cell.Style.Font.Bold            = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1565C0");
            cell.Style.Font.FontColor       = XLColor.White;
        }

        for (int r = 0; r < records.Count; r++)
        {
            var values = getRow(records[r]);
            for (int c = 0; c < values.Length; c++)
                ws.Cell(r + 2, c + 1).Value = values[c];

            ws.Cell(r + 2, 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#E3F2FD");
            ws.Cell(r + 2, 1).Style.Font.Bold            = true;
        }

        int lastRow2 = ws.LastRowUsed()?.RowNumber() ?? 1;
        if (lastRow2 > 1)
            ws.Columns().AdjustToContents(2, lastRow2);
        else
            ws.Columns().AdjustToContents();
        foreach (var col in ws.Columns())
            if (col.Width > 50) col.Width = 50;
        ws.SheetView.FreezeRows(1);

        SafeSave(wb, path);
        return path;
    }

    // ── 토스 양식 내보내기: 고객별 1행, Toss 컬럼 형식 ──────────
    public static string? ExportToss(FolderScanner.ScanResult result, string outputFolder, string suffix = "")
    {
        var customers = AllCustomerKeys(result);
        if (customers.Count == 0) return null;

        Directory.CreateDirectory(outputFolder);
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("토스양식");

        string[] headers = {
            "No", "성명", "신청구분", "주민번호", "대표계좌", "휴대폰",
            "홈택스 접수번호", "홈택스 전자납부번호", "양도지분",
            "홈택스 납부", "홈택스 납부액", "홈택스 납부2",
            "신청그룹", "지방세 신고납부", "지방세 납부서", "특이사항"
        };

        for (int c = 0; c < headers.Length; c++)
        {
            var cell = ws.Cell(1, c + 1);
            cell.Value                      = headers[c];
            cell.Style.Font.Bold            = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1565C0");
            cell.Style.Font.FontColor       = XLColor.White;
        }

        int row = 2;
        foreach (var key in customers.OrderBy(k => k))
        {
            var singo = result.SingoNapbu.FirstOrDefault(r => r.고객키 == key);
            var jeop  = result.Jeopsujung.FirstOrDefault(r => r.고객키 == key);
            var napAll = result.Napbuseo.Where(r => r.고객키 == key)
                                        .OrderBy(r => r.납부구분 == "1차" ? 0 : 1).ToList();
            var nap1  = napAll.Count > 0 ? napAll[0] : null;
            var nap2  = napAll.Count > 1 ? napAll[1] : null;
            var jibS  = result.JibangseeSingo.FirstOrDefault(r => r.고객키 == key);
            var jibN  = result.JibangseeNapbuseo.FirstOrDefault(r => r.고객키 == key);

            ws.Cell(row, 1).Value  = row - 1;
            ws.Cell(row, 2).Value  = singo?.성명 ?? jeop?.성명 ?? key;
            ws.Cell(row, 3).Value  = singo?.신고유형 ?? "";
            ws.Cell(row, 4).Value  = singo?.주민등록번호 ?? "";
            ws.Cell(row, 5).Value  = "";
            ws.Cell(row, 6).Value  = singo?.전화번호 ?? "";
            ws.Cell(row, 7).Value  = jeop?.접수번호 ?? "";
            ws.Cell(row, 8).Value  = nap1?.전자납부번호 ?? "";
            ws.Cell(row, 9).Value  = "";
            ws.Cell(row, 10).Value = nap1?.합계 ?? singo?.납부할세액 ?? "";
            ws.Cell(row, 11).Value = singo?.납부세액 ?? "";
            ws.Cell(row, 12).Value = nap2?.합계 ?? "";
            ws.Cell(row, 13).Value = "";
            ws.Cell(row, 14).Value = jibS?.납부할세액 ?? "";
            ws.Cell(row, 15).Value = jibN?.납부금액 ?? "";
            ws.Cell(row, 16).Value = "";
            row++;
        }

        int lastRow = ws.LastRowUsed()?.RowNumber() ?? 1;
        if (lastRow > 1)
            ws.Columns().AdjustToContents(2, lastRow);
        else
            ws.Columns().AdjustToContents();
        foreach (var col in ws.Columns())
            if (col.Width > 50) col.Width = 50;
        ws.SheetView.FreezeRows(1);

        string path = Path.Combine(outputFolder, $"토스양식{suffix}.xlsx");
        SafeSave(wb, path);
        return path;
    }

    private static HashSet<string> AllCustomerKeys(FolderScanner.ScanResult result) =>
        result.SingoNapbu.Select(r => r.고객키)
            .Concat(result.Jeopsujung.Select(r => r.고객키))
            .Concat(result.Napbuseo.Select(r => r.고객키))
            .Concat(result.JibangseeSingo.Select(r => r.고객키))
            .Concat(result.JibangseeNapbuseo.Select(r => r.고객키))
            .ToHashSet();

    // ── 안전 저장: temp 파일 → 완료 후 rename ────────────────────
    private static void SafeSave(XLWorkbook wb, string finalPath)
    {
        string dir  = Path.GetDirectoryName(finalPath)!;
        string stem = Path.GetFileNameWithoutExtension(finalPath);
        string tmp  = Path.Combine(dir, $"{stem}_~tmp.xlsx");
        try
        {
            wb.SaveAs(tmp);
            if (File.Exists(finalPath)) File.Delete(finalPath);
            File.Move(tmp, finalPath);
        }
        catch
        {
            try { if (File.Exists(tmp)) File.Delete(tmp); }
            catch (Exception delEx) { System.Diagnostics.Debug.WriteLine($"[SafeSave] 임시파일 삭제 실패: {delEx.Message}"); }
            throw;
        }
    }

    // ── 자체 테스트 (Ctrl+T) ──────────────────────────────────────
    public static (bool Ok, string Report) RunSelfTest(int customerCount = 50)
    {
        string tempDir = Path.Combine(Path.GetTempPath(), $"TaxPdfTest_{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
        var sb    = new System.Text.StringBuilder();
        bool allOk = true;

        try
        {
            var data = CreateTestData(customerCount);
            sb.AppendLine($"[테스트] 더미 데이터 생성: 고객 {customerCount}명");
            sb.AppendLine($"  신고납부계산서 {data.SingoNapbu.Count}건");
            sb.AppendLine($"  접수증 {data.Jeopsujung.Count}건");
            sb.AppendLine($"  납부서 {data.Napbuseo.Count}건");
            sb.AppendLine($"  지방세신고납부 {data.JibangseeSingo.Count}건");
            sb.AppendLine($"  지방세납부서 {data.JibangseeNapbuseo.Count}건");

            var sw = System.Diagnostics.Stopwatch.StartNew();

            var files1 = Export(data, tempDir);
            sw.Stop();
            sb.AppendLine($"[전체추출] {files1.Count}개 파일, {sw.ElapsedMilliseconds}ms");
            foreach (var f in files1)
            {
                bool exists = File.Exists(f);
                long kb     = exists ? new FileInfo(f).Length / 1024 : 0;
                sb.AppendLine($"  {(exists ? "OK" : "FAIL")} {Path.GetFileName(f)} ({kb}KB)");
                if (!exists) allOk = false;
            }

            sw.Restart();
            string custDir = Path.Combine(tempDir, "고객별");
            var files2 = ExportByCustomer(data, custDir);
            sw.Stop();
            sb.AppendLine($"[고객명별] {files2.Count}개 파일, {sw.ElapsedMilliseconds}ms");
            bool custOk = files2.Count == customerCount && files2.All(File.Exists);
            sb.AppendLine($"  {(custOk ? "OK" : "FAIL")} 고객 {files2.Count}/{customerCount}개");
            if (!custOk) allOk = false;

            sw.Restart();
            string mergeDir = Path.Combine(tempDir, "통합");
            string? merged  = ExportMerged(data, mergeDir);
            sw.Stop();
            bool mergeOk = merged != null && File.Exists(merged);
            long mergeKb = mergeOk ? new FileInfo(merged!).Length / 1024 : 0;
            sb.AppendLine($"[통합1파일] {(mergeOk ? "OK" : "FAIL")} {mergeKb}KB, {sw.ElapsedMilliseconds}ms");
            if (!mergeOk) allOk = false;

            sb.AppendLine($"\n결과: {(allOk ? "전체 통과" : "일부 실패")}");
        }
        catch (Exception ex)
        {
            sb.AppendLine($"[예외] {ex.Message}");
            allOk = false;
        }
        finally
        {
            try { Directory.Delete(tempDir, recursive: true); }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"[RunSelfTest] 임시폴더 삭제 실패: {ex.Message}"); }
        }

        return (allOk, sb.ToString());
    }

    private static FolderScanner.ScanResult CreateTestData(int customerCount)
    {
        var singoList = new List<SingoNapbuRecord>();
        var jeopList  = new List<JeopsujungRecord>();
        var napList   = new List<NapbuseoRecord>();
        var jibSList  = new List<JibangseeSingoRecord>();
        var jibNList  = new List<JibangseeNapbuseoRecord>();

        string[] names = { "김철수", "이영희", "박민준", "최지수", "정우진",
                           "강서연", "조현우", "윤미래", "임태양", "한소희" };

        for (int i = 0; i < customerCount; i++)
        {
            string key = $"{names[i % names.Length]}_{i + 1:D3}";
            string amt = $"{(i + 1) * 1_000_000:#,##0}";
            string tax = $"{(i + 1) * 100_000:#,##0}";

            singoList.Add(new() { 고객키=key, 관리번호=$"RN{i:D8}", 성명=key, 신고유형="예정",
                주민등록번호="900101-1000000", 전화번호="010-0000-0000", 주소="서울시 강남구",
                양도소득금액=amt, 과세표준=amt, 세율="20%", 산출세액=tax,
                납부할세액=tax, 납부세액=tax, 세무대리인="ST세무법인", 원본파일="test.pdf" });

            jeopList.Add(new() { 고객키=key, 성명=key, 접수번호=$"202604{i:D4}",
                접수일시="2026-04-26 09:00:00", 접수결과="접수완료",
                신고서종류="양도소득세 예정신고", 신고구분="예정", 양도연월="202603",
                과세표준=amt, 납부할세액=tax, 납부세액=tax, 원본파일="test.pdf" });

            napList.Add(new() { 고객키=key, 성명=key, 전자납부번호=$"EN{i:D8}",
                주민등록번호="900101-1000000", 주소="서울시 강남구",
                연도기분="2026년 1기", 양도소득세=tax, 합계=tax,
                납부기한="2026-05-31", 세무서명="강남세무서", 납부구분="1차", 원본파일="test.pdf" });

            jibSList.Add(new() { 고객키=key, 성명=key, 주민등록번호="900101-1000000",
                전화번호="010-0000-0000", 주소="서울시 강남구", 신고유형="예정",
                양도일자="2026-03-01", 과세표준=amt, 세율="10%",
                산출세액=$"{(i+1)*10000:#,##0}", 납부할세액=$"{(i+1)*10000:#,##0}",
                세무대리인="ST세무법인", 원본파일="test.pdf" });

            jibNList.Add(new() { 고객키=key, 성명=key, 주민등록번호="900101-1000000",
                주소="서울시 강남구", 납부금액=$"{(i+1)*10000:#,##0}",
                납부기한="2026-05-31", 전자납부번호=$"LEN{i:D7}", 과세기관="서울시", 원본파일="test.pdf" });
        }

        return new FolderScanner.ScanResult(
            singoList, new(), jeopList, napList, jibSList, jibNList, new());
    }
}
