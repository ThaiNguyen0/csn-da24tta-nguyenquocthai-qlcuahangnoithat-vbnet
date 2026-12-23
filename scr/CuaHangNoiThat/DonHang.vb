Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

Public Class DonHang
    Private ReadOnly dhDAL As New DonHangDAL()
    Private ReadOnly khDAL As New KhachHangDAL()
    Private ReadOnly nvDAL As New NhanVienDAL()
    Private ReadOnly spDAL As New SanPhamDAL()

    Private dtSanPham As DataTable
    Private ReadOnly dtGioHang As New DataTable()
    Private gridGioHang As DataGridView
    Private lblTongTien As Label
    Private daKhoiTao As Boolean = False

    Public Sub New()
        InitializeComponent()
        dtGioHang.Columns.Add("MaSP", GetType(String))
        dtGioHang.Columns.Add("TenSP", GetType(String))
        dtGioHang.Columns.Add("DonGia", GetType(Decimal))
        dtGioHang.Columns.Add("SoLuong", GetType(Integer))
        dtGioHang.Columns.Add("ThanhTien", GetType(Decimal))
    End Sub

    Private Sub DonHang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not daKhoiTao Then
            NavHelper.ApDungIcon(Me)
            Me.BackColor = SystemColors.Control
            Button10.BackColor = Color.DarkBlue

            Dim btnNhapKho As New Button() With {.BackColor = Color.MidnightBlue, .FlatStyle = FlatStyle.Flat, .Font = New Font("Segoe UI", 12.0F, FontStyle.Bold), .ForeColor = Color.White, .Location = New Point(3, 464), .Size = New Size(178, 52), .Text = "Nhập Kho", .UseVisualStyleBackColor = False}
            btnNhapKho.FlatAppearance.BorderSize = 0

            Dim btnQLDonHang As New Button() With {.BackColor = Color.MidnightBlue, .FlatStyle = FlatStyle.Flat, .Font = New Font("Segoe UI", 12.0F, FontStyle.Bold), .ForeColor = Color.White, .Location = New Point(3, 522), .Size = New Size(178, 52), .Text = "QL Đơn Hàng", .UseVisualStyleBackColor = False}
            btnQLDonHang.FlatAppearance.BorderSize = 0

            Panel1.Controls.AddRange({btnNhapKho, btnQLDonHang})
            NavHelper.KhoaSidebar(Panel1, Button11)

            ' Can chinh lai bo cuc cho dong bo voi cac form khac
            Label1.Location = New Point(210, 9)
            Label9.Text = "Thông tin đơn hàng"
            Label9.Location = New Point(222, 62)

            ' Cot trai: Ma don hang, Khach hang
            Label2.Location = New Point(215, 102)
            TextBox1.Location = New Point(215, 128)
            TextBox1.Size = New Size(294, 23)
            TextBox1.ReadOnly = True

            Label3.Location = New Point(215, 165)
            ComboBox4.Location = New Point(215, 191)
            ComboBox4.Size = New Size(294, 24)

            ' Cot phai: Ngay lap, Nhan vien lap, Trang thai don hang
            Label8.Location = New Point(640, 102)
            DateTimePicker1.Location = New Point(640, 128)
            DateTimePicker1.Size = New Size(294, 23)

            Label7.Location = New Point(640, 165)
            ComboBox3.Location = New Point(640, 191)
            ComboBox3.Size = New Size(294, 24)

            Label6.Location = New Point(640, 226)
            ComboBox2.Location = New Point(640, 250)
            ComboBox2.Size = New Size(294, 24)

            ' Hang them san pham vao don
            Label4.Location = New Point(215, 250)
            Label5.Location = New Point(215, 292)
            ComboBox1.Location = New Point(305, 291)
            ComboBox1.Size = New Size(255, 24)

            Label10.Location = New Point(575, 292)
            TextBox6.Location = New Point(655, 292)
            TextBox6.Size = New Size(65, 23)

            Button2.Location = New Point(735, 286)
            Button2.Size = New Size(110, 34)

            Button1.Text = "Xóa khỏi giỏ"
            Button1.Location = New Point(855, 286)
            Button1.Size = New Size(110, 34)

            btnThoat.Location = New Point(975, 286)
            btnThoat.Size = New Size(90, 34)

            ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList
            ComboBox2.DropDownStyle = ComboBoxStyle.DropDownList
            ComboBox3.DropDownStyle = ComboBoxStyle.DropDownList
            ComboBox4.DropDownStyle = ComboBoxStyle.DropDownList

            ComboBox2.Items.Clear()
            ComboBox2.Items.AddRange({"Chờ xử lý", "Đang giao", "Đã giao"})

            Dim btnQLDH As New Button() With {
                .Text = "Quản lý ĐH",
                .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
                .Location = New Point(810, 548),
                .Size = New Size(120, 34)
            }
            AddHandler btnQLDH.Click, Sub(s, ev) NavHelper.MoForm(Me, New frmQuanLyDonHang())

            Button3.Location = New Point(940, 548)
            Button3.Size = New Size(125, 34)

            gridGioHang = New DataGridView() With {
                .Location = New Point(215, 340),
                .Size = New Size(850, 195)
            }
            TienIch.CauHinhGrid(gridGioHang)

            lblTongTien = New Label() With {
                .Text = "Tổng tiền: 0 VNĐ",
                .Font = New Font("Segoe UI", 12.0F, FontStyle.Bold),
                .ForeColor = Color.DarkRed,
                .AutoSize = True,
                .Location = New Point(215, 554)
            }

            Me.Controls.Add(btnQLDH)
            Me.Controls.Add(gridGioHang)
            Me.Controls.Add(lblTongTien)
            daKhoiTao = True
        End If

        LoadCombos()
        gridGioHang.DataSource = dtGioHang
        gridGioHang.Columns("MaSP").HeaderText = "Mã SP"
        gridGioHang.Columns("TenSP").HeaderText = "Tên sản phẩm"
        gridGioHang.Columns("DonGia").HeaderText = "Đơn giá"
        gridGioHang.Columns("DonGia").DefaultCellStyle.Format = "N0"
        gridGioHang.Columns("SoLuong").HeaderText = "Số lượng"
        gridGioHang.Columns("ThanhTien").HeaderText = "Thành tiền"
        gridGioHang.Columns("ThanhTien").DefaultCellStyle.Format = "N0"

        ComboBox3.Enabled = True
        LamMoiForm()
    End Sub

    Private Sub LoadCombos()
        ComboBox4.DataSource = khDAL.GetDSKhachHang()
        ComboBox4.ValueMember = "MaKH"
        ComboBox4.DisplayMember = "HoTen"

        ComboBox3.DataSource = nvDAL.GetDSNhanVien()
        ComboBox3.ValueMember = "MaNV"
        ComboBox3.DisplayMember = "HoTen"
        If UserSession.DaDangNhap Then
            ComboBox3.SelectedValue = UserSession.MaNV
        End If

        dtSanPham = spDAL.GetDSSanPham()
        ComboBox1.DataSource = dtSanPham
        ComboBox1.ValueMember = "MaSP"
        ComboBox1.DisplayMember = "TenSP"
    End Sub

    Private Sub LamMoiForm()
        TextBox1.Text = dhDAL.TaoMaMoi()
        DateTimePicker1.Value = DateTime.Now
        If ComboBox2.Items.Count > 0 Then ComboBox2.SelectedIndex = 0
        TextBox6.Text = "1"
        dtGioHang.Rows.Clear()
        CapNhatTongTien()
    End Sub

    Private Sub CapNhatTongTien()
        Dim tong As Decimal = 0
        For Each row As DataRow In dtGioHang.Rows
            tong += Convert.ToDecimal(row("ThanhTien"))
        Next
        lblTongTien.Text = "Tổng tiền: " & tong.ToString("N0") & " VNĐ"
    End Sub

    Private Sub BtnThemVaoDon_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            If ComboBox1.SelectedValue Is Nothing Then Return
            Dim sl As Integer
            If Not Integer.TryParse(TextBox6.Text.Trim(), sl) OrElse sl <= 0 Then
                MessageBox.Show("Số lượng phải là số nguyên dương!")
                Return
            End If

            Dim maSP As String = ComboBox1.SelectedValue.ToString()
            Dim found() As DataRow = dtSanPham.Select("MaSP = '" & maSP.Replace("'", "''") & "'")
            If found.Length = 0 Then Return

            Dim tenSP As String = found(0)("TenSP").ToString()
            Dim gia As Decimal = Convert.ToDecimal(found(0)("GiaSP"))
            Dim ton As Integer = Convert.ToInt32(found(0)("SoLuongTon"))

            Dim daCo As DataRow = Nothing
            For Each r As DataRow In dtGioHang.Rows
                If r("MaSP").ToString() = maSP Then
                    daCo = r
                    Exit For
                End If
            Next

            Dim tongSL As Integer = sl + If(daCo IsNot Nothing, Convert.ToInt32(daCo("SoLuong")), 0)
            If tongSL > ton Then
                MessageBox.Show("Sản phẩm '" & tenSP & "' chỉ còn tồn " & ton & "!")
                Return
            End If

            If daCo IsNot Nothing Then
                daCo("SoLuong") = tongSL
                daCo("ThanhTien") = tongSL * gia
            Else
                dtGioHang.Rows.Add(maSP, tenSP, gia, sl, sl * gia)
            End If
            CapNhatTongTien()
        Catch ex As Exception
            TienIch.BaoLoi(ex)
        End Try
    End Sub

    Private Sub BtnXoaKhoiGio_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If gridGioHang.CurrentRow IsNot Nothing AndAlso Not gridGioHang.CurrentRow.IsNewRow Then
            dtGioHang.Rows.RemoveAt(gridGioHang.CurrentRow.Index)
            CapNhatTongTien()
        End If
    End Sub

    Private Sub BtnLuuDonHang_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Try
            If ComboBox4.SelectedValue Is Nothing OrElse ComboBox3.SelectedValue Is Nothing Then
                MessageBox.Show("Vui lòng chọn khách hàng và nhân viên lập!")
                Return
            End If
            If dtGioHang.Rows.Count = 0 Then
                MessageBox.Show("Giỏ hàng đang trống!")
                Return
            End If

            Dim maDH As String = TextBox1.Text.Trim()
            dhDAL.TaoDonHang(maDH, DateTimePicker1.Value, ComboBox2.Text,
                             ComboBox3.SelectedValue.ToString(),
                             ComboBox4.SelectedValue.ToString(), dtGioHang)
            MessageBox.Show("Lưu đơn hàng " & maDH & " thành công!")
            LoadCombos()
            LamMoiForm()
        Catch ex As Exception
            TienIch.BaoLoi(ex)
        End Try
    End Sub

    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Me.Close()
    End Sub

    Private Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox2.SelectedIndexChanged

    End Sub
End Class
