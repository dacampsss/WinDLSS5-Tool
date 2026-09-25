<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
  Inherits System.Windows.Forms.Form

  'Descartar substituições de formulário para limpar a lista de componentes.
  <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Exigido pelo Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'OBSERVAÇÃO: o procedimento a seguir é exigido pelo Windows Form Designer
    'Pode ser modificado usando o Windows Form Designer.  
    'Não o modifique usando o editor de códigos.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.AddBtn = New System.Windows.Forms.Button()
        Me.SettingsBtn = New System.Windows.Forms.Button()
        Me.ScanBtn = New System.Windows.Forms.Button()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.ListView1 = New System.Windows.Forms.ListView()
        Me.ColumnHeader1 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader2 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.GameSettingsBtn = New System.Windows.Forms.Button()
        Me.AddGameDialog = New System.Windows.Forms.FolderBrowserDialog()
        Me.WarningModRisks = New Ookii.Dialogs.WinForms.TaskDialog(Me.components)
        Me.WarningModRisksBtn1 = New Ookii.Dialogs.WinForms.TaskDialogButton(Me.components)
        Me.WarningModRisksBtn2 = New Ookii.Dialogs.WinForms.TaskDialogButton(Me.components)
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.SplitContainer2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SuspendLayout()
        '
        'SplitContainer1
        '
        resources.ApplyResources(Me.SplitContainer1, "SplitContainer1")
        Me.SplitContainer1.Name = "SplitContainer1"
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.Controls.Add(Me.AddBtn)
        Me.SplitContainer1.Panel1.Controls.Add(Me.SettingsBtn)
        Me.SplitContainer1.Panel1.Controls.Add(Me.ScanBtn)
        resources.ApplyResources(Me.SplitContainer1.Panel1, "SplitContainer1.Panel1")
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        '
        'AddBtn
        '
        resources.ApplyResources(Me.AddBtn, "AddBtn")
        Me.AddBtn.Name = "AddBtn"
        Me.AddBtn.UseVisualStyleBackColor = True
        '
        'SettingsBtn
        '
        resources.ApplyResources(Me.SettingsBtn, "SettingsBtn")
        Me.SettingsBtn.BackgroundImage = Global.WinDLSS5_Tool.My.Resources.Resources.settings
        Me.SettingsBtn.Name = "SettingsBtn"
        Me.SettingsBtn.UseVisualStyleBackColor = True
        '
        'ScanBtn
        '
        resources.ApplyResources(Me.ScanBtn, "ScanBtn")
        Me.ScanBtn.Name = "ScanBtn"
        Me.ScanBtn.UseVisualStyleBackColor = True
        '
        'SplitContainer2
        '
        resources.ApplyResources(Me.SplitContainer2, "SplitContainer2")
        Me.SplitContainer2.Name = "SplitContainer2"
        '
        'SplitContainer2.Panel1
        '
        Me.SplitContainer2.Panel1.Controls.Add(Me.ListView1)
        resources.ApplyResources(Me.SplitContainer2.Panel1, "SplitContainer2.Panel1")
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.GameSettingsBtn)
        resources.ApplyResources(Me.SplitContainer2.Panel2, "SplitContainer2.Panel2")
        '
        'ListView1
        '
        Me.ListView1.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnHeader1, Me.ColumnHeader2})
        resources.ApplyResources(Me.ListView1, "ListView1")
        Me.ListView1.FullRowSelect = True
        Me.ListView1.GridLines = True
        Me.ListView1.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable
        Me.ListView1.HideSelection = False
        Me.ListView1.Items.AddRange(New System.Windows.Forms.ListViewItem() {CType(resources.GetObject("ListView1.Items"), System.Windows.Forms.ListViewItem), CType(resources.GetObject("ListView1.Items1"), System.Windows.Forms.ListViewItem), CType(resources.GetObject("ListView1.Items2"), System.Windows.Forms.ListViewItem)})
        Me.ListView1.LargeImageList = Me.ImageList1
        Me.ListView1.MultiSelect = False
        Me.ListView1.Name = "ListView1"
        Me.ListView1.ShowGroups = False
        Me.ListView1.SmallImageList = Me.ImageList1
        Me.ListView1.Sorting = System.Windows.Forms.SortOrder.Ascending
        Me.ListView1.TileSize = New System.Drawing.Size(280, 32)
        Me.ListView1.UseCompatibleStateImageBehavior = False
        Me.ListView1.View = System.Windows.Forms.View.Details
        '
        'ColumnHeader1
        '
        resources.ApplyResources(Me.ColumnHeader1, "ColumnHeader1")
        '
        'ColumnHeader2
        '
        resources.ApplyResources(Me.ColumnHeader2, "ColumnHeader2")
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "2026-08-13_00-03.png")
        '
        'GameSettingsBtn
        '
        resources.ApplyResources(Me.GameSettingsBtn, "GameSettingsBtn")
        Me.GameSettingsBtn.Name = "GameSettingsBtn"
        Me.GameSettingsBtn.UseVisualStyleBackColor = True
        '
        'AddGameDialog
        '
        Me.AddGameDialog.RootFolder = System.Environment.SpecialFolder.MyComputer
        Me.AddGameDialog.SelectedPath = Global.WinDLSS5_Tool.My.MySettings.Default.LastGamePath
        Me.AddGameDialog.ShowNewFolderButton = False
        '
        'WarningModRisks
        '
        Me.WarningModRisks.Buttons.Add(Me.WarningModRisksBtn1)
        Me.WarningModRisks.Buttons.Add(Me.WarningModRisksBtn2)
        Me.WarningModRisks.ButtonStyle = Ookii.Dialogs.WinForms.TaskDialogButtonStyle.CommandLinksNoIcon
        resources.ApplyResources(Me.WarningModRisks, "WarningModRisks")
        '
        'WarningModRisksBtn1
        '
        resources.ApplyResources(Me.WarningModRisksBtn1, "WarningModRisksBtn1")
        '
        'WarningModRisksBtn2
        '
        resources.ApplyResources(Me.WarningModRisksBtn2, "WarningModRisksBtn2")
        '
        'Form1
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.SplitContainer1)
        Me.MaximizeBox = False
        Me.Name = "Form1"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.PerformLayout()
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents SplitContainer1 As SplitContainer
    Friend WithEvents ScanBtn As Button
    Friend WithEvents SettingsBtn As Button
    Friend WithEvents AddBtn As Button
    Friend WithEvents ImageList1 As ImageList
    Friend WithEvents SplitContainer2 As SplitContainer
    Friend WithEvents ListView1 As ListView
    Friend WithEvents GameSettingsBtn As Button
    Friend WithEvents AddGameDialog As FolderBrowserDialog
    Friend WithEvents ColumnHeader1 As ColumnHeader
    Friend WithEvents ColumnHeader2 As ColumnHeader
    Friend WithEvents WarningModRisks As Ookii.Dialogs.WinForms.TaskDialog
    Friend WithEvents WarningModRisksBtn1 As Ookii.Dialogs.WinForms.TaskDialogButton
    Friend WithEvents WarningModRisksBtn2 As Ookii.Dialogs.WinForms.TaskDialogButton
End Class
