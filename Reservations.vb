Module Reservations
    Dim nbPlaceDisponible As Integer = 50
    Public Structure Reservation
        Dim ligne As String
        Dim villeDepart As String
        Dim villeArrive As String
        Dim h_Debut As String
        Dim h_Fin As String
        Dim places As Integer
        Dim options As String
        Dim types As String

    End Structure
    Public listesReservation As New List(Of Reservation)
    Public Function AjouterReservation(r As Reservation)
        If r.places <= nbPlaceDisponible Then
            listesReservation.Add(r)
            nbPlaceDisponible = nbPlaceDisponible - r.places
            Return True
        Else
            Return False
        End If
    End Function
End Module
