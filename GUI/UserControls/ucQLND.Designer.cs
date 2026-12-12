using System.Windows.Forms;

namespace GUI.UserControls
{
    partial class ucQLND
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.siticoneGradientPanel1 = new Siticone.Desktop.UI.WinForms.SiticoneGradientPanel();
            this.siticoneContainerControl1 = new Siticone.Desktop.UI.WinForms.SiticoneContainerControl();
            this.butNhomND = new Siticone.Desktop.UI.WinForms.SiticoneButton();
            this.butNguoiDung = new Siticone.Desktop.UI.WinForms.SiticoneButton();
            this.container = new Siticone.Desktop.UI.WinForms.SiticonePanel();
            this.siticoneGradientPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // siticoneGradientPanel1
            // 
            this.siticoneGradientPanel1.BackColor = System.Drawing.Color.White;
            this.siticoneGradientPanel1.Controls.Add(this.siticoneContainerControl1);
            this.siticoneGradientPanel1.Controls.Add(this.butNhomND);
            this.siticoneGradientPanel1.Controls.Add(this.butNguoiDung);
            this.siticoneGradientPanel1.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.siticoneGradientPanel1.CustomBorderThickness = new System.Windows.Forms.Padding(0, 0, 0, 1);
            this.siticoneGradientPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.siticoneGradientPanel1.FillColor = System.Drawing.Color.White;
            this.siticoneGradientPanel1.FillColor2 = System.Drawing.Color.White;
            this.siticoneGradientPanel1.Location = new System.Drawing.Point(0, 0);
            this.siticoneGradientPanel1.Name = "siticoneGradientPanel1";
            this.siticoneGradientPanel1.Size = new System.Drawing.Size(997, 52);
            this.siticoneGradientPanel1.TabIndex = 1;
            // 
            // siticoneContainerControl1
            // 
            this.siticoneContainerControl1.Location = new System.Drawing.Point(3, 62);
            this.siticoneContainerControl1.Name = "siticoneContainerControl1";
            this.siticoneContainerControl1.Size = new System.Drawing.Size(229, 200);
            this.siticoneContainerControl1.TabIndex = 1;
            this.siticoneContainerControl1.Text = "siticoneContainerControl1";
            // 
            // butNhomND
            // 
            this.butNhomND.BackColor = System.Drawing.Color.Transparent;
            this.butNhomND.BorderColor = System.Drawing.Color.Transparent;
            this.butNhomND.ButtonMode = Siticone.Desktop.UI.WinForms.Enums.ButtonMode.RadioButton;
            this.butNhomND.CheckedState.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(75)))), ((int)(((byte)(141)))));
            this.butNhomND.CheckedState.FillColor = System.Drawing.Color.Transparent;
            this.butNhomND.CheckedState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(75)))), ((int)(((byte)(141)))));
            this.butNhomND.CustomBorderColor = System.Drawing.Color.Transparent;
            this.butNhomND.CustomBorderThickness = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.butNhomND.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.butNhomND.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.butNhomND.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butNhomND.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.butNhomND.Dock = System.Windows.Forms.DockStyle.Left;
            this.butNhomND.FillColor = System.Drawing.Color.Transparent;
            this.butNhomND.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.butNhomND.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.butNhomND.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.butNhomND.HoverState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.butNhomND.Location = new System.Drawing.Point(165, 0);
            this.butNhomND.Name = "butNhomND";
            this.butNhomND.PressedColor = System.Drawing.Color.Transparent;
            this.butNhomND.Size = new System.Drawing.Size(185, 52);
            this.butNhomND.TabIndex = 1;
            this.butNhomND.Text = "Nhóm người dùng";
            this.butNhomND.Click += new System.EventHandler(this.butNhomND_Click);
            // 
            // butNguoiDung
            // 
            this.butNguoiDung.BackColor = System.Drawing.Color.Transparent;
            this.butNguoiDung.BorderColor = System.Drawing.Color.Transparent;
            this.butNguoiDung.ButtonMode = Siticone.Desktop.UI.WinForms.Enums.ButtonMode.RadioButton;
            this.butNguoiDung.Checked = true;
            this.butNguoiDung.CheckedState.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(75)))), ((int)(((byte)(141)))));
            this.butNguoiDung.CheckedState.FillColor = System.Drawing.Color.Transparent;
            this.butNguoiDung.CheckedState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(75)))), ((int)(((byte)(141)))));
            this.butNguoiDung.CustomBorderColor = System.Drawing.Color.Transparent;
            this.butNguoiDung.CustomBorderThickness = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.butNguoiDung.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.butNguoiDung.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.butNguoiDung.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butNguoiDung.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.butNguoiDung.Dock = System.Windows.Forms.DockStyle.Left;
            this.butNguoiDung.FillColor = System.Drawing.Color.Transparent;
            this.butNguoiDung.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.butNguoiDung.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.butNguoiDung.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.butNguoiDung.HoverState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.butNguoiDung.Location = new System.Drawing.Point(0, 0);
            this.butNguoiDung.Name = "butNguoiDung";
            this.butNguoiDung.PressedColor = System.Drawing.Color.Transparent;
            this.butNguoiDung.Size = new System.Drawing.Size(165, 52);
            this.butNguoiDung.TabIndex = 0;
            this.butNguoiDung.Text = "Người dùng";
            this.butNguoiDung.Click += new System.EventHandler(this.butNguoiDung_Click);
            // 
            // container
            // 
            this.container.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.container.Dock = System.Windows.Forms.DockStyle.Fill;
            this.container.Location = new System.Drawing.Point(0, 52);
            this.container.Name = "container";
            this.container.Size = new System.Drawing.Size(997, 544);
            this.container.TabIndex = 2;
            // 
            // ucQLND
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.Controls.Add(this.container);
            this.Controls.Add(this.siticoneGradientPanel1);
            this.Name = "ucQLND";
            this.Size = new System.Drawing.Size(997, 596);
            this.siticoneGradientPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private Siticone.Desktop.UI.WinForms.SiticoneGradientPanel siticoneGradientPanel1;
        private Siticone.Desktop.UI.WinForms.SiticoneContainerControl siticoneContainerControl1;
        private Siticone.Desktop.UI.WinForms.SiticoneButton butNhomND;
        private Siticone.Desktop.UI.WinForms.SiticoneButton butNguoiDung;
        private Siticone.Desktop.UI.WinForms.SiticonePanel container;
    }
}