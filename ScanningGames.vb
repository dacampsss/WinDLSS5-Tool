Imports System.IO
Imports System.Text.RegularExpressions
Imports System.Windows.Forms
Imports WinDLSS5_Tool.Utils

Public Class ScanningGames


  Private Sub ScanSteamGames()
    For Each SteamLib As String In GetLocalSteamLibraries()
      Console.WriteLine(SteamLib)
    Next
  End Sub

  ''' <summary>
  ''' Returns a list of strings containing paths to detected Steam libraries on the local machine.
  ''' </summary>
  ''' <returns>List of Steam library paths</returns>
  Private Function GetLocalSteamLibraries() As List(Of String)
    Dim detectedLibraries As New List(Of String)()

    Try
      ' Get all logical drives mounted on the system
      Dim allDrives() As DriveInfo = DriveInfo.GetDrives()

      For Each drive As DriveInfo In allDrives
        ' Filter only for mounted fixed (local hard drives / SSDs) drives that are ready
        If drive.DriveType = DriveType.Fixed AndAlso drive.IsReady Then
          Dim targetFolderPath As String = Path.Combine(drive.RootDirectory.FullName, "SteamLibrary")

          ' Check if the "SteamLibrary" folder exists at the root of the partition
          If Directory.Exists(targetFolderPath) Then
            detectedLibraries.Add(targetFolderPath)
          End If
        End If
      Next
    Catch ex As Exception
      Console.WriteLine($"[Error]: Failed to query drive information: {ex.Message}")
    End Try

    Dim SteamFolder As String = PowershellOutput("Get-ItemProperty -Path 'HKCU:\Software\Valve\Steam' -Name 'SteamPath' | Select-Object -ExpandProperty SteamPath")
    SteamFolder = Regex.Replace(SteamFolder, "\r\n?|\n", "") ' Remove any newline characters from the output

    Dim SteamRootLibrary As String = $"{SteamFolder}/steamapps/common"

    If Directory.Exists(SteamRootLibrary) Then
      detectedLibraries.Add(SteamRootLibrary)
    End If

    Return detectedLibraries
  End Function

  Private Function GetGamesFromSteamLibrary(libraryPath As String) As List(Of String)
    Dim detectedGames As New List(Of String)()


    Return detectedGames
  End Function

  ' --- EVENT FUNCTIONS BELOW ---
  Private Sub ScanningGames_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    Form1.Enabled = False

    ScanSteamGames()
    GraphicsAPI.GetAll()
  End Sub

  ''' <summary>
  ''' Fecha a janela se a tecla ESC for pressionada
  ''' </summary>
  Private Sub ScanningGames_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
    If e.KeyCode = Keys.Escape Then
      Me.Close()
    End If
  End Sub

  Private Sub ScanningGames_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
    Form1.Enabled = True
  End Sub
End Class
