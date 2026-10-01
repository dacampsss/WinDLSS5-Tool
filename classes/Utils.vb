Imports System.Net.Http
Imports Newtonsoft.Json.Linq

Public Class Utils

  ''' <summary>
  ''' Executes a PowerShell command or script and returns the output
  ''' </summary>
  ''' <param name="script">Command or script to execute</param>
  ''' <returns>Output of the PowerShell command</returns>
  Shared Function PowershellOutput(script As String) As String
    Dim startInfo As New ProcessStartInfo()
    startInfo.FileName = "powershell.exe"
    startInfo.Arguments = $"-NoProfile -ExecutionPolicy Bypass -Command ""{script}"""
    startInfo.RedirectStandardOutput = True
    startInfo.RedirectStandardError = True
    startInfo.UseShellExecute = False
    startInfo.CreateNoWindow = True

    Using process As Process = Process.Start(startInfo)
      ' Read the standard output and standard error streams synchronously
      Dim standardOutput As String = process.StandardOutput.ReadToEnd()
      Dim standardError As String = process.StandardError.ReadToEnd()

      process.WaitForExit()

      If Not String.IsNullOrWhiteSpace(standardError) Then
        Console.WriteLine($"[Error/Warning]: {standardError}")
      End If

      Return standardOutput
    End Using
  End Function

  ''' <summary>
  ''' Recursively retrieves all controls within a given container control, including nested controls.
  ''' </summary>
  ''' <param name="container">Parent container control which may contain nested controls</param>
  ''' <returns>List of all controls within the container</returns>
  Shared Function GetAllControls(container As Control) As List(Of Control)
    Dim allControls As New List(Of Control)()

    For Each child As Control In container.Controls
      allControls.Add(child)
      If child.Controls.Count > 0 Then
        allControls.AddRange(GetAllControls(child))
      End If
    Next

    Return allControls
  End Function

  ''' <summary>
  ''' Download a JSON array and return a List object
  ''' </summary>
  ''' <param name="url">URL to the JSON file</param>
  ''' <param name="objName">Key of the object containing an array</param>
  ''' <returns>A list of String containing items of the JSON's Array object</returns>
  Public Shared Async Function JsonHttpToList(url As String, objName As String) As Task(Of List(Of String))
    ' Create a new instance of HttpClient.
    Using client As New HttpClient()
      ' Send a GET request to the specified URL.
      Dim response As HttpResponseMessage = Await client.GetAsync(url)

      ' Ensure the response is successful.
      response.EnsureSuccessStatusCode()

      ' Read the response content as a string.
      Dim jsonContent As String = Await response.Content.ReadAsStringAsync()

      ' Parse the JSON content.
      Dim jsonObject As JObject = JObject.Parse(jsonContent)

      ' Retrieve the "games" array as a List(Of String).
      Dim gamesList As List(Of String) = jsonObject(objName).ToObject(Of List(Of String))()

      ' Return the List(Of String) containing the games.
      Return gamesList
    End Using
  End Function
End Class
