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
    public partial class ucThongTinTaiKhoan : UserControl
    {
        private NGUOIDUNG usr;

        public ucThongTinTaiKhoan(int id)
        {
            InitializeComponent();
            usr = BUSNguoiDung.Instance.GetNguoiDungById(id);
            init();

            flowPermissions.Resize += (s, e) => UpdateFeatureCardsWidth();
        }

        private void butChangePass_Click(object sender, EventArgs e)
        {
            var f = new fChangePassword(usr.id);
            f.Show();
        }

        private void init()
        {
            if (usr == null) return;

            // Ensure left profile card docking order
            pnlLeftTop.SendToBack();
            pnlLeftMetrics.BringToFront();
            pnlLeftBottom.BringToFront();

            // 1. Left Profile Card
            labelName.Text = usr.TenNguoiDung ?? "Người dùng";
            labelRole.Text = usr.NHOMNGUOIDUNG != null ? usr.NHOMNGUOIDUNG.TenNhomNguoiDung : "Chưa phân quyền";
            labelMeta.Text = $"@{usr.TenDangNhap ?? "user"}   •   {usr.MaNguoiDung ?? "ND0000"}";

            lblLeftIdVal.Text = usr.MaNguoiDung ?? "-";
            lblLeftRoleVal.Text = usr.NHOMNGUOIDUNG != null ? usr.NHOMNGUOIDUNG.TenNhomNguoiDung : "-";

            // 2. Thong tin chi tiet (Card phai)
            labelMaND.Text = usr.MaNguoiDung ?? "-";
            labelUsrName.Text = usr.TenDangNhap ?? "-";
            labelNhomQuyen.Text = usr.NHOMNGUOIDUNG != null ? usr.NHOMNGUOIDUNG.TenNhomNguoiDung : "-";

            if (!string.IsNullOrWhiteSpace(usr.ChucVu))
            {
                labelChucVu.Text = usr.ChucVu;
                labelChucVu.ForeColor = Color.FromArgb(15, 23, 42);
            }
            else
            {
                // Fallback chuc vu theo nhom quyen cho admin/nguoi dung
                labelChucVu.Text = usr.NHOMNGUOIDUNG != null ? usr.NHOMNGUOIDUNG.TenNhomNguoiDung : "Quản lý hệ thống";
                labelChucVu.ForeColor = Color.FromArgb(15, 23, 42);
            }

            if (usr.NgaySinh != null)
            {
                labelNgaySinh.Text = ((DateTime)usr.NgaySinh).ToString("dd/MM/yyyy");
                labelNgaySinh.ForeColor = Color.FromArgb(15, 23, 42);
            }
            else
            {
                labelNgaySinh.Text = "Chưa cập nhật";
                labelNgaySinh.ForeColor = Color.FromArgb(148, 163, 184);
            }

            // 3. ListView tuong thich cu
            listView1.Clear();
            if (usr.NHOMNGUOIDUNG != null && usr.NHOMNGUOIDUNG.CHUCNANGs != null)
            {
                foreach (CHUCNANG cn in usr.NHOMNGUOIDUNG.CHUCNANGs)
                {
                    listView1.Items.Add(cn.TenManHinh);
                }
            }

            // 4. Danh sach chuc nang (Cot phai)
            RenderFeatureCards();
        }

        private void RenderFeatureCards()
        {
            flowPermissions.SuspendLayout();
            flowPermissions.Controls.Clear();

            if (usr.NHOMNGUOIDUNG != null && usr.NHOMNGUOIDUNG.CHUCNANGs != null)
            {
                int clientW = flowPermissions.ClientSize.Width;
                int cols = clientW >= 560 ? 2 : 1;
                int itemWidth = Math.Max(260, (clientW - (cols > 1 ? 24 : 10)) / cols);

                foreach (CHUCNANG cn in usr.NHOMNGUOIDUNG.CHUCNANGs)
                {
                    var itemPanel = new Siticone.Desktop.UI.WinForms.SiticonePanel
                    {
                        Width = itemWidth,
                        Height = 52,
                        BorderRadius = 8,
                        BorderColor = Color.FromArgb(226, 232, 240),
                        BorderThickness = 1,
                        FillColor = Color.FromArgb(248, 250, 252),
                        Margin = new Padding(0, 0, (cols > 1 ? 10 : 0), 10),
                        Padding = new Padding(0, 0, 12, 0)
                    };

                    // Vach mau xanh accent ben trai
                    var pnlAccent = new Siticone.Desktop.UI.WinForms.SiticonePanel
                    {
                        Width = 4,
                        Dock = DockStyle.Left,
                        FillColor = Color.FromArgb(21, 101, 192),
                        BorderRadius = 2
                    };

                    // Tag badge "Khả dụng" ben phai
                    var lblBadge = new Label
                    {
                        Text = "Khả dụng",
                        Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                        ForeColor = Color.FromArgb(5, 150, 105),
                        BackColor = Color.FromArgb(236, 253, 245),
                        Size = new Size(68, 24),
                        Dock = DockStyle.Right,
                        TextAlign = ContentAlignment.MiddleCenter
                    };

                    // Panel bao quanh badge de can giua theo chieu doc
                    var pnlBadgeWrap = new Panel
                    {
                        Dock = DockStyle.Right,
                        Width = 76,
                        Padding = new Padding(0, 14, 0, 14)
                    };
                    pnlBadgeWrap.Controls.Add(lblBadge);

                    // Ten chuc nang
                    var lblTitle = new Label
                    {
                        Text = cn.TenManHinh,
                        Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                        ForeColor = Color.FromArgb(30, 41, 59),
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleLeft,
                        Padding = new Padding(12, 0, 0, 0)
                    };

                    itemPanel.Controls.Add(lblTitle);
                    itemPanel.Controls.Add(pnlBadgeWrap);
                    itemPanel.Controls.Add(pnlAccent);

                    // Hover effects
                    Action onEnter = () =>
                    {
                        itemPanel.FillColor = Color.FromArgb(239, 246, 255);
                        itemPanel.BorderColor = Color.FromArgb(147, 197, 253);
                    };
                    Action onLeave = () =>
                    {
                        itemPanel.FillColor = Color.FromArgb(248, 250, 252);
                        itemPanel.BorderColor = Color.FromArgb(226, 232, 240);
                    };

                    itemPanel.MouseEnter += (s, e) => onEnter();
                    itemPanel.MouseLeave += (s, e) => onLeave();
                    lblTitle.MouseEnter += (s, e) => onEnter();
                    lblTitle.MouseLeave += (s, e) => onLeave();

                    flowPermissions.Controls.Add(itemPanel);
                }
            }

            flowPermissions.ResumeLayout();
        }

        private void UpdateFeatureCardsWidth()
        {
            int clientW = flowPermissions.ClientSize.Width;
            int cols = clientW >= 560 ? 2 : 1;
            int itemWidth = Math.Max(260, (clientW - (cols > 1 ? 24 : 10)) / cols);
            foreach (Control c in flowPermissions.Controls)
            {
                c.Width = itemWidth;
                c.Margin = new Padding(0, 0, (cols > 1 ? 10 : 0), 10);
            }
        }
    }
}
