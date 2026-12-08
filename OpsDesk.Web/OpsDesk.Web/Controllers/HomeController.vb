
Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient

Public Class HomeController
    Inherits System.Web.Mvc.Controller

    Function Index() As ActionResult

        Dim tickets As New DataTable()

        Dim connectionString As String =
            ConfigurationManager.ConnectionStrings("OpsDeskConnection").ConnectionString

        Using connection As New SqlConnection(connectionString)

            Dim query As String =
                "SELECT TicketId, TicketNumber, Title, Description, Status, CreatedDate " &
                "FROM dbo.Tickets ORDER BY TicketId"

            Using command As New SqlCommand(query, connection)

                Using adapter As New SqlDataAdapter(command)
                    adapter.Fill(tickets)
                End Using

            End Using

        End Using

        Return View(tickets)

    End Function

    Function About() As ActionResult
        ViewData("Message") = "Your application description page."
        Return View()
    End Function

    Function Contact() As ActionResult
        ViewData("Message") = "Your contact page."
        Return View()
    End Function

End Class
