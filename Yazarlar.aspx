<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Yazarlar.aspx.cs" Inherits="zeynepwebsite.Yazarlar" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container">
        <h2 style="margin-bottom: 20px;">Yazarlarımız</h2>
        
        <div class="row">
            <asp:Repeater ID="rpYazarlar" runat="server">
                <ItemTemplate>
                    
                    <div class="col-md-4" style="margin-bottom: 30px;">
                        <div class="thumbnail" style="padding: 15px; text-align: center; border-radius: 10px; background-color: #f9f9f9;">
                            
                            <img src="<%# Eval("ProfilResmi") == null ? "images/user_default.png" : Eval("ProfilResmi") %>" 
                                 alt="Yazar Resmi" 
                                 style="width: 100px; height: 100px; border-radius: 50%; object-fit: cover; margin-bottom: 10px;" />
                            
                            <h3 style="color: #333;"><%# Eval("AdSoyad") %></h3>
                            
                            <p style="color: #666; height: 60px; overflow: hidden;">
                                <%# Eval("Hakkinda") %>
                            </p>
                            
                            <a href="YazarYazilari.aspx?id=<%# Eval("KullaniciID") %>" class="btn btn-primary btn-block">
                                Yazılarını İncele
                            </a>

                        </div>
                    </div>

                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
</asp:Content>
