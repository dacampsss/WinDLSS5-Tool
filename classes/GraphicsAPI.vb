

Public Class GraphicsAPI
  Public ReadOnly Property Id As UInteger
  Private Property Name As String

  Public Sub New(id As UInteger)
    ' Initialize the GraphicsAPI class
    DBHelper.SetWorkingTable("GraphicsAPI")

    Try
      _setName(DBHelper.GetField_str("name", id))
      Me.Id = id

    Catch ex As Exception
      MsgBox(ex.Message, MsgBoxStyle.Critical, "Erro")
    End Try
  End Sub

  Private Sub _setName(name As String)
    Me.Name = name
  End Sub


End Class
