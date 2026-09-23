Imports System.IO

Public Class Game
  Public ReadOnly Property Id As UInteger
  Public Property Name As String
  Public Property Directory As Path
  Public Property TargetExe As String
  Private Property FullPath As Path
  Private Property Arch As String
  Private Property DgVoodooMode As UInteger
  Public Property DLSSDetected As String
  Public Property CurrentDLSS As String
  Private Property GraphicsAPI As GraphicsAPI
  Private Property CurrentMethod As Integer


End Class
