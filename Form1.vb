Imports System.Data.SQLite

Public Class Form1

  Private Sub AddBtn_Click(sender As Object, e As EventArgs) Handles AddBtn.Click
    AddGameDialog.ShowDialog()
  End Sub

  Private Sub ScanBtn_Click(sender As Object, e As EventArgs) Handles ScanBtn.Click
    ScanningGames.ShowDialog()
  End Sub

  Private Sub GameSettingsBtn_Click(sender As Object, e As EventArgs) Handles GameSettingsBtn.Click
    GameOptions.Show()
  End Sub

  Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    ' Para testar Espanhol (Espanha)
    Globalization.CultureInfo.CurrentUICulture = New Globalization.CultureInfo("es-ES")

    LocaleHelper.LoadLocale(Me)

    If My.Settings.ReminderModRisks = True Then
      WarningModRisks.Show()
    End If
  End Sub

  Private Sub WarningModRisks_ButtonClicked(sender As Object, e As Ookii.Dialogs.WinForms.TaskDialogItemClickedEventArgs) Handles WarningModRisks.ButtonClicked
    If e.Item Is WarningModRisksBtn2 Then
      My.Settings.ReminderModRisks = False
    End If
  End Sub

  Private Sub WarningModRisks_Created(sender As Object, e As EventArgs) Handles WarningModRisks.Created
    LocaleHelper.LoadLocale(Me)
  End Sub
End Class
