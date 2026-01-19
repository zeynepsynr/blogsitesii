<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Iletisim.aspx.cs" Inherits="zeynepwebsite.Iletisim" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-5">
        <div class="row justify-content-center">
            <div class="col-md-8">
                
                <div class="card shadow">
                    <div class="card-header bg-primary text-white">
                        <h3><i class="fas fa-envelope"></i> İletişim / Bize Ulaşın</h3>
                    </div>
                    
                    <div class="card-body">
                        
                        <div class="mb-3">
                            <label>Adınız Soyadınız:</label>
                            <asp:TextBox ID="txtAdSoyad" runat="server" CssClass="form-control" placeholder="Adınız Soyadınız"></asp:TextBox>
                        </div>

                        <div class="mb-3">
                            <label>Mail Adresiniz:</label>
                            <asp:TextBox ID="txtMail" runat="server" CssClass="form-control" placeholder="ornek@mail.com" TextMode="Email"></asp:TextBox>
                        </div>

                        <div class="mb-3">
                            <label>Konu:</label>
                            <asp:TextBox ID="txtKonu" runat="server" CssClass="form-control" placeholder="Mesajınızın Konusu"></asp:TextBox>
                        </div>

                        <div class="mb-3">
                            <label>Mesajınız:</label>
                            <asp:TextBox ID="txtMesaj" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="5" placeholder="Mesajınızı buraya yazın..."></asp:TextBox>
                        </div>

                        <asp:Button ID="btnGonder" runat="server" Text="Mesajı Gönder" CssClass="btn btn-primary w-100" OnClick="btnGonder_Click" />
                        
                        <br /><br />
                        <asp:Label ID="lblSonuc" runat="server" Font-Bold="true"></asp:Label>

                    </div>
                </div>

            </div>
        </div>
    </div>
</asp:Content>
