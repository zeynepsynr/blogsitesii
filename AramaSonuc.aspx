<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AramaSonuc.aspx.cs" Inherits="zeynepwebsite.AramaSonuc" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="well">
        <h3>
            Arama Sonuçları: 
            <asp:Label ID="lblAranan" runat="server" ForeColor="Red"></asp:Label>
        </h3>
    </div>

    <asp:Repeater ID="rpSonuc" runat="server">
        <ItemTemplate>
            
            <div class="blog-post">
                <h2 class="blog-post-title"><%# Eval("Baslik") %></h2>
                
                <p class="blog-post-meta">
                    <%# Eval("YayinTarihi") %> - Yazar: <%# Eval("Yazar") %>
                </p> 
                
                <p><%# Eval("Icerik") %></p> 
                
                <a href="YaziDetay.aspx?id=<%# Eval("YaziID") %>" class="btn btn-primary">Devamını Oku</a>
                
                <hr />
            </div>

        </ItemTemplate>
    </asp:Repeater>

    <asp:Label ID="lblBulunamadi" runat="server" Text="Aradığınız kriterlere uygun yazı bulunamadı." Visible="false" Font-Bold="true" ForeColor="Red"></asp:Label>
</asp:Content>
