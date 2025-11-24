<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class GestionBus
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Label1 = New Label()
        GroupBox1 = New GroupBox()
        btn_ajouter = New Button()
        time_arrivée = New DateTimePicker()
        time_départ = New DateTimePicker()
        txt_places = New NumericUpDown()
        lstvillearrive = New ComboBox()
        lstvilledepart = New ComboBox()
        lstligne = New ComboBox()
        Label7 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        grpoptions = New GroupBox()
        chk_bus = New CheckBox()
        chk_wifi = New CheckBox()
        chk_climatisation = New CheckBox()
        grptypes = New GroupBox()
        rdnoctume = New RadioButton()
        rdexpress = New RadioButton()
        rdregulier = New RadioButton()
        dgvReservation = New DataGridView()
        ligne = New DataGridViewTextBoxColumn()
        villedepart = New DataGridViewTextBoxColumn()
        villearrive = New DataGridViewTextBoxColumn()
        heure_Depart = New DataGridViewTextBoxColumn()
        heure_Arrive = New DataGridViewTextBoxColumn()
        places = New DataGridViewTextBoxColumn()
        options = New DataGridViewTextBoxColumn()
        type = New DataGridViewTextBoxColumn()
        ErrorProvider1 = New ErrorProvider(components)
        test = New Label()
        GroupBox1.SuspendLayout()
        CType(txt_places, ComponentModel.ISupportInitialize).BeginInit()
        grpoptions.SuspendLayout()
        grptypes.SuspendLayout()
        CType(dgvReservation, ComponentModel.ISupportInitialize).BeginInit()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Century Schoolbook", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.DarkRed
        Label1.Location = New Point(169, 39)
        Label1.Name = "Label1"
        Label1.Size = New Size(394, 35)
        Label1.TabIndex = 1
        Label1.Text = "Gestion des horaires de bus"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(btn_ajouter)
        GroupBox1.Controls.Add(time_arrivée)
        GroupBox1.Controls.Add(time_départ)
        GroupBox1.Controls.Add(txt_places)
        GroupBox1.Controls.Add(lstvillearrive)
        GroupBox1.Controls.Add(lstvilledepart)
        GroupBox1.Controls.Add(lstligne)
        GroupBox1.Controls.Add(Label7)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(Label5)
        GroupBox1.Controls.Add(Label6)
        GroupBox1.Font = New Font("Century Schoolbook", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        GroupBox1.ForeColor = Color.Navy
        GroupBox1.Location = New Point(12, 77)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(443, 348)
        GroupBox1.TabIndex = 2
        GroupBox1.TabStop = False
        GroupBox1.Text = "information du trajet"
        ' 
        ' btn_ajouter
        ' 
        btn_ajouter.Location = New Point(302, 285)
        btn_ajouter.Name = "btn_ajouter"
        btn_ajouter.Size = New Size(125, 47)
        btn_ajouter.TabIndex = 15
        btn_ajouter.Text = "Ajouter"
        btn_ajouter.UseVisualStyleBackColor = True
        ' 
        ' time_arrivée
        ' 
        time_arrivée.Format = DateTimePickerFormat.Time
        time_arrivée.Location = New Point(185, 237)
        time_arrivée.Name = "time_arrivée"
        time_arrivée.Size = New Size(224, 35)
        time_arrivée.TabIndex = 14
        time_arrivée.Value = New Date(2025, 12, 6, 0, 0, 0, 0)
        ' 
        ' time_départ
        ' 
        time_départ.Format = DateTimePickerFormat.Time
        time_départ.Location = New Point(185, 196)
        time_départ.Name = "time_départ"
        time_départ.Size = New Size(224, 35)
        time_départ.TabIndex = 13
        time_départ.Value = New Date(2025, 11, 6, 0, 0, 0, 0)
        ' 
        ' txt_places
        ' 
        txt_places.Location = New Point(126, 285)
        txt_places.Name = "txt_places"
        txt_places.Size = New Size(150, 35)
        txt_places.TabIndex = 12
        ' 
        ' lstvillearrive
        ' 
        lstvillearrive.FormattingEnabled = True
        lstvillearrive.Items.AddRange(New Object() {"Bizerte", "Manzel jemil", "Manzelm aabed rahmen"})
        lstvillearrive.Location = New Point(185, 154)
        lstvillearrive.Name = "lstvillearrive"
        lstvillearrive.Size = New Size(224, 36)
        lstvillearrive.TabIndex = 11
        ' 
        ' lstvilledepart
        ' 
        lstvilledepart.FormattingEnabled = True
        lstvilledepart.Items.AddRange(New Object() {"Bizerte", "Manzel jemil", "Manzelm aabed rahmen"})
        lstvilledepart.Location = New Point(185, 106)
        lstvilledepart.Name = "lstvilledepart"
        lstvilledepart.Size = New Size(224, 36)
        lstvilledepart.TabIndex = 10
        ' 
        ' lstligne
        ' 
        lstligne.FormattingEnabled = True
        lstligne.Items.AddRange(New Object() {"Ligne1", "Ligne2", "Ligne3"})
        lstligne.Location = New Point(185, 64)
        lstligne.Name = "lstligne"
        lstligne.Size = New Size(224, 36)
        lstligne.TabIndex = 9
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(6, 285)
        Label7.Name = "Label7"
        Label7.Size = New Size(92, 28)
        Label7.TabIndex = 8
        Label7.Text = "Places :"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(6, 63)
        Label2.Name = "Label2"
        Label2.Size = New Size(76, 28)
        Label2.TabIndex = 3
        Label2.Text = "ligne :"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(6, 106)
        Label3.Name = "Label3"
        Label3.Size = New Size(150, 28)
        Label3.TabIndex = 4
        Label3.Text = "Ville départ :"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(6, 149)
        Label4.Name = "Label4"
        Label4.Size = New Size(156, 28)
        Label4.TabIndex = 5
        Label4.Text = "Ville arrivée :"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(6, 193)
        Label5.Name = "Label5"
        Label5.Size = New Size(167, 28)
        Label5.TabIndex = 6
        Label5.Text = "Heure départ :"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(6, 239)
        Label6.Name = "Label6"
        Label6.Size = New Size(173, 28)
        Label6.TabIndex = 7
        Label6.Text = "Heure arrivée :"
        ' 
        ' grpoptions
        ' 
        grpoptions.Controls.Add(chk_bus)
        grpoptions.Controls.Add(chk_wifi)
        grpoptions.Controls.Add(chk_climatisation)
        grpoptions.Font = New Font("Century Schoolbook", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        grpoptions.ForeColor = Color.Navy
        grpoptions.Location = New Point(477, 85)
        grpoptions.Name = "grpoptions"
        grpoptions.Size = New Size(335, 169)
        grpoptions.TabIndex = 3
        grpoptions.TabStop = False
        grpoptions.Text = "Options"
        ' 
        ' chk_bus
        ' 
        chk_bus.AutoSize = True
        chk_bus.Location = New Point(39, 123)
        chk_bus.Name = "chk_bus"
        chk_bus.Size = New Size(159, 32)
        chk_bus.TabIndex = 17
        chk_bus.Text = "Bus a etage"
        chk_bus.UseVisualStyleBackColor = True
        ' 
        ' chk_wifi
        ' 
        chk_wifi.AutoSize = True
        chk_wifi.Location = New Point(39, 80)
        chk_wifi.Name = "chk_wifi"
        chk_wifi.Size = New Size(79, 32)
        chk_wifi.TabIndex = 16
        chk_wifi.Text = "Wifi"
        chk_wifi.UseVisualStyleBackColor = True
        ' 
        ' chk_climatisation
        ' 
        chk_climatisation.AutoSize = True
        chk_climatisation.Location = New Point(39, 39)
        chk_climatisation.Name = "chk_climatisation"
        chk_climatisation.Size = New Size(180, 32)
        chk_climatisation.TabIndex = 15
        chk_climatisation.Text = "Climatisation"
        chk_climatisation.UseVisualStyleBackColor = True
        ' 
        ' grptypes
        ' 
        grptypes.Controls.Add(rdnoctume)
        grptypes.Controls.Add(rdexpress)
        grptypes.Controls.Add(rdregulier)
        grptypes.Font = New Font("Century Schoolbook", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        grptypes.ForeColor = Color.Navy
        grptypes.Location = New Point(477, 260)
        grptypes.Name = "grptypes"
        grptypes.Size = New Size(335, 160)
        grptypes.TabIndex = 4
        grptypes.TabStop = False
        grptypes.Text = "Types de trajet"
        ' 
        ' rdnoctume
        ' 
        rdnoctume.AutoSize = True
        rdnoctume.Location = New Point(39, 115)
        rdnoctume.Name = "rdnoctume"
        rdnoctume.Size = New Size(129, 32)
        rdnoctume.TabIndex = 20
        rdnoctume.TabStop = True
        rdnoctume.Text = "Noctume"
        rdnoctume.UseVisualStyleBackColor = True
        ' 
        ' rdexpress
        ' 
        rdexpress.AutoSize = True
        rdexpress.Location = New Point(39, 76)
        rdexpress.Name = "rdexpress"
        rdexpress.Size = New Size(119, 32)
        rdexpress.TabIndex = 19
        rdexpress.TabStop = True
        rdexpress.Text = "Express"
        rdexpress.UseVisualStyleBackColor = True
        ' 
        ' rdregulier
        ' 
        rdregulier.AutoSize = True
        rdregulier.Location = New Point(39, 35)
        rdregulier.Name = "rdregulier"
        rdregulier.Size = New Size(124, 32)
        rdregulier.TabIndex = 18
        rdregulier.TabStop = True
        rdregulier.Text = "Régulier"
        rdregulier.UseVisualStyleBackColor = True
        ' 
        ' dgvReservation
        ' 
        dgvReservation.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvReservation.Columns.AddRange(New DataGridViewColumn() {ligne, villedepart, villearrive, heure_Depart, heure_Arrive, places, options, type})
        dgvReservation.Location = New Point(12, 431)
        dgvReservation.Name = "dgvReservation"
        dgvReservation.RowHeadersWidth = 51
        dgvReservation.Size = New Size(893, 114)
        dgvReservation.TabIndex = 22
        ' 
        ' ligne
        ' 
        ligne.HeaderText = "Ligne"
        ligne.MinimumWidth = 6
        ligne.Name = "ligne"
        ligne.Width = 125
        ' 
        ' villedepart
        ' 
        villedepart.HeaderText = "Départ"
        villedepart.MinimumWidth = 6
        villedepart.Name = "villedepart"
        villedepart.Width = 125
        ' 
        ' villearrive
        ' 
        villearrive.HeaderText = "Arrivée"
        villearrive.MinimumWidth = 6
        villearrive.Name = "villearrive"
        villearrive.Width = 125
        ' 
        ' heure_Depart
        ' 
        heure_Depart.HeaderText = "Heure_Départ"
        heure_Depart.MinimumWidth = 6
        heure_Depart.Name = "heure_Depart"
        heure_Depart.Width = 125
        ' 
        ' heure_Arrive
        ' 
        heure_Arrive.HeaderText = "Heure_Arrivée"
        heure_Arrive.MinimumWidth = 6
        heure_Arrive.Name = "heure_Arrive"
        heure_Arrive.Width = 125
        ' 
        ' places
        ' 
        places.HeaderText = "Places"
        places.MinimumWidth = 6
        places.Name = "places"
        places.Width = 125
        ' 
        ' options
        ' 
        options.HeaderText = "Options"
        options.MinimumWidth = 6
        options.Name = "options"
        options.Width = 125
        ' 
        ' type
        ' 
        type.HeaderText = "Type"
        type.MinimumWidth = 6
        type.Name = "type"
        type.Width = 125
        ' 
        ' ErrorProvider1
        ' 
        ErrorProvider1.ContainerControl = Me
        ' 
        ' test
        ' 
        test.AutoSize = True
        test.Font = New Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        test.Location = New Point(650, 45)
        test.Name = "test"
        test.Size = New Size(0, 31)
        test.TabIndex = 18
        ' 
        ' GestionBus
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(970, 576)
        Controls.Add(test)
        Controls.Add(dgvReservation)
        Controls.Add(grptypes)
        Controls.Add(grpoptions)
        Controls.Add(GroupBox1)
        Controls.Add(Label1)
        Name = "GestionBus"
        Text = "Form1"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        CType(txt_places, ComponentModel.ISupportInitialize).EndInit()
        grpoptions.ResumeLayout(False)
        grpoptions.PerformLayout()
        grptypes.ResumeLayout(False)
        grptypes.PerformLayout()
        CType(dgvReservation, ComponentModel.ISupportInitialize).EndInit()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Label1 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents btn_ajouter As Button
    Friend WithEvents time_arrivée As DateTimePicker
    Friend WithEvents time_départ As DateTimePicker
    Friend WithEvents txt_places As NumericUpDown
    Friend WithEvents lstvillearrive As ComboBox
    Friend WithEvents lstvilledepart As ComboBox
    Friend WithEvents lstligne As ComboBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents grpoptions As GroupBox
    Friend WithEvents chk_bus As CheckBox
    Friend WithEvents chk_wifi As CheckBox
    Friend WithEvents chk_climatisation As CheckBox
    Friend WithEvents grptypes As GroupBox
    Friend WithEvents rdnoctume As RadioButton
    Friend WithEvents rdexpress As RadioButton
    Friend WithEvents rdregulier As RadioButton
    Friend WithEvents dgvReservation As DataGridView
    Friend WithEvents ligne As DataGridViewTextBoxColumn
    Friend WithEvents villedepart As DataGridViewTextBoxColumn
    Friend WithEvents villearrive As DataGridViewTextBoxColumn
    Friend WithEvents heure_Depart As DataGridViewTextBoxColumn
    Friend WithEvents heure_Arrive As DataGridViewTextBoxColumn
    Friend WithEvents places As DataGridViewTextBoxColumn
    Friend WithEvents options As DataGridViewTextBoxColumn
    Friend WithEvents type As DataGridViewTextBoxColumn
    Friend WithEvents ErrorProvider1 As ErrorProvider
    Friend WithEvents test As Label

End Class
