

Public Class GraphicsAPI
  Public ReadOnly Property Id As Byte
  Public ReadOnly Property Name As String
  Private Shared ReadOnly Db As New DBHelper("GraphicsAPI")

  Public Sub New(id As Byte)
    ' Initialize the GraphicsAPI class

    Try
      Me.Name = Db.GetField_str("name", id)
      Me.Id = id

    Catch ex As Exception
      MsgBox(ex.Message, MsgBoxStyle.Critical, "Erro")
    End Try
  End Sub

  Public Function GetCompatibleMethods() As List(Of Method)
    Dim id = Me.Id
  End Function

  Shared Function GetAll() As List(Of GraphicsAPI)
    Dim graphicsAPIs As New List(Of GraphicsAPI)
    Dim rows As List(Of Dictionary(Of String, String)) = Db.GetRows()

    For Each row In rows
      Console.WriteLine(row)
      Dim id As Byte = CByte(row("id"))
      graphicsAPIs.Add(New GraphicsAPI(id))
    Next

    Return graphicsAPIs
  End Function
End Class
