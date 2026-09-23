Imports System.Data.SQLite

''' <summary>
''' Handles SQLite database operations and connections.
''' </summary>
Public Class DBHelper
  Private ReadOnly _connectionString As String
  Private ReadOnly _workingTable As String

  ''' <summary>
  ''' Initializes a new instance of the DBHelper class with the database file path.
  ''' </summary>
  ''' <param name="_workingTable">The name of the table to work with.</param>
  Public Sub New(_workingTable As String)
    Me._connectionString = $"Data Source=database.sqlite3;Version=3;"
    Me._workingTable = _workingTable
  End Sub

  ' --- DB QUERIES ---

  ''' <summary>
  ''' Retrieves a field value from the working table by its unique ID.
  ''' </summary>
  ''' <param name="id">The unique ID to search for.</param>
  ''' <param name="fieldName">The name of the field to retrieve.</param>
  ''' <returns>The field value (String) if found, otherwise Nothing.</returns>
  Public Function GetField_str(fieldName As String, id As Integer) As String
    If _workingTable.Count = 0 Then
      Console.WriteLine("Working table is not set.")
      Return Nothing
    End If

    Dim foundName As String = Nothing
    Dim query As String = $"SELECT {fieldName} FROM {_workingTable} WHERE id = @Id LIMIT 1;"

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

  ''' <summary>
  ''' Retrieves a field value from the working table by its unique ID.
  ''' </summary>
  ''' <param name="id">The unique ID to search for.</param>
  ''' <param name="fieldName">The name of the field to retrieve.</param>
  ''' <returns>The field value (Integer) if found, otherwise Nothing.</returns>
  Public Function GetField_int(fieldName As String, id As Integer) As Integer
    If _workingTable.Count = 0 Then
      Console.WriteLine("Working table is not set.")
      Return Nothing
    End If
    Dim foundValue As Integer = Nothing
    Dim query As String = $"SELECT {fieldName} FROM {_workingTable} WHERE id = @Id LIMIT 1;"
    Using connection As New SQLiteConnection(_connectionString)
      Try
        connection.Open()
        Using command As New SQLiteCommand(query, connection)
          command.Parameters.AddWithValue("@Id", id)
          Using reader As SQLiteDataReader = command.ExecuteReader()
            If reader.Read() Then
              foundValue = Convert.ToInt32(reader(fieldName))
            End If
          End Using
        End Using
      Catch ex As SQLiteException
        Console.WriteLine("Database Error: " & ex.Message)
      Catch ex As Exception
        Console.WriteLine("General Error: " & ex.Message)
      End Try
    End Using
    Return foundValue
  End Function

  Public Function GetRows(Optional conditions As Dictionary(Of String, String) = Nothing) As List(Of Dictionary(Of String, String))
    Dim rows As New List(Of Dictionary(Of String, String))
    Dim query As String = $"SELECT * FROM {_workingTable}"

    If conditions IsNot Nothing AndAlso conditions.Count > 0 Then
      query &= " WHERE "
      Dim first As Boolean = True
      For Each kvp In conditions
        If Not first Then query &= " AND "
        query &= $"{kvp.Key} = @_{kvp.Key}"
        first = False
      Next
    End If

    Using connection As New SQLiteConnection(_connectionString)
      Try
        connection.Open()
        Using command As New SQLiteCommand(query, connection)
          If conditions IsNot Nothing Then
            For Each kvp In conditions
              command.Parameters.AddWithValue($"@_{kvp.Key}", kvp.Value)
            Next
          End If

          Using reader As SQLiteDataReader = command.ExecuteReader()
            While reader.Read()
              Dim row As New Dictionary(Of String, String)
              For i As Integer = 0 To reader.FieldCount - 1
                row(reader.GetName(i)) = reader.GetValue(i).ToString()
              Next
              rows.Add(row)
            End While
          End Using
        End Using
      Catch ex As SQLiteException
        Console.WriteLine("Database Error: " & ex.Message)
      Catch ex As Exception
        Console.WriteLine("General Error: " & ex.Message)
      End Try
    End Using

    Return rows
  End Function
End Class