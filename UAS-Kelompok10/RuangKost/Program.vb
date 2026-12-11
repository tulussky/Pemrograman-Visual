Imports System.Globalization

Friend Module Program
    <STAThread>
    Public Sub Main()
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("id-ID")
        CultureInfo.CurrentUICulture = CultureInfo.CurrentCulture
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2)
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.Run(New LoginForm(New Database()))
    End Sub
End Module
