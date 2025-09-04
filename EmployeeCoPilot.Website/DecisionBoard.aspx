<%@ Page Title="" Language="C#" MasterPageFile="~/Masters/MainMaster.Master" AutoEventWireup="true" CodeBehind="DecisionBoard.aspx.cs" Inherits="EmployeeCoPilot.Website.DecisionBoard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="https://cdn.jsdelivr.net/npm/apexcharts"></script>


    <!-- Navbar -->
    <div id="topMenu">
        <div class="row">
            <div class="col-12">
                <div class="d-flex justify-content-center">
                    <div class="bg-info w-75 heroSection text-center">
                        <div class="d-flex justify-content-between">
                            <div>
                                <asp:Label ID="lblLoggedInUser" runat="server"></asp:Label>
                            </div>
                            <h3 class="text-white mt-2" id="topTitle"></h3>
                            <div class="m-1">
                                <asp:LinkButton ID="btnLogout" Visible="false" runat="server" CssClass="btn rounded-pill btn-icon btn-dark" OnClick="btnLogout_Click"><span class="bx bx-log-out"></span></asp:LinkButton>
                            </div>
                        </div>
                    </div>

                </div>
                <div class="fs-6 text-gray text-center"><span id="slagonText" class="fs-5 fw-bold text-gray"></span></div>
            </div>
        </div>
    </div>

    <div class="d-flex flex-column p-4">
        <div class="pb-0" id="workspacesList">
        </div>
        <div class="card" style="border-top-left-radius: 0px; border-top-right-radius: 0px;">
            <div class="chat-container">
                <div class="tab-main" id="workspace">
                    <div class="text-center">
                        <div class="demo-inline-spacing">
                            <div class="spinner-grow text-success" role="status">
                                <span class="visually-hidden">Loading...</span>
                            </div>
                            <div class="spinner-grow text-danger" role="status">
                                <span class="visually-hidden">Loading...</span>
                            </div>
                            <div class="spinner-grow text-warning" role="status">
                                <span class="visually-hidden">Loading...</span>
                            </div>
                        </div>
                    </div>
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
