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

namespace GUI.UserControls
{
    public partial class ucHome_TTTK : UserControl
    {
        private static DOCGIA dg;
        private static NGUOIDUNG user;

        public ucHome_TTTK(int idNguoiDung)
        {
            InitializeComponent();
            dg = BUSDocGia.Instance.FindDocGiaByIdND(idNguoiDung);
            user = BUSNguoiDung.Instance.GetNguoiDungById(idNguoiDung);
            Binding();
        }

        private void Binding()
        {
            labelMaDG.Text = "Mã ĐG: " + dg.MaDocGia;
            labelLoaiDG.Text = dg.LOAIDOCGIA.TenLoaiDocGia;
            labelDiaChi.Text = string.IsNullOrWhiteSpace(dg.DiaChi) ? "Chưa cập nhật" : dg.DiaChi;
            labelEmail.Text = string.IsNullOrWhiteSpace(dg.Email) ? "Chưa cập nhật" : dg.Email;
            labelHoTen.Text = dg.TenDocGia;
            labelNgayHetHan.Text = dg.NgayHetHan.ToShortDateString();
            labelNgayLapThe.Text = dg.NgayLapThe.ToShortDateString();
            labelNgaySinh.Text = dg.NgaySinh.ToShortDateString();
            labelTenDangNhap.Text = "@" + user.TenDangNhap;

            PhieuMuonGrid.Rows.Clear();
            var phieumuonList = BUSPhieuMuonTra.Instance.FindPhieuMuonByDocGia(dg.ID);
            int countQuaHan = 0;
            int donGiaPhat = 1000;
            try
            {
                var ts = BUSThamSo.Instance.GetAllThamSo();
                if (ts != null) donGiaPhat = (int)ts.DonGiaPhat;
            }
            catch { }

            // Tính tổng nợ = nợ đã xác nhận + phạt tạm tính sách đang mượn quá hạn
            int tongNoTamTinh = (int)dg.TongNoHienTai;
            foreach (var pm in phieumuonList)
            {
                if (pm.NgayTra == null && DateTime.Now.Date > pm.HanTra.Date)
                {
                    int ngayTre = (DateTime.Now.Date - pm.HanTra.Date).Days;
                    tongNoTamTinh += ngayTre * donGiaPhat;
                }
            }

            if (tongNoTamTinh > 0)
            {
                labelTongNo.Text = string.Format("{0:#,##0} VNĐ", tongNoTamTinh);
                labelTongNo.ForeColor = Color.FromArgb(220, 38, 38);
            }
            else
            {
                labelTongNo.Text = "0 VNĐ (Không nợ)";
                labelTongNo.ForeColor = Color.FromArgb(22, 163, 74);
            }

            if (phieumuonList.Any())
            {
                foreach (var pm in phieumuonList)
                {
                    bool isChuaTra = (pm.NgayTra == null);
                    bool isQuaHan = false;
                    int soNgayTre = 0;

                    if (isChuaTra)
                    {
                        if (DateTime.Now.Date > pm.HanTra.Date)
                        {
                            isQuaHan = true;
                            soNgayTre = (DateTime.Now.Date - pm.HanTra.Date).Days;
                            countQuaHan++;
                        }
                    }
                    else
                    {
                        if (pm.NgayTra.Value.Date > pm.HanTra.Date)
                        {
                            soNgayTre = (pm.NgayTra.Value.Date - pm.HanTra.Date).Days;
                        }
                    }

                    string ngayTraText = "";
                    string soTienPhat = "0";

                    if (isChuaTra)
                    {
                        if (isQuaHan)
                        {
                            ngayTraText = $"Quá hạn {soNgayTre} ngày";
                            int tienPhatTamTinh = soNgayTre * donGiaPhat;
                            soTienPhat = string.Format("{0:#,##0}*", tienPhatTamTinh);
                        }
                        else
                        {
                            ngayTraText = "Đang mượn";
                            soTienPhat = "0";
                        }
                    }
                    else
                    {
                        if (soNgayTre > 0)
                        {
                            ngayTraText = $"{pm.NgayTra.Value.ToShortDateString()} (trễ {soNgayTre} ngày)";
                            soTienPhat = (pm.SoTienPhat != null && pm.SoTienPhat.Value > 0)
                                ? string.Format("{0:#,##0}", pm.SoTienPhat.Value)
                                : string.Format("{0:#,##0}", soNgayTre * donGiaPhat);
                        }
                        else
                        {
                            ngayTraText = pm.NgayTra.Value.ToShortDateString();
                            soTienPhat = "0";
                        }
                    }

                    int rowIdx = PhieuMuonGrid.Rows.Add(
                        pm.SoPhieuMuonTra,
                        pm.CUONSACH.MaCuonSach,
                        pm.CUONSACH.SACH.TUASACH.TenTuaSach,
                        pm.NgayMuon.ToShortDateString(),
                        pm.HanTra.ToShortDateString(),
                        ngayTraText,
                        soTienPhat
                    );

                    var row = PhieuMuonGrid.Rows[rowIdx];

                    if (isChuaTra && isQuaHan)
                    {
                        // Sách đang mượn nhưng đã quá hạn: Nổi bật cảnh báo đặc biệt
                        row.DefaultCellStyle.BackColor = Color.FromArgb(254, 242, 242); // Rose/Red-50
                        row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(254, 226, 226);
                        row.DefaultCellStyle.SelectionForeColor = Color.FromArgb(153, 27, 27);

                        row.Cells["HanTra"].Style.ForeColor = Color.FromArgb(220, 38, 38);
                        row.Cells["HanTra"].Style.Font = new Font(PhieuMuonGrid.Font.FontFamily, 9.5f, FontStyle.Bold);

                        row.Cells["NgayTra"].Style.ForeColor = Color.FromArgb(220, 38, 38);
                        row.Cells["NgayTra"].Style.Font = new Font(PhieuMuonGrid.Font.FontFamily, 9.5f, FontStyle.Bold);

                        row.Cells["SoTienPhat"].Style.ForeColor = Color.FromArgb(220, 38, 38);
                        row.Cells["SoTienPhat"].Style.Font = new Font(PhieuMuonGrid.Font.FontFamily, 9.5f, FontStyle.Bold);
                    }
                    else if (isChuaTra && !isQuaHan)
                    {
                        // Đang mượn trong hạn
                        row.Cells["NgayTra"].Style.ForeColor = Color.FromArgb(37, 99, 235); // Blue-600
                        row.Cells["NgayTra"].Style.Font = new Font(PhieuMuonGrid.Font.FontFamily, 9.5f, FontStyle.Bold);
                    }
                    else if (!isChuaTra && soNgayTre > 0)
                    {
                        // Đã trả nhưng trễ hạn
                        row.Cells["NgayTra"].Style.ForeColor = Color.FromArgb(217, 119, 6); // Amber-600
                        row.Cells["SoTienPhat"].Style.ForeColor = Color.FromArgb(220, 38, 38);
                        row.Cells["SoTienPhat"].Style.Font = new Font(PhieuMuonGrid.Font.FontFamily, 9.5f, FontStyle.Bold);
                    }
                    else
                    {
                        // Đã trả đúng hạn
                        row.Cells["NgayTra"].Style.ForeColor = Color.FromArgb(22, 163, 74); // Green-600
                    }
                }
            }

            if (countQuaHan > 0)
            {
                lblGridDesc.Text = $"Bạn có {countQuaHan} cuốn sách quá hạn, vui lòng trả sớm để tránh phát sinh thêm phí.";
                lblGridDesc.ForeColor = Color.FromArgb(220, 38, 38);
                lblGridDesc.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            }
            else
            {
                lblGridDesc.Text = "• Theo dõi chi tiết các phiếu mượn, hạn trả và phí phạt quá hạn (nếu có)";
                lblGridDesc.ForeColor = Color.FromArgb(100, 116, 139);
                lblGridDesc.Font = new Font("Segoe UI", 9.0f, FontStyle.Regular);
            }
        }

        private void butChange_Click(object sender, EventArgs e)
        {
            var f = new fChangePassword(user.id);
            f.ShowDialog();

        }
    }
}
