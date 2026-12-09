Imports System.Configuration
Imports System.Data.SqlClient
Imports System.Web

' Promobadge per project (door CPMCore beheerd, tab "SEO & website"; zie _migrations/184_ProjectWebsitePromo.sql).
' Design-handoff "Promobadge - toepassing": één badge per project, als zegel (op een beeld), lint (bij tekst of prijs)
' of pill (in kaarten en de prijslijst), met een i-knop die de voorwaarden toont en een uitlegblok "Actie".
Public Class ProjectPromo
    Public Property ProjectId As Integer
    Public Property FromDate As Date?
    Public Property UntilDate As Date?
    ' goud | groen | wit
    Public Property Tone As String = "goud"
    Public Property Tilt As Boolean = True
    Public Property Value As String
    Public Property ShortText As String
    Public Property Title As String
    Public Property Subtitle As String
    Public Property InfoTitle As String
    Public Property InfoText As String
    Public Property InfoLinkText As String
    Public Property PriceNote As String
    ' Plaatsen
    Public Property ListSeal As Boolean = True
    Public Property ListText As Boolean = True
    Public Property DetailSeal As Boolean = True
    Public Property DetailRibbon As Boolean = True
    Public Property DetailPriceList As Boolean = True
    ' Uitlegblok "Actie"
    Public Property ExplainTitle As String
    Public Property ExplainText As String
    Public Property ExplainNote As String
    Public Property ExplainCta As String
    Public Property Conditions As New List(Of V4TitleText)

    ' Zichtbaar op deze dag: er is een waarde en de dag valt binnen de (optionele) periode, grenzen inclusief.
    Public Function IsVisibleOn(day As Date) As Boolean
        If String.IsNullOrWhiteSpace(Value) Then Return False
        If FromDate.HasValue AndAlso day.Date < FromDate.Value.Date Then Return False
        If UntilDate.HasValue AndAlso day.Date > UntilDate.Value.Date Then Return False
        Return True
    End Function

    Public ReadOnly Property HasInfo As Boolean
        Get
            Return Not String.IsNullOrWhiteSpace(InfoText)
        End Get
    End Property

    Public ReadOnly Property HasExplain As Boolean
        Get
            Return Not String.IsNullOrWhiteSpace(ExplainTitle) OrElse Not String.IsNullOrWhiteSpace(ExplainText) OrElse Conditions.Count > 0
        End Get
    End Property
End Class

Public Class ProjectPromoReader
    Private Const CacheKey As String = "promobadge-alle"
    Private Const CacheMinutes As Integer = 5

    ' Alle actieve badges in één round-trip (kleine set: enkel projecten met PromoActive = 1), 5 minuten gecachet.
    ' De periode wordt bij het tonen gecontroleerd (IsVisibleOn), niet bij het lezen, zodat de cache een datumgrens niet mist.
    ' Bestaan de kolommen nog niet (migratie 184 niet gedraaid) of is de databank even weg: geen badges, de pagina werkt gewoon.
    Public Shared Function LoadAll() As Dictionary(Of Integer, ProjectPromo)
        Dim cached = TryCast(HttpRuntime.Cache.Get(CacheKey), Dictionary(Of Integer, ProjectPromo))
        If cached IsNot Nothing Then Return cached

        Dim result As New Dictionary(Of Integer, ProjectPromo)
        Try
            result = Query()
        Catch
            result = New Dictionary(Of Integer, ProjectPromo)
        End Try
        HttpRuntime.Cache.Insert(CacheKey, result, Nothing, DateTime.UtcNow.AddMinutes(CacheMinutes), System.Web.Caching.Cache.NoSlidingExpiration)
        Return result
    End Function

    ' Badge van één project als ze vandaag zichtbaar is, anders Nothing.
    Public Shared Function VisibleFor(projectId As Integer) As ProjectPromo
        Dim promo As ProjectPromo = Nothing
        If LoadAll().TryGetValue(projectId, promo) AndAlso promo.IsVisibleOn(Date.Today) Then Return promo
        Return Nothing
    End Function

    Private Shared Function Query() As Dictionary(Of Integer, ProjectPromo)
        Const sql As String =
            "SELECT ProjectId, PromoFrom, PromoUntil, PromoTone, PromoTilt, PromoValue, PromoShort, PromoTitle, PromoSubtitle, " &
            "PromoInfoTitle, PromoInfoText, PromoInfoLinkText, PromoPriceNote, PromoPlacesJson, " &
            "PromoExplainTitle, PromoExplainText, PromoExplainNote, PromoExplainCta " &
            "FROM dbo.ProjectWebsite WHERE PromoActive = 1;" &
            "SELECT c.ProjectId, c.Title, c.[Text] FROM dbo.ProjectWebsitePromoCondition c " &
            "JOIN dbo.ProjectWebsite w ON w.ProjectId = c.ProjectId AND w.PromoActive = 1 ORDER BY c.ProjectId, c.SortOrder, c.Id;"
        Dim result As New Dictionary(Of Integer, ProjectPromo)
        Using conn As New SqlConnection(ConfigurationManager.ConnectionStrings("testdbSql").ConnectionString)
            conn.Open()
            Using cmd As New SqlCommand(sql, conn)
                Using r = cmd.ExecuteReader()
                    Dim s As Func(Of Integer, String) = Function(i) If(r.IsDBNull(i), Nothing, r.GetString(i))
                    While r.Read()
                        Dim p As New ProjectPromo With {
                            .ProjectId = r.GetInt32(0),
                            .FromDate = If(r.IsDBNull(1), CType(Nothing, Date?), r.GetDateTime(1)),
                            .UntilDate = If(r.IsDBNull(2), CType(Nothing, Date?), r.GetDateTime(2)),
                            .Tone = NormalizeTone(s(3)),
                            .Tilt = r.IsDBNull(4) OrElse r.GetBoolean(4),
                            .Value = s(5), .ShortText = s(6), .Title = s(7), .Subtitle = s(8),
                            .InfoTitle = s(9), .InfoText = s(10), .InfoLinkText = s(11), .PriceNote = s(12),
                            .ExplainTitle = s(14), .ExplainText = s(15), .ExplainNote = s(16), .ExplainCta = s(17)
                        }
                        ApplyPlaces(p, s(13))
                        result(p.ProjectId) = p
                    End While
                    If r.NextResult() Then
                        While r.Read()
                            Dim p As ProjectPromo = Nothing
                            If result.TryGetValue(r.GetInt32(0), p) Then
                                p.Conditions.Add(New V4TitleText With {.Title = r.GetString(1), .Text = If(r.IsDBNull(2), "", r.GetString(2))})
                            End If
                        End While
                    End If
                End Using
            End Using
        End Using
        Return result
    End Function

    Private Shared Function NormalizeTone(tone As String) As String
        Dim t = If(tone, "").Trim().ToLowerInvariant()
        Return If(t = "groen" OrElse t = "wit", t, "goud")
    End Function

    ' {"listSeal":true,...}; ontbrekende sleutel of onleesbare JSON = aan
    Private Shared Sub ApplyPlaces(p As ProjectPromo, json As String)
        If String.IsNullOrWhiteSpace(json) Then Return
        Try
            Dim d = New System.Web.Script.Serialization.JavaScriptSerializer().Deserialize(Of Dictionary(Of String, Object))(json)
            Dim read As Func(Of String, Boolean) = Function(k) Not d.ContainsKey(k) OrElse Not (TypeOf d(k) Is Boolean) OrElse CBool(d(k))
            p.ListSeal = read("listSeal")
            p.ListText = read("listText")
            p.DetailSeal = read("detailSeal")
            p.DetailRibbon = read("detailRibbon")
            p.DetailPriceList = read("detailPriceList")
        Catch
            ' onleesbaar: overal aan
        End Try
    End Sub
End Class

' HTML van de promobadge in één van de drie vormen. Bewust server-side (SEO, geen layout-sprong); promobadge.js regelt
' enkel het infovenster. Stijlen: Content/promobadge.css.
'   vorm      : "zegel" (rond, enkel op een beeld, hele zegel is de link) | "notitie" (rustige regel bij prijs, intro of
'               prijslijst) | "lint" (één keer, als kop van het uitlegblok) | "pill" (kleine kaartjes)
'   groot     : grotere zegel/lint (uitgelicht project, projectpagina)
'   showInfo  : i-knop met infovenster, enkel bij notitie en lint (zegel en pill hebben nooit een i-knop) en enkel als er
'               infotekst is; nooit binnen een link zoals een projectkaart
'   infoRight : het venster lijnt rechts uit (voor een badge tegen de rechterrand)
'   onImage   : schaduw onder lint/pill op een foto
'   infoLink  : doel van de link in het venster (bv. "#actie"); leeg = geen link
'   href      : maakt de zegel klikbaar (bv. "#actie")
'   subOverride: andere tekst in de notitie in plaats van de ondertitel (bv. de zin onder de prijslijst)
Public Module PromoBadgeHtml
    Private Function E(s As String) As String
        Return HttpUtility.HtmlEncode(If(s, ""))
    End Function

    Private Function NextId() As String
        Dim ctx = HttpContext.Current
        Dim n As Integer = 0
        If ctx IsNot Nothing Then
            n = CInt(If(ctx.Items("pb-n"), 0)) + 1
            ctx.Items("pb-n") = n
        End If
        Return "pb-pop-" & n
    End Function

    Public Function Render(promo As ProjectPromo, vorm As String,
                           Optional groot As Boolean = False, Optional showInfo As Boolean = False,
                           Optional infoRight As Boolean = False, Optional onImage As Boolean = False,
                           Optional infoLink As String = Nothing, Optional extraClass As String = Nothing,
                           Optional href As String = Nothing, Optional subOverride As String = Nothing) As IHtmlString
        If promo Is Nothing OrElse String.IsNullOrWhiteSpace(promo.Value) Then Return New HtmlString("")
        Dim withInfo As Boolean = showInfo AndAlso promo.HasInfo AndAlso (vorm = "lint" OrElse vorm = "notitie")
        Dim cls As New List(Of String) From {"pb", "pb--" & vorm, "pb--" & promo.Tone}
        If groot Then cls.Add("pb--groot")
        If vorm = "zegel" AndAlso Not promo.Tilt Then cls.Add("pb--flat")
        If onImage Then cls.Add("pb--opbeeld")
        If infoRight Then cls.Add("pb--info-rechts")
        If Not String.IsNullOrWhiteSpace(extraClass) Then cls.Add(extraClass)

        Dim shortText As String = If(String.IsNullOrWhiteSpace(promo.ShortText), promo.Title, promo.ShortText)
        Dim title As String = If(String.IsNullOrWhiteSpace(promo.Title), promo.ShortText, promo.Title)
        Dim infoTitle As String = If(String.IsNullOrWhiteSpace(promo.InfoTitle), (promo.Value & " " & If(title, "")).Trim(), promo.InfoTitle)
        Dim popId As String = If(withInfo, NextId(), "")
        Dim button As String = ""
        If withInfo Then
            button = "<button type=""button"" class=""pb-info"" data-pb-toggle aria-expanded=""false"" aria-controls=""" & popId & """ aria-label=""Voorwaarden: " & E(infoTitle) & """><span class=""pb-info__i"" aria-hidden=""true"">i</span></button>"
        End If

        Dim sb As New System.Text.StringBuilder()
        sb.Append("<span class=""").Append(String.Join(" ", cls)).Append(""">")
        Select Case vorm
            Case "zegel"
                sb.Append("<span class=""pb-seal"">")
                sb.Append("<span class=""pb-seal__ring"" aria-hidden=""true""></span>")
                sb.Append("<span class=""pb-seal__v"">").Append(E(promo.Value)).Append("</span>")
                If Not String.IsNullOrWhiteSpace(shortText) Then sb.Append("<span class=""pb-seal__k"">").Append(E(shortText)).Append("</span>")
                If Not String.IsNullOrWhiteSpace(promo.Subtitle) Then sb.Append("<span class=""pb-seal__s"">").Append(E(promo.Subtitle)).Append("</span>")
                If Not String.IsNullOrWhiteSpace(href) Then
                    sb.Append("<a class=""pb-seal__link"" href=""").Append(HttpUtility.HtmlAttributeEncode(href)).Append(""" aria-label=""")
                    sb.Append(E((promo.Value & " " & If(shortText, "") & ", " & If(promo.Subtitle, "") & ": lees de voorwaarden").Replace(" , ", ", "))).Append("""></a>")
                End If
                sb.Append("</span>")
            Case "notitie"
                Dim noteSub As String = If(subOverride, promo.Subtitle)
                sb.Append("<span class=""pb-note"">")
                sb.Append("<span class=""pb-note__v"" aria-hidden=""true"">").Append(E(promo.Value)).Append("</span>")
                sb.Append("<span class=""pb-note__t"">")
                If Not String.IsNullOrWhiteSpace(title) Then sb.Append("<strong>").Append(E(title)).Append("</strong>")
                If Not String.IsNullOrWhiteSpace(noteSub) Then sb.Append(" <span class=""pb-sub"">").Append(E(noteSub)).Append("</span>")
                sb.Append("</span>")
                sb.Append(button)
                sb.Append("</span>")
            Case "lint"
                sb.Append("<span class=""pb-ribbon"">")
                sb.Append("<span class=""pb-a"">").Append(E(promo.Value)).Append("</span>")
                sb.Append("<span class=""pb-ribbon__b"">")
                If Not String.IsNullOrWhiteSpace(title) Then sb.Append("<span class=""pb-ribbon__t"">").Append(E(title)).Append("</span>")
                If Not String.IsNullOrWhiteSpace(promo.Subtitle) Then sb.Append("<span class=""pb-sub"">").Append(E(promo.Subtitle)).Append("</span>")
                sb.Append("</span>")
                sb.Append(button)
                sb.Append("</span>")
            Case Else ' pill
                sb.Append("<span class=""pb-pill"">")
                sb.Append("<span class=""pb-a"">").Append(E(promo.Value)).Append("</span>")
                sb.Append("<span class=""pb-pill__txt"">")
                If Not String.IsNullOrWhiteSpace(shortText) Then sb.Append("<b>").Append(E(shortText)).Append("</b>")
                If Not String.IsNullOrWhiteSpace(promo.Subtitle) Then sb.Append("<span class=""pb-sub"">").Append(If(String.IsNullOrWhiteSpace(shortText), "", " · ")).Append(E(promo.Subtitle)).Append("</span>")
                sb.Append("</span>")
                sb.Append(button)
                sb.Append("</span>")
        End Select

        If withInfo Then
            sb.Append("<span class=""pb-pop"" id=""").Append(popId).Append(""" role=""dialog"" aria-label=""").Append(E(infoTitle)).Append(""" hidden>")
            sb.Append("<span class=""pb-pop__head""><span class=""pb-pop__title"">").Append(E(infoTitle)).Append("</span>")
            sb.Append("<button type=""button"" class=""pb-pop__close"" data-pb-close aria-label=""Sluiten""><span aria-hidden=""true"">&times;</span></button></span>")
            sb.Append("<span class=""pb-pop__text"">").Append(E(promo.InfoText.Trim())).Append("</span>")
            If Not String.IsNullOrWhiteSpace(infoLink) Then
                Dim linkText As String = If(String.IsNullOrWhiteSpace(promo.InfoLinkText), "Lees alle voorwaarden", promo.InfoLinkText)
                sb.Append("<a class=""pb-pop__link"" data-pb-close href=""").Append(HttpUtility.HtmlAttributeEncode(infoLink)).Append(""">").Append(E(linkText)).Append("</a>")
            End If
            sb.Append("</span>")
        End If
        sb.Append("</span>")
        Return New HtmlString(sb.ToString())
    End Function
End Module
