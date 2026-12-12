using BUS;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class fInfoDocGia : Form
    {
        private readonly int docGiaId;
        DOCGIA DocGia;

        public fInfoDocGia(int _id)
        {
            InitializeComponent();
            docGiaId = _id;
            DocGia = BUSDocGia.Instance.GetDocGia(docGiaId);
            if (DocGia != null)
            {
                Binding();
            }
        }

        private void fInfoDocGia_Load(object sender, EventArgs e)
        {
            if (DocGia == null)
            {
                MessageBox.Show("Không tìm thấy thông tin độc giả!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
            }
        }

        private void Binding()
        {
            if (DocGia == null) return;

            PhieuMuonGrid.Rows.Clear();
            if (DocGia.PHIEUMUONTRAs != null)
            {
                foreach (PHIEUMUONTRA pmt in DocGia.PHIEUMUONTRAs)
                {
                    DateTime NgayMuon = pmt.NgayMuon;
                    string NgayTra = pmt.NgayTra != null
                        ? ((DateTime)pmt.NgayTra).ToShortDateString()
                        : "Chưa trả";
                    DateTime HanTra = pmt.HanTra;
                    string maCuon = pmt.CUONSACH != null ? pmt.CUONSACH.MaCuonSach : "";
                    string tenSach = pmt.CUONSACH?.SACH?.TUASACH?.TenTuaSach ?? "";
                    int tienPhat = pmt.SoTienPhat ?? 0;

                    PhieuMuonGrid.Rows.Add(
                        pmt.SoPhieuMuonTra,
                        maCuon,
                        tenSach,
                        NgayMuon.ToShortDateString(),
                        HanTra.ToShortDateString(),
                        NgayTra,
                        string.Format("{0:#,##0}", tienPhat));
                }
            }

            labelMaDG.Text = DocGia.MaDocGia;
            labelHoTen.Text = DocGia.TenDocGia;
            labelEmail.Text = string.IsNullOrWhiteSpace(DocGia.Email) ? "Chưa cập nhật" : DocGia.Email;
            labelMaLoaiDG.Text = DocGia.LOAIDOCGIA != null ? DocGia.LOAIDOCGIA.TenLoaiDocGia : "";
            labelDiaChi.Text = string.IsNullOrWhiteSpace(DocGia.DiaChi) ? "Chưa cập nhật" : DocGia.DiaChi;
            labelNgayLapThe.Text = DocGia.NgayLapThe.ToShortDateString();
            labelNgayHetHan.Text = DocGia.NgayHetHan.ToShortDateString();
            labelNgaySinh.Text = DocGia.NgaySinh.ToShortDateString();
            labelTongNo.Text = string.Format("{0:#,##0} VNĐ", DocGia.TongNoHienTai);
        }

        private void butChange_Click(object sender, EventArgs e)
        {
            if (DocGia == null) return;
            var f = new fEditDocGia(DocGia.ID);
            f.ShowDialog();
            DocGia = BUSDocGia.Instance.GetDocGia(docGiaId);
            Binding();
        }

        private void PhieuMuonGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int idx = e.RowIndex;
            if (idx < 0 || idx >= PhieuMuonGrid.Rows.Count) return;

            var cellVal = PhieuMuonGrid.Rows[idx].Cells["SoPhieuMuon"].Value;
            if (cellVal == null || !int.TryParse(cellVal.ToString(), out int soPhieu)) return;

            var f = new fEditPhieuMuon(soPhieu);
            f.ShowDialog();
            DocGia = BUSDocGia.Instance.GetDocGia(docGiaId);
            Binding();
        }
    }
}
