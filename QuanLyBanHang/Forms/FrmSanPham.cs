using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using QuanLyBanHang.Data;


namespace QuanLyBanHang.Forms
{
    public partial class FrmSanPham : Form
    {
        QLBHDbContext context = new QLBHDbContext(); // Khởi tạo biến ngữ cảnh CSDL
        bool xuLyThem = false; // Kiểm tra có nhấn vào nút Thêm hay không?
        int id; // Lấy mã sản phẩm (dùng cho Sửa và Xóa)
        string imagesFolder = Path.Combine(Application.StartupPath, "Images");
        public FrmSanPham()
        {
            InitializeComponent();
        }

        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            cboHangSanXuat.Enabled = giaTri;
            cboLoaiSanPham.Enabled = giaTri;
            txtTenSanPham.Enabled = giaTri;
            numSoLuong.Enabled = giaTri;
            numDonGia.Enabled = giaTri;
            txtMoTa.Enabled = giaTri;
            picHinhAnh.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnDoiAnh.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
            btnTimKiem.Enabled = !giaTri;
            btnNhap.Enabled = !giaTri;
            btnXuat.Enabled = !giaTri;
        }

        public void LayLoaiSanPhamVaoComboBox()
        {
            cboLoaiSanPham.DataSource = context.LoaiSanPham.ToList();
            cboLoaiSanPham.ValueMember = "ID";
            cboLoaiSanPham.DisplayMember = "TenLoai";
        }
        public void LayHangSanXuatVaoComboBox()
        {
            cboHangSanXuat.DataSource = context.HangSanXuat.ToList();
            cboHangSanXuat.ValueMember = "ID";
            cboHangSanXuat.DisplayMember = "TenHangSanXuat";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);

            cboLoaiSanPham.Text = "";
            cboHangSanXuat.Text = "";
            txtTenSanPham.Clear();
            txtMoTa.Clear();
            numSoLuong.Value = 0;
            numDonGia.Value = 0;
            picHinhAnh.Image = null;

        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cboLoaiSanPham.Text))
                MessageBox.Show("Vui lòng chọn loại sản phẩm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (string.IsNullOrWhiteSpace(cboHangSanXuat.Text))
                MessageBox.Show("Vui lòng chọn hãng sản xuất.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (string.IsNullOrWhiteSpace(txtTenSanPham.Text))
                MessageBox.Show("Vui lòng nhập tên sản phẩm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (numSoLuong.Value <= 0)
                MessageBox.Show("Số lượng phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (numDonGia.Value <= 0)
                MessageBox.Show("Đơn giá sản phẩm phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                if (xuLyThem)
                {
                    SanPham sp = new SanPham();

                    sp.LoaiSanPhamID = (int)cboLoaiSanPham.SelectedValue;
                    sp.HangSanXuatID = (int)cboHangSanXuat.SelectedValue;
                    sp.TenSanPham = txtTenSanPham.Text.Trim();
                    sp.SoLuong = (int)numSoLuong.Value;
                    sp.DonGia = (int)numDonGia.Value;
                    sp.MoTa = txtMoTa.Text.Trim();

                    if (!string.IsNullOrEmpty(picHinhAnh.ImageLocation))
                        sp.HinhAnh = Path.GetFileName(picHinhAnh.ImageLocation);

                    context.SanPham.Add(sp);
                    context.SaveChanges();

                    MessageBox.Show("Thêm sản phẩm thành công!");
                }
                else
                {
                    SanPham sp = context.SanPham.Find(id);
                    if (sp != null)
                    {
                        sp.LoaiSanPhamID = (int)cboLoaiSanPham.SelectedValue;
                        sp.HangSanXuatID = (int)cboHangSanXuat.SelectedValue;
                        sp.TenSanPham = txtTenSanPham.Text.Trim();
                        sp.SoLuong = (int)numSoLuong.Value;
                        sp.DonGia = (int)numDonGia.Value;
                        sp.MoTa = txtMoTa.Text.Trim();

                        if (!string.IsNullOrEmpty(picHinhAnh.ImageLocation))
                            sp.HinhAnh = Path.GetFileName(picHinhAnh.ImageLocation);

                        context.SaveChanges();
                        MessageBox.Show("Cập nhật sản phẩm thành công!");
                    }
                }

                FrmSanPham_Load(sender, e);
            }

        }


        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null) return;

            if (MessageBox.Show(
                "Xác nhận xóa sản phẩm " + txtTenSanPham.Text + "?",
                "Xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);

                SanPham sp = context.SanPham.Find(id);
                if (sp != null)
                {
                    context.SanPham.Remove(sp);
                    context.SaveChanges();
                }

                FrmSanPham_Load(sender, e);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null) return;

            xuLyThem = false;
            BatTatChucNang(true);

            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            FrmSanPham_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmSanPham_Load(object sender, EventArgs e)
        {
            if (!Directory.Exists(imagesFolder))
                Directory.CreateDirectory(imagesFolder);

            BatTatChucNang(false);
            LayLoaiSanPhamVaoComboBox();
            LayHangSanXuatVaoComboBox();

            dataGridView.AutoGenerateColumns = false;

            List<DanhSachSanPham> sp = context.SanPham.Select(r => new DanhSachSanPham
            {
                ID = r.ID,

                LoaiSanPhamID = r.LoaiSanPhamID,
                TenLoai = r.LoaiSanPham.TenLoai,

                HangSanXuatID = r.HangSanXuatID,
                TenHangSanXuat = r.HangSanXuat.TenHangSanXuat,

                TenSanPham = r.TenSanPham,
                SoLuong = r.SoLuong,
                DonGia = r.DonGia,
                HinhAnh = r.HinhAnh,
                MoTa = r.MoTa
            }).ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = sp;

            #region === DATA BINDING CHO CÁC CONTROL TRÊN FORM ===

            // Combo Loại sản phẩm
            cboLoaiSanPham.DataBindings.Clear();
            cboLoaiSanPham.DataBindings.Add(
                "SelectedValue", bindingSource, "LoaiSanPhamID",
                false, DataSourceUpdateMode.Never);

            // Combo Hãng sản xuất
            cboHangSanXuat.DataBindings.Clear();
            cboHangSanXuat.DataBindings.Add(
                "SelectedValue", bindingSource, "HangSanXuatID",
                false, DataSourceUpdateMode.Never);

            // Tên sản phẩm
            txtTenSanPham.DataBindings.Clear();
            txtTenSanPham.DataBindings.Add(
                "Text", bindingSource, "TenSanPham",
                false, DataSourceUpdateMode.Never);

            // Mô tả
            txtMoTa.DataBindings.Clear();
            txtMoTa.DataBindings.Add(
                "Text", bindingSource, "MoTa",
                false, DataSourceUpdateMode.Never);

            // Số lượng
            numSoLuong.DataBindings.Clear();
            numSoLuong.DataBindings.Add(
                "Value", bindingSource, "SoLuong",
                false, DataSourceUpdateMode.Never);

            // Đơn giá
            numDonGia.DataBindings.Clear();
            numDonGia.DataBindings.Add(
                "Value", bindingSource, "DonGia",
                false, DataSourceUpdateMode.Never);

            // Hình ảnh
            picHinhAnh.DataBindings.Clear();
            Binding hinhAnh = new Binding("ImageLocation", bindingSource, "HinhAnh");
            hinhAnh.Format += (s, e) =>
            {
                if (e.Value != null)
                {
                    string fullPath = Path.Combine(imagesFolder, e.Value.ToString());
                    picHinhAnh.ImageLocation = fullPath;   // ÉP PictureBox load ảnh
                    e.Value = fullPath;
                }
            };
            picHinhAnh.DataBindings.Add(hinhAnh);


            #endregion

            // Grid
            dataGridView.DataSource = bindingSource;
        }

        private void dataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView.Columns[e.ColumnIndex].Name == "HinhAnh" && e.Value != null)
            {
                string fileName = Path.GetFileName(e.Value.ToString());
                string filePath = Path.Combine(imagesFolder, fileName);

                if (File.Exists(filePath))
                {
                    byte[] bytes = File.ReadAllBytes(filePath);
                    using (var ms = new MemoryStream(bytes))
                    {
                        e.Value = new Bitmap(Image.FromStream(ms), 24, 24);
                    }
                }
                else
                {
                    e.Value = null;
                }
            }
        }

    


        private void btnDoiAnh_Click(object sender, EventArgs e)
        {
          
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                if (!Directory.Exists(imagesFolder))
                    Directory.CreateDirectory(imagesFolder);

                string fileName = Path.GetFileName(ofd.FileName);
                string destPath = Path.Combine(imagesFolder, fileName);

                File.Copy(ofd.FileName, destPath, true);

                picHinhAnh.ImageLocation = destPath;
            }
        }

    }
}





