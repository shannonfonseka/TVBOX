Public Class Channels
    Dim file As IO.StreamReader

    Private Sub CHlist_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles CHlist.KeyDown
        If e.KeyCode = Keys.Enter Then
            PlayButton.Focus()
        End If
    End Sub
    Private Sub CHlist_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CHlist.SelectedIndexChanged
        Try
            LinkBox.SelectedIndex = CHlist.SelectedIndex
            PlayButton.Enabled = True
        Catch ex As Exception
            Label2.Text = "E05: The selected channel is missing some data, channel cannot be played!"
            PlayButton.Enabled = False
        End Try
    End Sub

    Private Sub PlayButton_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles PlayButton.LinkClicked
        Try
            Form1.ChName.Text = CHlist.SelectedItem
            Form1.VideoPlayer.playlist.stop()
            Form1.VideoPlayer.playlist.items.clear()
            Form1.VideoPlayer.playlist.add(LinkBox.SelectedItem)
            Form1.VideoPlayer.playlist.play()
            Form1.PictureBox1.Hide()
            Form1.StopButton.Enabled = True
            Form1.ChannelsButton.Enabled = False
            Form1.PlayButton.Enabled = True
            Form1.PlayButton.Text = "&Pause"
            Form1.StopButton.Focus()
            Me.Close()
        Catch ex As Exception
            Dim msgresult As DialogResult = MessageBox.Show("Channel did not load because of incompatible channel list. Change your list in the TV Options. " +
                                                            "If you do not know the format of the channel list, see the Help section in the TV Options.", _
    "Error loading channel : E03", _
    MessageBoxButtons.OK, _
    MessageBoxIcon.Exclamation, _
    MessageBoxDefaultButton.Button1)
        End Try
    End Sub

    Private Sub Channels_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'Me.Width = 341
        Try
            Me.Cursor = Cursors.AppStarting
            Form1.Cursor = Cursors.AppStarting
            file = New IO.StreamReader(My.Settings.ChannelsListLocation)
            While file.Peek() > -1
                CHlist.Items.Add(file.ReadLine)
            End While
            file = New IO.StreamReader(My.Settings.ChannelsLinkLocation)
            While file.Peek() > -1
                LinkBox.Items.Add(file.ReadLine)
            End While
            Form1.Cursor = Cursors.Default
            Me.Cursor = Cursors.Default
        Catch ex As Exception
            Dim msgresult As DialogResult = MessageBox.Show("Your channel list is empty/some missing, goto TV Options to configure your channel lists.", _
"Error loading preliminary channels! : E04", _
MessageBoxButtons.OK, _
MessageBoxIcon.Information, _
MessageBoxDefaultButton.Button1)
            'Me.Close()
            SettingsPage.Show()
            SettingsPage.Focus()
            SettingsPage.Button1.Focus()
            Form1.Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub PlayButton_PreviewKeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.PreviewKeyDownEventArgs) Handles PlayButton.PreviewKeyDown
        If e.KeyCode = Keys.Up Then
            CHlist.Focus()
        End If
    End Sub

    Private Sub LinkLabel1_PreviewKeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.PreviewKeyDownEventArgs) Handles LinkLabel1.PreviewKeyDown
        If e.KeyCode = Keys.Up Then
            CHlist.Focus()
        End If
    End Sub
End Class