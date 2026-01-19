<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="YazarYazilari.aspx.cs" Inherits="zeynepwebsite.YazarYazilari" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="well">
        <h3>
            <asp:Label ID="lblYazarAdi" runat="server" ForeColor="#d9534f"></asp:Label> 
            isimli yazarın paylaşımları
        </h3>
    </div>

    <asp:Repeater ID="rpYazarYazilari" runat="server">
        <ItemTemplate>
            
            <div class="blog-post">
                <h2 class="blog-post-title"><%# Eval("Baslik") %></h2>
                
                <p class="blog-post-meta">
                    <%# Eval("YayinTarihi") %> - Yazar: <strong><%# Eval("Yazar") %></strong>
                </p> 
                
                <p><%# Eval("Icerik") %></p> 
                
                <a href="YaziDetay.aspx?id=<%# Eval("YaziID") %>" class="btn btn-primary">Devamını Oku</a>
                
                <hr />
            </div>

        </ItemTemplate>
    </asp:Repeater>

    <asp:Label ID="lblUyari" runat="server" Text="Bu yazar henüz hiç yazı paylaşmamış." Visible="false" Font-Bold="true"></asp:Label>
</asp:Content>
