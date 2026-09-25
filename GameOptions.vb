Imports System.IO
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class GameOptions
  Private Property EditingMode As Boolean = False

  Private ReadOnly FormFields As New List(Of Control) From {
    TargetField, PathField, NameField, ArchField, APIField, DLSSField, DgVoodooField, ModdingField, ModdingVersionField
  }

  ' VALIDATION
  Private Function HasExes(path As String) As Boolean
    Dim exeFiles As String() = Directory.GetFiles(path, "*.exe", SearchOption.TopDirectoryOnly)
    Return exeFiles.Length > 0
  End Function

  ' WINDOW EVENTS
  Private Sub GameOptions_Load(sender As Object, e As EventArgs) Handles Me.Load
    LocaleHelper.LoadLocale(Me)
  End Sub

  Private Sub GameOptions_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
    GameDataGroup.Width = Me.Width - 44
    ModdingDataGroup.Width = Me.Width - 44
  End Sub

  ' COMPONENT EVENTS
  Private Sub PathBtn_Click(sender As Object, e As EventArgs) Handles PathBtn.Click
    If GameFolderBrowser.ShowDialog() = DialogResult.OK Then
      If HasExes(GameFolderBrowser.SelectedPath) Then
        PathField.Text = GameFolderBrowser.SelectedPath


      Else
        MsgBox("Nenhum executável foi encontrado na pasta. É necessário escolher a pasta contendo o executável do processo principal do jogo.", MsgBoxStyle.Exclamation, "Erro: Pasta Inválida")
      End If
    End If
  End Sub

  Private Sub CloseBtn_Click(sender As Object, e As EventArgs) Handles BottomBtn3.Click
    Me.Close()
  End Sub

  Private Sub ChangeIconBtn_Click(sender As Object, e As EventArgs) Handles ChangeIconBtn.Click
    GameIconBrowser.ShowDialog()
  End Sub

  Private Sub BottomBtn1_Click(sender As Object, e As EventArgs) Handles BottomBtn1.Click

  End Sub

End Class