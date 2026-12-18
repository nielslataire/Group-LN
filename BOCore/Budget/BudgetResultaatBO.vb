Namespace Budget

    Public Class BudgetKostenPostBO
        Public Property Omschrijving As String
        Public Property Bedrag As Decimal
        Public Property Percentage As Decimal
        Public Property IsPerc As Boolean
        Public Property BasisBedrag As Decimal
        ''' <summary>De activiteit (tabel Activity) waaronder deze post valt, voor de koppeling met contracten en facturen; leeg = geen vaste activiteit.</summary>
        Public Property ActivityId As Integer?
    End Class

    Public Class BudgetResultaatBO
        Public Property BudgetVersieId As Integer
        Public Property VersieNaam As String
        ''' <summary>Scenario waarvoor dit resultaat berekend is: A klassieke aankoop, B opstal alles tijdig verkocht, T opstal tussenscenario, C opstal niets tijdig verkocht.</summary>
        Public Property Scenario As String = "A"
        Public Property ScenarioNaam As String
        Public Property Versienummer As Integer
        Public Property AantalEenheden As Integer
        ''' <summary>Woon-/commerciële eenheden: vermenigvuldiger voor activiteitlijn-totalen.</summary>
        Public Property AantalWoonCommEenheden As Integer
        Public Property TotaalGBA As Decimal

        Public Property TotaalBouw As Decimal
        ''' <summary>Grondgebonden posten die geen forfait zijn: de aankoopprijs van de grond (okt. 2026 — stond voordien nergens in de kostprijs).</summary>
        Public Property Grond As New List(Of BudgetKostenPostBO)
        Public Property KostenOpBouw As New List(Of BudgetKostenPostBO)
        Public Property Forfaits As New List(Of BudgetKostenPostBO)
        Public Property Financiering As New List(Of BudgetKostenPostBO)
        Public Property Onvoorzien As Decimal

        ''' <summary>Verkoopkant (voorstel + verkooplijnen); Nothing als niet opgehaald.</summary>
        Public Property Verkoop As BudgetVerkoopSamenvattingBO

        Public ReadOnly Property TotaalKosten As Decimal
            Get
                Return TotaalBouw _
                    + Grond.Sum(Function(k) k.Bedrag) _
                    + KostenOpBouw.Sum(Function(k) k.Bedrag) _
                    + Forfaits.Sum(Function(k) k.Bedrag) _
                    + Financiering.Sum(Function(k) k.Bedrag) _
                    + Onvoorzien
            End Get
        End Property

        Public ReadOnly Property TotaalPerEenheid As Decimal
            Get
                Return If(AantalEenheden > 0, TotaalKosten / AantalEenheden, 0D)
            End Get
        End Property

        Public ReadOnly Property TotaalPerM2GBA As Decimal
            Get
                Return If(TotaalGBA > 0, TotaalKosten / TotaalGBA, 0D)
            End Get
        End Property
    End Class

End Namespace
