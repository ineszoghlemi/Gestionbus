Imports System.Numerics

Public Class GestionBus
    Private Sub btn_ajouter_Click(sender As Object, e As EventArgs) Handles btn_ajouter.Click
        Dim r As Reservation
        If lstligne.SelectedIndex = -1 Then
            ErrorProvider1.SetError(lstligne, "veuillez selectionner une ligne")
        End If
        r.ligne = lstligne.Text
        If lstvillearrive.SelectedIndex = -1 Then
            ErrorProvider1.SetError(lstvillearrive, "veuillez selectionner une ville d'arrivée")
        End If
        r.villeArrive = lstvillearrive.Text
        If lstvilledepart.SelectedIndex = -1 Then
            ErrorProvider1.SetError(lstvilledepart, "veuillez selectionner une ville départ")
        End If
        r.villeDepart = lstvilledepart.Text
        If lstvilledepart.Text = lstvillearrive.Text Then
            ErrorProvider1.SetError(lstvilledepart, "veuillez selectionner une ville départ différente")
        End If

        r.options = ""
        For Each ctrl In grpoptions.Controls
            If ctrl.Checked Then
                r.options = ctrl.text + " et " + r.options
            End If

        Next
        For Each ctrl In grptypes.Controls
            If ctrl.Checked Then
                r.types = ctrl.text
            End If

        Next


        r.places = txt_places.Value
        r.h_Debut = time_départ.Text
        r.h_Fin = time_arrivée.Text


        AjouterReservation(r)
        MAJ_DGV()
        init()
    End Sub
    Private Sub init()
        lstvilledepart.ResetText()
        lstvillearrive.ResetText()
        lstligne.ResetText()
        txt_places.ResetText()
        time_départ.ResetText()
        time_arrivée.ResetText()
        For Each ctrl In grptypes.Controls
            ctrl.Checked = False
        Next
        For Each ctrl In grpoptions.Controls
            ctrl.Checked = False
        Next

    End Sub
    Private Sub MAJ_DGV()
        dgvReservation.Rows.Clear()
        For Each r As Reservation In listesReservation
            dgvReservation.Rows.Add(r.ligne, r.villeDepart, r.villeArrive, r.h_Debut, r.h_Fin, r.places, r.options, r.types)
        Next
    End Sub


End Class
