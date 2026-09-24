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
End Class
