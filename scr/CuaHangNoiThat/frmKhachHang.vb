Imports System.Collections.Generic
Imports System.Data
Imports System.Drawing
Imports System.Linq
Imports System.Windows.Forms

Public Class frmKhachHang
    Inherits Form

    Private ReadOnly dal As New KhachHangDAL()
    Private txtMaKH As TextBox
    Private txtHoTen As TextBox
    Private txtSDT As TextBox
    Private cbTinhThanh As ComboBox
    Private cbPhuongXa As ComboBox
    Private txtDiaChi As TextBox
    Private txtTimKiem As TextBox
    Private dgv As DataGridView

    Private ReadOnly dsDiaPhuong As New Dictionary(Of String, String()) From {
        {"Tỉnh Vĩnh Long", {"Phường Trà Vinh", "Phường Nguyệt Hóa", "Phường Long Đức", "Phường Long Châu", "Phường Hòa Thuận", "Phường Duyên Hải", "Phường Trường Long Hòa", "Phường Vĩnh Long", "Phường Bến Tre", "Phường An Hội", "Phường Phú Khương", "Phường Phú Tân", "Phường Sơn Đông", "Phường Cái Vồn", "Phường Bình Minh", "Phường Tân Hạnh", "Phường Tân Ngãi", "Phường Thanh Đức", "Phường Phước Hậu", "Phường Đông Thành", "Xã Càng Long", "Xã Cầu Kè", "Xã Cầu Ngang", "Xã Châu Thành", "Xã Đại An", "Xã Đông Hải", "Xã Phú Quới", "Xã Ba Tri", "Xã Bình Đại", "Xã Chợ Lách", "Xã Giồng Trôm"}},
        {"TP. Hồ Chí Minh", {"Phường Sài Gòn", "Phường Bến Thành", "Phường Tân Định", "Phường Cầu Ông Lãnh", "Phường Bàn Cờ", "Phường Xuân Hòa", "Phường Nhiêu Lộc", "Phường An Khánh", "Phường Thủ Đức", "Phường Bình Dương", "Phường Thủ Dầu Một", "Phường Dĩ An", "Phường Thuận An", "Phường Vũng Tàu", "Phường Tam Thắng", "Phường Bà Rịa"}},
        {"TP. Cần Thơ", {"Phường Ninh Kiều", "Phường Cái Khế", "Phường Tân An", "Phường An Bình", "Phường Cái Răng", "Phường Bình Thủy", "Phường Vị Thanh", "Phường Ngã Bảy", "Phường Sóc Trăng", "Phường Phú Lợi", "Phường Vĩnh Châu"}},
        {"TP. Hà Nội", {"Phường Hoàn Kiếm", "Phường Cửa Nam", "Phường Ba Đình", "Phường Ngọc Hà", "Phường Đống Đa", "Phường Văn Miếu - Quốc Tử Giám", "Phường Hai Bà Trưng", "Phường Cầu Giấy", "Phường Tây Hồ", "Phường Thanh Xuân", "Phường Hà Đông", "Phường Long Biên"}},
        {"TP. Đà Nẵng", {"Phường Hải Châu", "Phường Hòa Cường", "Phường Thanh Khê", "Phường An Hải", "Phường Sơn Trà", "Phường Ngũ Hành Sơn", "Phường Liên Chiểu", "Phường Cẩm Lệ", "Phường Tam Kỳ", "Phường Hội An"}},
        {"TP. Hải Phòng", {"Phường Hồng Bàng", "Phường Ngô Quyền", "Phường Lê Chân", "Phường Hải An", "Phường Kiến An", "Phường Đồ Sơn", "Phường Hải Dương", "Phường Lê Thanh Nghị", "Phường Chí Linh"}},
        {"TP. Huế", {"Phường Thuận Hóa", "Phường Phú Xuân", "Phường An Cựu", "Phường Thủy Xuân", "Phường Hương Thủy", "Phường Hương Trà"}},
        {"Tỉnh Đồng Nai", {"Phường Biên Hòa", "Phường Trấn Biên", "Phường Tam Hiệp", "Phường Long Bình", "Phường Long Khánh", "Phường Bình Phước", "Phường Đồng Xoài"}},
        {"Tỉnh Tây Ninh", {"Phường Tân Ninh", "Phường Bình Minh", "Phường Ninh Thạnh", "Phường Long An", "Phường Tân An", "Phường Khánh Hậu", "Phường Kiến Tường"}},
        {"Tỉnh Đồng Tháp", {"Phường Cao Lãnh", "Phường Mỹ Ngãi", "Phường Sa Đéc", "Phường Hồng Ngự", "Phường Mỹ Tho", "Phường Đạo Thạnh", "Phường Gò Công"}},
        {"Tỉnh An Giang", {"Phường Long Xuyên", "Phường Bình Đức", "Phường Châu Đốc", "Phường Rạch Giá", "Phường Vĩnh Thông", "Phường Hà Tiên", "Phường Phú Quốc"}},
        {"Tỉnh Cà Mau", {"Phường An Xuyên", "Phường Tân Thành", "Phường Lý Văn Lâm", "Phường Hòa Thành", "Phường Bạc Liêu", "Phường Vĩnh Trạch", "Phường Giá Rai"}},
        {"Tỉnh Lâm Đồng", {"Phường Xuân Hương - Đà Lạt", "Phường Cam Ly - Đà Lạt", "Phường Bảo Lộc", "Phường Phan Thiết", "Phường Mũi Né", "Phường Gia Nghĩa"}},
        {"Tỉnh Khánh Hòa", {"Phường Nha Trang", "Phường Bắc Nha Trang", "Phường Nam Nha Trang", "Phường Cam Ranh", "Phường Ninh Hòa", "Phường Phan Rang"}},
        {"Tỉnh Đắk Lắk", {"Phường Buôn Ma Thuột", "Phường Tân Lập", "Phường Tân An", "Phường Tuy Hòa", "Phường Bình Kiến", "Phường Sông Cầu"}},
        {"Tỉnh Gia Lai", {"Phường Pleiku", "Phường Diên Hồng", "Phường An Khê", "Phường Quy Nhơn", "Phường Quy Nhơn Nam", "Phường An Nhơn"}},
        {"Tỉnh Quảng Ngãi", {"Phường Cẩm Thành", "Phường Nghĩa Lộ", "Phường Trương Quang Trọng", "Phường Kon Tum", "Phường Đăk Cấm"}},
        {"Tỉnh Quảng Trị", {"Phường Đông Hà", "Phường Nam Đông Hà", "Phường Quảng Trị", "Phường Đồng Hới", "Phường Đồng Thuận"}},
        {"Tỉnh Hà Tĩnh", {"Phường Thành Sen", "Phường Trần Phú", "Phường Hà Huy Tập", "Phường Hồng Lĩnh", "Phường Sông Trí"}},
        {"Tỉnh Nghệ An", {"Phường Trường Vinh", "Phường Thành Vinh", "Phường Vinh Hưng", "Phường Vinh Phú", "Phường Cửa Lò"}},
        {"Tỉnh Thanh Hóa", {"Phường Hạc Thành", "Phường Quảng Phú", "Phường Đông Quang", "Phường Sầm Sơn", "Phường Bỉm Sơn"}},
        {"Tỉnh Ninh Bình", {"Phường Hoa Lư", "Phường Tam Điệp", "Phường Nam Định", "Phường Thiên Trường", "Phường Phủ Lý", "Phường Hà Nam"}},
        {"Tỉnh Hưng Yên", {"Phường Phố Hiến", "Phường Sơn Nam", "Phường Hồng Châu", "Phường Thái Bình", "Phường Trần Hưng Đạo"}},
        {"Tỉnh Bắc Ninh", {"Phường Kinh Bắc", "Phường Võ Cường", "Phường Từ Sơn", "Phường Bắc Giang", "Phường Đa Mai"}},
        {"Tỉnh Phú Thọ", {"Phường Việt Trì", "Phường Nông Trang", "Phường Vĩnh Yên", "Phường Vĩnh Phúc", "Phường Hòa Bình"}},
        {"Tỉnh Thái Nguyên", {"Phường Phan Đình Phùng", "Phường Quyết Thắng", "Phường Gia Sàng", "Phường Sông Công", "Phường Bắc Kạn"}},
        {"Tỉnh Lào Cai", {"Phường Lào Cai", "Phường Cam Đường", "Phường Sa Pa", "Phường Yên Bái", "Phường Nam Cường"}},
        {"Tỉnh Tuyên Quang", {"Phường Minh Xuân", "Phường Nông Tiến", "Phường An Tường", "Phường Hà Giang 1", "Phường Hà Giang 2"}},
        {"Tỉnh Quảng Ninh", {"Phường Hạ Long", "Phường Hồng Gai", "Phường Bãi Cháy", "Phường Cẩm Phả", "Phường Uông Bí", "Phường Móng Cái"}},
        {"Tỉnh Lạng Sơn", {"Phường Lương Văn Tri", "Phường Đông Kinh", "Phường Kỳ Lừa", "Phường Tam Thanh"}},
        {"Tỉnh Cao Bằng", {"Phường Thục Phán", "Phường Nùng Trí Cao", "Phường Tân Giang"}},
        {"Tỉnh Sơn La", {"Phường Tô Hiệu", "Phường Chiềng An", "Phường Chiềng Cơi", "Phường Mộc Châu"}},
        {"Tỉnh Điện Biên", {"Phường Điện Biên Phủ", "Phường Mường Thanh", "Phường Mường Lay"}},
        {"Tỉnh Lai Châu", {"Phường Tân Phong", "Phường Đoàn Kết"}}
    }

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub InitializeComponent()
        Me.Text = "KhachHang"
        Me.ClientSize = New Size(1092, 594)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = SystemColors.Control

        Dim sidebar As Panel = NavHelper.TaoSidebar(Me, "KhachHang")

        Dim lblTitle As New Label() With {.Text = "Quản lý khách hàng", .Font = New Font("Segoe UI", 21.75F, FontStyle.Bold), .ForeColor = SystemColors.HotTrack, .AutoSize = True, .Location = New Point(210, 9)}
        Dim lblSub As New Label() With {.Text = "Thông tin khách hàng", .Font = New Font("Segoe UI", 12.0F, FontStyle.Bold), .AutoSize = True, .Location = New Point(232, 62)}

        Dim lblMa As New Label() With {.Text = "Mã khách hàng", .Font = New Font("Segoe UI", 11.25F, FontStyle.Bold), .AutoSize = True, .Location = New Point(219, 118)}
        txtMaKH = New TextBox() With {.BorderStyle = BorderStyle.FixedSingle, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(349, 118), .Size = New Size(284, 23), .ReadOnly = True}

        Dim lblTen As New Label() With {.Text = "Họ và tên", .Font = New Font("Segoe UI", 11.25F, FontStyle.Bold), .AutoSize = True, .Location = New Point(219, 162)}
        txtHoTen = New TextBox() With {.BorderStyle = BorderStyle.FixedSingle, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(349, 162), .Size = New Size(284, 23)}

        Dim lblSDT As New Label() With {.Text = "Số điện thoại", .Font = New Font("Segoe UI", 11.25F, FontStyle.Bold), .AutoSize = True, .Location = New Point(219, 206)}
        txtSDT = New TextBox() With {.BorderStyle = BorderStyle.FixedSingle, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(349, 206), .Size = New Size(284, 23)}

        Dim lblTinh As New Label() With {.Text = "Tỉnh / Thành", .Font = New Font("Segoe UI", 11.25F, FontStyle.Bold), .AutoSize = True, .Location = New Point(219, 250)}
        cbTinhThanh = New ComboBox() With {.Location = New Point(349, 249), .Size = New Size(205, 24), .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .DropDownStyle = ComboBoxStyle.DropDown}
        For Each tinh As String In dsDiaPhuong.Keys
            cbTinhThanh.Items.Add(tinh)
        Next

        Dim lblPhuong As New Label() With {.Text = "Phường / Xã", .Font = New Font("Segoe UI", 11.25F, FontStyle.Bold), .AutoSize = True, .Location = New Point(575, 250)}
        cbPhuongXa = New ComboBox() With {.Location = New Point(685, 249), .Size = New Size(210, 24), .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .DropDownStyle = ComboBoxStyle.DropDown}

        Dim lblDiaChi As New Label() With {.Text = "Số nhà / Đường", .Font = New Font("Segoe UI", 11.25F, FontStyle.Bold), .AutoSize = True, .Location = New Point(219, 294)}
        txtDiaChi = New TextBox() With {.BorderStyle = BorderStyle.FixedSingle, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(349, 294), .Size = New Size(546, 23), .PlaceholderText = "Ví dụ: Đường Sơn Thông, Số 12..."}

        txtTimKiem = New TextBox() With {.BorderStyle = BorderStyle.FixedSingle, .Font = New Font("Segoe UI", 9.0F), .Location = New Point(660, 118), .Size = New Size(220, 23), .PlaceholderText = "Tìm mã, họ tên, SĐT..."}
        Dim btnTim As New Button() With {.Text = "Tìm kiếm", .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(890, 113), .Size = New Size(95, 34), .UseVisualStyleBackColor = True}

        Dim btnThem As New Button() With {.Text = "Thêm", .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(205, 355), .Size = New Size(93, 39), .UseVisualStyleBackColor = True}
        Dim btnSua As New Button() With {.Text = "Sửa", .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(314, 355), .Size = New Size(93, 39), .UseVisualStyleBackColor = True}
        Dim btnXoa As New Button() With {.Text = "Xóa", .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(427, 355), .Size = New Size(93, 39), .UseVisualStyleBackColor = True}
        Dim btnLamMoi As New Button() With {.Text = "Làm mới", .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(540, 355), .Size = New Size(93, 39), .UseVisualStyleBackColor = True}
        Dim btnThoat As New Button() With {.Text = "Thoát", .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(660, 355), .Size = New Size(100, 39), .UseVisualStyleBackColor = True}

        dgv = New DataGridView() With {.Location = New Point(205, 410), .Size = New Size(865, 170)}
        TienIch.CauHinhGrid(dgv)

        AddHandler Me.Load, AddressOf Frm_Load
        AddHandler cbTinhThanh.SelectedIndexChanged, AddressOf CbTinhThanh_SelectedIndexChanged
        AddHandler btnThem.Click, AddressOf BtnThem_Click
        AddHandler btnSua.Click, AddressOf BtnSua_Click
        AddHandler btnXoa.Click, AddressOf BtnXoa_Click
        AddHandler btnLamMoi.Click, AddressOf BtnLamMoi_Click
        AddHandler btnTim.Click, Sub(s, e) LoadData(txtTimKiem.Text.Trim())
        AddHandler btnThoat.Click, Sub(s, e) Me.Close()
        AddHandler dgv.CellClick, AddressOf Dgv_CellClick

        Me.Controls.AddRange({sidebar, lblTitle, lblSub, lblMa, txtMaKH, lblTen, txtHoTen, lblSDT, txtSDT,
                              lblTinh, cbTinhThanh, lblPhuong, cbPhuongXa, lblDiaChi, txtDiaChi,
                              txtTimKiem, btnTim, btnThem, btnSua, btnXoa, btnLamMoi, btnThoat, dgv})
    End Sub

    Private Sub CbTinhThanh_SelectedIndexChanged(sender As Object, e As EventArgs)
        CapNhatPhuongXa(cbTinhThanh.Text)
    End Sub

    Private Sub CapNhatPhuongXa(tinh As String)
        cbPhuongXa.Items.Clear()
        If dsDiaPhuong.ContainsKey(tinh) Then
            cbPhuongXa.Items.AddRange(dsDiaPhuong(tinh))
            If cbPhuongXa.Items.Count > 0 Then cbPhuongXa.SelectedIndex = 0
        Else
            cbPhuongXa.Text = ""
        End If
    End Sub

    Private Function GhepDiaChiDayDu() As String
        Dim parts As String() = {txtDiaChi.Text.Trim(), cbPhuongXa.Text.Trim(), cbTinhThanh.Text.Trim()}
        Return String.Join(", ", parts.Where(Function(p) p <> ""))
    End Function

    Private Sub TachDiaChi(diaChiDayDu As String)
        Dim parts As String() = diaChiDayDu.Split(","c).Select(Function(p) p.Trim()).Where(Function(p) p <> "").ToArray()
        If parts.Length >= 3 Then
            cbTinhThanh.Text = parts(parts.Length - 1)
            CapNhatPhuongXa(cbTinhThanh.Text)
            cbPhuongXa.Text = parts(parts.Length - 2)
            txtDiaChi.Text = String.Join(", ", parts.Take(parts.Length - 2))
        ElseIf parts.Length = 2 Then
            cbTinhThanh.Text = parts(1)
            CapNhatPhuongXa(cbTinhThanh.Text)
            cbPhuongXa.Text = ""
            txtDiaChi.Text = parts(0)
        Else
            txtDiaChi.Text = diaChiDayDu
        End If
    End Sub

    Private Sub Frm_Load(sender As Object, e As EventArgs)
        BtnLamMoi_Click(sender, e)
    End Sub

    Private Sub LoadData(Optional kw As String = "")
        dgv.DataSource = dal.GetDSKhachHang(kw)
        dgv.Columns("MaKH").HeaderText = "Mã khách hàng"
        dgv.Columns("HoTen").HeaderText = "Họ và tên"
        dgv.Columns("SDT").HeaderText = "Số điện thoại"
        dgv.Columns("DiaChi").HeaderText = "Địa chỉ"
    End Sub

    Private Sub BtnLamMoi_Click(sender As Object, e As EventArgs)
        txtMaKH.Text = dal.TaoMaMoi()
        txtHoTen.Clear()
        txtSDT.Clear()
        txtDiaChi.Clear()
        If cbTinhThanh.Items.Count > 0 Then
            cbTinhThanh.SelectedIndex = 0
            CapNhatPhuongXa(cbTinhThanh.Text)
        End If
        txtTimKiem.Clear()
        LoadData()
    End Sub

    Private Sub Dgv_CellClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return
        Dim r As DataGridViewRow = dgv.Rows(e.RowIndex)
        txtMaKH.Text = r.Cells("MaKH").Value.ToString()
        txtHoTen.Text = r.Cells("HoTen").Value.ToString()
        txtSDT.Text = r.Cells("SDT").Value.ToString()
        TachDiaChi(r.Cells("DiaChi").Value.ToString())
    End Sub

    Private Sub BtnThem_Click(sender As Object, e As EventArgs)
        Try
            Dim diaChiDayDu As String = GhepDiaChiDayDu()
            If txtHoTen.Text.Trim() = "" OrElse txtSDT.Text.Trim() = "" OrElse diaChiDayDu = "" Then
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin khách hàng!")
                Return
            End If
            dal.AddKhachHang(txtMaKH.Text.Trim(), txtHoTen.Text.Trim(), txtSDT.Text.Trim(), diaChiDayDu)
            MessageBox.Show("Thêm khách hàng thành công!")
            BtnLamMoi_Click(sender, e)
        Catch ex As Exception
            TienIch.BaoLoi(ex)
        End Try
    End Sub

    Private Sub BtnSua_Click(sender As Object, e As EventArgs)
        Try
            Dim diaChiDayDu As String = GhepDiaChiDayDu()
            If txtHoTen.Text.Trim() = "" OrElse txtSDT.Text.Trim() = "" OrElse diaChiDayDu = "" Then
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin khách hàng!")
                Return
            End If
            dal.UpdateKhachHang(txtMaKH.Text.Trim(), txtHoTen.Text.Trim(), txtSDT.Text.Trim(), diaChiDayDu)
            MessageBox.Show("Cập nhật khách hàng thành công!")
            BtnLamMoi_Click(sender, e)
        Catch ex As Exception
            TienIch.BaoLoi(ex)
        End Try
    End Sub

    Private Sub BtnXoa_Click(sender As Object, e As EventArgs)
        Try
            If MessageBox.Show("Xóa khách hàng " & txtMaKH.Text & "?", "Xác nhận", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                dal.DeleteKhachHang(txtMaKH.Text.Trim())
                MessageBox.Show("Đã xóa!")
                BtnLamMoi_Click(sender, e)
            End If
        Catch ex As Exception
            TienIch.BaoLoi(ex)
        End Try
    End Sub
End Class
