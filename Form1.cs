using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GUI1.Model;

namespace GUI1
{

    public partial class cmbLoaiSach : Form
    {
        BookDBContext db = new BookDBContext();

        public cmbLoaiSach()
        {
            InitializeComponent();
        }

        private void fillTheLoaiCombobox()
        {
            var ListTheLoai = db.LoaiSaches.OrderBy(l => l.TenLoai)
                .ToList();

            cmbTheLoai.DataSource = ListTheLoai;
            cmbTheLoai.DisplayMember = "TenLoai";
            cmbTheLoai.ValueMember = "MaLoai";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            fillTheLoaiCombobox();
            BindGrid(db.Saches.ToList());

        }

        private void BindGrid(List<Sach> listSach)
        {
            dgvSach.Rows.Clear();
            foreach (var item in listSach)
            {
                int index = dgvSach.Rows.Add();
                dgvSach.Rows[index].Cells[0].Value = item.MaSach;
                dgvSach.Rows[index].Cells[1].Value = item.TenSach;
                dgvSach.Rows[index].Cells[2].Value = item.NamXB;
                dgvSach.Rows[index].Cells[3].Value = item.LoaiSach.TenLoai;

            }
        }

        private void thốngKêToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void dgvSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvSach.Rows.Count)
            {
                var sach = dgvSach.Rows[e.RowIndex];
                txtMaSach.Text = sach.Cells[0].Value.ToString();
                txtTenSach.Text = sach.Cells[1].Value.ToString();
                txtNamXB.Text = sach.Cells[2].Value.ToString();
                cmbTheLoai.SelectedIndex = cmbTheLoai.FindStringExact(sach.Cells[3].Value.ToString());
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string maSach = txtMaSach.Text.Trim();

            var Sachcanxoa = db.Saches.FirstOrDefault(s => s.MaSach == maSach);

            if (Sachcanxoa != null)
            {
                var result = MessageBox.Show("Bạn có chắc chắn muốn xóa không?", "Xác nhận xóa",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    db.Saches.Remove(Sachcanxoa);
                    db.SaveChanges();
                    BindGrid(db.Saches.ToList());
                    MessageBox.Show("Xóa thành công");
                }

            }
            else
            {
                MessageBox.Show("Mã sách không tồn tại");
            }

        }
       

        private void button1_Click(object sender, EventArgs e)
        {
            string MaSach = txtMaSach.Text.Trim();
            string TenSach = txtTenSach.Text.Trim();
            string NamXB = txtNamXB.Text.Trim();
            int MaLoai = (int)cmbTheLoai.SelectedValue != null ? (int)cmbTheLoai.SelectedValue : 0;

            if(string.IsNullOrEmpty(MaSach) || string.IsNullOrEmpty(TenSach) || string.IsNullOrEmpty(NamXB) || MaLoai == 0)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin");
                return;
            }

            if(MaSach.Length !=6 )
            {
                MessageBox.Show("Mã sách phải có 6 ký tự");
                return;
            }

            if(!int.TryParse(NamXB,out int nam))
            {
                MessageBox.Show("Năm xuất bản phải là số");
                return;
            }
            
            var sach = db.Saches.FirstOrDefault(s => s.MaSach == MaSach);
            if (sach != null)
            {
                MessageBox.Show("Mã sách đã tồn tại");
                return;
            }

            sach = new Sach()
                {
                    MaSach = MaSach,
                    TenSach = TenSach,
                    NamXB = int.Parse(NamXB),
                    MaLoai = MaLoai
                };
            db.Saches.Add(sach);
            db.SaveChanges();

            MessageBox.Show("Thêm thành công");
            
          
            BindGrid(db.Saches.ToList());

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim().ToLower();
            if(string.IsNullOrEmpty(keyword))
            {
                BindGrid(db.Saches.ToList());
                
            }
            else
            {
                var listSach = db.Saches
                    .Where(s => s.TenSach.ToLower().Contains(keyword) || s.MaSach.ToLower().Contains(keyword))
                    .ToList();
                BindGrid(listSach);
            }
        }

        private void thốngKêSáchTheoNămToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReport frm = new frmReport();
            frm.ShowDialog();
        }
    }
}
