<%@ Page Title="" Language="C#" MasterPageFile="~/Masters/MainMaster.Master" AutoEventWireup="true" CodeBehind="MyForm.aspx.cs" Inherits="EmployeeCoPilot.Website.MyForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <%--    <script src="/Assets/Js/ApexChart.1.0.js"></script>--%>
    <script src="https://cdn.jsdelivr.net/npm/apexcharts"></script>

    

    <div class="d-flex flex-column p-4">
        <div class="pb-0" id="workspacesList">
        </div>
        <div class="card" style="border-top-left-radius: 0px; border-top-right-radius: 0px;">
            <div class="chat-container">
                <div class="tab-main" id="workspace">
                </div>
            </div>
        </div>
    </div>

    <script>
        getWorkspacesList();
        document.addEventListener("DOMContentLoaded", function () {
            populateCard();
        });


    </script>
</asp:Content>
