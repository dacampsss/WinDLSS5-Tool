Imports System.Net.Http
Imports System.Threading.Tasks
Imports Newtonsoft.Json.Linq
Imports WinDLSS5_Tool.Utils

Public Class VulkanGames
  Const ListURL As String = "https://pastebin.com/raw/vA2KCFeg"

  ' Shared function to check if a game is in the Vulkan games list.
  Public Shared Function IsVulkanGame(gameName As String) As Boolean
    ' Create a new instance of ApproximateSearcher with the Vulkan games list.
    Dim teste As Task(Of List(Of String)) = GetVulkanGamesList()
    teste.Start()
    teste.Wait()
    Dim testeResult = teste.Result

    Dim searcher As New ApproximateSearcher(testeResult)
    Dim result As String = searcher.Search(gameName)

    ' Return true if a match is found, false otherwise.
    Return Not String.IsNullOrEmpty(result)
  End Function

  ' Method to get the list of Vulkan games.
  Private Shared Async Function GetVulkanGamesList() As Task(Of List(Of String))

    Dim list As List(Of String) = Await JsonHttpToList(ListURL, "games")
    Console.WriteLine($"lista aqui {list}")

    Return list
  End Function
End Class

' Example usage:
Module Module1
  Sub Main()
    Dim gameName As String = "GameA"
    If VulkanGames.IsVulkanGame(gameName) Then
      Console.WriteLine($"{gameName} is a Vulkan game.")
    Else
      Console.WriteLine($"{gameName} is not a Vulkan game.")
    End If
  End Sub
End Module