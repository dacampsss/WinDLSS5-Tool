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
End Class
