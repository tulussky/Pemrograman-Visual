Imports System.Globalization

Friend Module Program
    <STAThread>
    Public Sub Main(args As String())
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("id-ID")
        CultureInfo.CurrentUICulture = CultureInfo.CurrentCulture
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2)
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Dim demo=args.Contains("--demo",StringComparer.OrdinalIgnoreCase)
        Dim config As New Microsoft.Data.SqlClient.SqlConnectionStringBuilder(Database.Lokal)
        If demo Then config.InitialCatalog="RuangKostK10Demo5"
        Application.Run(New LoginForm(New Database(config.ConnectionString),demo))
    End Sub
End Module
