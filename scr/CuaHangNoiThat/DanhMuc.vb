Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

Public Class DanhMuc
    Private ReadOnly dal As New DanhMucDAL()
    Private dgv As DataGridView
    Private txtTimKiem As TextBox
    Private daKhoiTao As Boolean = False

    Private Sub DanhMuc_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not daKhoiTao Then
            NavHelper.ApDungIcon(Me)
            Me.BackColor = SystemColors.Control
            Button6.BackColor = Color.DarkBlue
            TextBox1.ReadOnly = True
            TextBox3.Multiline = True
            TextBox3.Font = New Font("Segoe UI", 9.5F)

            Dim btnNhapKho As New Button() With {.BackColor = Color.MidnightBlue, .FlatStyle = FlatStyle.Flat, .Font = New Font("Segoe UI", 12.0F, FontStyle.Bold), .ForeColor = Color.White, .Location = New Point(3, 464), .Size = New Size(178, 52), .Text = "Nhập Kho", .UseVisualStyleBackColor = False}
            btnNhapKho.FlatAppearance.BorderSize = 0

            Dim btnQLDonHang As New Button() With {.BackColor = Color.MidnightBlue, .FlatStyle = FlatStyle.Flat, .Font = New Font("Segoe UI", 12.0F, FontStyle.Bold), .ForeColor = Color.White, .Location = New Point(3, 522), .Size = New Size(178, 52), .Text = "QL Đơn Hàng", .UseVisualStyleBackColor = False}
            btnQLDonHang.FlatAppearance.BorderSize = 0

            Panel1.Controls.AddRange({btnNhapKho, btnQLDonHang})
            NavHelper.KhoaSidebar(Panel1, Button11)

            txtTimKiem = New TextBox() With {
                .Location = New Point(660, 145),
                .Size = New Size(220, 25),
                .PlaceholderText = "Tìm mã hoặc tên danh mục..."
            }
            Dim btnTim As New Button() With {
                .Text = "Tìm kiếm",
                .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
                .Location = New Point(890, 140),
                .Size = New Size(95, 34)
            }
            AddHandler btnTim.Click, Sub(s, ev) LoadData(txtTimKiem.Text.Trim())

            dgv = New DataGridView() With {
                .Location = New Point(205, 412),
                .Size = New Size(865, 170)
            }
            TienIch.CauHinhGrid(dgv)
            AddHandler dgv.CellClick, AddressOf Dgv_CellClick

            Me.Controls.Add(txtTimKiem)
            Me.Controls.Add(btnTim)
            Me.Controls.Add(dgv)
            daKhoiTao = True
        End If

        BtnLamMoi_Click(sender, e)
    End Sub

    Private Sub LoadData(Optional kw As String = "")
        dgv.DataSource = dal.GetDSDanhMuc(kw)
        dgv.Columns("MaDM").HeaderText = "Mã danh mục"
        dgv.Columns("TenDM").HeaderText = "Tên danh mục"
        dgv.Columns("MoTa").HeaderText = "Mô tả"
    End Sub

    Private Sub Dgv_CellClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return
        Dim r As DataGridViewRow = dgv.Rows(e.RowIndex)
        TextBox1.Text = r.Cells("MaDM").Value.ToString()
        TextBox2.Text = r.Cells("TenDM").Value.ToString()
        TextBox3.Text = If(IsDBNull(r.Cells("MoTa").Value), "", r.Cells("MoTa").Value.ToString())
    End Sub

    Private Sub BtnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Try
            If TextBox2.Text.Trim() = "" Then
                MessageBox.Show("Vui lòng nhập tên danh mục!")
                Return
            End If
            dal.AddDanhMuc(TextBox1.Text.Trim(), TextBox2.Text.Trim(), TextBox3.Text.Trim())
            MessageBox.Show("Thêm danh mục thành công!")
            BtnLamMoi_Click(sender, e)
        Catch ex As Exception
            TienIch.BaoLoi(ex)
        End Try
    End Sub

    Private Sub BtnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        Try
            If TextBox2.Text.Trim() = "" Then
                MessageBox.Show("Vui lòng nhập tên danh mục!")
                Return
            End If
            dal.UpdateDanhMuc(TextBox1.Text.Trim(), TextBox2.Text.Trim(), TextBox3.Text.Trim())
            MessageBox.Show("Cập nhật danh mục thành công!")
            BtnLamMoi_Click(sender, e)
        Catch ex As Exception
            TienIch.BaoLoi(ex)
        End Try
    End Sub

    Private Sub BtnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        Try
            If MessageBox.Show("Xóa danh mục " & TextBox1.Text & "?", "Xác nhận", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                dal.DeleteDanhMuc(TextBox1.Text.Trim())
                MessageBox.Show("Đã xóa!")
                BtnLamMoi_Click(sender, e)
            End If
        Catch ex As Exception
            TienIch.BaoLoi(ex)
        End Try
    End Sub

    Private Sub BtnLamMoi_Click(sender As Object, e As EventArgs) Handles btnLamMoi.Click
        TextBox1.Text = dal.TaoMaMoi()
        TextBox2.Clear()
        TextBox3.Clear()
        If txtTimKiem IsNot Nothing Then txtTimKiem.Clear()
        LoadData()
    End Sub

    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Me.Close()
    End Sub
End Class
