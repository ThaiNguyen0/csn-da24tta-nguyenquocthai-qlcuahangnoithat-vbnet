Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

Public Class frmQuanLyDonHang
    Inherits Form

    Private ReadOnly dhDAL As New DonHangDAL()
    Private maDHChon As String = ""
    Private cbLocTrangThai As ComboBox
    Private cbTrangThaiMoi As ComboBox
    Private gridDonHang As DataGridView
    Private gridChiTiet As DataGridView

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub InitializeComponent()
        Me.Text = "QuanLyDonHang"
        Me.ClientSize = New Size(1092, 594)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = SystemColors.Control

        Dim sidebar As Panel = NavHelper.TaoSidebar(Me, "QLDonHang")

        Dim lblTitle As New Label() With {.Text = "Quản lý đơn hàng", .Font = New Font("Segoe UI", 21.75F, FontStyle.Bold), .ForeColor = SystemColors.HotTrack, .AutoSize = True, .Location = New Point(210, 9)}

        Dim lblLoc As New Label() With {.Text = "Lọc trạng thái", .Font = New Font("Segoe UI", 11.25F, FontStyle.Bold), .AutoSize = True, .Location = New Point(210, 72)}
        cbLocTrangThai = New ComboBox() With {.Location = New Point(325, 71), .Size = New Size(165, 24), .DropDownStyle = ComboBoxStyle.DropDownList}
        cbLocTrangThai.Items.AddRange({"Tất cả", "Chờ xử lý", "Đang giao", "Đã giao", "Đã hủy"})

        Dim lblTTMoi As New Label() With {.Text = "Trạng thái mới", .Font = New Font("Segoe UI", 11.25F, FontStyle.Bold), .AutoSize = True, .Location = New Point(510, 72)}
        cbTrangThaiMoi = New ComboBox() With {.Location = New Point(630, 71), .Size = New Size(155, 24), .DropDownStyle = ComboBoxStyle.DropDownList}
        cbTrangThaiMoi.Items.AddRange({"Chờ xử lý", "Đang giao", "Đã giao", "Đã hủy"})

        Dim btnCapNhat As New Button() With {.Text = "Cập nhật", .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(798, 66), .Size = New Size(90, 35), .UseVisualStyleBackColor = True}
        Dim btnTaiLai As New Button() With {.Text = "Tải lại", .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(895, 66), .Size = New Size(82, 35), .UseVisualStyleBackColor = True}
        Dim btnThoat As New Button() With {.Text = "Thoát", .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(985, 66), .Size = New Size(82, 35), .UseVisualStyleBackColor = True}

        gridDonHang = New DataGridView() With {.Location = New Point(205, 115), .Size = New Size(865, 235)}
        TienIch.CauHinhGrid(gridDonHang)

        Dim lblCT As New Label() With {.Text = "Chi tiết đơn hàng đã chọn", .Font = New Font("Segoe UI", 11.25F, FontStyle.Bold), .AutoSize = True, .Location = New Point(205, 362)}
        gridChiTiet = New DataGridView() With {.Location = New Point(205, 390), .Size = New Size(865, 190)}
        TienIch.CauHinhGrid(gridChiTiet)

        AddHandler Me.Load, AddressOf Frm_Load
        AddHandler cbLocTrangThai.SelectedIndexChanged, Sub(s, e) LoadDonHang()
        AddHandler gridDonHang.CellClick, AddressOf GridDonHang_CellClick
        AddHandler btnCapNhat.Click, AddressOf BtnCapNhat_Click
        AddHandler btnTaiLai.Click, Sub(s, e) LoadDonHang()
        AddHandler btnThoat.Click, Sub(s, e) Me.Close()

        Me.Controls.AddRange({sidebar, lblTitle, lblLoc, cbLocTrangThai, lblTTMoi, cbTrangThaiMoi, btnCapNhat, btnTaiLai, btnThoat,
                              gridDonHang, lblCT, gridChiTiet})
    End Sub

    Private Sub Frm_Load(sender As Object, e As EventArgs)
        cbLocTrangThai.SelectedIndex = 0
        cbTrangThaiMoi.SelectedIndex = 0
        LoadDonHang()
    End Sub

    Private Sub LoadDonHang()
        gridDonHang.DataSource = dhDAL.GetDSDonHang(cbLocTrangThai.Text)
        gridDonHang.Columns("MaDH").HeaderText = "Mã ĐH"
        gridDonHang.Columns("NgayLap").HeaderText = "Ngày lập"
        gridDonHang.Columns("NgayLap").DefaultCellStyle.Format = "dd/MM/yyyy HH:mm"
        gridDonHang.Columns("MaKH").HeaderText = "Mã KH"
        gridDonHang.Columns("TenKH").HeaderText = "Khách hàng"
        gridDonHang.Columns("MaNV").HeaderText = "Mã NV"
        gridDonHang.Columns("TenNV").HeaderText = "Nhân viên lập"
        gridDonHang.Columns("TongTien").HeaderText = "Tổng tiền"
        gridDonHang.Columns("TongTien").DefaultCellStyle.Format = "N0"
        gridDonHang.Columns("TrangThaiDH").HeaderText = "Trạng thái ĐH"
    End Sub

    Private Sub LoadChiTiet()
        gridChiTiet.DataSource = dhDAL.GetChiTietDonHang(maDHChon)
        gridChiTiet.Columns("MaSP").HeaderText = "Mã SP"
        gridChiTiet.Columns("TenSP").HeaderText = "Tên sản phẩm"
        gridChiTiet.Columns("SoLuong").HeaderText = "Số lượng"
        gridChiTiet.Columns("DonGia").HeaderText = "Đơn giá"
        gridChiTiet.Columns("DonGia").DefaultCellStyle.Format = "N0"
        gridChiTiet.Columns("ThanhTien").HeaderText = "Thành tiền"
        gridChiTiet.Columns("ThanhTien").DefaultCellStyle.Format = "N0"
    End Sub

    Private Sub GridDonHang_CellClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return
        Dim r As DataGridViewRow = gridDonHang.Rows(e.RowIndex)
        maDHChon = r.Cells("MaDH").Value.ToString()
        cbTrangThaiMoi.SelectedItem = r.Cells("TrangThaiDH").Value.ToString()
        LoadChiTiet()
    End Sub

    Private Sub BtnCapNhat_Click(sender As Object, e As EventArgs)
        Try
            If maDHChon = "" Then
                MessageBox.Show("Vui lòng chọn một đơn hàng!")
                Return
            End If
            Dim ttMoi As String = cbTrangThaiMoi.Text
            If ttMoi = "Đã hủy" Then
                If MessageBox.Show("Hủy đơn " & maDHChon & "? Tồn kho sẽ được hoàn lại và không thể khôi phục đơn.",
                                   "Xác nhận", MessageBoxButtons.YesNo) <> DialogResult.Yes Then
                    Return
                End If
            End If
            dhDAL.CapNhatTrangThai(maDHChon, ttMoi)
            LoadDonHang()
            MessageBox.Show("Đã cập nhật đơn hàng " & maDHChon)
        Catch ex As Exception
            TienIch.BaoLoi(ex)
        End Try
    End Sub
End Class
