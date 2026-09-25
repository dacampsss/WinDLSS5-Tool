Imports Newtonsoft.Json.Linq

Public Class LocaleHelper
  Shared Property CurrentLocale As Dictionary(Of String, Object)

  ''' <summary>
  ''' Loads the locale data from a JSON file based on the user's settings or system locale, and applies it to the controls of the given root control. If no matching file is found, it defaults to English ("en").
  ''' </summary>
  ''' <param name="root">The root control to which the locale data will be applied, and also its children</param>
  Public Shared Sub LoadLocale(root As Control)
    Dim localeFolder As String = IO.Path.Combine(Application.StartupPath, "locale")
    Dim localeData As Dictionary(Of String, Object)

    ' --- Trecho que define o locale adequado ---
    If My.Settings.Locale.Length = 0 Then
      ' Load the best matching locale file from the locale folder
      Dim userLocale As String = Globalization.CultureInfo.CurrentUICulture.Name.ToLowerInvariant()
      Console.Write(userLocale)

      Dim localeFile As String =
        IO.Directory.GetFiles(localeFolder, "*.json") _
        .Select(Function(f) IO.Path.GetFileNameWithoutExtension(f).ToLowerInvariant()) _
        .FirstOrDefault(Function(name) name = userLocale)

      If String.IsNullOrWhiteSpace(localeFile) Then
        localeFile = "en"
      End If

      My.Settings.Locale = localeFile
      Dim localePath As String = IO.Path.Combine(localeFolder, localeFile & ".json")
      localeData = JsonHelper.JsonToDictionary(localePath)
    Else
      Dim localePath As String = IO.Path.Combine(localeFolder, My.Settings.Locale & ".json")
      Console.Write(localePath)
      localeData = JsonHelper.JsonToDictionary(localePath)
    End If
    ' --- Trecho que recorta o segmento adequado do json para o formulário designado ---
    If localeData.ContainsKey(root.Name) Then
      Dim formSpecificData = Newtonsoft.Json.JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(localeData(root.Name).ToString())

      ApplyLocale(root, formSpecificData)
    Else
      Console.WriteLine("Avisos: Não foram encontradas traduções para " & root.Name)
    End If

    CurrentLocale = localeData
    'ApplyLocale(root, localeData)
  End Sub

  Private Shared Sub OokiiLocalize()

  End Sub

  ''' <summary>
  ''' Internal method to this class, that treats the locale data as a dictionary and applies it to the controls of a given root control, recursively
  ''' </summary>
  ''' <param name="root">The parent control which localization will be applied to</param>
  ''' <param name="localeData">Dictionary which keys are component names and values are the localized strings</param>
  Private Shared Sub ApplyLocale(root As Control, localeData As Dictionary(Of String, Object))
    LocalizeControl(root, localeData)
  End Sub

  ''' <summary>
  ''' Sets the Text property of controls recursively based on the provided dictionary of values. If a value is a nested dictionary, it will recursively set the texts for child controls.
  ''' </summary>
  ''' <param name="parent"></param>
  ''' <param name="values"></param>
  Private Shared Sub LocalizeControl(parent As Control, values As Dictionary(Of String, Object))
    For Each kvp In values
      Dim key As String = kvp.Key
      Dim valueText As String = If(kvp.Value Is Nothing, "", kvp.Value.ToString())

      If key.Contains("."c) Then
        Dim parts() As String = key.Split("."c)
        Dim controlName As String = parts(0)
        Dim propertyName As String = parts(1)

        Dim ctrl As Control = FindControlRecursive(parent, controlName)

        If ctrl IsNot Nothing Then
          Select Case propertyName.ToLowerInvariant()
            Case "maininstruction"
              Dim dlg As Object = ctrl
              Dim prop = dlg.GetType().GetProperty("MainInstruction")
              If prop IsNot Nothing Then prop.SetValue(dlg, valueText, Nothing)

            Case "content"
              Dim dlg As Object = ctrl
              Dim prop = dlg.GetType().GetProperty("Content")
              If prop IsNot Nothing Then prop.SetValue(dlg, valueText, Nothing)
          End Select
        End If
      Else
        Dim ctrl As Control = FindControlRecursive(parent, key)

        If ctrl IsNot Nothing Then
          ctrl.Text = valueText
        End If
      End If
    Next
  End Sub

  ''' <summary>
  ''' Returns the childest control recursively, given a parent control and the name of the child control to find
  ''' </summary>
  ''' <param name="parent">The parent control to search within</param>
  ''' <param name="name">The name of the child control to find</param>
  ''' <returns>The found control, or Nothing if not found</returns>
  Private Shared Function FindControlRecursive(parent As Control, name As String) As Control
    For Each c As Control In parent.Controls
      If c.Name = name Then Return c

      Dim child As Control = FindControlRecursive(c, name)
      If child IsNot Nothing Then Return child
    Next

    Return Nothing
  End Function
End Class
