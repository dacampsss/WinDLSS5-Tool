Imports System.IO
Imports Newtonsoft.Json

Public Class JsonHelper
  ''' <summary>
  ''' Converts a JSON object to native Dictionary type
  ''' </summary>
  ''' <param name="jsonPath">Path to a valid JSON file</param>
  ''' <returns>A dictionary containing the JSON data</returns>
  Shared Function JsonToDictionary(jsonPath As String) As Dictionary(Of String, Object)
    Dim jsonText As String = File.ReadAllText(jsonPath)

    Return JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(jsonText)
  End Function
End Class
