<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="YaziDetay.aspx.cs" Inherits="zeynepwebsite.YaziDetay" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <div class="row justify-content-center">
            <div class="col-md-9">
                
                <div class="card shadow-sm">
                    <div class="card-body">
                        
                        <h1 class="card-title mb-3">
                            <asp:Label ID="lblBaslik" runat="server" Text=""></asp:Label>
                        </h1>
                        
                        <div class="text-muted mb-4" style="font-size: 0.9rem;">
                            <i class="fas fa-calendar-alt"></i> 
                            <asp:Label ID="lblTarih" runat="server" Text=""></asp:Label>
                            
                            &nbsp; | &nbsp;
                            
                            <i class="fas fa-user"></i> 
                            <asp:Label ID="lblYazar" runat="server" Text=""></asp:Label>

                            &nbsp; | &nbsp;

                            <i class="fas fa-eye"></i> 
                            <asp:Label ID="lblOkunma" runat="server" Text=""></asp:Label> Okunma
                        </div>

                        <hr />

                        <div class="card-text mt-4" style="line-height: 1.8; font-size: 1.1rem;">
                            <asp:Label ID="lblIcerik" runat="server" Text=""></asp:Label>
                        </div>

                    </div>
                </div>
                
                <div class="mt-3">
                    <a href="Default.aspx" class="btn btn-secondary">&larr; Ana Sayfaya Dön</a>
                </div>
                <div class="row justify-content-center mt-5">
    <div class="col-md-9">

        <div class="card bg-light mb-4">
            <div class="card-body">
                <h4 class="card-title">Yorum Yap</h4>
                
                <div class="mb-3">
                    <label>Adınız Soyadınız:</label>
                    <asp:TextBox ID="txtAdSoyad" runat="server" CssClass="form-control" placeholder="Adınız Soyadınız" required></asp:TextBox>
                </div>
                
                <div class="mb-3">
                    <label>Yorumunuz:</label>
                    <asp:TextBox ID="txtYorum" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" placeholder="Yorumunuzu buraya yazın..." required></asp:TextBox>
                </div>
                
                <asp:Button ID="btnYorumYap" runat="server" Text="Yorumu Gönder" CssClass="btn btn-primary" OnClick="btnYorumYap_Click" />
            </div>
        </div>

        <h4>Yorumlar</h4>
        <hr />
        
        <asp:Repeater ID="Repeater1" runat="server">
            <ItemTemplate>
                
                <div class="card mb-3 shadow-sm border-0">
                    <div class="card-body">
                        <h5 class="card-title text-primary"><%# Eval("AdSoyad") %></h5>
                        
                        <h6 class="card-subtitle mb-2 text-muted" style="font-size:0.8rem">
                            <i class="far fa-clock"></i> <%# Eval("YorumTarihi") %>
                        </h6>
                        
                        <p class="card-text"><%# Eval("YorumIcerik") %></p>
                    </div>
                </div>

            </ItemTemplate>
        </asp:Repeater>
        
        <asp:Panel ID="pnlYorumYok" runat="server" Visible="false">
            <div class="alert alert-info">Bu yazıya henüz yorum yapılmamış. İlk yorumu sen yap!</div>
        </asp:Panel>

    </div>
</div>

            </div>
        </div>
    </div>
</asp:Content>
