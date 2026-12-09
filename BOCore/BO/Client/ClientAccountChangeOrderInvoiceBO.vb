Imports System.ComponentModel.DataAnnotations
Public Class ClientAccountChangeOrderInvoiceBO
    Public Sub New()

    End Sub
    Private _clientaccountid As Integer
    Public Property ClientAccountId() As Integer
        Get
            Return _clientaccountid
        End Get
        Set(ByVal value As Integer)
            _clientaccountid = value
        End Set
    End Property
    Private _coid As Integer
    Public Property ChangeOrderId() As Integer
        Get
            Return _coid
        End Get
        Set(ByVal value As Integer)
            _coid = value
        End Set
    End Property
    Private _codId As Integer
    Public Property ChangeOrderDetailId() As Integer
        Get
            Return _codId
        End Get
        Set(ByVal value As Integer)
            _codId = value
        End Set
    End Property
    ''' <summary>Termijn van het facturatieplan die met deze selectie gefactureerd wordt (Nothing = oude WO zonder plan).</summary>
    Public Property ChangeOrderPaymentTermId As Integer?
    Private _companyId As Integer
    Public Property CompanyId() As Integer
        Get
            Return _companyId
        End Get
        Set(ByVal value As Integer)
            _companyId = value
        End Set
    End Property
    Private _percentage As Decimal
    Public Property Percentage() As Decimal
        Get
            Return _percentage
        End Get
        Set(ByVal value As Decimal)
            _percentage = value
        End Set
    End Property
End Class
