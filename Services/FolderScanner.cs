using TaxPdfExtractor.Models;
using TaxPdfExtractor.Parsers;

namespace TaxPdfExtractor.Services;

public static class FolderScanner
{
    public record ScanResult(
        List<SingoNapbuRecord>        SingoNapbu,
        List<GyesanJusiksRecord>      GyesanJusiks,
        List<JeopsujungRecord>        Jeopsujung,
        List<NapbuseoRecord>          Napbuseo,
        List<JibangseeSingoRecord>    JibangseeSingo,
        List<JibangseeNapbuseoRecord> JibangseeNapbuseo,
        List<string>                  Errors
    );

    public static ScanResult Scan(
        string rootFolder,
        Action<string>? progress = null,
        IProgress<(int current, int total)>? progressCount = null,
        HashSet<DocumentType>? enabledTypes = null)
    {
        var singoList      = new List<SingoNapbuRecord>();
        var gyesanJList    = new List<GyesanJusiksRecord>();
        var jeopsujungList = new List<JeopsujungRecord>();
        var napbuseoList   = new List<NapbuseoRecord>();
        var jibSingoList   = new List<JibangseeSingoRecord>();
        var jibNapList     = new List<JibangseeNapbuseoRecord>();
        var errors         = new List<string>();

        var customerFolders = GetCustomerFolders(rootFolder);
        progress?.Invoke($"고객 폴더 {customerFolders.Count}개 발견");

        var allPdfs = customerFolders
            .SelectMany(cf => Directory.GetFiles(cf.Path, "*.pdf", SearchOption.TopDirectoryOnly)
                .Select(p => (pdf: p, key: cf.Key)))
            .ToList();

        int totalPdfs = allPdfs.Count;
        int donePdfs  = 0;
        progressCount?.Report((0, totalPdfs));

        foreach (var (folderPath, customerKey) in customerFolders)
        {
            var pdfs = Directory.GetFiles(folderPath, "*.pdf", SearchOption.TopDirectoryOnly);
            progress?.Invoke($"  [{customerKey}] PDF {pdfs.Length}개");

            foreach (var pdf in pdfs)
            {
                try
                {
                    progress?.Invoke($"    처리 중: {Path.GetFileName(pdf)}");

                    var readResult = PdfTextExtractor.CheckReadability(pdf);
                    if (readResult == PdfReadResult.ImageBased)
                    {
                        errors.Add($"[이미지PDF] {customerKey} / {Path.GetFileName(pdf)}");
                        donePdfs++;
                        progressCount?.Report((donePdfs, totalPdfs));
                        continue;
                    }
                    if (readResult == PdfReadResult.Unreadable)
                    {
                        errors.Add($"[읽기오류] {customerKey} / {Path.GetFileName(pdf)} — 파일 손상 또는 접근 불가");
                        donePdfs++;
                        progressCount?.Report((donePdfs, totalPdfs));
                        continue;
                    }

                    string text = PdfTextExtractor.ExtractAll(pdf);
                    var type    = DocumentTypeDetector.Detect(text);

                    if (enabledTypes != null && type != DocumentType.Unknown && !enabledTypes.Contains(type))
                    {
                        donePdfs++;
                        progressCount?.Report((donePdfs, totalPdfs));
                        continue;
                    }

                    switch (type)
                    {
                        case DocumentType.SingoNapbu:
                            var r1 = SingoNapbuParser.Parse(pdf);
                            r1.고객키 = customerKey;
                            singoList.Add(r1);
                            break;
                        case DocumentType.GyesanJusiks:
                            var jusiksList = GyesanJusiksParser.Parse(pdf);
                            foreach (var jr in jusiksList) { jr.고객키 = customerKey; gyesanJList.Add(jr); }
                            break;
                        case DocumentType.Jeopsujung:
                            var r3 = JeopsujungParser.Parse(pdf);
                            r3.고객키 = customerKey;
                            jeopsujungList.Add(r3);
                            break;
                        case DocumentType.Napbuseo:
                            var r4 = NapbuseoParser.Parse(pdf);
                            r4.고객키 = customerKey;
                            napbuseoList.Add(r4);
                            break;
                        case DocumentType.JibangseeSingo:
                            var r5 = JibangseeSingoParser.Parse(pdf);
                            r5.고객키 = customerKey;
                            jibSingoList.Add(r5);
                            break;
                        case DocumentType.JibangseeNapbuseo:
                            var r6 = JibangseeNapbuseoParser.Parse(pdf);
                            r6.고객키 = customerKey;
                            jibNapList.Add(r6);
                            break;
                        default:
                            errors.Add($"[알 수 없는 문서] {customerKey} / {Path.GetFileName(pdf)}");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    errors.Add($"[파싱 오류] {customerKey} / {Path.GetFileName(pdf)}: {ex.Message}");
                }

                donePdfs++;
                progressCount?.Report((donePdfs, totalPdfs));
            }
        }

        return new ScanResult(singoList, gyesanJList, jeopsujungList,
                              napbuseoList, jibSingoList, jibNapList, errors);
    }

    /// <summary>
    /// 고객 폴더 목록 반환. (폴더경로, 고객키) 쌍.
    /// 동명이인은 _002, _003 접미사로 구분.
    /// </summary>
    private static List<(string Path, string Key)> GetCustomerFolders(string rootFolder)
    {
        var subDirs  = Directory.GetDirectories(rootFolder);
        var rootPdfs = Directory.GetFiles(rootFolder, "*.pdf", SearchOption.TopDirectoryOnly);

        var result    = new List<(string, string)>();
        var keyCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        // 루트 폴더에 PDF가 직접 있으면 루트도 고객 폴더로 포함
        if (rootPdfs.Length > 0)
            result.Add((rootFolder, Path.GetFileName(rootFolder)));

        // 하위 폴더 각각 고객 폴더로 처리
        foreach (var dir in subDirs.OrderBy(d => d))
        {
            if (!Directory.GetFiles(dir, "*.pdf", SearchOption.TopDirectoryOnly).Any()) continue;

            string name = Path.GetFileName(dir);
            keyCounts.TryGetValue(name, out int count);
            count++;
            keyCounts[name] = count;

            string key = count == 1 ? name : $"{name}_{count:D3}";
            result.Add((dir, key));
        }

        return result;
    }
}
