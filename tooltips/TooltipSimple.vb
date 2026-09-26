Public Class TooltipSimple
  Public Property Content As String

  Public Sub New(content As String, Optional width As UInteger = 234)
    Me.Content = content

    InitializeComponent()

    Me.Width = width
    Panel1.Width = width
    Me.Height = Panel1.Height
  End Sub

  Public Sub ShowMe(Optional location As Point = Nothing)
    If IsNothing(location) Then
      Me.Location = New Point(Cursor.Position.X + 10, Cursor.Position.Y + 10)
    Else
      Me.Location = location
    End If

    Me.Opacity = 100.0
    Me.WindowState = FormWindowState.Normal
  End Sub

  Public Sub HideMe()
    Me.Opacity = 0.0
    Me.WindowState = FormWindowState.Minimized
  End Sub

  Protected Overloads Overrides ReadOnly Property ShowWithoutActivation() As Boolean
    Get
      Return True
    End Get
  End Property
End Class