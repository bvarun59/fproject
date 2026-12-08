
@ModelType System.Data.DataTable

@Code
    ViewData("Title") = "OpsDesk Ticket Dashboard"
End Code

<h2>OpsDesk - Ticket Dashboard</h2>

<p>Enterprise IT Support Requests</p>

<table class="table table-bordered table-striped">
    <thead>
        <tr>
            <th>Ticket Number</th>
            <th>Title</th>
            <th>Description</th>
            <th>Status</th>
            <th>Created Date</th>
        </tr>
    </thead>

    <tbody>
        @For Each ticket As System.Data.DataRow In Model.Rows
            @<tr>
                <td>@ticket("TicketNumber")</td>
                <td>@ticket("Title")</td>
                <td>@ticket("Description")</td>
                <td>@ticket("Status")</td>
                <td>@Convert.ToDateTime(ticket("CreatedDate")).ToString("dd-MMM-yyyy HH:mm")</td>
            </tr>
        Next
    </tbody>
</table>
