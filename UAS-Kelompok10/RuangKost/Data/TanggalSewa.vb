Imports System.Data

Friend Partial Class Kost
    Friend Shared Sub PeriksaTanggal(hari As Date, Optional palingAwal As Date?=Nothing)
        If hari.Date>Date.Today Then Throw New ArgumentException("Tanggal tidak boleh melewati hari ini.")
        If hari.Date<New Date(1753,1,1) Then Throw New ArgumentException("Tanggal di luar rentang kalender.")
        If palingAwal.HasValue AndAlso hari.Date<palingAwal.Value.Date Then
            Throw New ArgumentException("Tanggal tidak boleh sebelum " & palingAwal.Value.ToString("dd MMMM yyyy") & ".")
        End If
    End Sub

    Friend Shared Sub PeriksaKoreksi(awal As Date, baru As Date)
        PeriksaTanggal(baru)
        If awal.Month<>baru.Month OrElse awal.Year<>baru.Year Then
            Throw New ArgumentException("Pilih tanggal dalam bulan yang sama agar periode tagihan tetap sesuai.")
        End If
    End Sub

    Friend Shared Sub PeriksaRencana(masuk As Date, rencana As Date?)
        If rencana.HasValue AndAlso rencana.Value.Date<masuk.Date Then
            Throw New ArgumentException("Rencana keluar tidak boleh sebelum tanggal masuk.")
        End If
    End Sub

    ' Rencana mengikuti sewa saat pindah kamar. Hanya konfirmasi keluar yang menutup sewa.
    Public Sub KoreksiTanggal(id As Integer, tanggalMasuk As Date, tanggalKeluar As Date?, Optional rencanaKeluar As Date?=Nothing)
        Petugas()
        Dim masuk=tanggalMasuk.Date
        Dim keluar=tanggalKeluar?.Date
        PeriksaTanggal(masuk)
        If keluar.HasValue Then PeriksaTanggal(keluar.Value,masuk)
        If keluar.HasValue AndAlso rencanaKeluar.HasValue Then Throw New ArgumentException("Penempatan yang sudah selesai tidak dapat dijadwalkan.")
        PeriksaRencana(masuk,rencanaKeluar)
        db.Write(Sub(u)
            Dim urutan=u.Rows("SELECT PenempatanID,SewaID,TanggalMasuk,TanggalKeluar
                FROM dbo.PenempatanKamar WHERE SewaID=(SELECT SewaID FROM dbo.PenempatanKamar WHERE PenempatanID=@p0)
                ORDER BY PenempatanID",id)
            Dim baris=urutan.AsEnumerable().SingleOrDefault(Function(r) CInt(r("PenempatanID"))=id)
            If baris Is Nothing OrElse baris.IsNull("TanggalKeluar")=keluar.HasValue Then
                Throw New InvalidOperationException("Riwayat telah berubah. Muat ulang halaman.")
            End If
            Dim i=urutan.Rows.IndexOf(baris)
            Dim sewa=CInt(baris("SewaID"))
            Dim awal=CDate(baris("TanggalMasuk"))
            PeriksaKoreksi(awal,masuk)
            If masuk<>awal Then
                If i=0 Then
                    If CInt(u.Scalar("SELECT COUNT(*) FROM dbo.Pembayaran b JOIN dbo.Tagihan t ON t.TagihanID=b.TagihanID
                        WHERE t.SewaID=@p0 AND b.TanggalBayar<@p1",sewa,masuk))>0 Then
                        Throw New InvalidOperationException("Tanggal masuk tidak boleh setelah pembayaran pertama.")
                    End If
                    CekBaris(u.Exec("UPDATE dbo.Sewa SET TanggalMulai=@p1 WHERE SewaID=@p0",sewa,masuk))
                    u.Exec("UPDATE dbo.Tagihan SET JatuhTempo=DATEADD(day,9,@p1)
                        WHERE SewaID=@p0 AND Periode=DATEFROMPARTS(YEAR(@p1),MONTH(@p1),1)",sewa,masuk)
                Else
                    Dim lalu=urutan.Rows(i-1)
                    PeriksaTanggal(masuk,CDate(lalu("TanggalMasuk")))
                    CekBaris(u.Exec("UPDATE dbo.PenempatanKamar SET TanggalKeluar=@p1 WHERE PenempatanID=@p0",lalu("PenempatanID"),masuk))
                End If
            End If
            If Not keluar.HasValue Then
                CekBaris(u.Exec("UPDATE dbo.Sewa SET RencanaKeluar=@p1 WHERE SewaID=@p0 AND TanggalSelesai IS NULL",sewa,rencanaKeluar?.Date))
                If masuk=awal Then Return
            Else
                Dim akhir=CDate(baris("TanggalKeluar"))
                PeriksaKoreksi(akhir,keluar.Value)
                If i=urutan.Rows.Count-1 Then
                    CekBaris(u.Exec("UPDATE dbo.Sewa SET TanggalSelesai=@p1 WHERE SewaID=@p0 AND TanggalSelesai IS NOT NULL",sewa,keluar.Value))
                Else
                    Dim berikut=urutan.Rows(i+1)
                    If Not berikut.IsNull("TanggalKeluar") AndAlso keluar.Value>CDate(berikut("TanggalKeluar")) Then
                        Throw New ArgumentException("Tanggal pindah melewati akhir penempatan berikutnya.")
                    End If
                    CekBaris(u.Exec("UPDATE dbo.PenempatanKamar SET TanggalMasuk=@p1 WHERE PenempatanID=@p0",berikut("PenempatanID"),keluar.Value))
                End If
            End If
            CekBaris(u.Exec("UPDATE dbo.PenempatanKamar SET TanggalMasuk=@p1,TanggalKeluar=@p2 WHERE PenempatanID=@p0",id,masuk,keluar))
            ' Tanggal serah terima boleh sama. Benturan membatalkan seluruh transaksi.
            If CInt(u.Scalar("SELECT COUNT(*) FROM dbo.PenempatanKamar a
                JOIN dbo.PenempatanKamar b ON a.KamarID=b.KamarID AND a.SewaID<>b.SewaID
                WHERE a.SewaID=@p0 AND (a.TanggalKeluar IS NULL OR b.TanggalMasuk<a.TanggalKeluar)
                AND (b.TanggalKeluar IS NULL OR a.TanggalMasuk<b.TanggalKeluar)",sewa))>0 Then
                Throw New InvalidOperationException("Tanggal bertabrakan dengan riwayat kamar penghuni lain.")
            End If
            If CInt(u.Scalar("SELECT COUNT(*) FROM dbo.Sewa a JOIN dbo.Sewa b ON a.PenghuniID=b.PenghuniID AND a.SewaID<>b.SewaID
                WHERE a.SewaID=@p0 AND (a.TanggalSelesai IS NULL OR b.TanggalMulai<a.TanggalSelesai)
                AND (b.TanggalSelesai IS NULL OR a.TanggalMulai<b.TanggalSelesai)",sewa))>0 Then
                Throw New InvalidOperationException("Tanggal bertabrakan dengan sewa lain milik penghuni ini.")
            End If
        End Sub)
    End Sub
End Class
