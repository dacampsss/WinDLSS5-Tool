Public Class Method
  Public ReadOnly Property Id As Byte
  Private Property Name As String
  Private Property Author As String
  Private Property Description As String
  Private Property Homepage As String
  Private Property License As String
  Private Property CreationDate As Date
  Private Property LastUpdated As Date

  Private Shared ReadOnly Db As New DBHelper("Method")

  Public Sub New(id As Byte)
    ' Initialize the Method class

    Try
      _setName(Db.GetField_str("name", id))
      _setAuthor(Db.GetField_str("author", id))
      _setDescription(Db.GetField_str("description", id))
      _setHomepage(Db.GetField_str("homepage", id))
      _setLicense(Db.GetField_str("license", id))
      _setCreationDate(Date.Parse(Db.GetField_str("creation_date", id)))
      _setLastUpdated(Date.Parse(Db.GetField_str("last_updated", id)))
      Me.Id = id
    Catch ex As Exception
      MsgBox(ex.Message, MsgBoxStyle.Critical, "Erro")
    End Try
  End Sub

  ' --- SIMPLE GETTERS AND SETTERS ---

  Private Sub _setName(name As String)
    Me.Name = name
  End Sub

  Private Sub _setAuthor(author As String)
    Me.Author = author
  End Sub

  Private Sub _setDescription(description As String)
    Me.Description = description
  End Sub

  Private Sub _setHomepage(homepage As String)
    Me.Homepage = homepage
  End Sub

  Private Sub _setLicense(license As String)
    Me.License = license
  End Sub

  Private Sub _setCreationDate(creationDate As Date)
    Me.CreationDate = creationDate
  End Sub

  Private Sub _setLastUpdated(lastUpdated As Date)
    Me.LastUpdated = lastUpdated
  End Sub
End Class
