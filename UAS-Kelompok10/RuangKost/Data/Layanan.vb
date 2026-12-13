Imports System.IO
Imports Microsoft.Data.SqlClient

' Satu sesi per koneksi terenkripsi, dengan aturan identik di server daring dan LAN.
Friend NotInheritable Class Layanan
    Private ReadOnly masuk As Func(Of String,String,SesiKost)
    Private ReadOnly daftar As Action(Of String,String,String,String,String)
    Private ReadOnly kunciStaf,kunciPenghuni As String

    Public Sub New(login As Func(Of String,String,SesiKost),buat As Action(Of String,String,String,String,String),staf As String,penghuni As String)
        If String.IsNullOrWhiteSpace(staf) OrElse String.IsNullOrWhiteSpace(penghuni) OrElse staf=penghuni Then
            Throw New ArgumentException("Gunakan dua kunci yang berbeda.")
        End If
        masuk=login
        daftar=buat
        kunciStaf=staf
        kunciPenghuni=penghuni
    End Sub

    Public Sub Layani(tls As Stream,Optional perpanjang As Action=Nothing,Optional batasProses As Action=Nothing)
        Dim awal=Terima(Of Permintaan)(tls)
        Dim staf=awal.Kunci=kunciStaf
        If awal.Aksi<>"Sambung" OrElse (Not staf AndAlso awal.Kunci<>kunciPenghuni) Then
            Kirim(tls,New Jawaban With {.Kesalahan="Kode ditolak. Minta kode yang aktif dari pengelola."})
            Return
        End If
        Kirim(tls,New Jawaban With {.Pengelola=staf})
        Dim sesi As SesiKost=Nothing
        Do
            Dim p=Terima(Of Permintaan)(tls)
            batasProses?.Invoke()
            Dim balas As Jawaban
            Try
                balas=Jalankan(p,staf,sesi)
            Catch ex As SqlException
                Dim pesan="Database pusat tidak dapat memproses data. Muat ulang lalu periksa kembali."
                If ex.Number=2627 OrElse ex.Number=2601 Then pesan="Data sudah terdaftar atau kamar sedang terisi. Muat ulang data."
                If ex.Number=547 Then pesan="Data masih terhubung ke riwayat atau tidak memenuhi ketentuan."
                balas=New Jawaban With {.Kesalahan=pesan}
            Catch ex As Exception When TypeOf ex Is ArgumentException OrElse TypeOf ex Is UnauthorizedAccessException OrElse TypeOf ex Is InvalidOperationException
                balas=New Jawaban With {.Kesalahan=ex.Message}
            Catch ex As Exception
                balas=New Jawaban With {.Kesalahan="Permintaan tidak dapat diproses di server."}
            End Try
            Kirim(tls,balas)
            If sesi Is Nothing Then Return
            If tls.CanTimeout Then tls.ReadTimeout=30*60*1000
            perpanjang?.Invoke()
        Loop
    End Sub

    Private Function Jalankan(p As Permintaan, staf As Boolean, ByRef sesi As SesiKost) As Jawaban
        Dim hasil As New Jawaban()
        If sesi Is Nothing Then
            Select Case p.Aksi
                Case "Daftar"
                    If staf Then Throw New UnauthorizedAccessException("Gunakan kode penghuni untuk mendaftar.")
                    daftar(p.Nama,p.HP,p.Darurat,p.Username,p.Sandi)
                Case "Masuk"
                    Dim akun=masuk(p.Username,p.Sandi)
                    If akun Is Nothing Then Return hasil
                    If staf<>(akun.Peran="Pemilik" OrElse akun.Peran="Petugas") Then
                        Throw New UnauthorizedAccessException("Peran akun tidak sesuai kode. Putuskan sambungan dan gunakan kode yang sesuai.")
                    End If
                    sesi=akun
                    hasil.Nama=akun.Nama
                    hasil.Peran=akun.Peran
                Case Else
                    Throw New UnauthorizedAccessException("Masuk terlebih dahulu.")
            End Select
            Return hasil
        End If

        Select Case p.Aksi
            Case "Revisi"
                hasil.Revisi=sesi.Revisi()
            Case "Kamar"
                hasil.Data=IsiTabel.Salin(sesi.Kamar())
            Case "Penghuni"
                hasil.Data=IsiTabel.Salin(sesi.Penghuni())
            Case "Riwayat"
                hasil.Data=IsiTabel.Salin(sesi.Riwayat())
            Case "Tagihan"
                hasil.Data=IsiTabel.Salin(sesi.Tagihan())
            Case "Pembayaran"
                hasil.Data=IsiTabel.Salin(sesi.Pembayaran(p.Bulan,p.Semua))
            Case "SimpanKamar"
                sesi.SimpanKamar(p.Id,p.Nomor,p.Lantai,p.Tipe,p.Nilai,p.Perawatan)
            Case "HapusKamar"
                sesi.HapusKamar(p.Id)
            Case "SimpanPenghuni"
                sesi.SimpanPenghuni(p.Id,p.Nama,p.HP,p.Darurat,p.Username,p.Sandi)
            Case "HapusPenghuni"
                sesi.HapusPenghuni(p.Id)
            Case "BuatTagihan"
                sesi.BuatTagihan()
            Case "UbahPenempatan"
                sesi.UbahPenempatan(p.Id,p.Sewa,p.Kamar)
            Case "Bayar"
                sesi.Bayar(p.Id,p.Nilai,p.Metode)
            Case Else
                Throw New ArgumentException("Operasi tidak dikenal.")
        End Select
        Return hasil
    End Function

End Class
