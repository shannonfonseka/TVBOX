Public Class SettingsPage
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim OpenFileDialog1 As New OpenFileDialog
        OpenFileDialog1.Filter = "s•cable Channel lists (Name)|*.chk|Text files|*.txt"
        If OpenFileDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
            Try
                TextBox1.Text = OpenFileDialog1.FileName
            Catch ex As Exception
                Dim msgresult As DialogResult = MessageBox.Show("Sorry this file is unrecognizable!",
"Error opening list! : E02",
MessageBoxButtons.OK,
MessageBoxIcon.Error,
MessageBoxDefaultButton.Button1)
            End Try
        End If

        Dim OpenFileDialog2 As New OpenFileDialog
        OpenFileDialog2.Filter = "s•cable Channel lists (Name)|*.chm|Text files|*.txt"
        If OpenFileDialog2.ShowDialog = Windows.Forms.DialogResult.OK Then
            TextBox2.Text = OpenFileDialog1.FileName
        End If
    End Sub

    Private Sub SettingsPage_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        TextBox1.Text = My.Settings.ChannelsListLocation
        If My.Settings.Volume = 0 Then
            CheckBox1.Checked = True
        Else
            TrackBar1.Value = My.Settings.Volume / 10
        End If
        AspectCombo.SelectedItem = My.Settings.AspectRatio
        CropCombo.SelectedItem = My.Settings.CropValue
        DeinterCombo.SelectedItem = My.Settings.DeinterSetting
        DeinterModeCombo.SelectedItem = My.Settings.DeinterMode
        Button3.Focus()
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        My.Settings.ChannelsListLocation = TextBox1.Text
        My.Settings.ChannelsLinkLocation = TextBox2.Text
        My.Settings.AspectRatio = AspectCombo.SelectedItem
        My.Settings.CropValue = CropCombo.SelectedItem
        My.Settings.DeinterMode = DeinterModeCombo.SelectedItem
        My.Settings.DeinterSetting = DeinterCombo.SelectedItem
        If CheckBox1.Checked = True Then
            My.Settings.Volume = 0
        Else
            My.Settings.Volume = TrackBar1.Value * 10
        End If
        reloadsettings()
        scable.My.Settings.Save()
        Me.Close()
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Dim msgresult As DialogResult = MessageBox.Show("This would reset all of the values for the s•cable Settings. They will be reset to the values that the software shipped with. Stored TV channels and other TV data will be removed. Are you sure to restore defaults?", _
"Clear defaults?", _
MessageBoxButtons.YesNo, _
MessageBoxIcon.Question, _
MessageBoxDefaultButton.Button2)
        If msgresult = DialogResult.Yes Then
            My.Settings.ChannelsListLocation = ""
            My.Settings.ChannelsLinkLocation = ""
            My.Settings.AspectRatio = "16:9"
            My.Settings.CropValue = "4:3"
            My.Settings.DeinterMode = "Auto"
            My.Settings.DeinterSetting = "Off"
            My.Settings.Volume = 80
            scable.My.Settings.Save()
            Me.Close()
        End If
    End Sub

    Private Sub TrackBar1_Scroll(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TrackBar1.Scroll
        CheckBox1.Checked = False
        ToolTip1.Show(TrackBar1.Value * 10, TrackBar1)
    End Sub
    Public Sub reloadsettings()
        Form1.VideoPlayer.video.aspectRatio = My.Settings.AspectRatio
        Form1.VideoPlayer.volume = My.Settings.Volume
        Form1.VideoPlayer.video.crop = My.Settings.CropValue
    End Sub

    Private Sub PlayButton_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles PlayButton.LinkClicked
        Dim msgresult As DialogResult = MessageBox.Show("This is a video streaming software build for users to stream media.          © 2019 Shannon Fonseka, shannon•company, Build 002.", _
"About", _
MessageBoxButtons.OK, _
MessageBoxIcon.Question, _
MessageBoxDefaultButton.Button1)
    End Sub

    Private Sub LinkLabel1_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Dim msgresult As DialogResult = MessageBox.Show(RichTextBox1.Text, _
"Used libraries", _
MessageBoxButtons.OK, _
MessageBoxIcon.Question, _
MessageBoxDefaultButton.Button1)
    End Sub

    Private Sub TextBox1_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox1.MouseHover
        ToolTip1.Show(TextBox1.Text, TextBox1)
    End Sub

    Private Sub CheckBox1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked = True Then
            TrackBar1.Value = 0
        Else
            TrackBar1.Value = My.Settings.Volume / 10
        End If
    End Sub

    Private Sub LinkLabel3_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel3.LinkClicked
        Try
            Me.Close()
            Form1.ChannelsButton.Enabled = True
            Form1.ChannelsButton.Focus()
            Form1.StopButton.Enabled = False
            Form1.PictureBox1.Show()
            Form1.VideoPlayer.playlist.stop()
            Form1.PlayButton.Text = "&Play"
            Form1.PlayButton.Enabled = False
        Catch ex As Exception
            Dim msgresult As DialogResult = MessageBox.Show("Sorry, the video player did not respond, check your system requirements.", _
           "Error stopping playback : E06", _
    MessageBoxButtons.OK, _
    MessageBoxIcon.Exclamation, _
    MessageBoxDefaultButton.Button1)
        End Try
    End Sub
End Class