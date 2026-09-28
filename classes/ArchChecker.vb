Imports System.Runtime.InteropServices
Imports System.Diagnostics

Public Class ArchChecker

  ' DllImport para CreateProcess
  <DllImport("kernel32.dll", SetLastError:=True, CharSet:=CharSet.Auto, CallingConvention:=CallingConvention.StdCall)>
  Private Shared Function CreateProcess(
      ByVal lpApplicationName As String,
      ByVal lpCommandLine As String,
      ByVal lpProcessAttributes As IntPtr,
      ByVal lpThreadAttributes As IntPtr,
      ByVal bInheritHandles As Boolean,
      ByVal dwCreationFlags As Integer,
      ByVal lpEnvironment As IntPtr,
      ByVal lpCurrentDirectory As String,
      ByRef lpStartupInfo As STARTUPINFO,
      ByRef lpProcessInformation As PROCESS_INFORMATION) As Boolean
  End Function

  ' DllImport para OpenProcess
  <DllImport("kernel32.dll", SetLastError:=True)>
  Private Shared Function OpenProcess(ByVal dwDesiredAccess As Integer, ByVal bInheritHandle As Boolean, ByVal dwProcessId As Integer) As IntPtr
  End Function

  ' DllImport para CloseHandle
  <DllImport("kernel32.dll", SetLastError:=True)>
  Private Shared Function CloseHandle(ByVal hObject As IntPtr) As Boolean
  End Function

  ' DllImport para IsWow64Process
  <DllImport("kernel32.dll", SetLastError:=True)>
  Private Shared Function IsWow64Process(ByVal hProcess As IntPtr, ByRef lpSystemInfo As Boolean) As Boolean
  End Function

  ' DllImport para TerminateProcess
  <DllImport("kernel32.dll", SetLastError:=True)>
  Private Shared Function TerminateProcess(ByVal hProcess As IntPtr, ByVal uExitCode As Integer) As Boolean
  End Function

  ' Constantes para CreateProcess
  Private Const CREATE_NO_WINDOW As Integer = &H8000000
  Private Const PROCESS_QUERY_INFORMATION As Integer = &H400
  Private Const PROCESS_TERMINATE As Integer = &H1

  ' Estruturas para CreateProcess
  <StructLayout(LayoutKind.Sequential)>
  Public Structure STARTUPINFO
    Public cb As Integer
    Public lpReserved As String
    Public lpDesktop As String
    Public lpTitle As String
    Public dwX As Integer
    Public dwY As Integer
    Public dwXSize As Integer
    Public dwYSize As Integer
    Public dwXCountChars As Integer
    Public dwYCountChars As Integer
    Public dwFillAttribute As Integer
    Public dwFlags As Integer
    Public wShowWindow As Short
    Public cbReserved2 As Short
    Public lpReserved2 As IntPtr
    Public hStdInput As IntPtr
    Public hStdOutput As IntPtr
    Public hStdError As IntPtr
  End Structure

  <StructLayout(LayoutKind.Sequential)>
  Public Structure PROCESS_INFORMATION
    Public hProcess As IntPtr
    Public hThread As IntPtr
    Public dwProcessId As Integer
    Public dwThreadId As Integer
  End Structure

  ''' <summary>
  ''' This method starts up an executable and as soon as possible infers its architecture between x64 and x86 with the same criteria as Windows Task Manager. Then, it immediately closes the process
  ''' </summary>
  ''' <param name="exePath">Complete path to the executable</param>
  ''' <returns>String containing "x86" or "x64"</returns>
  Public Shared Function GetArch(exePath As String) As String
    Dim si As STARTUPINFO = New STARTUPINFO()
    Dim pi As PROCESS_INFORMATION = New PROCESS_INFORMATION()

    si.cb = Marshal.SizeOf(si)

    ' Create the process without a window
    Dim createSuccess As Boolean = CreateProcess(exePath, Nothing, IntPtr.Zero, IntPtr.Zero, False, CREATE_NO_WINDOW, IntPtr.Zero, Nothing, si, pi)
    If Not createSuccess Then
      Throw New Exception($"Error creating process {exePath}. Error code: {Marshal.GetLastWin32Error()}")
    End If

    Try
      ' Wait briefly to allow the process to start
      System.Threading.Thread.Sleep(100)

      ' Open the process with query information and terminate permissions
      Dim hProcess As IntPtr = OpenProcess(PROCESS_QUERY_INFORMATION Or PROCESS_TERMINATE, False, pi.dwProcessId)
      If hProcess = IntPtr.Zero Then
        Throw New Exception($"Error opening process {pi.dwProcessId}. Error code: {Marshal.GetLastWin32Error()}")
      End If

      Try
        Dim isWow64 As Boolean
        If IsWow64Process(hProcess, isWow64) Then
          If isWow64 Then
            Return "x86"
          Else
            Return "x64"
          End If
        Else
          Throw New Exception($"Error determining architecture for process {exePath}. Error code: {Marshal.GetLastWin32Error()}")
        End If
      Finally
        ' Close the process handle
        CloseHandle(hProcess)
      End Try
    Finally
      ' Terminate the process
      If Not TerminateProcess(pi.hProcess, 0) Then
        Throw New Exception($"Error terminating process {exePath}. Error code: {Marshal.GetLastWin32Error()}")
      End If
      ' Close the process and thread handles
      CloseHandle(pi.hProcess)
      CloseHandle(pi.hThread)
    End Try
  End Function

End Class