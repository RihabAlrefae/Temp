<%@ Page Title="" Language="C#" MasterPageFile="~/Masters/MainMaster.Master" AutoEventWireup="true" CodeBehind="TestReport.aspx.cs" Inherits="EmployeeCoPilot.Website.TestReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="/Assets/Js/ApplicationForm-01.js"></script>
    <button id="btn1" onclick="event.preventDefault(); initForm('UserProfile');" class="btn btn-primary">Click Me!</button>

    <button type="button" onclick="event.preventDefault(); loadScript('UserProfile.1.0.js');" class="btn btn-primary">Load Script1</button>

    <button type="button" onclick="event.preventDefault(); loadScript('UserProfile.2.0.js');" class="btn btn-primary">Load Script2</button>

    <button type="button" onclick="event.preventDefault(); callFun1();" class="btn btn-primary">Call 1</button>

    

    <button id="btn11" onclick="event.preventDefault(); authenticate();" class="btn btn-primary">Click Me!111</button>

    <div data-div="true" id="administrationDiv">
    </div>

    <script>

</script>

</asp:Content>
