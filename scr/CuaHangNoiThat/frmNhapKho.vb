Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

Public Class frmNhapKho
    Inherits Form

    Private ReadOnly spDAL As New SanPhamDAL()
    Private ReadOnly nccDAL As New NhaCungCapDAL()
    Private cbSanPham As ComboBox
    Private cbNCC As ComboBox
    Private txtSoLuong As TextBox
    Private dtpThoiDiem As DateTimePicker
    Private dgv As DataGridView

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub InitializeComponent()
        Me.Text = "NhapKho"
        Me.ClientSize = New Size(1092, 594)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = SystemColors.Control

        Dim sidebar As Panel = NavHelper.TaoSidebar(Me, "NhapKho")

        Dim lblTitle As New Label() With {.Text = "Nhập kho sản phẩm", .Font = New Font("Segoe UI", 21.75F, FontStyle.Bold), .ForeColor = SystemColors.HotTrack, .AutoSize = True, .Location = New Point(210, 9)}
        Dim lblSub As New Label() With {.Text = "Thông tin nhập kho (Cung cấp nhiều)", .Font = New Font("Segoe UI", 12.0F, FontStyle.Bold), .AutoSize = True, .Location = New Point(232, 66)}

        Dim lblSP As New Label() With {.Text = "Sản phẩm", .Font = New Font("Segoe UI", 11.25F, FontStyle.Bold), .AutoSize = True, .Location = New Point(219, 130)}
        cbSanPham = New ComboBox() With {.Location = New Point(345, 130), .Size = New Size(280, 24), .DropDownStyle = ComboBoxStyle.DropDownList}

        Dim lblNCC As New Label() With {.Text = "Nhà cung cấp", .Font = New Font("Segoe UI", 11.25F, FontStyle.Bold), .AutoSize = True, .Location = New Point(655, 130)}
        cbNCC = New ComboBox() With {.Location = New Point(780, 130), .Size = New Size(275, 24), .DropDownStyle = ComboBoxStyle.DropDownList}

        Dim lblSL As New Label() With {.Text = "Số lượng CC", .Font = New Font("Segoe UI", 11.25F, FontStyle.Bold), .AutoSize = True, .Location = New Point(219, 185)}
        txtSoLuong = New TextBox() With {.BorderStyle = BorderStyle.FixedSingle, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(345, 185), .Size = New Size(280, 23), .Text = "10"}

        Dim lblTD As New Label() With {.Text = "Thời điểm CC", .Font = New Font("Segoe UI", 11.25F, FontStyle.Bold), .AutoSize = True, .Location = New Point(655, 185)}
        dtpThoiDiem = New DateTimePicker() With {.Location = New Point(780, 185), .Size = New Size(275, 24), .Format = DateTimePickerFormat.Custom, .CustomFormat = "dd/MM/yyyy HH:mm"}

        Dim btnNhap As New Button() With {.Text = "Nhập kho", .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(205, 250), .Size = New Size(110, 39), .UseVisualStyleBackColor = True}
        Dim btnThoat As New Button() With {.Text = "Thoát", .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(335, 250), .Size = New Size(100, 39), .UseVisualStyleBackColor = True}

        dgv = New DataGridView() With {.Location = New Point(205, 310), .Size = New Size(865, 270)}
        TienIch.CauHinhGrid(dgv)

        AddHandler Me.Load, AddressOf Frm_Load
        AddHandler btnNhap.Click, AddressOf BtnNhap_Click
        AddHandler btnThoat.Click, Sub(s, e) Me.Close()

        Me.Controls.AddRange({sidebar, lblTitle, lblSub, lblSP, cbSanPham, lblNCC, cbNCC, lblSL, txtSoLuong, lblTD, dtpThoiDiem, btnNhap, btnThoat, dgv})
    End Sub

    Private Sub Frm_Load(sender As Object, e As EventArgs)
        cbSanPham.DataSource = spDAL.GetDSSanPham()
        cbSanPham.ValueMember = "MaSP"
        cbSanPham.DisplayMember = "TenSP"

        cbNCC.DataSource = nccDAL.GetDSNhaCungCap()
        cbNCC.ValueMember = "MaNCC"
        cbNCC.DisplayMember = "TenNCC"

        LoadGrid()
    End Sub

    Private Sub LoadGrid()
        dgv.DataSource = spDAL.GetDSSanPham()
        dgv.Columns("MaSP").HeaderText = "Mã SP"
        dgv.Columns("TenSP").HeaderText = "Tên sản phẩm"
        dgv.Columns("TenNCC").HeaderText = "Nhà cung cấp"
        dgv.Columns("SoLuongTon").HeaderText = "Tồn kho"
        dgv.Columns("ThoiDiemCC").HeaderText = "Thời điểm CC"
        dgv.Columns("SoLuongCC").HeaderText = "SL cung cấp"
        dgv.Columns("GiaSP").Visible = False
        dgv.Columns("ChatLieu").Visible = False
        dgv.Columns("KichThuoc").Visible = False
        dgv.Columns("MauSac").Visible = False
        dgv.Columns("MaDM").Visible = False
        dgv.Columns("MaNCC").Visible = False
    End Sub

    Private Sub BtnNhap_Click(sender As Object, e As EventArgs)
        Try
            Dim sl As Integer
            If Not Integer.TryParse(txtSoLuong.Text.Trim(), sl) OrElse sl <= 0 Then
                MessageBox.Show("Số lượng nhập phải là số nguyên dương!")
                Return
            End If
            spDAL.NhapKho(cbSanPham.SelectedValue.ToString(), cbNCC.SelectedValue.ToString(), sl, dtpThoiDiem.Value)
            MessageBox.Show("Nhập kho thành công!")
            LoadGrid()
        Catch ex As Exception
            TienIch.BaoLoi(ex)
        End Try
    End Sub
End Class
