Imports System.Data
Imports System.Drawing

Friend Partial Class DokumenPembayaran
    Private Shared ReadOnly Satuan As String()={"nol","satu","dua","tiga","empat","lima","enam","tujuh","delapan","sembilan","sepuluh","sebelas"}

    Private Shared Function Bilangan(n As Long) As String
        If n<12 Then Return Satuan(CInt(n))
        If n<20 Then Return Satuan(CInt(n-10)) & " belas"
        Dim unit As Long
        Dim nama As String
        Select Case n
            Case Is < 100
                unit=10
                nama="puluh"
            Case Is < 1000
                unit=100
                nama="ratus"
            Case Is < 1000000
                unit=1000
                nama="ribu"
            Case Is < 1000000000
                unit=1000000
                nama="juta"
            Case Is < 1000000000000L
                unit=1000000000
                nama="miliar"
            Case Else
                unit=1000000000000L
                nama="triliun"
        End Select
        Dim banyak=n \ unit
        Dim depan=If(banyak=1 AndAlso (unit=100 OrElse unit=1000),"se" & nama,Bilangan(banyak) & " " & nama)
        Return If(n Mod unit=0,depan,depan & " " & Bilangan(n Mod unit))
    End Function

    Friend Shared Function Terbilang(nilai As Decimal) As String
        Dim kata=Bilangan(CLng(nilai))
        Return Char.ToUpper(kata(0),Id) & kata.Substring(1) & " rupiah"
    End Function

    Private Sub GambarKuitansi(k As Kanvas,r As DataRow)
        Dim emas=Color.FromArgb(239,197,123)
        Dim kamar=r("NomorKamar").ToString()
        Dim tanggal=CDate(r("TanggalBayar")).ToString("dd MMMM yyyy",Id)
        Dim tagihan=CDec(r("NominalTagihan"))
        Dim sebelumnya=CDec(r("DibayarSebelumnya"))
        Dim sisa=tagihan-sebelumnya-Total

        KepalaSurat(k,247)
        k.Teks("Diterima dari",42,112,261,17,11,Mint)
        Dim setelahNama=k.Paragraf(CStr(r("NamaLengkap")),42,134,264,23,2,18,Color.White,True)
        If kamar<>"" Then k.Teks("Kamar " & kamar,42,setelahNama+7,264,17,11.5,Krem,True)
        Dim label={"No. kuitansi","Tanggal bayar","No. tagihan"}
        Dim nilai={Nomor(r),tanggal,"TG-" & CInt(r("TagihanID")).ToString("D6")}
        For i=0 To label.Length-1
            k.Teks(label(i),327,112+27*i,82,22,10.5,Mint)
            k.Teks(nilai(i),412,112+27*i,141,22,11.5,Color.White,True,True)
        Next

        ' Kolom selalu mengikuti satu transaksi, meskipun pembayaran dicicil.
        KepalaTabel(k,217,57,176,313,416)
        k.Teks("KETERANGAN",57,217,109,57,10,Hutan,True)
        k.Teks("PERIODE",192,217,110,57,10,Hutan,True)
        k.Teks("METODE",328,217,78,57,10,Hutan,True)
        k.Teks("JUMLAH",427,217,111,57,10,Hutan,True,True)
        k.Teks("Sewa kamar",57,284,110,46,11.5,Tinta)
        k.Teks(CDate(r("Periode")).ToString("MMMM yyyy",Id),192,284,112,46,11.5,Tinta)
        k.Teks(CStr(r("MetodeBayar")),328,284,80,46,11.5,Tinta)
        k.Teks(Rupiah(Total),424,284,114,46,11.5,Tinta,True,True)
        k.Kotak(42,341,511,0.9,Hutan)

        k.Teks("TERBILANG",42,366,218,21,10,Hutan,True)
        k.Paragraf(Terbilang(Total),42,393,217,19,6,13,Tinta,True)
        k.Teks("Nilai tagihan",297,365,122,23,10.5,Pudar)
        k.Teks(Rupiah(tagihan),420,365,118,23,11,Tinta,False,True)
        k.Teks("Dibayar sebelumnya",297,389,122,23,10.5,Pudar)
        k.Teks(Rupiah(sebelumnya),420,389,118,23,11,Tinta,False,True)
        k.Kotak(282,424,271,45,Hutan,9)
        k.Teks("Total diterima",297,424,102,45,11.5,Color.White,True)
        k.Teks(Rupiah(Total),400,424,138,45,15,Krem,True,True)
        k.Teks("Sisa tagihan",297,477,112,24,11,Hutan,True)
        k.Teks(If(sisa=0,"Lunas",Rupiah(sisa)),413,477,125,24,11,Hutan,True,True)

        k.Kotak(42,536,511,0.8,Garis)
        k.Kotak(42,576,26,3,emas)
        k.Teks("Catatan pembayaran",42,590,260,24,12,Hutan,True)
        k.Paragraf("Simpan kuitansi ini sebagai bukti pembayaran sewa. Saldo yang tertera berlaku saat transaksi dicatat.",42,622,231,16,5,10.5,Pudar)
        TandaTangan(k,"Penerima,",CStr(r("Petugas")),584)
        k.Kotak(109,797,377,45,Hutan,22)
        k.Kotak(109,819,377,23,Hutan)
        k.Tengah("Terima kasih atas pembayaran Anda",109,797,377,45,12,Krem,True)
    End Sub
End Class
