Public Class Form1
    Dim channelname As String
    Private Sub Form1_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        Channels.Close()
        SettingsPage.Close()
        Dim msgresult As DialogResult = MessageBox.Show("Are you sure you want to exit, s•cable?", _
"Exit application", _
MessageBoxButtons.YesNo, _
MessageBoxIcon.Question, _
MessageBoxDefaultButton.Button2)
        If msgresult = DialogResult.No Then
            e.Cancel = True
        ElseIf msgresult = Windows.Forms.DialogResult.Yes Then
            If VideoPlayer.playlist.isPlaying = True Then
                scable.My.Settings.Save()
                End
            Else
            End If
        End If
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        VideoPlayer.video.aspectRatio = My.Settings.AspectRatio
        VideoPlayer.volume = My.Settings.Volume
        VideoPlayer.video.crop = My.Settings.CropValue

    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChannelsButton.Click
        Try
            SettingsPage.Close()
            Channels.ShowDialog()
            Channels.CHlist.Focus()
            Channels.CHlist.SelectedIndex = 0
        Catch ex As Exception
        End Try
    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloseButton.Click
        Me.Close()
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        lblTime.Text = TimeOfDay
        channelname = ChName.Text
    End Sub

    Private Sub StopButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles StopButton.Click
        Try
            ChannelsButton.Enabled = True
            ChannelsButton.Focus()
            StopButton.Enabled = False
            PictureBox1.Show()
            VideoPlayer.playlist.stop()
            PlayButton.Text = "&Restart"
        Catch ex As Exception
            Dim msgresult As DialogResult = MessageBox.Show("Sorry, the video player did not respond, check your system requirements.", _
           "Error stopping playback : E06", _
    MessageBoxButtons.OK, _
    MessageBoxIcon.Exclamation, _
    MessageBoxDefaultButton.Button1)
        End Try
    End Sub


    Private Sub VideoPlayer_ClickEvent(ByVal sender As Object, ByVal e As System.EventArgs) Handles VideoPlayer.ClickEvent
        If Panel1.Visible = True Then
            Panel1.Visible = False
            SettingsPage.Hide()
        Else
            Panel1.Visible = True
        End If
    End Sub

    Private Sub VideoPlayer_MediaPlayerEncounteredError(ByVal sender As Object, ByVal e As System.EventArgs) Handles VideoPlayer.MediaPlayerEncounteredError
        Dim msgresult As DialogResult = MessageBox.Show("Could not load channel because : network disconnected or unrecognizable format or missing device. Consider connecting to a different network or configure channel lists or connect device.",
"Error during/before playback : E01",
MessageBoxButtons.OK,
MessageBoxIcon.Exclamation,
MessageBoxDefaultButton.Button1)
        VideoPlayer.playlist.stop()
        PictureBox1.Show()
        ChannelsButton.Enabled = True
        PlayButton.Enabled = True
        PlayButton.Text = "&Restart"
        StopButton.Enabled = False
        ChannelsButton.Focus()
        Channels.Close()
    End Sub

    Private Sub SettingsButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SettingsButton.Click
        Channels.Close()
        SettingsPage.ShowDialog()
    End Sub

    Private Sub PlayButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PlayButton.Click
        If PlayButton.Text = "&Play" Then
            VideoPlayer.playlist.play()
            PictureBox1.Hide()
            StopButton.Enabled = True
            ChannelsButton.Enabled = False
            PlayButton.Enabled = True
            PlayButton.Text = "&Pause"
            StopButton.Focus()
        ElseIf PlayButton.Text = "&Pause" Then
            VideoPlayer.playlist.pause()
            PlayButton.Text = "&Play"
        ElseIf PlayButton.Text = "&Restart" Then
            Dim msgresult As DialogResult = MessageBox.Show("Would you like to restart stream/playback of " + channelname + "?", _
   "Restart playback?", _
   MessageBoxButtons.YesNo, _
   MessageBoxIcon.Information, _
   MessageBoxDefaultButton.Button1)
            If msgresult = DialogResult.Yes Then
                VideoPlayer.playlist.play()
                PictureBox1.Hide()
                StopButton.Enabled = True
                ChannelsButton.Enabled = False
                PlayButton.Enabled = True
                PlayButton.Text = "&Pause"
                StopButton.Focus()
            End If
        End If
    End Sub
End Class
