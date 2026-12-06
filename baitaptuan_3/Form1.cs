using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace baitaptuan_3
{
    public partial class Frm_NhapDL : Form
    {

        public Frm_NhapDL()
        {
            InitializeComponent();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            if (txt_Ho.Text == "" || txt_Ten.Text == "" || txt_SDT.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.");
                return;
            }
            ListViewItem dong = new ListViewItem(txt_Ho.Text);
            dong.SubItems.Add(txt_Ten.Text);
            dong.SubItems.Add(txt_SDT.Text);
            lvw_Contacts.Items.Add(dong);

            txt_Ho.Clear();
            txt_Ten.Clear();
            txt_SDT.Clear();
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (lvw_Contacts.SelectedItems.Count > 0)
            {
                lvw_Contacts.Items.RemoveAt(lvw_Contacts.SelectedIndices[0]);
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một mục để xóa.");
            }
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            if (lvw_Contacts.SelectedItems.Count > 0)
            {
               lvw_Contacts.SelectedItems[0].SubItems[0].Text = txt_Ho.Text;
                lvw_Contacts.SelectedItems[0].SubItems[1].Text = txt_Ten.Text;
                lvw_Contacts.SelectedItems[0].SubItems[2].Text = txt_SDT.Text;
                txt_Ho.Clear();
                txt_Ten.Clear();
                txt_SDT.Clear();
            }
        }

        private void Frm_NhapDL_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);  
            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
