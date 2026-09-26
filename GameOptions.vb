Imports System.IO
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar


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
  End Sub

  Private Sub ApplyTooltipHandlers()
    'For Each control As Control In Utils.GetAllControls(Me)
    '  If TypeOf control Is PictureBox AndAlso control.Name.Contains("TooltipIcn") Then
    '    If LocaleHelper.CurrentLocale("GameOptions").ContainsKey($"hardcoded:{control.Name}") Then
    '      AddHandler control.MouseHover, AddressOf TooltipOn_Event
    '    End If
    '  End If
    'Next
  End Sub

  Private Sub TooltipOn_Event(sender As Object, e As EventArgs)
    'Dim c As Control = CType(sender, Control)
    'Dim tooltipText As String = LocaleHelper.CurrentLocale("GameOptions")($"hardcoded:{c.Name}")

    'If Not String.IsNullOrEmpty(tooltipText) Then
    '  Dim TooltipWindow As New TooltipSimple(tooltipText)
    '  Console.WriteLine(tooltipText)
    '  TooltipWindow.ShowMe()
    'End If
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

    'ApplyTooltipHandlers()
    'GamePathTooltip.Show()'
  End Sub

  Private Sub GameOptions_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
    GameDataGroup.Width = Me.Width - 44
    ModdingDataGroup.Width = Me.Width - 44
  End Sub

  ' 5. COMPONENT EVENTS
  Private Sub PathBtn_Click(sender As Object, e As EventArgs) Handles PathBtn.Click
    If GameFolderBrowser.ShowDialog() = DialogResult.OK Then
      If HasExes(GameFolderBrowser.SelectedPath) Then
        PathField.Text = GameFolderBrowser.SelectedPath
      Else
        MsgBox("Nenhum executável foi encontrado na pasta. É necessário escolher a pasta contendo o executável do processo principal do jogo.", MsgBoxStyle.Exclamation, "Erro: Pasta Inválida")
      End If
    End If
  End Sub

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