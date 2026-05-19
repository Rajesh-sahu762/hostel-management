<%@ Page Title="" Language="C#" MasterPageFile="~/admin/MasterPage.master" AutoEventWireup="true" CodeFile="Payment.aspx.cs" Inherits="admin_Payment" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    
<div class="main-content1 p-4">
    <h3 class="mb-4">Payment Management</h3>

    <!-- Payment Table -->
    <div class="card p-3 shadow-sm">
        <table class="table table-hover align-middle">
            <thead class="table-dark">
                <tr>
                    <th>Student</th>
                    <th>Room No</th>
                    <th>Rent Amount (₹)</th>
                    <th>Month</th>
                    <th>Status</th>
                    <th>Action</th>
                </tr>
            </thead>
            <tbody id="paymentTable" runat="server">
                <tr>
                    <td colspan="6" class="text-center text-muted">Loading...</td>
                </tr>
            </tbody>
        </table>
    </div>
</div>

<!-- AJAX Script -->
<script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
<script type="text/javascript">
    function markPaid(id) {
        if (confirm("Mark this payment as Paid?")) {
            $.ajax({
                type: "POST",
                url: "Payment.aspx/MarkAsPaid",
                data: JSON.stringify({ paymentId: id }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    if (response.d === "success") {
                        alert("✅ Payment marked as Paid!");
                        location.reload(true); // force reload (fresh data)
                    } else {
                        alert("Error: " + response.d);
                    }
                },
                error: function () {
                    alert("Error updating payment.");
                }
            });
        }
    }
</script>

</asp:Content>

