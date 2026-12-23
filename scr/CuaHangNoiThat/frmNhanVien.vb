Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

Public Class frmNhanVien
    Inherits Form

    Private ReadOnly dal As New NhanVienDAL()
    Private txtMaNV As TextBox
    Private txtHoTen As TextBox
    Private cbChucVu As ComboBox
    Private txtSDT As TextBox
    Private txtTimKiem As TextBox
    Private dgv As DataGridView

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub InitializeComponent()
        Me.Text = "NhanVien"
        Me.ClientSize = New Size(1092, 594)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = SystemColors.Control

        Dim sidebar As Panel = NavHelper.TaoSidebar(Me, "NhanVien")

        Dim lblTitle As New Label() With {.Text = "Quản lý nhân viên", .Font = New Font("Segoe UI", 21.75F, FontStyle.Bold), .ForeColor = SystemColors.HotTrack, .AutoSize = True, .Location = New Point(210, 9)}
        Dim lblSub As New Label() With {.Text = "Thông tin nhân viên", .Font = New Font("Segoe UI", 12.0F, FontStyle.Bold), .AutoSize = True, .Location = New Point(232, 66)}

        Dim lblMa As New Label() With {.Text = "Mã nhân viên", .Font = New Font("Segoe UI", 11.25F, FontStyle.Bold), .AutoSize = True, .Location = New Point(219, 130)}
        txtMaNV = New TextBox() With {.BorderStyle = BorderStyle.FixedSingle, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(349, 130), .Size = New Size(284, 23), .ReadOnly = True}

        Dim lblTen As New Label() With {.Text = "Họ và tên", .Font = New Font("Segoe UI", 11.25F, FontStyle.Bold), .AutoSize = True, .Location = New Point(219, 180)}
        txtHoTen = New TextBox() With {.BorderStyle = BorderStyle.FixedSingle, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(349, 180), .Size = New Size(284, 23)}

        Dim lblCV As New Label() With {.Text = "Chức vụ", .Font = New Font("Segoe UI", 11.25F, FontStyle.Bold), .AutoSize = True, .Location = New Point(219, 230)}
        cbChucVu = New ComboBox() With {.Location = New Point(349, 230), .Size = New Size(284, 24), .DropDownStyle = ComboBoxStyle.DropDownList}
        cbChucVu.Items.AddRange({"Quản lý", "Nhân viên bán hàng chính", "Nhân viên bán hàng phụ", "Nhân viên kho"})

        Dim lblSDT As New Label() With {.Text = "Số điện thoại", .Font = New Font("Segoe UI", 11.25F, FontStyle.Bold), .AutoSize = True, .Location = New Point(219, 280)}
        txtSDT = New TextBox() With {.BorderStyle = BorderStyle.FixedSingle, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(349, 280), .Size = New Size(284, 23)}

        txtTimKiem = New TextBox() With {.BorderStyle = BorderStyle.FixedSingle, .Font = New Font("Segoe UI", 9.0F), .Location = New Point(660, 130), .Size = New Size(220, 23), .PlaceholderText = "Tìm mã, họ tên, chức vụ..."}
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

        Me.Controls.AddRange({sidebar, lblTitle, lblSub, lblMa, txtMaNV, lblTen, txtHoTen, lblCV, cbChucVu,
                              lblSDT, txtSDT, txtTimKiem, btnTim, btnThem, btnSua, btnXoa, btnLamMoi, btnThoat, dgv})
    End Sub

    Private Sub Frm_Load(sender As Object, e As EventArgs)
        BtnLamMoi_Click(sender, e)
    End Sub

    Private Sub LoadData(Optional kw As String = "")
        dgv.DataSource = dal.GetDSNhanVien(kw)
        dgv.Columns("MaNV").HeaderText = "Mã NV"
        dgv.Columns("HoTen").HeaderText = "Họ tên"
        dgv.Columns("ChucVu").HeaderText = "Chức vụ"
        dgv.Columns("SDT").HeaderText = "Số điện thoại"
    End Sub

    Private Sub BtnLamMoi_Click(sender As Object, e As EventArgs)
        txtMaNV.Text = dal.TaoMaMoi()
        txtHoTen.Clear()
        If cbChucVu.Items.Count > 0 Then cbChucVu.SelectedIndex = 1
        txtSDT.Clear()
        txtTimKiem.Clear()
        LoadData()
    End Sub

    Private Sub Dgv_CellClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return
        Dim r As DataGridViewRow = dgv.Rows(e.RowIndex)
        txtMaNV.Text = r.Cells("MaNV").Value.ToString()
        txtHoTen.Text = r.Cells("HoTen").Value.ToString()
        cbChucVu.Text = r.Cells("ChucVu").Value.ToString()
        txtSDT.Text = r.Cells("SDT").Value.ToString()
    End Sub

    Private Sub BtnThem_Click(sender As Object, e As EventArgs)
        Try
            If txtHoTen.Text.Trim() = "" OrElse txtSDT.Text.Trim() = "" Then
                MessageBox.Show("Vui lòng nhập đầy đủ họ tên và số điện thoại!")
                Return
            End If
            dal.AddNhanVien(txtMaNV.Text.Trim(), txtHoTen.Text.Trim(), cbChucVu.Text, txtSDT.Text.Trim())
            MessageBox.Show("Thêm nhân viên thành công!")
            BtnLamMoi_Click(sender, e)
        Catch ex As Exception
            TienIch.BaoLoi(ex)
        End Try
    End Sub

    Private Sub BtnSua_Click(sender As Object, e As EventArgs)
        Try
            If txtHoTen.Text.Trim() = "" OrElse txtSDT.Text.Trim() = "" Then
                MessageBox.Show("Vui lòng nhập đầy đủ họ tên và số điện thoại!")
                Return
            End If
            dal.UpdateNhanVien(txtMaNV.Text.Trim(), txtHoTen.Text.Trim(), cbChucVu.Text, txtSDT.Text.Trim())
            MessageBox.Show("Cập nhật nhân viên thành công!")
            BtnLamMoi_Click(sender, e)
        Catch ex As Exception
            TienIch.BaoLoi(ex)
        End Try
    End Sub

    Private Sub BtnXoa_Click(sender As Object, e As EventArgs)
        Try
            If MessageBox.Show("Xóa nhân viên " & txtMaNV.Text & "?", "Xác nhận", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                dal.DeleteNhanVien(txtMaNV.Text.Trim())
                MessageBox.Show("Đã xóa!")
                BtnLamMoi_Click(sender, e)
            End If
        Catch ex As Exception
            TienIch.BaoLoi(ex)
        End Try
    End Sub
End Class
