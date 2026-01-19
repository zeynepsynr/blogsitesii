<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="default.aspx.cs" Inherits="zeynepwebsite._default" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
   <div class="container mt-4">
        <div class="row">
            
            <div class="col-md-3">
                
                <div class="card mb-4">
                    <div class="card-header">Yazar / Yazı Ara</div>
                    <div class="card-body">
                        <div class="input-group">
                            <asp:TextBox ID="txtArama" runat="server" CssClass="form-control" placeholder="Aranacak kelime..."></asp:TextBox>
                            <span class="input-group-btn">
                                 <asp:Button ID="btnAra" runat="server" Text="Ara" CssClass="btn btn-default" OnClick="btnAra_Click" />
                            </span>
                        </div>
                    </div>
                </div>

                <div class="card mb-4">
                    
                    </ul>
                    <div class="card my-4 shadow-sm">
                        <h5 class="card-header bg-dark text-white">Bize Ulaşın</h5>
                             <div class="card-body">
                              <p>Görüşleriniz bizim için değerli. Soru ve önerileriniz için bize mesaj atabilirsiniz.</p>
        
                              <a href='<%= ResolveUrl("~/Iletisim.aspx") %>' class="btn btn-primary w-100">Mesaj Gönder &rarr;</a>
    
                             </div>
                    </div>
                </div>

                <div class="card mb-4">
                    <div class="card-header">Blog Hakkında</div>
                    <div class="card-body">
                        <p>Bu blog sitesi ASP.NET Web Forms ile geliştirilmiş, kullanıcı etkileşimli bir projedir.</p>
                    </div>
                </div>

            </div>

            <div class="col-md-9">
                
                <h2 class="mb-3">Son Yazılar</h2>

                <asp:Repeater ID="Repeater1" runat="server">
                    <ItemTemplate>
                        <div class="card mb-4 shadow-sm"> 
                            <div class="card-body">
                                <h3 class="card-title"><%# Eval("Baslik") %></h3>
                                <p class="card-text text-muted">
                                    <small>
                                        Yazar: <strong><%# Eval("AdSoyad") %></strong> | 
                                        <%# Eval("YayinTarihi", "{0:dd MMMM yyyy}") %> </small>
                                </p>
                                <p class="card-text">
                                    <%# Eval("Icerik").ToString().Length > 200 ? Eval("Icerik").ToString().Substring(0, 200) + "..." : Eval("Icerik") %>
                                </p>
                                <a href="YaziDetay.aspx?id=<%# Eval("YaziID") %>" class="btn btn-primary btn-sm">Devamını Oku &rarr;</a>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>

            </div>

        </div>
    </div>
</asp:Content>
