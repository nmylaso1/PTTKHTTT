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
    public partial class fPhieuThu : Form
    {
        public fPhieuThu()
        {
            InitializeComponent();
            init();
        }

        private DOCGIA DocGia;
        private int TienThu;

        private void init()
        {
            TienThu = 0;
            dateNgayLap.Value = DateTime.Now.Date;
            List<DOCGIA> docGiaList = BUSDocGia.Instance.GetAllDocGia();
            foreach (var dg in docGiaList)
            {
                dg.MaDocGia = dg.MaDocGia + " - " + dg.TenDocGia;
            }
            comboDocGia.DataSource = docGiaList;
            comboDocGia.ValueMember = "ID";
            comboDocGia.DisplayMember = "MaDocGia";
            if (comboDocGia.Items.Count > 0)
            {
                comboDocGia.SelectedIndex = 0;
                DocGia = BUSDocGia.Instance.GetDocGia(Convert.ToInt32(comboDocGia.SelectedValue));
                if (DocGia != null)
                {
                    labelNoHienTai.Text = DocGia.TongNoHienTai.ToString("N0") + " VNĐ";
                    labelNoMoi.Text = DocGia.TongNoHienTai.ToString("N0") + " VNĐ";
                }
            }
        }

        private void siticoneTextBox5_TextChanged(object sender, EventArgs e)
        {
            if (DocGia == null) return;
            if (string.IsNullOrWhiteSpace(textTienThu.Text))
            {
                labelNoMoi.Text = DocGia.TongNoHienTai.ToString("N0") + " VNĐ";
                return;
            }
            try 
            {
                TienThu = Convert.ToInt32(textTienThu.Text);
            }
            catch
            {
                textTienThu.Text = "";
                MessageBox.Show("Số tiền thu sai định dạng (chỉ nhập số)", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (TienThu <= 0)
            {
                labelNoMoi.Text = DocGia.TongNoHienTai.ToString("N0") + " VNĐ";
                return;
            }
            THAMSO thamso = BUSThamSo.Instance.GetAllThamSo();
            if (thamso.AD_QDKTTienThu == 1 && TienThu > DocGia.TongNoHienTai)
            {
                textTienThu.Text = "";
                MessageBox.Show("Số tiền thu không được vượt quá số tiền độc giả đang nợ theo quy định thư viện!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                labelNoMoi.Text = DocGia.TongNoHienTai.ToString("N0") + " VNĐ";
                return;
            }
            int noMoi = (int)DocGia.TongNoHienTai - TienThu;
            labelNoMoi.Text = (noMoi >= 0 ? noMoi : 0).ToString("N0") + " VNĐ";
        }

        private void butLogin_Click(object sender, EventArgs e)
        {
            if (DocGia == null)
            {
                MessageBox.Show("Vui lòng chọn độc giả", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(textTienThu.Text))
            {
                MessageBox.Show("Chưa nhập số tiền thu", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                TienThu = Convert.ToInt32(textTienThu.Text);
            }
            catch
            {
                MessageBox.Show("Số tiền thu sai định dạng", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (TienThu <= 0)
            {
                MessageBox.Show("Số tiền thu phải lớn hơn 0", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dateNgayLap.Value.Date > DateTime.Now.Date || dateNgayLap.Value.Date < DocGia.NgayLapThe.Date)
            {
                MessageBox.Show("Ngày lập không hợp lệ (không được lớn hơn ngày hiện tại và không được trước ngày lập thẻ)", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string err = BUSPhieuThu.Instance.AddPhieuThu(DocGia.ID, TienThu, dateNgayLap.Value.Date);
            if (!string.IsNullOrEmpty(err))
            {
                MessageBox.Show(err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            MessageBox.Show("Lập phiếu thu tiền phạt thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void comboDocGia_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboDocGia.SelectedValue == null) return;
            DocGia = BUSDocGia.Instance.GetDocGia(Convert.ToInt32(comboDocGia.SelectedValue));
            if (DocGia != null)
            {
                labelNoHienTai.Text = DocGia.TongNoHienTai.ToString("N0") + " VNĐ";
                labelNoMoi.Text = DocGia.TongNoHienTai.ToString("N0") + " VNĐ";
            }
            TienThu = 0;
            textTienThu.Text = "";
        }
    }
}
