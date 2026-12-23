Imports System.Data
Imports Microsoft.Data.SqlClient

Public Class ThaotacCSDL
    ' Doi chuoi ket noi cho phu hop may cua ban (ten server, ten CSDL)
    Public Shared ReadOnly ChuoiKetNoi As String =
        "Data Source=(localdb)\MSSQLLocalDB; Database=QLCuaHangNoiThat; Integrated Security=True; TrustServerCertificate=True;"

    ' Tao tham so (Nothing -> DBNull)
    Public Shared Function P(name As String, value As Object) As SqlParameter
        Return New SqlParameter(name, If(value, DBNull.Value))
    End Function

    ' Cho cau lenh SELECT
    Public Function Execute(sqlStr As String, ParamArray ps As SqlParameter()) As DataTable
        Using conn As New SqlConnection(ChuoiKetNoi)
            Using da As New SqlDataAdapter(sqlStr, conn)
                If ps IsNot Nothing AndAlso ps.Length > 0 Then
                    da.SelectCommand.Parameters.AddRange(ps)
                End If
                Dim dt As New DataTable()
                da.Fill(dt)
                Return dt
            End Using
        End Using
    End Function

    ' Cho cau lenh Them, Xoa, Sua
    Public Sub ExecuteNonQuery(sqlStr As String, ParamArray ps As SqlParameter())
        Using conn As New SqlConnection(ChuoiKetNoi)
            Using cmd As New SqlCommand(sqlStr, conn)
                If ps IsNot Nothing AndAlso ps.Length > 0 Then
                    cmd.Parameters.AddRange(ps)
                End If
                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    ' Tao ma tu dong tang theo tien to (VD: SP001 -> SP002)
    Public Function TaoMaTuDong(tenBang As String, tenCotMa As String, tienTo As String, Optional doDaiSo As Integer = 3) As String
        Dim sql As String = String.Format("SELECT {0} FROM {1} WHERE {0} LIKE @tt", tenCotMa, tenBang)
        Dim dt As DataTable = Execute(sql, P("@tt", tienTo & "%"))

        Dim maxSo As Integer = 0
        For Each row As DataRow In dt.Rows
            Dim ma As String = row(0).ToString().Trim()
            If ma.Length > tienTo.Length Then
                Dim phanSo As String = ma.Substring(tienTo.Length)
                Dim so As Integer
                If Integer.TryParse(phanSo, so) AndAlso so > maxSo Then
                    maxSo = so
                End If
            End If
        Next
        Return tienTo & (maxSo + 1).ToString("D" & doDaiSo)
    End Function
End Class
