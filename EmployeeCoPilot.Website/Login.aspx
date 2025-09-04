<%@ Page Title="" Language="C#" MasterPageFile="~/Masters/MainMaster.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="EmployeeCoPilot.Website.Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-xxl">
        <div class="authentication-wrapper authentication-basic container-p-y">
            <div class="authentication-inner">
                <div class="row">
                    <div class="col-lg-4 col-md-6 col-12 m-auto">
                        <div class="card">
                            <div class="card-body">
                                <div class="d-flex-column text-center">
                                    <h4 class="mb-2">الدخول إلى النظام</h4>
                                    <p><small class="mb-6">الرجاء إدخال اسم المستخدم وكلمة المرور الخاصة بالويندوز</small></p>
                                </div>


                                <div class="mb-3">
                                    <label for="email" class="form-label">إسم المستخدم</label>
                                    <asp:TextBox
                                        type="text" runat="server"
                                        CssClass="form-control"
                                        ID="txtUsername"
                                        name="email-username"
                                        placeholder="أدخل كلمة المستخدم"
                                        autofocus />
                                </div>
                                <div class="mb-3 form-password-toggle">
                                    <div class="d-flex justify-content-between">
                                        <label class="form-label" for="password">كلمة المرور</label>
                                    </div>
                                    <div class="input-group input-group-merge">
                                        <asp:TextBox runat="server"
                                            type="password"
                                            ID="txtPassword"
                                            CssClass="form-control"
                                            name="password"
                                            placeholder="&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;"
                                            aria-describedby="password" />
                                    </div>
                                </div>
                                <div class="mb-3">
                                    <div class="form-check d-flex">
                                        <label class="form-check-label m-2 mt-0 mb-0 mr-0" for="chkRememberMe">تذكرني</label>
                                        <asp:CheckBox runat="server" CssClass="form-check-input" ID="chkRememberMe" />
                                    </div>
                                </div>
                                <div class="mb-3">
                                    <asp:Button ID="btnLogin" runat="server" OnClick="btnLogin_Click" CssClass="btn btn-primary d-grid w-100" Text="الدخول إلى النظام"></asp:Button>
                                </div>
                                <div class="mb-3 text-center">
                                    <span runat="server" class="badge bg-label-danger" id="loginError" visible="false">اسم المستخدم أو كلمة المرور غير صحيحة</span>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
