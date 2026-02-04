using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyBanHang.Data;

namespace QuanLyBanHang.Forms
{
    public partial class FrmHangSanXuat : Form
    {
        QLBHDbContext db = new QLBHDbContext();
        int idDangChon = 0;

        public FrmHangSanXuat()
        {
            InitializeComponent();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
        "Bạn có chắc chắn muốn thoát không?",
        "Xác nhận",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            txtTenHangSanXuat.Clear();
            txtTenHangSanXuat.Focus();
            idDangChon = 0;
            SetButtonState(false);
        }

        private void FrmHangSanXuat_Load(object sender, EventArgs e)
        {
            LoadData();
            SetButtonState(true);
        }
        private void LoadData()
        {
            dataGridView.DataSource = db.HangSanXuat.ToList();
        }
        private void SetButtonState(bool isDefault)
        {
            btnThem.Enabled = isDefault;
            btnSua.Enabled = !isDefault;
            btnXoa.Enabled = !isDefault;
            btnLuu.Enabled = !isDefault;
            btnHuyBo.Enabled = !isDefault;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenHangSanXuat.Text))
            {
                MessageBox.Show("Tên hãng sản xuất không được để trống!");
                return;
            }

            if (idDangChon == 0)
            {
                // Thêm
                HangSanXuat hsx = new HangSanXuat();
                hsx.TenHangSanXuat = txtTenHangSanXuat.Text;

                db.HangSanXuat.Add(hsx);
            }
            else
            {
                // Sửa
                HangSanXuat hsx = db.HangSanXuat.Find(idDangChon);
                if (hsx != null)
                {
                    hsx.TenHangSanXuat = txtTenHangSanXuat.Text;
                }
            }

            db.SaveChanges();
            LoadData();
            SetButtonState(true);
            txtTenHangSanXuat.Clear();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (idDangChon == 0)
            {
                MessageBox.Show("Vui lòng chọn hãng sản xuất cần sửa!");
                return;
            }

            SetButtonState(false);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (idDangChon == 0)
            {
                MessageBox.Show("Vui lòng chọn hãng sản xuất cần xoá!");
                return;
            }

            DialogResult r = MessageBox.Show(
                "Bạn có chắc chắn muốn xoá không?",
                "Xác nhận",
                MessageBoxButtons.YesNo);

            if (r == DialogResult.Yes)
            {
                HangSanXuat hsx = db.HangSanXuat.Find(idDangChon);
                if (hsx != null)
                {
                    db.HangSanXuat.Remove(hsx);
                    db.SaveChanges();
                }

                LoadData();
                txtTenHangSanXuat.Clear();
                idDangChon = 0;
                SetButtonState(true);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            txtTenHangSanXuat.Clear();
            idDangChon = 0;
            SetButtonState(true);
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                idDangChon = Convert.ToInt32(dataGridView.Rows[e.RowIndex].Cells["ID"].Value);
                txtTenHangSanXuat.Text =
                    dataGridView.Rows[e.RowIndex].Cells["TenHangSanXuat"].Value.ToString();

                SetButtonState(false);
            }
        }
    }
}
