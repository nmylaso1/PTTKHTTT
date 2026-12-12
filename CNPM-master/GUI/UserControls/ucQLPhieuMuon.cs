using BUS;
using DTO;
using GUI;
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
    public partial class ucQLPhieuMuon : UserControl
    {
        List<PHIEUMUONTRA> PhieuMuonList;
        public ucQLPhieuMuon()
        {
            InitializeComponent();
            Binding(BUSPhieuMuonTra.Instance.GetAllPhieuMuon());
            List<string> comboList = new List<string> { "Chưa trả", "Đã trả"};
            comboTinhTrang.DataSource = comboList;
        }
        private void Binding(List<PHIEUMUONTRA> PhieuMuonList)
        {
            PhieuMuonGrid.Rows.Clear();
            Image img = Properties.Resources.edit_icon;
            img = (Image)(new Bitmap(img, new Size(20, 20)));

            int donGiaPhat = 1000;
            try
            {
                var ts = BUSThamSo.Instance.GetAllThamSo();
                if (ts != null) donGiaPhat = (int)ts.DonGiaPhat;
            }
            catch { }

            foreach(PHIEUMUONTRA pmt in PhieuMuonList)
            {
                bool isChuaTra = (pmt.NgayTra == null);
                bool isQuaHan = false;
                int soNgayTre = 0;

                if (isChuaTra)
                {
                    if (DateTime.Now.Date > pmt.HanTra.Date)
                    {
                        isQuaHan = true;
                        soNgayTre = (DateTime.Now.Date - pmt.HanTra.Date).Days;
                    }
                }
                else
                {
                    if (pmt.NgayTra.Value.Date > pmt.HanTra.Date)
                    {
                        soNgayTre = (pmt.NgayTra.Value.Date - pmt.HanTra.Date).Days;
                    }
                }

                string NgayTra = "";
                string soTienPhat = "0";

                if (isChuaTra)
                {
                    if (isQuaHan)
                    {
                        NgayTra = $"Quá hạn {soNgayTre} ngày";
                        int tienPhatTamTinh = soNgayTre * donGiaPhat;
                        soTienPhat = string.Format("{0:#,##0}*", tienPhatTamTinh);
                    }
                    else
                    {
                        NgayTra = "Chưa trả";
                        soTienPhat = "0";
                    }
                }
                else
                {
                    if (soNgayTre > 0)
                    {
                        NgayTra = $"{pmt.NgayTra.Value.ToShortDateString()} (trễ {soNgayTre} ngày)";
                        soTienPhat = (pmt.SoTienPhat != null && pmt.SoTienPhat.Value > 0)
                            ? string.Format("{0:#,##0}", pmt.SoTienPhat.Value)
                            : string.Format("{0:#,##0}", soNgayTre * donGiaPhat);
                    }
                    else
                    {
                        NgayTra = pmt.NgayTra.Value.ToShortDateString();
                        soTienPhat = "0";
                    }
                }

                int rowIdx = PhieuMuonGrid.Rows.Add(0, pmt.SoPhieuMuonTra, pmt.CUONSACH.MaCuonSach, pmt.CUONSACH.SACH.TUASACH.TenTuaSach, pmt.DOCGIA.MaDocGia, ((DateTime)pmt.NgayMuon).ToShortDateString(), ((DateTime)pmt.HanTra).ToShortDateString(), NgayTra, soTienPhat, img);
                var row = PhieuMuonGrid.Rows[rowIdx];

                if (isChuaTra && isQuaHan)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(254, 242, 242);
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
                    row.Cells["NgayTra"].Style.ForeColor = Color.FromArgb(37, 99, 235);
                    row.Cells["NgayTra"].Style.Font = new Font(PhieuMuonGrid.Font.FontFamily, 9.5f, FontStyle.Bold);
                }
                else if (!isChuaTra && soNgayTre > 0)
                {
                    row.Cells["NgayTra"].Style.ForeColor = Color.FromArgb(217, 119, 6);
                    row.Cells["SoTienPhat"].Style.ForeColor = Color.FromArgb(220, 38, 38);
                    row.Cells["SoTienPhat"].Style.Font = new Font(PhieuMuonGrid.Font.FontFamily, 9.5f, FontStyle.Bold);
                }
                else
                {
                    row.Cells["NgayTra"].Style.ForeColor = Color.FromArgb(22, 163, 74);
                }
            }
        }
        private void butAdd_Click(object sender, EventArgs e)
        {
            var f = new fPhieuMuonSach();
            f.ShowDialog();
            Binding(BUSPhieuMuonTra.Instance.GetAllPhieuMuon());
        }

        private void PhieuMuonGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void PhieuMuonGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int idx = e.RowIndex;
            if (e.ColumnIndex == 0) return;
            if (idx == -1) return;
            var f = new fEditPhieuMuon((Convert.ToInt32(PhieuMuonGrid.Rows[idx].Cells["SoPhieuMuon"].Value)));
            f.ShowDialog();
            Binding(BUSPhieuMuonTra.Instance.GetAllPhieuMuon());

            return;
        }

        private void butRefresh_Click(object sender, EventArgs e)
        {
            Binding(BUSPhieuMuonTra.Instance.GetAllPhieuMuon());
            txtFind.Text = "";
        }

        private void butFind_Click(object sender, EventArgs e)
        {
            string pat = txtFind.Text.ToLower();
            List<PHIEUMUONTRA> Res = new List<PHIEUMUONTRA>();
            foreach(PHIEUMUONTRA pmt in BUSPhieuMuonTra.Instance.GetAllPhieuMuon())
            {
                if (pmt.CUONSACH.MaCuonSach.ToLower().Contains(pat) || pmt.DOCGIA.MaDocGia.ToLower().Contains(pat) || pmt.SoPhieuMuonTra.ToString().Contains(pat))
                    Res.Add(pmt);
            }
            Binding(Res);
        }


        private void butFil_Click(object sender, EventArgs e)
        {
            string pat = comboTinhTrang.SelectedValue.ToString();
          
            List<PHIEUMUONTRA> Res = new List<PHIEUMUONTRA>();
           
                foreach (PHIEUMUONTRA pmt in BUSPhieuMuonTra.Instance.GetAllPhieuMuon())
                {

                    if (pmt.NgayTra != null && pat == "Đã trả")
                        Res.Add(pmt);
                   Console.Write(pmt.NgayTra.ToString());
                    if(pmt.NgayTra == null && pat == "Chưa trả") 
                        Res.Add(pmt);
                }
            Binding(Res);
        }

        private void butFindNgay_Click(object sender, EventArgs e)
        {

        }
    }
}
