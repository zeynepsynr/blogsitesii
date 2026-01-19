<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="zeynepwebsite.Register" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-5">
        <div class="row justify-content-center">
            <div class="col-md-6">
                
                <div class="card shadow">
                    <div class="card-header bg-warning text-dark">
                        <h4 class="mb-0">Kayıt Ol</h4>
                    </div>
                    
                    <div class="card-body">
                        
                        <div class="mb-3">
                            <label>Ad Soyad</label>
                            <asp:TextBox ID="txtAd" runat="server" CssClass="form-control" placeholder="Adınız Soyadınız"></asp:TextBox>
                        </div>

                        <div class="mb-3">
                            <label>E-Mail Adresi</label>
                            <asp:TextBox ID="txtMail" runat="server" CssClass="form-control" TextMode="Email" placeholder="ornek@mail.com"></asp:TextBox>
                        </div>

                        <div class="mb-3">
                            <label>Şifre</label>
                            <asp:TextBox ID="txtSifre" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                        </div>

                        <div class="mb-3">
                            <label>Hesap Türü Seçin</label>
                            <asp:DropDownList ID="ddlRol" runat="server" CssClass="form-control">
                                <asp:ListItem Value="Okur">Ben Sadece Okuyucuyum</asp:ListItem>
                                <asp:ListItem Value="Yazar">Yazar Olmak İstiyorum</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <asp:Button ID="btnKayit" runat="server" Text="Kayıt Ol" CssClass="btn btn-dark w-100" OnClick="btnKayit_Click" />
                        
                        <div class="mt-3">
                            <asp:Label ID="lblSonuc" runat="server" Text="" Font-Bold="true"></asp:Label>
                        </div>

                    </div>
                    <div class="card-footer text-center">
                        Zaten üye misin? <a href="Login.aspx">Giriş Yap</a>
                    </div>
                </div>

            </div>
        </div>
    </div>
</asp:Content>
