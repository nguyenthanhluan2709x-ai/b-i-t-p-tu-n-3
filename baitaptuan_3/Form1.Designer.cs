namespace baitaptuan_3
{
    partial class Frm_NhapDL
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lvw_Contacts = new System.Windows.Forms.ListView();
            this.cot_Ho = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cot_Ten = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cot_SDT = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lbl_Ho = new System.Windows.Forms.Label();
            this.lbl_Ten = new System.Windows.Forms.Label();
            this.lbl_SDT = new System.Windows.Forms.Label();
            this.txt_Ho = new System.Windows.Forms.TextBox();
            this.txt_Ten = new System.Windows.Forms.TextBox();
            this.txt_SDT = new System.Windows.Forms.TextBox();
            this.btn_Them = new System.Windows.Forms.Button();
            this.btn_Xoa = new System.Windows.Forms.Button();
            this.btn_Sua = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lvw_Contacts
            // 
            this.lvw_Contacts.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.cot_Ho,
            this.cot_Ten,
            this.cot_SDT});
            this.lvw_Contacts.HideSelection = false;
            this.lvw_Contacts.Location = new System.Drawing.Point(12, 12);
            this.lvw_Contacts.Name = "lvw_Contacts";
            this.lvw_Contacts.Size = new System.Drawing.Size(544, 355);
            this.lvw_Contacts.TabIndex = 0;
            this.lvw_Contacts.UseCompatibleStateImageBehavior = false;
            this.lvw_Contacts.View = System.Windows.Forms.View.Details;
            this.lvw_Contacts.SelectedIndexChanged += new System.EventHandler(this.listView1_SelectedIndexChanged);
            // 
            // cot_Ho
            // 
            this.cot_Ho.Text = "Họ Lót";
            this.cot_Ho.Width = 150;
            // 
            // cot_Ten
            // 
            this.cot_Ten.Text = "Tên";
            this.cot_Ten.Width = 150;
            // 
            // cot_SDT
            // 
            this.cot_SDT.Text = "Số Điện Thoại";
            this.cot_SDT.Width = 200;
            // 
            // lbl_Ho
            // 
            this.lbl_Ho.AutoSize = true;
            this.lbl_Ho.Location = new System.Drawing.Point(586, 47);
            this.lbl_Ho.Name = "lbl_Ho";
            this.lbl_Ho.Size = new System.Drawing.Size(50, 13);
            this.lbl_Ho.TabIndex = 1;
            this.lbl_Ho.Text = "Nhập Họ";
            // 
            // lbl_Ten
            // 
            this.lbl_Ten.AutoSize = true;
            this.lbl_Ten.Location = new System.Drawing.Point(586, 86);
            this.lbl_Ten.Name = "lbl_Ten";
            this.lbl_Ten.Size = new System.Drawing.Size(55, 13);
            this.lbl_Ten.TabIndex = 2;
            this.lbl_Ten.Text = "Nhập Tên";
            // 
            // lbl_SDT
            // 
            this.lbl_SDT.AutoSize = true;
            this.lbl_SDT.Location = new System.Drawing.Point(586, 125);
            this.lbl_SDT.Name = "lbl_SDT";
            this.lbl_SDT.Size = new System.Drawing.Size(104, 13);
            this.lbl_SDT.TabIndex = 3;
            this.lbl_SDT.Text = "Nhập Số Điện Thoại";
            // 
            // txt_Ho
            // 
            this.txt_Ho.Location = new System.Drawing.Point(589, 63);
            this.txt_Ho.Name = "txt_Ho";
            this.txt_Ho.Size = new System.Drawing.Size(184, 20);
            this.txt_Ho.TabIndex = 4;
            // 
            // txt_Ten
            // 
            this.txt_Ten.Location = new System.Drawing.Point(589, 102);
            this.txt_Ten.Name = "txt_Ten";
            this.txt_Ten.Size = new System.Drawing.Size(184, 20);
            this.txt_Ten.TabIndex = 5;
            // 
            // txt_SDT
            // 
            this.txt_SDT.Location = new System.Drawing.Point(589, 141);
            this.txt_SDT.Name = "txt_SDT";
            this.txt_SDT.Size = new System.Drawing.Size(184, 20);
            this.txt_SDT.TabIndex = 6;
            // 
            // btn_Them
            // 
            this.btn_Them.Location = new System.Drawing.Point(561, 344);
            this.btn_Them.Name = "btn_Them";
            this.btn_Them.Size = new System.Drawing.Size(75, 23);
            this.btn_Them.TabIndex = 7;
            this.btn_Them.Text = "Thêm";
            this.btn_Them.UseVisualStyleBackColor = true;
            this.btn_Them.Click += new System.EventHandler(this.btn_Them_Click);
            // 
            // btn_Xoa
            // 
            this.btn_Xoa.Location = new System.Drawing.Point(642, 344);
            this.btn_Xoa.Name = "btn_Xoa";
            this.btn_Xoa.Size = new System.Drawing.Size(75, 23);
            this.btn_Xoa.TabIndex = 8;
            this.btn_Xoa.Text = "Xóa";
            this.btn_Xoa.UseVisualStyleBackColor = true;
            this.btn_Xoa.Click += new System.EventHandler(this.btn_Xoa_Click);
            // 
            // btn_Sua
            // 
            this.btn_Sua.Location = new System.Drawing.Point(723, 344);
            this.btn_Sua.Name = "btn_Sua";
            this.btn_Sua.Size = new System.Drawing.Size(75, 23);
            this.btn_Sua.TabIndex = 9;
            this.btn_Sua.Text = "Sửa";
            this.btn_Sua.UseVisualStyleBackColor = true;
            this.btn_Sua.Click += new System.EventHandler(this.btn_Sua_Click);
            // 
            // Frm_NhapDL
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(817, 387);
            this.Controls.Add(this.btn_Sua);
            this.Controls.Add(this.btn_Xoa);
            this.Controls.Add(this.btn_Them);
            this.Controls.Add(this.txt_SDT);
            this.Controls.Add(this.txt_Ten);
            this.Controls.Add(this.txt_Ho);
            this.Controls.Add(this.lbl_SDT);
            this.Controls.Add(this.lbl_Ten);
            this.Controls.Add(this.lbl_Ho);
            this.Controls.Add(this.lvw_Contacts);
            this.Name = "Frm_NhapDL";
            this.Text = "Nhập Dữ Liệu";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Frm_NhapDL_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView lvw_Contacts;
        private System.Windows.Forms.ColumnHeader cot_Ho;
        private System.Windows.Forms.ColumnHeader cot_Ten;
        private System.Windows.Forms.ColumnHeader cot_SDT;
        private System.Windows.Forms.Label lbl_Ho;
        private System.Windows.Forms.Label lbl_Ten;
        private System.Windows.Forms.Label lbl_SDT;
        private System.Windows.Forms.TextBox txt_Ho;
        private System.Windows.Forms.TextBox txt_Ten;
        private System.Windows.Forms.TextBox txt_SDT;
        private System.Windows.Forms.Button btn_Them;
        private System.Windows.Forms.Button btn_Xoa;
        private System.Windows.Forms.Button btn_Sua;
    }
}

