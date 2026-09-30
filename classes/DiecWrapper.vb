Imports System.Diagnostics
Imports Newtonsoft.Json

Public Class DiecWrapper
  ' Property to hold the path to the executable.
  Public Property ExecutablePath As String

  ' Constructor to initialize the ExecutablePath.
  Public Sub New(executablePath As String)
    ' Normalize the file path by replacing all newlines with spaces and surrounding it with quotes.
    Me.ExecutablePath = String.Format("""{0}""", executablePath.Replace(Environment.NewLine, " "))
  End Sub

  ' Define a method to check the API of the given executable using the diec tool.
  Public Function CheckAPI() As String
    ' Construct the full path to the diec tool.
    Dim diecPath As String = System.IO.Path.Combine(Application.StartupPath, "tools\diec\diec.exe")

    ' Create a new process to run the diec tool.
    Dim process As New Process()
    process.StartInfo.FileName = diecPath
    process.StartInfo.Arguments = Me.ExecutablePath
    process.StartInfo.UseShellExecute = False
    process.StartInfo.RedirectStandardOutput = True
    process.StartInfo.CreateNoWindow = True

    ' Start the process and capture the output.
    process.Start()
    Dim output As String = process.StandardOutput.ReadToEnd()
    process.WaitForExit()

    ' Parse the output to determine the API category.
    If output.Contains("Vulkan") Or output.Contains("OpenGL") Then
      ' Check if Vulkan or OpenGL is used, but prefer DirectX if also found.
      If output.Contains("Direct3D") Then
        ' DirectX is used, parse the DirectX version.
        Return ParseDirectXVersion(output)
      Else
        ' Vulkan or OpenGL is used, no DirectX.
        Return "Vulkan" ' or "OpenGL" depending on the specific output.
      End If
    Else
      ' Check for DirectX versions.
      If output.Contains("DirectDraw") Then
        ' DirectDraw is used, check for DX9 or higher.
        If output.Contains("Direct3D(9)") Or output.Contains("Direct3D(10)") Or output.Contains("Direct3D(11)") Or output.Contains("Direct3D(12)") Then
          Return ParseDirectXVersion(output)
        Else
          Return "DX3-8"
        End If
      ElseIf output.Contains("Direct3D") Then
        ' DirectX is used, parse the DirectX version.
        Return ParseDirectXVersion(output)
      Else
        ' No known API detected.
        Return "Unknown"
      End If
    End If
  End Function

  ' Define a helper method to parse the DirectX version from the output.
  Private Function ParseDirectXVersion(output As String) As String
    ' Look for Direct3D version in the output.
    Dim dxVersions As New List(Of String) From {"Direct3D(12)", "Direct3D(11)", "Direct3D(10)", "Direct3D(9)"}
    For Each dxVersion In dxVersions
      If output.Contains(dxVersion) Then
        Return dxVersion.Replace("Direct3D(", "DX").Replace(")", "")
      End If
    Next
    Return "Unknown DirectX version"
  End Function

  ' Define a method to check the architecture of the given executable using the diec tool.
  Public Function CheckArch() As String
    ' Construct the full path to the diec tool.
    Dim diecPath As String = System.IO.Path.Combine(Application.StartupPath, "tools\diec\diec.exe")

    ' Create a new process to run the diec tool with the "-i" argument.
    Dim process As New Process()
    process.StartInfo.FileName = diecPath
    process.StartInfo.Arguments = Me.ExecutablePath & " -i"
    process.StartInfo.UseShellExecute = False
    process.StartInfo.RedirectStandardOutput = True
    process.StartInfo.CreateNoWindow = True

    ' Start the process and capture the output.
    process.Start()
    Dim output As String = process.StandardOutput.ReadToEnd()
    process.WaitForExit()

    ' Parse the output to determine the architecture.
    If output.Contains("Mode: 32-bit") Then
      Return "x86"
    ElseIf output.Contains("Mode: 64-bit") Then
      Return "x64"
    Else
      Return "Unknown architecture"
    End If
  End Function
End Class