Imports System.Data

' Kontrak form untuk sesi lokal dan sesi yang dilayani laptop pusat.
Friend MustInherit Class SesiKost
    Public ReadOnly Property Nama As String
    Public ReadOnly Property Peran As String

    Protected Sub New(namaAkun As String, peranAkun As String)
        Nama=namaAkun
        Peran=peranAkun
    End Sub

    Public MustOverride Function Revisi() As Long
    Public MustOverride Function Kamar() As DataTable
    Public MustOverride Function Penghuni() As DataTable
    Public MustOverride Function Riwayat() As DataTable
    Public MustOverride Function Tagihan() As DataTable
    Public MustOverride Function Pembayaran(bulan As Date, Optional semuaPeriode As Boolean = False) As DataTable
    Public MustOverride Sub SimpanKamar(id As Integer, nomor As String, lantai As Integer, tipe As String, tarif As Decimal, perawatan As Boolean)
    Public MustOverride Sub HapusKamar(id As Integer)
    Public MustOverride Sub SimpanPenghuni(id As Integer, namaBaru As String, hp As String, darurat As String, username As String, sandi As String)
    Public MustOverride Sub HapusPenghuni(id As Integer)
    Public MustOverride Sub BuatTagihan()
    Public MustOverride Sub UbahPenempatan(resident As Integer, idSewa As Integer, kamarTujuan As Integer)
    Public MustOverride Sub Bayar(idTagihan As Integer, jumlah As Decimal, metode As String)
End Class
