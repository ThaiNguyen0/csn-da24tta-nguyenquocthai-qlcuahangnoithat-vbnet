Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

Public Class frmNhaCungCap
    Inherits Form

    Private ReadOnly dal As New NhaCungCapDAL()
    Private txtMaNCC As TextBox
    Private txtTenNCC As TextBox
    Private txtSDT As TextBox
    Private txtDiaChi As TextBox
    Private txtTimKiem As TextBox
    Private dgv As DataGridView

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub InitializeComponent()
        Me.Text = "NhaCungCap"
        Me.ClientSize = New Size(1092, 594)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = SystemColors.Control

        Dim sidebar As Panel = NavHelper.TaoSidebar(Me, "NhaCungCap")

        Dim lblTitle As New Label() With {.Text = "Quản lý nhà cung cấp", .Font = New Font("Segoe UI", 21.75F, FontStyle.Bold), .ForeColor = SystemColors.HotTrack, .AutoSize = True, .Location = New Point(210, 9)}
        Dim lblSub As New Label() With {.Text = "Thông tin nhà cung cấp", .Font = New Font("Segoe UI", 12.0F, FontStyle.Bold), .AutoSize = True, .Location = New Point(232, 66)}

        Dim lblMa As New Label() With {.Text = "Mã NCC", .Font = New Font("Segoe UI", 11.25F, FontStyle.Bold), .AutoSize = True, .Location = New Point(219, 130)}
        txtMaNCC = New TextBox() With {.BorderStyle = BorderStyle.FixedSingle, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(339, 130), .Size = New Size(294, 23), .ReadOnly = True}

        Dim lblTen As New Label() With {.Text = "Tên NCC", .Font = New Font("Segoe UI", 11.25F, FontStyle.Bold), .AutoSize = True, .Location = New Point(219, 180)}
        txtTenNCC = New TextBox() With {.BorderStyle = BorderStyle.FixedSingle, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(339, 180), .Size = New Size(294, 23)}

        Dim lblSDT As New Label() With {.Text = "Số điện thoại", .Font = New Font("Segoe UI", 11.25F, FontStyle.Bold), .AutoSize = True, .Location = New Point(219, 230)}
        txtSDT = New TextBox() With {.BorderStyle = BorderStyle.FixedSingle, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(339, 230), .Size = New Size(294, 23)}

        Dim lblDiaChi As New Label() With {.Text = "Địa chỉ", .Font = New Font("Segoe UI", 11.25F, FontStyle.Bold), .AutoSize = True, .Location = New Point(219, 280)}
        txtDiaChi = New TextBox() With {.BorderStyle = BorderStyle.FixedSingle, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(339, 280), .Size = New Size(294, 23)}

        txtTimKiem = New TextBox() With {.BorderStyle = BorderStyle.FixedSingle, .Font = New Font("Segoe UI", 9.0F), .Location = New Point(660, 130), .Size = New Size(220, 23), .PlaceholderText = "Tìm mã, tên, SĐT..."}
        Dim btnTim As New Button() With {.Text = "Tìm kiếm", .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(890, 125), .Size = New Size(95, 34), .UseVisualStyleBackColor = True}

        Dim btnThem As New Button() With {.Text = "Thêm", .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(205, 355), .Size = New Size(93, 39), .UseVisualStyleBackColor = True}
        Dim btnSua As New Button() With {.Text = "Sửa", .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(314, 355), .Size = New Size(93, 39), .UseVisualStyleBackColor = True}
        Dim btnXoa As New Button() With {.Text = "Xóa", .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(427, 355), .Size = New Size(93, 39), .UseVisualStyleBackColor = True}
        Dim btnLamMoi As New Button() With {.Text = "Làm mới", .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(540, 355), .Size = New Size(93, 39), .UseVisualStyleBackColor = True}
        Dim btnThoat As New Button() With {.Text = "Thoát", .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(660, 355), .Size = New Size(100, 39), .UseVisualStyleBackColor = True}

        dgv = New DataGridView() With {.Location = New Point(205, 410), .Size = New Size(865, 170)}
        TienIch.CauHinhGrid(dgv)

        AddHandler Me.Load, AddressOf Frm_Load
        AddHandler btnThem.Click, AddressOf BtnThem_Click
        AddHandler btnSua.Click, AddressOf BtnSua_Click
        AddHandler btnXoa.Click, AddressOf BtnXoa_Click
        AddHandler btnLamMoi.Click, AddressOf BtnLamMoi_Click
        AddHandler btnTim.Click, Sub(s, e) LoadData(txtTimKiem.Text.Trim())
        AddHandler btnThoat.Click, Sub(s, e) Me.Close()
        AddHandler dgv.CellClick, AddressOf Dgv_CellClick

        Me.Controls.AddRange({sidebar, lblTitle, lblSub, lblMa, txtMaNCC, lblTen, txtTenNCC, lblSDT, txtSDT,
                              lblDiaChi, txtDiaChi, txtTimKiem, btnTim, btnThem, btnSua, btnXoa, btnLamMoi, btnThoat, dgv})
    End Sub

    Private Sub Frm_Load(sender As Object, e As EventArgs)
        BtnLamMoi_Click(sender, e)
    End Sub

    Private Sub LoadData(Optional kw As String = "")
        dgv.DataSource = dal.GetDSNhaCungCap(kw)
        dgv.Columns("MaNCC").HeaderText = "Mã NCC"
        dgv.Columns("TenNCC").HeaderText = "Tên nhà cung cấp"
        dgv.Columns("SDT").HeaderText = "Số điện thoại"
        dgv.Columns("DiaChi").HeaderText = "Địa chỉ"
    End Sub

    Private Sub BtnLamMoi_Click(sender As Object, e As EventArgs)
        txtMaNCC.Text = dal.TaoMaMoi()
        txtTenNCC.Clear()
        txtSDT.Clear()
        txtDiaChi.Clear()
        txtTimKiem.Clear()
        LoadData()
    End Sub

    Private Sub Dgv_CellClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return
        Dim r As DataGridViewRow = dgv.Rows(e.RowIndex)
        txtMaNCC.Text = r.Cells("MaNCC").Value.ToString()
        txtTenNCC.Text = r.Cells("TenNCC").Value.ToString()
        txtSDT.Text = r.Cells("SDT").Value.ToString()
        txtDiaChi.Text = r.Cells("DiaChi").Value.ToString()
    End Sub

    Private Sub BtnThem_Click(sender As Object, e As EventArgs)
        Try
            If txtTenNCC.Text.Trim() = "" OrElse txtSDT.Text.Trim() = "" OrElse txtDiaChi.Text.Trim() = "" Then
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin nhà cung cấp!")
                Return
            End If
            dal.AddNhaCungCap(txtMaNCC.Text.Trim(), txtTenNCC.Text.Trim(), txtSDT.Text.Trim(), txtDiaChi.Text.Trim())
            MessageBox.Show("Thêm nhà cung cấp thành công!")
            BtnLamMoi_Click(sender, e)
        Catch ex As Exception
            TienIch.BaoLoi(ex)
        End Try
    End Sub

    Private Sub BtnSua_Click(sender As Object, e As EventArgs)
        Try
            dal.UpdateNhaCungCap(txtMaNCC.Text.Trim(), txtTenNCC.Text.Trim(), txtSDT.Text.Trim(), txtDiaChi.Text.Trim())
            MessageBox.Show("Cập nhật nhà cung cấp thành công!")
            BtnLamMoi_Click(sender, e)
        Catch ex As Exception
            TienIch.BaoLoi(ex)
        End Try
    End Sub

    Private Sub BtnXoa_Click(sender As Object, e As EventArgs)
        Try
            If MessageBox.Show("Xóa nhà cung cấp " & txtMaNCC.Text & "?", "Xác nhận", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                dal.DeleteNhaCungCap(txtMaNCC.Text.Trim())
                MessageBox.Show("Đã xóa!")
                BtnLamMoi_Click(sender, e)
            End If
        Catch ex As Exception
            TienIch.BaoLoi(ex)
        End Try
    End Sub
End Class
