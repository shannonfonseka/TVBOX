<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.PlayButton = New System.Windows.Forms.Button()
        Me.lblTime = New System.Windows.Forms.Label()
        Me.CloseButton = New System.Windows.Forms.Button()
        Me.SettingsButton = New System.Windows.Forms.Button()
        Me.ChannelsButton = New System.Windows.Forms.Button()
        Me.StopButton = New System.Windows.Forms.Button()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.VideoPlayer = New AxAXVLC.AxVLCPlugin2()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.ChName = New System.Windows.Forms.Label()
        Me.Panel1.SuspendLayout()
        CType(Me.VideoPlayer, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.DimGray
        Me.Panel1.Controls.Add(Me.ChName)
        Me.Panel1.Controls.Add(Me.PlayButton)
        Me.Panel1.Controls.Add(Me.lblTime)
        Me.Panel1.Controls.Add(Me.CloseButton)
        Me.Panel1.Controls.Add(Me.SettingsButton)
        Me.Panel1.Controls.Add(Me.ChannelsButton)
        Me.Panel1.Controls.Add(Me.StopButton)
        Me.Panel1.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Panel1.ForeColor = System.Drawing.Color.White
        Me.Panel1.Location = New System.Drawing.Point(24, 16)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(520, 40)
        Me.Panel1.TabIndex = 1
        '
        'PlayButton
        '
        Me.PlayButton.Enabled = False
        Me.PlayButton.FlatAppearance.BorderSize = 0
        Me.PlayButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.PlayButton.ForeColor = System.Drawing.Color.White
        Me.PlayButton.Location = New System.Drawing.Point(8, 8)
        Me.PlayButton.Name = "PlayButton"
        Me.PlayButton.Size = New System.Drawing.Size(72, 24)
        Me.PlayButton.TabIndex = 7
        Me.PlayButton.Text = "&Play"
        Me.ToolTip1.SetToolTip(Me.PlayButton, "Play or pause selected media.")
        Me.PlayButton.UseVisualStyleBackColor = True
        '
        'lblTime
        '
        Me.lblTime.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTime.Location = New System.Drawing.Point(432, 8)
        Me.lblTime.Name = "lblTime"
        Me.lblTime.Size = New System.Drawing.Size(80, 24)
        Me.lblTime.TabIndex = 6
        Me.lblTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.ToolTip1.SetToolTip(Me.lblTime, "Displays your current local time.")
        '
        'CloseButton
        '
        Me.CloseButton.FlatAppearance.BorderSize = 0
        Me.CloseButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CloseButton.ForeColor = System.Drawing.Color.White
        Me.CloseButton.Location = New System.Drawing.Point(352, 8)
        Me.CloseButton.Name = "CloseButton"
        Me.CloseButton.Size = New System.Drawing.Size(72, 24)
        Me.CloseButton.TabIndex = 5
        Me.CloseButton.Text = "&Exit"
        Me.ToolTip1.SetToolTip(Me.CloseButton, "Close stream or media playing and close program.")
        Me.CloseButton.UseVisualStyleBackColor = True
        '
        'SettingsButton
        '
        Me.SettingsButton.FlatAppearance.BorderSize = 0
        Me.SettingsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.SettingsButton.ForeColor = System.Drawing.Color.White
        Me.SettingsButton.Location = New System.Drawing.Point(256, 8)
        Me.SettingsButton.Name = "SettingsButton"
        Me.SettingsButton.Size = New System.Drawing.Size(88, 24)
        Me.SettingsButton.TabIndex = 3
        Me.SettingsButton.Text = "TV &Options"
        Me.ToolTip1.SetToolTip(Me.SettingsButton, "Configure & control most of the TV settings from this" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "section.")
        Me.SettingsButton.UseVisualStyleBackColor = True
        '
        'ChannelsButton
        '
        Me.ChannelsButton.FlatAppearance.BorderSize = 0
        Me.ChannelsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ChannelsButton.ForeColor = System.Drawing.Color.White
        Me.ChannelsButton.Location = New System.Drawing.Point(168, 8)
        Me.ChannelsButton.Name = "ChannelsButton"
        Me.ChannelsButton.Size = New System.Drawing.Size(80, 24)
        Me.ChannelsButton.TabIndex = 2
        Me.ChannelsButton.Text = "&Channels"
        Me.ToolTip1.SetToolTip(Me.ChannelsButton, resources.GetString("ChannelsButton.ToolTip"))
        Me.ChannelsButton.UseVisualStyleBackColor = True
        '
        'StopButton
        '
        Me.StopButton.Enabled = False
        Me.StopButton.FlatAppearance.BorderSize = 0
        Me.StopButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.StopButton.ForeColor = System.Drawing.Color.White
        Me.StopButton.Location = New System.Drawing.Point(88, 8)
        Me.StopButton.Name = "StopButton"
        Me.StopButton.Size = New System.Drawing.Size(72, 24)
        Me.StopButton.TabIndex = 1
        Me.StopButton.Text = "&Stop"
        Me.ToolTip1.SetToolTip(Me.StopButton, "Stop current media.")
        Me.StopButton.UseVisualStyleBackColor = True
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        '
        'VideoPlayer
        '
        Me.VideoPlayer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.VideoPlayer.Enabled = True
        Me.VideoPlayer.Location = New System.Drawing.Point(0, 0)
        Me.VideoPlayer.Name = "VideoPlayer"
        Me.VideoPlayer.OcxState = CType(resources.GetObject("VideoPlayer.OcxState"), System.Windows.Forms.AxHost.State)
        Me.VideoPlayer.Size = New System.Drawing.Size(1366, 768)
        Me.VideoPlayer.TabIndex = 9
        '
        'PictureBox1
        '
        Me.PictureBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PictureBox1.Image = Global.scable.My.Resources.Resources.SplashScreen
        Me.PictureBox1.Location = New System.Drawing.Point(0, 0)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(1366, 768)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 2
        Me.PictureBox1.TabStop = False
        '
        'ToolTip1
        '
        Me.ToolTip1.AutoPopDelay = 5000
        Me.ToolTip1.BackColor = System.Drawing.Color.White
        Me.ToolTip1.InitialDelay = 500
        Me.ToolTip1.ReshowDelay = 100
        '
        'ChName
        '
        Me.ChName.AutoSize = True
        Me.ChName.Location = New System.Drawing.Point(440, 16)
        Me.ChName.Name = "ChName"
        Me.ChName.Size = New System.Drawing.Size(43, 15)
        Me.ChName.TabIndex = 8
        Me.ChName.Text = "Label1"
        Me.ChName.Visible = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlDarkDark
        Me.ClientSize = New System.Drawing.Size(1366, 768)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.VideoPlayer)
        Me.ForeColor = System.Drawing.Color.DarkGray
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MinimumSize = New System.Drawing.Size(1364, 736)
        Me.Name = "Form1"
        Me.Text = "s•cable Television"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.VideoPlayer, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents StopButton As System.Windows.Forms.Button
    Friend WithEvents SettingsButton As System.Windows.Forms.Button
    Friend WithEvents ChannelsButton As System.Windows.Forms.Button
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents CloseButton As System.Windows.Forms.Button
    Friend WithEvents lblTime As System.Windows.Forms.Label
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents VideoPlayer As AxAXVLC.AxVLCPlugin2
    Friend WithEvents PlayButton As System.Windows.Forms.Button
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents ChName As System.Windows.Forms.Label

End Class
