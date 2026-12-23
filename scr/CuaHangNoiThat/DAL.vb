Imports System.Data
Imports Microsoft.Data.SqlClient

Public Class DanhMucDAL
    Private ReadOnly db As New ThaotacCSDL()

    Public Function TaoMaMoi() As String
        Return db.TaoMaTuDong("DANH_MUC", "MaDM", "DM", 3)
    End Function

    Public Function GetDSDanhMuc(Optional tuKhoa As String = "") As DataTable
        Dim sql As String = "SELECT MaDM, TenDM, MoTa FROM DANH_MUC WHERE MaDM LIKE @kw OR TenDM LIKE @kw ORDER BY MaDM"
        Return db.Execute(sql, ThaotacCSDL.P("@kw", "%" & tuKhoa & "%"))
    End Function

    Public Sub AddDanhMuc(maDM As String, tenDM As String, moTa As String)
        Dim sql As String = "INSERT INTO DANH_MUC (MaDM, TenDM, MoTa) VALUES (@MaDM, @TenDM, @MoTa)"
        db.ExecuteNonQuery(sql,
            ThaotacCSDL.P("@MaDM", maDM),
            ThaotacCSDL.P("@TenDM", tenDM),
            ThaotacCSDL.P("@MoTa", If(String.IsNullOrWhiteSpace(moTa), Nothing, moTa)))
    End Sub

    Public Sub UpdateDanhMuc(maDM As String, tenDM As String, moTa As String)
        Dim sql As String = "UPDATE DANH_MUC SET TenDM = @TenDM, MoTa = @MoTa WHERE MaDM = @MaDM"
        db.ExecuteNonQuery(sql,
            ThaotacCSDL.P("@MaDM", maDM),
            ThaotacCSDL.P("@TenDM", tenDM),
            ThaotacCSDL.P("@MoTa", If(String.IsNullOrWhiteSpace(moTa), Nothing, moTa)))
    End Sub

    Public Sub DeleteDanhMuc(maDM As String)
        db.ExecuteNonQuery("DELETE FROM DANH_MUC WHERE MaDM = @MaDM", ThaotacCSDL.P("@MaDM", maDM))
    End Sub
End Class

Public Class NhaCungCapDAL
    Private ReadOnly db As New ThaotacCSDL()

    Public Function TaoMaMoi() As String
        Return db.TaoMaTuDong("NHA_CCAP", "MaNCC", "NCC", 3)
    End Function

    Public Function GetDSNhaCungCap(Optional tuKhoa As String = "") As DataTable
        Dim sql As String = "SELECT MaNCC, TenNCC, SDT, DiaChi FROM NHA_CCAP WHERE MaNCC LIKE @kw OR TenNCC LIKE @kw OR SDT LIKE @kw ORDER BY MaNCC"
        Return db.Execute(sql, ThaotacCSDL.P("@kw", "%" & tuKhoa & "%"))
    End Function

    Public Sub AddNhaCungCap(maNCC As String, tenNCC As String, sdt As String, diaChi As String)
        Dim sql As String = "INSERT INTO NHA_CCAP (MaNCC, TenNCC, SDT, DiaChi) VALUES (@MaNCC, @TenNCC, @SDT, @DiaChi)"
        db.ExecuteNonQuery(sql,
            ThaotacCSDL.P("@MaNCC", maNCC),
            ThaotacCSDL.P("@TenNCC", tenNCC),
            ThaotacCSDL.P("@SDT", sdt),
            ThaotacCSDL.P("@DiaChi", diaChi))
    End Sub

    Public Sub UpdateNhaCungCap(maNCC As String, tenNCC As String, sdt As String, diaChi As String)
        Dim sql As String = "UPDATE NHA_CCAP SET TenNCC = @TenNCC, SDT = @SDT, DiaChi = @DiaChi WHERE MaNCC = @MaNCC"
        db.ExecuteNonQuery(sql,
            ThaotacCSDL.P("@MaNCC", maNCC),
            ThaotacCSDL.P("@TenNCC", tenNCC),
            ThaotacCSDL.P("@SDT", sdt),
            ThaotacCSDL.P("@DiaChi", diaChi))
    End Sub

    Public Sub DeleteNhaCungCap(maNCC As String)
        db.ExecuteNonQuery("DELETE FROM NHA_CCAP WHERE MaNCC = @MaNCC", ThaotacCSDL.P("@MaNCC", maNCC))
    End Sub
End Class

Public Class SanPhamDAL
    Private ReadOnly db As New ThaotacCSDL()

    Public Function TaoMaMoi() As String
        Return db.TaoMaTuDong("SAN_PHAM", "MaSP", "SP", 3)
    End Function

    Public Function GetDSSanPham(Optional tuKhoa As String = "") As DataTable
        Dim sql As String =
            "SELECT sp.MaSP, sp.TenSP, sp.GiaSP, sp.ChatLieu, sp.KichThuoc, sp.MauSac, sp.SoLuongTon, " &
            "       sp.MaDM, dm.TenDM, sp.MaNCC, ncc.TenNCC, sp.ThoiDiemCC, sp.SoLuongCC " &
            "FROM SAN_PHAM sp " &
            "INNER JOIN DANH_MUC dm ON sp.MaDM = dm.MaDM " &
            "INNER JOIN NHA_CCAP ncc ON sp.MaNCC = ncc.MaNCC " &
            "WHERE (sp.MaSP LIKE @kw OR sp.TenSP LIKE @kw OR sp.ChatLieu LIKE @kw OR sp.MauSac LIKE @kw OR dm.TenDM LIKE @kw OR ncc.TenNCC LIKE @kw) " &
            "ORDER BY sp.MaSP"
        Return db.Execute(sql, ThaotacCSDL.P("@kw", "%" & tuKhoa & "%"))
    End Function

    Public Sub AddSanPham(maSP As String, tenSP As String, giaSP As Decimal, chatLieu As String,
                          kichThuoc As String, mauSac As String, soLuongTon As Integer,
                          maDM As String, maNCC As String, thoiDiemCC As DateTime, soLuongCC As Integer)
        Dim sql As String =
            "INSERT INTO SAN_PHAM (MaSP, TenSP, GiaSP, ChatLieu, KichThuoc, MauSac, SoLuongTon, MaDM, MaNCC, ThoiDiemCC, SoLuongCC) " &
            "VALUES (@MaSP, @TenSP, @GiaSP, @ChatLieu, @KichThuoc, @MauSac, @SoLuongTon, @MaDM, @MaNCC, @ThoiDiemCC, @SoLuongCC)"
        db.ExecuteNonQuery(sql,
            ThaotacCSDL.P("@MaSP", maSP),
            ThaotacCSDL.P("@TenSP", tenSP),
            ThaotacCSDL.P("@GiaSP", giaSP),
            ThaotacCSDL.P("@ChatLieu", chatLieu),
            ThaotacCSDL.P("@KichThuoc", kichThuoc),
            ThaotacCSDL.P("@MauSac", mauSac),
            ThaotacCSDL.P("@SoLuongTon", soLuongTon),
            ThaotacCSDL.P("@MaDM", maDM),
            ThaotacCSDL.P("@MaNCC", maNCC),
            ThaotacCSDL.P("@ThoiDiemCC", thoiDiemCC),
            ThaotacCSDL.P("@SoLuongCC", soLuongCC))
    End Sub

    Public Sub UpdateSanPham(maSP As String, tenSP As String, giaSP As Decimal, chatLieu As String,
                             kichThuoc As String, mauSac As String, soLuongTon As Integer,
                             maDM As String, maNCC As String, thoiDiemCC As DateTime, soLuongCC As Integer)
        Dim sql As String =
            "UPDATE SAN_PHAM SET TenSP = @TenSP, GiaSP = @GiaSP, ChatLieu = @ChatLieu, KichThuoc = @KichThuoc, " &
            "MauSac = @MauSac, SoLuongTon = @SoLuongTon, MaDM = @MaDM, MaNCC = @MaNCC, ThoiDiemCC = @ThoiDiemCC, SoLuongCC = @SoLuongCC " &
            "WHERE MaSP = @MaSP"
        db.ExecuteNonQuery(sql,
            ThaotacCSDL.P("@MaSP", maSP),
            ThaotacCSDL.P("@TenSP", tenSP),
            ThaotacCSDL.P("@GiaSP", giaSP),
            ThaotacCSDL.P("@ChatLieu", chatLieu),
            ThaotacCSDL.P("@KichThuoc", kichThuoc),
            ThaotacCSDL.P("@MauSac", mauSac),
            ThaotacCSDL.P("@SoLuongTon", soLuongTon),
            ThaotacCSDL.P("@MaDM", maDM),
            ThaotacCSDL.P("@MaNCC", maNCC),
            ThaotacCSDL.P("@ThoiDiemCC", thoiDiemCC),
            ThaotacCSDL.P("@SoLuongCC", soLuongCC))
    End Sub

    Public Sub DeleteSanPham(maSP As String)
        db.ExecuteNonQuery("DELETE FROM SAN_PHAM WHERE MaSP = @MaSP", ThaotacCSDL.P("@MaSP", maSP))
    End Sub

    Public Sub NhapKho(maSP As String, maNCC As String, soLuongNhap As Integer, thoiDiemCC As DateTime)
        Dim sql As String =
            "UPDATE SAN_PHAM SET SoLuongTon = SoLuongTon + @sl, MaNCC = @ncc, ThoiDiemCC = @td, SoLuongCC = @sl " &
            "WHERE MaSP = @ma"
        db.ExecuteNonQuery(sql,
            ThaotacCSDL.P("@sl", soLuongNhap),
            ThaotacCSDL.P("@ncc", maNCC),
            ThaotacCSDL.P("@td", thoiDiemCC),
            ThaotacCSDL.P("@ma", maSP))
    End Sub
End Class

Public Class KhachHangDAL
    Private ReadOnly db As New ThaotacCSDL()

    Public Function TaoMaMoi() As String
        Return db.TaoMaTuDong("KHACH_HANG", "MaKH", "KH", 3)
    End Function

    Public Function GetDSKhachHang(Optional tuKhoa As String = "") As DataTable
        Dim sql As String = "SELECT MaKH, HoTen, SDT, DiaChi FROM KHACH_HANG WHERE MaKH LIKE @kw OR HoTen LIKE @kw OR SDT LIKE @kw ORDER BY MaKH"
        Return db.Execute(sql, ThaotacCSDL.P("@kw", "%" & tuKhoa & "%"))
    End Function

    Public Sub AddKhachHang(maKH As String, hoTen As String, sdt As String, diaChi As String)
        Dim sql As String = "INSERT INTO KHACH_HANG (MaKH, HoTen, SDT, DiaChi) VALUES (@MaKH, @HoTen, @SDT, @DiaChi)"
        db.ExecuteNonQuery(sql,
            ThaotacCSDL.P("@MaKH", maKH),
            ThaotacCSDL.P("@HoTen", hoTen),
            ThaotacCSDL.P("@SDT", sdt),
            ThaotacCSDL.P("@DiaChi", diaChi))
    End Sub

    Public Sub UpdateKhachHang(maKH As String, hoTen As String, sdt As String, diaChi As String)
        Dim sql As String = "UPDATE KHACH_HANG SET HoTen = @HoTen, SDT = @SDT, DiaChi = @DiaChi WHERE MaKH = @MaKH"
        db.ExecuteNonQuery(sql,
            ThaotacCSDL.P("@MaKH", maKH),
            ThaotacCSDL.P("@HoTen", hoTen),
            ThaotacCSDL.P("@SDT", sdt),
            ThaotacCSDL.P("@DiaChi", diaChi))
    End Sub

    Public Sub DeleteKhachHang(maKH As String)
        db.ExecuteNonQuery("DELETE FROM KHACH_HANG WHERE MaKH = @MaKH", ThaotacCSDL.P("@MaKH", maKH))
    End Sub
End Class

Public Class NhanVienDAL
    Private ReadOnly db As New ThaotacCSDL()

    Public Function TaoMaMoi() As String
        Return db.TaoMaTuDong("NHAN_VIEN", "MaNV", "NV", 3)
    End Function

    Public Function GetDSNhanVien(Optional tuKhoa As String = "") As DataTable
        Dim sql As String = "SELECT MaNV, HoTen, ChucVu, SDT FROM NHAN_VIEN WHERE MaNV LIKE @kw OR HoTen LIKE @kw OR ChucVu LIKE @kw ORDER BY MaNV"
        Return db.Execute(sql, ThaotacCSDL.P("@kw", "%" & tuKhoa & "%"))
    End Function

    Public Sub AddNhanVien(maNV As String, hoTen As String, chucVu As String, sdt As String)
        Dim sql As String = "INSERT INTO NHAN_VIEN (MaNV, HoTen, ChucVu, SDT) VALUES (@MaNV, @HoTen, @ChucVu, @SDT)"
        db.ExecuteNonQuery(sql,
            ThaotacCSDL.P("@MaNV", maNV),
            ThaotacCSDL.P("@HoTen", hoTen),
            ThaotacCSDL.P("@ChucVu", chucVu),
            ThaotacCSDL.P("@SDT", sdt))
    End Sub

    Public Sub UpdateNhanVien(maNV As String, hoTen As String, chucVu As String, sdt As String)
        Dim sql As String = "UPDATE NHAN_VIEN SET HoTen = @HoTen, ChucVu = @ChucVu, SDT = @SDT WHERE MaNV = @MaNV"
        db.ExecuteNonQuery(sql,
            ThaotacCSDL.P("@MaNV", maNV),
            ThaotacCSDL.P("@HoTen", hoTen),
            ThaotacCSDL.P("@ChucVu", chucVu),
            ThaotacCSDL.P("@SDT", sdt))
    End Sub

    Public Sub DeleteNhanVien(maNV As String)
        db.ExecuteNonQuery("DELETE FROM NHAN_VIEN WHERE MaNV = @MaNV", ThaotacCSDL.P("@MaNV", maNV))
    End Sub
End Class

Public Class DonHangDAL
    Private ReadOnly db As New ThaotacCSDL()

    Public Function TaoMaMoi() As String
        Return db.TaoMaTuDong("DON_HANG", "MaDH", "DH", 3)
    End Function

    Public Function GetDSDonHang(Optional trangThaiDH As String = "") As DataTable
        Dim sql As String =
            "SELECT dh.MaDH, dh.NgayLap, dh.MaKH, kh.HoTen AS TenKH, dh.MaNV, nv.HoTen AS TenNV, " &
            "       dh.TongTien, dh.TrangThaiDH " &
            "FROM DON_HANG dh " &
            "INNER JOIN KHACH_HANG kh ON dh.MaKH = kh.MaKH " &
            "INNER JOIN NHAN_VIEN nv ON dh.MaNV = nv.MaNV "
        If String.IsNullOrEmpty(trangThaiDH) OrElse trangThaiDH = "Tất cả" Then
            Return db.Execute(sql & "ORDER BY dh.NgayLap DESC, dh.MaDH DESC")
        End If
        Return db.Execute(sql & "WHERE dh.TrangThaiDH = @tt ORDER BY dh.NgayLap DESC, dh.MaDH DESC",
            ThaotacCSDL.P("@tt", trangThaiDH))
    End Function

    Public Function GetChiTietDonHang(maDH As String) As DataTable
        Dim sql As String =
            "SELECT ct.MaSP, sp.TenSP, ct.SoLuong, ct.DonGia, ct.ThanhTien " &
            "FROM CHI_TIET_DON_HANG ct " &
            "INNER JOIN SAN_PHAM sp ON ct.MaSP = sp.MaSP " &
            "WHERE ct.MaDH = @ma ORDER BY ct.MaSP"
        Return db.Execute(sql, ThaotacCSDL.P("@ma", maDH))
    End Function

    Private Shared Sub Run(conn As SqlConnection, tran As SqlTransaction, sql As String, ParamArray ps As SqlParameter())
        Using cmd As New SqlCommand(sql, conn, tran)
            cmd.Parameters.AddRange(ps)
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Public Sub TaoDonHang(maDH As String, ngayLap As DateTime, trangThaiDH As String, maNV As String, maKH As String, gioHang As DataTable)
        Using conn As New SqlConnection(ThaotacCSDL.ChuoiKetNoi)
            conn.Open()
            Using tran As SqlTransaction = conn.BeginTransaction()
                Try
                    Run(conn, tran,
                        "INSERT INTO DON_HANG (MaDH, NgayLap, TongTien, TrangThaiDH, MaNV, MaKH) " &
                        "VALUES (@ma, @ngayLap, 0, @tt, @maNV, @maKH)",
                        ThaotacCSDL.P("@ma", maDH),
                        ThaotacCSDL.P("@ngayLap", ngayLap),
                        ThaotacCSDL.P("@tt", trangThaiDH),
                        ThaotacCSDL.P("@maNV", maNV),
                        ThaotacCSDL.P("@maKH", maKH))

                    For Each row As DataRow In gioHang.Rows
                        Dim sl As Integer = Convert.ToInt32(row("SoLuong"))
                        Dim donGia As Decimal = Convert.ToDecimal(row("DonGia"))
                        Dim thanhTien As Decimal = sl * donGia
                        Run(conn, tran,
                            "INSERT INTO CHI_TIET_DON_HANG (MaDH, MaSP, SoLuong, DonGia, ThanhTien) " &
                            "VALUES (@ma, @maSP, @sl, @dg, @tt)",
                            ThaotacCSDL.P("@ma", maDH),
                            ThaotacCSDL.P("@maSP", row("MaSP").ToString()),
                            ThaotacCSDL.P("@sl", sl),
                            ThaotacCSDL.P("@dg", donGia),
                            ThaotacCSDL.P("@tt", thanhTien))
                    Next

                    Run(conn, tran,
                        "UPDATE DON_HANG SET TongTien = ISNULL((SELECT SUM(ThanhTien) FROM CHI_TIET_DON_HANG WHERE MaDH = @ma), 0) WHERE MaDH = @ma",
                        ThaotacCSDL.P("@ma", maDH))

                    tran.Commit()
                Catch
                    tran.Rollback()
                    Throw
                End Try
            End Using
        End Using
    End Sub

    Public Sub CapNhatTrangThai(maDH As String, trangThaiMoi As String)
        db.ExecuteNonQuery("UPDATE DON_HANG SET TrangThaiDH = @tt WHERE MaDH = @ma",
            ThaotacCSDL.P("@tt", trangThaiMoi),
            ThaotacCSDL.P("@ma", maDH))
    End Sub
End Class
