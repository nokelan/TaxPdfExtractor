using DngCommon;

namespace TaxPdfExtractor;

partial class FormOptions
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.components              = new System.ComponentModel.Container();
        this.lblTitle                = new Label();
        this.grpExport               = new GroupBox();
        this.chkExportAll            = new CheckBox();
        this.chkExportByCustomer     = new CheckBox();
        this.chkExportMerged         = new CheckBox();
        this.chkExportToss           = new CheckBox();
        this.grpDocTypes             = new GroupBox();
        this.chkDocSingoNapbu        = new CheckBox();
        this.chkDocGyesanJusiks      = new CheckBox();
        this.chkDocJeopsujung        = new CheckBox();
        this.chkDocNapbuseo          = new CheckBox();
        this.chkDocJibangseeSingo    = new CheckBox();
        this.chkDocJibangseeNapbuseo = new CheckBox();
        this.btnOk                   = new DngButton();
        this.btnCancel               = new DngButton();

        SuspendLayout();
        grpExport.SuspendLayout();
        grpDocTypes.SuspendLayout();

        // lblTitle
        lblTitle.Text     = "추출 옵션";
        lblTitle.Font     = new Font("맑은 고딕", 12F, FontStyle.Bold);
        lblTitle.Location = new Point(12, 12);
        lblTitle.Size     = new Size(356, 28);
        lblTitle.AutoSize = false;

        // grpExport
        grpExport.Text     = "엑셀 생성 방식";
        grpExport.Font     = new Font("맑은 고딕", 9F, FontStyle.Bold);
        grpExport.Location = new Point(12, 48);
        grpExport.Size     = new Size(356, 152);

        // chkExportAll
        chkExportAll.Text     = "전체 추출  (문서 유형별 파일)";
        chkExportAll.Font     = new Font("맑은 고딕", 10F, FontStyle.Bold);
        chkExportAll.Location = new Point(12, 24);
        chkExportAll.Size     = new Size(330, 24);
        chkExportAll.CheckedChanged += new EventHandler(chkExportAll_CheckedChanged);

        // chkExportByCustomer
        chkExportByCustomer.Text     = "고객명별  (고객당 1파일, 시트 구분)";
        chkExportByCustomer.Font     = new Font("맑은 고딕", 10F, FontStyle.Bold);
        chkExportByCustomer.Location = new Point(12, 56);
        chkExportByCustomer.Size     = new Size(330, 24);
        chkExportByCustomer.CheckedChanged += new EventHandler(chkExportByCustomer_CheckedChanged);

        // chkExportMerged
        chkExportMerged.Text     = "통합 1파일  (시트=PDF종류, 행=전체 고객)";
        chkExportMerged.Font     = new Font("맑은 고딕", 10F, FontStyle.Bold);
        chkExportMerged.Location = new Point(12, 88);
        chkExportMerged.Size     = new Size(330, 24);
        chkExportMerged.CheckedChanged += new EventHandler(chkExportMerged_CheckedChanged);

        // chkExportToss
        chkExportToss.Text     = "토스 양식  (별도 파일 1개 추가 생성)";
        chkExportToss.Font     = new Font("맑은 고딕", 10F, FontStyle.Bold);
        chkExportToss.Location = new Point(12, 120);
        chkExportToss.Size     = new Size(330, 24);

        grpExport.Controls.AddRange(new Control[] {
            chkExportAll, chkExportByCustomer, chkExportMerged, chkExportToss
        });

        // grpDocTypes
        grpDocTypes.Text     = "처리할 문서 종류";
        grpDocTypes.Font     = new Font("맑은 고딕", 9F, FontStyle.Bold);
        grpDocTypes.Location = new Point(12, 212);
        grpDocTypes.Size     = new Size(356, 192);

        // 6개 CheckBox
        chkDocSingoNapbu.Text     = "신고납부계산서";
        chkDocSingoNapbu.Font     = new Font("맑은 고딕", 9.5F);
        chkDocSingoNapbu.Location = new Point(12, 24);
        chkDocSingoNapbu.Size     = new Size(320, 22);

        chkDocGyesanJusiks.Text     = "주식등 계산명세서";
        chkDocGyesanJusiks.Font     = new Font("맑은 고딕", 9.5F);
        chkDocGyesanJusiks.Location = new Point(12, 50);
        chkDocGyesanJusiks.Size     = new Size(320, 22);

        chkDocJeopsujung.Text     = "신고서 접수증";
        chkDocJeopsujung.Font     = new Font("맑은 고딕", 9.5F);
        chkDocJeopsujung.Location = new Point(12, 76);
        chkDocJeopsujung.Size     = new Size(320, 22);

        chkDocNapbuseo.Text     = "납부서";
        chkDocNapbuseo.Font     = new Font("맑은 고딕", 9.5F);
        chkDocNapbuseo.Location = new Point(12, 102);
        chkDocNapbuseo.Size     = new Size(320, 22);

        chkDocJibangseeSingo.Text     = "지방세 신고납부";
        chkDocJibangseeSingo.Font     = new Font("맑은 고딕", 9.5F);
        chkDocJibangseeSingo.Location = new Point(12, 128);
        chkDocJibangseeSingo.Size     = new Size(320, 22);

        chkDocJibangseeNapbuseo.Text     = "지방세 납부서";
        chkDocJibangseeNapbuseo.Font     = new Font("맑은 고딕", 9.5F);
        chkDocJibangseeNapbuseo.Location = new Point(12, 154);
        chkDocJibangseeNapbuseo.Size     = new Size(320, 22);

        grpDocTypes.Controls.AddRange(new Control[] {
            chkDocSingoNapbu, chkDocGyesanJusiks,
            chkDocJeopsujung, chkDocNapbuseo,
            chkDocJibangseeSingo, chkDocJibangseeNapbuseo
        });

        // btnOk
        btnOk.Text         = "확인";
        btnOk.Font         = new Font("맑은 고딕", 10F, FontStyle.Bold);
        btnOk.Location     = new Point(196, 418);
        btnOk.Size         = new Size(80, 30);
        btnOk.ColorStyle   = ButtonStyle.Primary;
        btnOk.DialogResult = DialogResult.OK;
        btnOk.Click       += new EventHandler(btnOk_Click);

        // btnCancel
        btnCancel.Text         = "취소";
        btnCancel.Font         = new Font("맑은 고딕", 10F);
        btnCancel.Location     = new Point(288, 418);
        btnCancel.Size         = new Size(80, 30);
        btnCancel.ColorStyle   = ButtonStyle.Secondary;
        btnCancel.DialogResult = DialogResult.Cancel;

        // Form
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize          = new Size(380, 462);
        Text                = "추출 옵션";
        Font                = new Font("맑은 고딕", 9F);
        StartPosition       = FormStartPosition.CenterParent;
        FormBorderStyle     = FormBorderStyle.FixedDialog;
        MaximizeBox         = false;
        MinimizeBox         = false;
        AcceptButton        = btnOk;
        CancelButton        = btnCancel;
        Controls.AddRange(new Control[] { lblTitle, grpExport, grpDocTypes, btnOk, btnCancel });

        grpDocTypes.ResumeLayout(false);
        grpExport.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    private Label      lblTitle;
    private GroupBox   grpExport;
    private CheckBox   chkExportAll;
    private CheckBox   chkExportByCustomer;
    private CheckBox   chkExportMerged;
    private CheckBox   chkExportToss;
    private GroupBox   grpDocTypes;
    private CheckBox   chkDocSingoNapbu;
    private CheckBox   chkDocGyesanJusiks;
    private CheckBox   chkDocJeopsujung;
    private CheckBox   chkDocNapbuseo;
    private CheckBox   chkDocJibangseeSingo;
    private CheckBox   chkDocJibangseeNapbuseo;
    private DngButton  btnOk;
    private DngButton  btnCancel;
}
