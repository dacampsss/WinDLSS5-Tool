Public Class GameOptions
  Private Sub GameOptions_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
    GameDataGroup.Width = Me.Width - 44
    ModdingDataGroup.Width = Me.Width - 44
  End Sub
End Class