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
    public partial class fAddSachDaCo : Form
    {
        List<SACH> SachNhap;
        int TongTien;
        public fAddSachDaCo()
        {
            InitializeComponent();
            dateNgayNhap.Value = DateTime.Now;
            List<SACH> SachList = BUSSach.Instance.GetAllSach();
            foreach (SACH sach in SachList)
            {
                sach.MaSach = sach.TUASACH.TenTuaSach + " (" + sach.MaSach + ")";
            }
            comboSach.DataSource = SachList;
            comboSach.DisplayMember = "MaSach";
            comboSach.ValueMember= "id";
            TongTien = 0;
            labelTongTien.Text = "Tổng tiền: 0 VNĐ";
        }

        private void txtSoLuongNhap_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void butAdd_Click(object sender, EventArgs e)
        {
            
        }

        private void butAdd_Click_1(object sender, EventArgs e)
        {
            int SoLuongNhap;
            if (string.IsNullOrWhiteSpace(txtSoLuongNhap.Text))
            {
                MessageBox.Show("Chưa điền số lượng nhập", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                SoLuongNhap = Convert.ToInt32(txtSoLuongNhap.Text);
            }
            catch
            {
                MessageBox.Show("Sai định dạng số lượng nhập", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (SoLuongNhap <= 0)
            {
                MessageBox.Show("Số lượng nhập không hợp lệ (phải lớn hơn 0)", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (comboSach.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn sách cần nhập", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int idSach = Convert.ToInt32(comboSach.SelectedValue);
            SACH sach = BUSSach.Instance.GetSach(idSach);
            if (sach == null)
            {
                MessageBox.Show("Không tìm thấy thông tin sách đã chọn", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (sach.NamXB > dateNgayNhap.Value.Year)
            {
                MessageBox.Show("Năm xuất bản của sách (" + sach.NamXB + ") lớn hơn năm ngày nhập (" + dateNgayNhap.Value.Year + ")!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int ThanhTien = SoLuongNhap * (int)sach.DonGia;
            TongTien += ThanhTien;
            labelTongTien.Text = "Tổng tiền: " + TongTien.ToString("N0") + " VNĐ";
            foreach (DataGridViewRow row in SachGrid.Rows)
            {
                if (Convert.ToInt32(row.Cells["id"].Value) == sach.id)
                {
                    row.Cells["SoLuong"].Value = Convert.ToInt32(row.Cells["SoLuong"].Value) + SoLuongNhap;
                    row.Cells["ThanhTien"].Value = Convert.ToInt32(row.Cells["ThanhTien"].Value) + ThanhTien;
                    txtSoLuongNhap.Text = "";
                    return;
                }
            }
            SachGrid.Rows.Add(sach.id, sach.MaSach, sach.TUASACH.TenTuaSach, sach.DonGia, SoLuongNhap, ThanhTien);
            txtSoLuongNhap.Text = "";
        }

        private void butOK_Click(object sender, EventArgs e)
        {
            DateTime NgayNhap = dateNgayNhap.Value.Date;
            if (NgayNhap > DateTime.Now.Date)
            {
                MessageBox.Show("Ngày nhập không được lớn hơn ngày hiện tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Nếu người dùng đã nhập số lượng vào ô nhưng chưa nhấn nút "Thêm Vào Phiếu", tự động thêm vào phiếu
            if (!string.IsNullOrWhiteSpace(txtSoLuongNhap.Text))
            {
                if (int.TryParse(txtSoLuongNhap.Text, out int qty) && qty > 0)
                {
                    butAdd_Click_1(sender, e);
                }
            }

            // Kiểm tra danh sách phiếu nhập
            if (SachGrid.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có sách nào trong phiếu nhập!\nVui lòng chọn sách, nhập số lượng và nhấn '+ Thêm Vào Phiếu'.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra năm xuất bản của các sách trong danh sách
            foreach (DataGridViewRow row in SachGrid.Rows)
            {
                int id = Convert.ToInt32(row.Cells["id"].Value);
                SACH sach = BUSSach.Instance.GetSach(id);
                if (sach == null)
                {
                    MessageBox.Show("Có sách không hợp lệ trong danh sách!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (sach.NamXB > NgayNhap.Year)
                {
                    MessageBox.Show("Sách " + sach.MaSach + " có năm xuất bản (" + sach.NamXB + ") lớn hơn năm ngày nhập (" + NgayNhap.Year + ")!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            // Tạo phiếu nhập
            int pn = BUSPhieuNhap.Instance.AddPhieuNhap(NgayNhap);
            if (pn <= 0)
            {
                MessageBox.Show("Không thể tạo phiếu nhập sách. Vui lòng thử lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Lưu chi tiết phiếu nhập và tăng số lượng sách
            string errList = "";
            int successCount = 0;
            foreach (DataGridViewRow row in SachGrid.Rows)
            {
                int id = Convert.ToInt32(row.Cells["id"].Value);
                int DonGia = Convert.ToInt32(row.Cells["donGia"].Value);
                int SoLuongNhap = Convert.ToInt32(row.Cells["SoLuong"].Value);
                string err = BUSCT_PhieuNhap.Instance.AddCtPhieuNhap(pn, id, DonGia, SoLuongNhap);
                if (!string.IsNullOrEmpty(err))
                {
                    errList += "- Sách " + row.Cells["maSach"].Value + ": " + err + "\n";
                }
                else
                {
                    successCount++;
                }
            }

            if (!string.IsNullOrEmpty(errList))
            {
                if (successCount == 0)
                {
                    BUSPhieuNhap.Instance.DelPhieuNhap(pn);
                    MessageBox.Show("Không thể nhập sách:\n" + errList, "Lỗi nhập sách", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    MessageBox.Show("Một số sách chưa thể nhập:\n" + errList + "\nCác sách còn lại đã được cập nhật thành công.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Thêm phiếu nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            this.Close();
        }

        private void SachGrid_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            TongTien = 0;
            foreach(DataGridViewRow row in SachGrid.Rows)
            {

                TongTien += Convert.ToInt32(row.Cells["ThanhTien"].Value);
            }
            labelTongTien.Text = "Tổng tiền: " + TongTien.ToString("N0") + " VNĐ";
        }

        private void SachGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void closeControlBox_Click(object sender, EventArgs e)
        {

        }

        private void miniControlBox_Click(object sender, EventArgs e)
        {

        }

        private void controlPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
