Public Class Method
  Public ReadOnly Property Id As UInteger
  Private Property Name As String
  Private Property Author As String
  Private Property Description As String
  Private Property Homepage As String
  Private Property License As String
  Private Property CreationDate As Date
  Private Property LastUpdated As Date

  Public Sub New(id As UInteger)
    ' Initialize the Method class

    DBHelper.SetWorkingTable("Method")

    Try
      _setName(DBHelper.GetField_str("name", id))
      _setAuthor(DBHelper.GetField_str("author", id))
      _setDescription(DBHelper.GetField_str("description", id))
      _setHomepage(DBHelper.GetField_str("homepage", id))
      _setLicense(DBHelper.GetField_str("license", id))
      _setCreationDate(Date.Parse(DBHelper.GetField_str("creation_date", id)))
      _setLastUpdated(Date.Parse(DBHelper.GetField_str("last_updated", id)))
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
