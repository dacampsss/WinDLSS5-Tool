Imports System.Globalization
Imports System.Linq
Imports System.Text
Imports System.Text.RegularExpressions

Public Class ApproximateSearcher

  ' Property to hold the list of strings
  Public Property SearchList As List(Of String)

  ' Constructor to initialize the SearchList property
  Public Sub New(ByVal initialSearchList As List(Of String))
    SearchList = initialSearchList
  End Sub

  ' Method to perform the approximate search
  Public Function Search(ByVal searchText As String, Optional ByVal tolerance As Integer = 3) As String
    ' Normalize the search text by removing accents and converting to lower case
    Dim normalizedSearchText As String = RemoveAccents(searchText.ToLower())

    ' Variable to store the closest match and its distance
    Dim closestMatch As String = Nothing
    Dim closestDistance As Integer = Integer.MaxValue

    ' Iterate through each item in the SearchList property
    For Each item As String In SearchList
      ' Normalize the item by removing accents and converting to lower case
      Dim normalizedItem As String = RemoveAccents(item.ToLower())

      ' Remove unwanted symbols from the normalized item and search text
      Dim cleanedItem As String = Regex.Replace(normalizedItem, "[,;:]", "")
      Dim cleanedSearchText As String = Regex.Replace(normalizedSearchText, "[,;:]", "")

      ' Calculate the Levenshtein distance between the cleaned item and search text
      Dim distance As Integer = LevenshteinDistance(cleanedItem, cleanedSearchText)

      ' Check if the distance is within the tolerance and closer than the current closest match
      If distance <= tolerance AndAlso distance < closestDistance Then
        closestMatch = item
        closestDistance = distance
      End If
    Next

    ' Return the closest match or Nothing if no match is found
    Return closestMatch
  End Function

  ' Helper function to remove accents
  Private Function RemoveAccents(ByVal input As String) As String
    Dim normalizedString As String = input.Normalize(NormalizationForm.FormKD)
    Dim stringBuilder As New System.Text.StringBuilder()
    Dim enumerator As TextElementEnumerator = System.Globalization.StringInfo.GetTextElementEnumerator(normalizedString)

    While enumerator.MoveNext()
      Dim currentChar As String = enumerator.Current
      Dim charValue As Char = currentChar.Chars(0)
      Dim UnicodeCategory As UnicodeCategory = Char.GetUnicodeCategory(charValue)

      ' Add only the characters without accents to the StringBuilder
      If UnicodeCategory <> UnicodeCategory.NonSpacingMark Then
        stringBuilder.Append(currentChar)
      End If
    End While

    ' Return the resulting string without accents
    Return stringBuilder.ToString()
  End Function

  ' Function to calculate Levenshtein distance
  Private Function LevenshteinDistance(ByVal s As String, ByVal t As String) As Integer
    If String.IsNullOrEmpty(s) Then
      Return If(String.IsNullOrEmpty(t), 0, t.Length)
    End If

    If String.IsNullOrEmpty(t) Then
      Return s.Length
    End If

    Dim d(s.Length, t.Length) As Integer

    For i As Integer = 0 To s.Length - 1
      d(i, 0) = i
    Next

    For j As Integer = 0 To t.Length - 1
      d(0, j) = j
    Next

    For i As Integer = 1 To s.Length - 1
      For j As Integer = 1 To t.Length - 1
        d(i, j) = Math.Min(d(i - 1, j) + 1, Math.Min(d(i, j - 1) + 1, d(i - 1, j - 1) + If(s(i) = t(j), 0, 1)))
      Next
    Next

    Return d(s.Length - 1, t.Length - 1)
  End Function

End Class