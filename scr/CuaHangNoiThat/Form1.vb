Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

Public Class Form1
    Private ReadOnly spDAL As New SanPhamDAL()
    Private ReadOnly dmDAL As New DanhMucDAL()
    Private ReadOnly nccDAL As New NhaCungCapDAL()

    Private cbDanhMuc As ComboBox
    Private cbNCC As ComboBox
    Private cbChatLieu As ComboBox
    Private txtSoLuongCC As TextBox
    Private dtpThoiDiemCC As DateTimePicker
    Private txtTimKiem As TextBox
    Private dgvSanPham As DataGridView
    Private lblUser As Label
    Private btnNhapKho As Button
    Private btnQLDonHang As Button
    Private btnLamMoi As Button
    Private daKhoiTao As Boolean = False

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not daKhoiTao Then
            NavHelper.ApDungIcon(Me)
            Me.ClientSize = New Size(1092, 594)
            Me.BackColor = SystemColors.Control
            Me.StartPosition = FormStartPosition.CenterScreen
            Button5.BackColor = Color.DarkBlue

            TextBox1.ReadOnly = True ' MaSP
            TextBox7.Visible = False
            cbChatLieu = New ComboBox() With {
                .Location = TextBox7.Location,
                .Size = New Size(TextBox7.Width, 24),
                .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
                .DropDownStyle = ComboBoxStyle.DropDown
            }
            cbChatLieu.Items.AddRange({
                "Vải nỉ & Gỗ sồi",
                "Đá nhân tạo & Sắt",
                "Gỗ MDF An Cường",
                "Gỗ sồi tự nhiên",
                "Hợp kim & Pha lê",
                "Gỗ tự nhiên",
                "Gỗ công nghiệp",
                "Da công nghiệp",
                "Kim loại & Kính",
                "Nhựa cao cấp"
            })
            ' Sap xep lai vung nhap lieu de bo sung Danh muc, NCC, Thoi diem CC, So luong CC
            lblUser = New Label() With {
                .Text = "Hệ thống Quản lý Cửa Hàng Nội Thất - TNDecoVN",
                .Font = New Font("Segoe UI", 9.5F, FontStyle.Italic),
                .ForeColor = Color.MidnightBlue,
                .AutoSize = True,
                .Location = New Point(205, 50)
            }

            Dim lblDM As New Label() With {.Text = "Danh mục", .Font = New Font("Segoe UI", 11.25F, FontStyle.Bold), .AutoSize = True, .Location = New Point(206, 300)}
            cbDanhMuc = New ComboBox() With {.Location = New Point(309, 299), .Size = New Size(294, 24), .DropDownStyle = ComboBoxStyle.DropDownList}

            Dim lblNCC As New Label() With {.Text = "Nhà CC", .Font = New Font("Segoe UI", 11.25F, FontStyle.Bold), .AutoSize = True, .Location = New Point(702, 262)}
            cbNCC = New ComboBox() With {.Location = New Point(778, 261), .Size = New Size(294, 24), .DropDownStyle = ComboBoxStyle.DropDownList}

            Dim lblTDCC As New Label() With {.Text = "Ngày CC", .Font = New Font("Segoe UI", 11.25F, FontStyle.Bold), .AutoSize = True, .Location = New Point(702, 300)}
            dtpThoiDiemCC = New DateTimePicker() With {.Location = New Point(778, 299), .Size = New Size(175, 24), .Format = DateTimePickerFormat.Short}

            Dim lblSLCC As New Label() With {.Text = "SL CC:", .Font = New Font("Segoe UI", 10.0F, FontStyle.Bold), .AutoSize = True, .Location = New Point(960, 301)}
            txtSoLuongCC = New TextBox() With {.Location = New Point(1012, 299), .Size = New Size(60, 24), .Text = "0"}

            ' Dieu chinh vi tri hang nut chuc nang
            btnThem.Location = New Point(206, 345)
            btnSua.Location = New Point(316, 345)
            btnXoa.Location = New Point(426, 345)

            btnLamMoi = New Button() With {.Text = "Làm mới", .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(536, 345), .Size = New Size(95, 39)}
            AddHandler btnLamMoi.Click, AddressOf BtnLamMoi_Click

            txtTimKiem = New TextBox() With {.Location = New Point(650, 353), .Size = New Size(215, 25), .PlaceholderText = "Tìm mã, tên, chất liệu, DM..."}
            btnTimKiem.Location = New Point(875, 345)
            btnThoat.Location = New Point(985, 345)

            ' Them cac nut nghiep vu mo rong o sidebar / thanh tren
            btnNhapKho = New Button() With {.BackColor = Color.MidnightBlue, .FlatStyle = FlatStyle.Flat, .Font = New Font("Segoe UI", 12.0F, FontStyle.Bold), .ForeColor = SystemColors.MenuBar, .Location = New Point(3, 464), .Size = New Size(178, 52), .Text = "Nhập Kho", .UseVisualStyleBackColor = False}
            btnNhapKho.FlatAppearance.BorderSize = 0
            btnNhapKho.FlatAppearance.MouseOverBackColor = Color.DarkBlue
            AddHandler btnNhapKho.Click, Sub(s, ev)
                                             NavHelper.MoForm(Me, New frmNhapKho())
                                             LoadSanPham()
                                         End Sub

            btnQLDonHang = New Button() With {.BackColor = Color.MidnightBlue, .FlatStyle = FlatStyle.Flat, .Font = New Font("Segoe UI", 12.0F, FontStyle.Bold), .ForeColor = SystemColors.MenuBar, .Location = New Point(3, 522), .Size = New Size(178, 52), .Text = "QL Đơn Hàng", .UseVisualStyleBackColor = False}
            btnQLDonHang.FlatAppearance.BorderSize = 0
            btnQLDonHang.FlatAppearance.MouseOverBackColor = Color.DarkBlue
            AddHandler btnQLDonHang.Click, Sub(s, ev)
                                               NavHelper.MoForm(Me, New frmQuanLyDonHang())
                                               LoadSanPham()
                                           End Sub

            Panel1.Controls.AddRange({btnNhapKho, btnQLDonHang})

            dgvSanPham = New DataGridView() With {
                .Location = New Point(206, 398),
                .Size = New Size(865, 182)
            }
            TienIch.CauHinhGrid(dgvSanPham)
            AddHandler dgvSanPham.CellClick, AddressOf DgvSanPham_CellClick

            Me.Controls.AddRange({lblUser, cbChatLieu, lblDM, cbDanhMuc, lblNCC, cbNCC, lblTDCC, dtpThoiDiemCC, lblSLCC, txtSoLuongCC,
                                  btnLamMoi, txtTimKiem, dgvSanPham})
            daKhoiTao = True
        End If
    End Sub

    Private Sub Form1_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        Try
            LoadCombos()
            BtnLamMoi_Click(Me, EventArgs.Empty)
        Catch ex As Exception
            TienIch.BaoLoi(ex)
        End Try
    End Sub

    Private Sub LoadCombos()
        cbDanhMuc.DataSource = dmDAL.GetDSDanhMuc()
        cbDanhMuc.ValueMember = "MaDM"
        cbDanhMuc.DisplayMember = "TenDM"

        cbNCC.DataSource = nccDAL.GetDSNhaCungCap()
        cbNCC.ValueMember = "MaNCC"
        cbNCC.DisplayMember = "TenNCC"
    End Sub

    Private Sub LoadSanPham(Optional kw As String = "")
        dgvSanPham.DataSource = spDAL.GetDSSanPham(kw)
        dgvSanPham.Columns("MaSP").HeaderText = "Mã SP"
        dgvSanPham.Columns("TenSP").HeaderText = "Tên SP"
        dgvSanPham.Columns("GiaSP").HeaderText = "Giá SP"
        dgvSanPham.Columns("GiaSP").DefaultCellStyle.Format = "N0"
        dgvSanPham.Columns("ChatLieu").HeaderText = "Chất liệu"
        dgvSanPham.Columns("KichThuoc").HeaderText = "Kích thước"
        dgvSanPham.Columns("MauSac").HeaderText = "Màu sắc"
        dgvSanPham.Columns("SoLuongTon").HeaderText = "Tồn kho"
        dgvSanPham.Columns("TenDM").HeaderText = "Danh mục"
        dgvSanPham.Columns("TenNCC").HeaderText = "Nhà CC"
        dgvSanPham.Columns("ThoiDiemCC").HeaderText = "Ngày CC"
        dgvSanPham.Columns("SoLuongCC").HeaderText = "SL CC"
        dgvSanPham.Columns("MaDM").Visible = False
        dgvSanPham.Columns("MaNCC").Visible = False
    End Sub

    Private Sub DgvSanPham_CellClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return
        Dim r As DataGridViewRow = dgvSanPham.Rows(e.RowIndex)
        TextBox1.Text = r.Cells("MaSP").Value.ToString()
        TextBox8.Text = r.Cells("TenSP").Value.ToString()
        TextBox2.Text = r.Cells("GiaSP").Value.ToString()
        cbChatLieu.Text = r.Cells("ChatLieu").Value.ToString()
        TextBox3.Text = r.Cells("KichThuoc").Value.ToString()
        TextBox6.Text = r.Cells("MauSac").Value.ToString()
        TextBox4.Text = r.Cells("SoLuongTon").Value.ToString()
        cbDanhMuc.SelectedValue = r.Cells("MaDM").Value.ToString()
        cbNCC.SelectedValue = r.Cells("MaNCC").Value.ToString()
        If TypeOf r.Cells("ThoiDiemCC").Value Is DateTime Then
            dtpThoiDiemCC.Value = CDate(r.Cells("ThoiDiemCC").Value)
        End If
        txtSoLuongCC.Text = r.Cells("SoLuongCC").Value.ToString()
    End Sub

    Private Sub BtnLamMoi_Click(sender As Object, e As EventArgs)
        TextBox1.Text = spDAL.TaoMaMoi()
        TextBox8.Clear()
        TextBox2.Clear()
        If cbChatLieu IsNot Nothing AndAlso cbChatLieu.Items.Count > 0 Then cbChatLieu.SelectedIndex = 0
        TextBox3.Clear()
        TextBox6.Clear()
        TextBox4.Text = "0"
        txtSoLuongCC.Text = "0"
        dtpThoiDiemCC.Value = DateTime.Now
        If txtTimKiem IsNot Nothing Then txtTimKiem.Clear()
        LoadSanPham()
    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Try
            Dim gia As Decimal
            Dim ton As Integer
            Dim slCC As Integer
            If TextBox8.Text.Trim() = "" OrElse Not Decimal.TryParse(TextBox2.Text.Trim(), gia) OrElse Not Integer.TryParse(TextBox4.Text.Trim(), ton) Then
                MessageBox.Show("Vui lòng nhập đầy đủ Tên SP, Giá SP và Số lượng tồn hợp lệ!")
                Return
            End If
            Integer.TryParse(txtSoLuongCC.Text.Trim(), slCC)
            spDAL.AddSanPham(TextBox1.Text.Trim(), TextBox8.Text.Trim(), gia, cbChatLieu.Text.Trim(),
                             TextBox3.Text.Trim(), TextBox6.Text.Trim(), ton,
                             cbDanhMuc.SelectedValue.ToString(), cbNCC.SelectedValue.ToString(),
                             dtpThoiDiemCC.Value, slCC)
            MessageBox.Show("Thêm sản phẩm thành công!")
            BtnLamMoi_Click(sender, e)
        Catch ex As Exception
            TienIch.BaoLoi(ex)
        End Try
    End Sub

    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        Try
            Dim gia As Decimal
            Dim ton As Integer
            Dim slCC As Integer
            If TextBox8.Text.Trim() = "" OrElse Not Decimal.TryParse(TextBox2.Text.Trim(), gia) OrElse Not Integer.TryParse(TextBox4.Text.Trim(), ton) Then
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin hợp lệ!")
                Return
            End If
            Integer.TryParse(txtSoLuongCC.Text.Trim(), slCC)
            spDAL.UpdateSanPham(TextBox1.Text.Trim(), TextBox8.Text.Trim(), gia, cbChatLieu.Text.Trim(),
                                TextBox3.Text.Trim(), TextBox6.Text.Trim(), ton,
                                cbDanhMuc.SelectedValue.ToString(), cbNCC.SelectedValue.ToString(),
                                dtpThoiDiemCC.Value, slCC)
            MessageBox.Show("Cập nhật sản phẩm thành công!")
            BtnLamMoi_Click(sender, e)
        Catch ex As Exception
            TienIch.BaoLoi(ex)
        End Try
    End Sub

    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        Try
            If MessageBox.Show("Xóa sản phẩm " & TextBox1.Text & "?", "Xác nhận", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                spDAL.DeleteSanPham(TextBox1.Text.Trim())
                MessageBox.Show("Đã xóa sản phẩm!")
                BtnLamMoi_Click(sender, e)
            End If
        Catch ex As Exception
            TienIch.BaoLoi(ex)
        End Try
    End Sub

    Private Sub btnTimKiem_Click(sender As Object, e As EventArgs) Handles btnTimKiem.Click
        LoadSanPham(txtTimKiem.Text.Trim())
    End Sub

    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Application.Exit()
    End Sub

    Private Sub Button5_Click_1(sender As Object, e As EventArgs) Handles Button5.Click
        LoadCombos()
        LoadSanPham()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        NavHelper.MoForm(Me, New DanhMuc())
        LoadCombos()
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        NavHelper.MoForm(Me, New frmNhaCungCap())
        LoadCombos()
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        NavHelper.MoForm(Me, New frmKhachHang())
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        NavHelper.MoForm(Me, New frmNhanVien())
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        NavHelper.MoForm(Me, New DonHang())
        LoadSanPham()
    End Sub
End Class
