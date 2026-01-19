<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="zeynepwebsite.Login" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-5">
        <div class="row justify-content-center">
            <div class="col-md-5">
                
                <div class="card shadow">
                    <div class="card-header bg-primary text-white">
                        <h4 class="mb-0"><i class="fas fa-sign-in-alt"></i> Giriş Yap</h4>
                    </div>
                    
                    <div class="card-body">
                        
                        <div class="mb-3">
                            <label>E-Mail Adresi</label>
                            <asp:TextBox ID="txtMail" runat="server" CssClass="form-control" TextMode="Email" placeholder="mail@adresiniz.com"></asp:TextBox>
                        </div>

                        <div class="mb-3">
                            <label>Şifre</label>
                            <asp:TextBox ID="txtSifre" runat="server" CssClass="form-control" TextMode="Password" placeholder="******"></asp:TextBox>
                        </div>

                        <asp:Button ID="btnGiris" runat="server" Text="Giriş Yap" 
                            CssClass="btn btn-primary w-100" OnClick="btnGiris_Click" />
                        
                        <div class="mt-3 text-center">
                            <asp:Label ID="lblHata" runat="server" Text="" ForeColor="Red" Font-Bold="true"></asp:Label>
                        </div>

                    </div>
                    <div class="card-footer text-center">
                        Hesabın yok mu? <a href="Register.aspx">Kayıt Ol</a>
                    </div>
                </div>

            </div>
        </div>
    </div>
</asp:Content>
