Imports System.Data.SQLite

''' <summary>
''' Handles SQLite database operations and connections.
''' </summary>
Public Class DBHelper
  Private Shared ReadOnly _connectionString As String
  Private Shared Property WorkingTable As String

  ''' <summary>
  ''' Initializes a new instance of the DBHelper class with the database file path.
  ''' </summary>
  Shared Sub New()
    _connectionString = $"Data Source=database.sqlite3;Version=3;"
  End Sub

  ' --- SIMPLE GETTERS AND SETTERS ---
  Shared Sub SetWorkingTable(tableName As String)
    WorkingTable = tableName
  End Sub

  Shared Function GetWorkingTable() As String
    Return WorkingTable
  End Function

  ' --- DB QUERIES ---

  ''' <summary>
  ''' Retrieves a field value from the working table by its unique ID.
  ''' </summary>
  ''' <param name="id">The unique ID to search for.</param>
  ''' <param name="fieldName">The name of the field to retrieve.</param>
  ''' <returns>The field value (String) if found, otherwise Nothing.</returns>
  Shared Function GetField_str(fieldName As String, id As Integer) As String
    If WorkingTable.Count = 0 Then
      Console.WriteLine("Working table is not set.")
      Return Nothing
    End If

    Dim foundName As String = Nothing
    Dim query As String = $"SELECT {fieldName} FROM {WorkingTable} WHERE id = @Id LIMIT 1;"

    Using connection As New SQLiteConnection(_connectionString)
      Try
        connection.Open()

        Using command As New SQLiteCommand(query, connection)
          command.Parameters.AddWithValue("@Id", id)

          Using reader As SQLiteDataReader = command.ExecuteReader()
            If reader.Read() Then
              foundName = reader(fieldName).ToString()
            End If
          End Using
        End Using

      Catch ex As SQLiteException
        Console.WriteLine("Database Error: " & ex.Message)
      Catch ex As Exception
        Console.WriteLine("General Error: " & ex.Message)
      End Try
    End Using

    Return foundName
  End Function

End Class