Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.Threading.Tasks

Public Class Form1

  ' CUSTOM HOOKS

  ''' <summary>
  ''' Applies custom localization fixes for specific components that are not automatically handled by the LocaleHelper.
  ''' </summary>
  Private Sub LocaleFixes()
    Dim formStrings = LocaleHelper.CurrentLocale("Form1")

    ' -- WARNING MOD RISKS LOCALIZATION
    If LocaleHelper.CurrentLocale.ContainsKey("OokiiDialogs") Then
      Dim dlgStrings = LocaleHelper.CurrentLocale("OokiiDialogs")

      WarningModRisks.Content = dlgStrings("WarningModRisks")
      WarningModRisksBtn1.Text = dlgStrings("WarningModRisksBtn1")
      WarningModRisksBtn2.Text = dlgStrings("WarningModRisksBtn2")
      WarningModRisks.MainInstruction = dlgStrings("WarningModRisksInstruction")
    End If

    ' -- MAIN TABLE
    ColumnHeader1.Text = formStrings("ColumnHeader1")
  End Sub

  ' WINDOW EVENTS

  Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    ' Para testar Espanhol (Espanha)
    Globalization.CultureInfo.CurrentUICulture = New Globalization.CultureInfo("es-ES")

    LocaleHelper.LoadLocale(Me)
    LocaleFixes()

    If My.Settings.ReminderModRisks = True Then
      WarningModRisks.ShowDialog()
    End If

    'Console.WriteLine($"GPU type is {CStr(GPUDetect.GPUType)}")
    'Console.WriteLine($"GPU name is {GPUDetect.GPUName()}")

    Dim vulkanteste As New VulkanGames
    Dim teste = VulkanGames.IsVulkanGame("Red Dead Redemption 2")
    Console.WriteLine($"a1 {teste}")
  End Sub

  ' COMPONENT EVENTS

  Private Sub AddBtn_Click(sender As Object, e As EventArgs) Handles AddBtn.Click
    AddGameDialog.ShowDialog()
  End Sub

  Private Sub ScanBtn_Click(sender As Object, e As EventArgs) Handles ScanBtn.Click
    ScanningGames.ShowDialog()
  End Sub

  Private Sub GameSettingsBtn_Click(sender As Object, e As EventArgs) Handles GameSettingsBtn.Click
    GameOptions.Show()
  End Sub

  Private Sub WarningModRisks_ButtonClicked(sender As Object, e As Ookii.Dialogs.WinForms.TaskDialogItemClickedEventArgs) Handles WarningModRisks.ButtonClicked
    If e.Item Is WarningModRisksBtn2 Then
      My.Settings.ReminderModRisks = False
    End If
  End Sub
End Class
