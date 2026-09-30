Imports System.IO
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar
Imports System.Windows.Forms
Imports Newtonsoft.Json


Public Class GameOptions
  Private Property EditingMode As Boolean = False
  Private Property WindowMode As UInteger = 0 ' Modes of operation: 0 = Default (Existing Game), 1 = New Game

  Private Property FormFields
  Private Property FormState As Dictionary(Of String, String)
  Private Property NewFormState As New Dictionary(Of String, String)

  ' 1. VALIDATION
  Private Function HasExes(path As String) As Boolean
    Dim exeFiles As String() = Directory.GetFiles(path, "*.exe", SearchOption.TopDirectoryOnly)
    Return exeFiles.Length > 0
  End Function

  ' 2. EDITING
  Private Sub EnableEditingMode()
    Me.EditingMode = True
    BottomBtn2.Visible = True
    BottomBtn1.Text = LocaleHelper.CurrentLocale("GameOptions")("hardcoded:ExitEditing")

    FormState = New Dictionary(Of String, String) From {
      {"TargetField", TargetField.Text},
      {"PathField", PathField.Text},
      {"NameField", NameField.Text},
      {"ArchField", ArchField.Text},
      {"APIField", APIField.Text},
      {"DLSSField", DLSSField.Text},
      {"DgVoodooField", DgVoodooField.Text},
      {"ModdingField", ModdingField.Text},
      {"ModdingVersionField", ModdingVersionField.Text}
    }

    Console.WriteLine(FormState("NameField"))

    For Each field In Me.FormFields
      field.Enabled = True
    Next
  End Sub

  Private Sub DisableEditingMode()
    Me.EditingMode = False
    BottomBtn2.Visible = False
    BottomBtn1.Text = LocaleHelper.CurrentLocale("GameOptions")("hardcoded:EnterEditing")

    For Each field In Me.FormFields
      field.Enabled = False
    Next
  End Sub

  ' 2.1. EDITING - VALIDATIONS
  Private Sub RegisterFieldChange(sender As Object, e As EventArgs)
    Dim c As Control = CType(sender, Control)

    NewFormState("saved") = "false"

    NewFormState(c.Name) = c.Text
    Console.WriteLine(NewFormState(c.Name))
  End Sub

  ' 2.2. EDITING - ACCESSORY
  Private Function DidFieldChanged(c As Control) As Boolean
    Dim current = c.Text

    If current = FormState(c.Name) Then
      Return False
    Else
      Return True
    End If
  End Function

  Private Function DidStateChanged() As Boolean
    For Each field In Me.FormFields
      If DidFieldChanged(field) Then
        Return True
      End If
    Next

    Return False
  End Function

  ' 3. CUSTOM HOOKS
  Private Sub LocaleFixes()
    Dim formStrings = LocaleHelper.CurrentLocale("GameOptions")

    ' -- HARD-CODED STRINGS
    Select Case Me.WindowMode
      Case 0
        BottomBtn1.Text = formStrings("hardcoded:EnterEditing")
        'Case 1
        'BottomBtn1.Text = formStrings("hardcoded:AddGame")
    End Select

    ' - TOOLTIPS
    Dim tooltipStrings = formStrings.ToObject(Of Dictionary(Of String, String))()

    For Each tooltipString As KeyValuePair(Of String, String) In tooltipStrings
      If tooltipString.Key.Contains("TooltipIcn") Then
        Dim componentName = tooltipString.Key.Substring(10)
        Dim content = tooltipString.Value
        Dim controlsArray As Control() = Me.Controls.Find(componentName, True)

        If controlsArray.Length > 0 Then
          Dim theControl = controlsArray(0)
          ToolTip1.SetToolTip(theControl, content)
        End If
      End If
    Next
  End Sub

  ' 3.1. FOLDER SELECTOR
  Private Sub OpenFolderSelector(sender As Object, e As EventArgs)
    If GameFolderBrowser.ShowDialog() = DialogResult.OK Then
      If HasExes(GameFolderBrowser.SelectedPath) Then
        PathField.Text = GameFolderBrowser.SelectedPath

        LoadExeFilesToField(GameFolderBrowser.SelectedPath)
      Else
        MsgBox("Nenhum executável foi encontrado na pasta. É necessário escolher a pasta contendo o executável do processo principal do jogo.", MsgBoxStyle.Exclamation, "Erro: Pasta Inválida")
      End If
    End If
  End Sub

  ' Função para carregar os .exe de uma pasta específica para o ComboBox
  Private Sub LoadExeFilesToField(folderPath As String)

    If Directory.Exists(folderPath) Then
      Dim exeFiles = Directory.GetFiles(folderPath, "*.exe")

      ' Limpa os itens atuais do ComboBox
      TargetField.Items.Clear()

      ' Adiciona cada nome de arquivo ao ComboBox
      For Each exeFile As String In exeFiles
        TargetField.Items.Add(Path.GetFileName(exeFile))
      Next

      TargetField.SelectedIndex = 0
    Else
      MessageBox.Show("A pasta especificada não existe.")
    End If
  End Sub

  ' 3.2. LOAD GRAPHICS APIS
  Private Sub LoadApisAsFields()
    Dim ApiList = GraphicsAPI.GetAll()

    For Each API In ApiList
      APIField.Items.Add(API.Name)
    Next
  End Sub

  ' 4. WINDOW EVENTS
  Private Sub GameOptions_Load(sender As Object, e As EventArgs) Handles Me.Load
    LocaleHelper.LoadLocale(Me)
    LocaleFixes()

    FormFields = New List(Of Control) From {
      TargetField,
      PathField,
      PathBtn,
      NameField,
      ArchField,
      APIField,
      DLSSField,
      DgVoodooField,
      ModdingField,
      ModdingVersionField,
      SymbolicModeTrigger
    }

    For Each field As Control In Me.FormFields
      AddHandler field.TextChanged, AddressOf RegisterFieldChange
    Next

    LoadApisAsFields()

    AddHandler PathBtn.Click, AddressOf OpenFolderSelector
  End Sub

  Private Sub GameOptions_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
    GameDataGroup.Width = Me.Width - 44
    ModdingDataGroup.Width = Me.Width - 44
  End Sub

  ' 5. COMPONENT EVENTS

  Private Sub CloseBtn_Click(sender As Object, e As EventArgs) Handles BottomBtn3.Click
    Me.Close()
  End Sub

  Private Sub ChangeIconBtn_Click(sender As Object, e As EventArgs) Handles ChangeIconBtn.Click
    GameIconBrowser.ShowDialog()
  End Sub

  Private Sub BottomBtn1_Click(sender As Object, e As EventArgs) Handles BottomBtn1.Click
    If Me.WindowMode = 0 Then
      If Me.EditingMode = False Then
        EnableEditingMode()
      Else
        DisableEditingMode()
      End If
    End If
  End Sub

  Private Sub TargetField_SelectedValueChanged(sender As Object, e As EventArgs) Handles TargetField.SelectedValueChanged
    Dim path = $"{PathField.Text}\{TargetField.Text}"

    Select Case ArchChecker.GetArch(path)
      Case "x86"
        Console.WriteLine("x86")
        ArchField.SelectedIndex = 1
      Case "x64"
        Console.WriteLine("x64")
        ArchField.SelectedIndex = 0
    End Select


  End Sub

  'Private Sub PathTooltipIcn_MouseLeave(sender As Object, e As EventArgs) Handles PathTooltipIcn.MouseLeave
  '  'GamePathTooltip.Opacity = 0.0
  '  'GamePathTooltip.WindowState = FormWindowState.Minimized
  'End Sub

  'Private Sub PathTooltipIcn_MouseEnter(sender As Object, e As EventArgs) Handles PathTooltipIcn.MouseEnter
  '  'Dim tooltipLocation As Point = PathTooltipIcn.PointToScreen(New Point(0, PathTooltipIcn.Height))

  '  'GamePathTooltip.Location = tooltipLocation
  '  'GamePathTooltip.WindowState = FormWindowState.Normal
  '  'GamePathTooltip.Opacity = 100.0

  'End Sub
End Class