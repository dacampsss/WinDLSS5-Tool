Imports System.Diagnostics
Imports Newtonsoft.Json.Linq

Class GPUDetect

  Private Shared Sub StoreSetting(gpuType As Short)
    My.Settings.GPUType = gpuType
  End Sub

  ''' <summary>
  ''' Determines the GPU type based on a predefined dictionary of GPU categories, according to the level of support and performance hit for DLSS5 mods. Optionally stores the determined GPU category.
  ''' </summary>
  ''' <param name="_storeSetting">Indicates whether to store the determined GPU category. Default is True.</param>
  ''' <returns>The determined GPU category as a UShort. 1 is Nvidia Blackwell; 2 is Nvidia RTX 3000/4000; 3 is Other Nvidia; 4 is AMD RX 9000/7000; 5 is Other AMD; 0 is Other; -1 is reserved for advanced setting</returns>
  Shared Function GPUType(Optional _storeSetting As Boolean = True) As Short
    Dim categories As Dictionary(Of String, Short) = New Dictionary(Of String, Short) From {
        {"RTX 50", 1},
        {"RTX 30", 2},
        {"RTX 40", 2},
        {"Nvidia", 3},
        {"RX 90", 4},
        {"RX 7", 4},
        {"AMD", 5}
    }

    Dim gpuList As List(Of String) = GPUNames()
    Dim gpuCategory As Short
    Dim gpuName

    If gpuList.Count > 1 Then
      ' Create an array for multiple GPUs, handle later
      ' For now, just get the first GPU name
      gpuName = GPUNames(0)
    Else
      gpuName = GPUNames(0)
    End If

    For Each kvp In categories
      If gpuName.Contains(kvp.Key) Then
        gpuCategory = kvp.Value
        Exit For
      End If
    Next

    If _storeSetting = True Then
      StoreSetting(gpuCategory)
    End If

    Return gpuCategory
  End Function

  Shared Function GPUNames() As List(Of String)
    ' Run command to get GPU information
    Dim process As New Process()
    process.StartInfo.FileName = "wmic"
    process.StartInfo.Arguments = "path Win32_VideoController get Name"
    process.StartInfo.RedirectStandardOutput = True
    process.StartInfo.UseShellExecute = False
    process.StartInfo.CreateNoWindow = True
    process.Start()

    Dim output As String = process.StandardOutput.ReadToEnd()
    process.WaitForExit()

    ' Parse the output to get GPU name
    Dim gpuList As List(Of String) = New List(Of String)()
    Dim lines As String() = output.Split(New String() {Environment.NewLine}, StringSplitOptions.RemoveEmptyEntries)
    For Each line In lines
      If Not line.Contains("SudoMaker") AndAlso Not line.Contains("Sunshine") AndAlso Not line.Contains("Virtual Display") AndAlso line.Length > 4 AndAlso Not line.Contains("Name") Then
        gpuList.Add(line)
        Console.WriteLine($"linha é {line}")
      End If
    Next
    Return gpuList
  End Function
End Class