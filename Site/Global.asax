<%@ Application Language="VB" %>
<%@ Import Namespace="Resources" %>

<script runat="server">

    Sub Application_Start(ByVal sender As Object, ByVal e As EventArgs)
        ' Code that runs on application startup
    End Sub
    
    Sub Application_End(ByVal sender As Object, ByVal e As EventArgs)
        ' Code that runs on application shutdown
    End Sub
        
    Sub Application_Error(ByVal sender As Object, ByVal e As EventArgs)
        ' Code that runs when an unhandled error occurs
    End Sub

    Sub Session_Start(ByVal sender As Object, ByVal e As EventArgs)
        Dim Cookie As HttpCookie = Request.Cookies("LoginCookies")
        If Cookie IsNot Nothing Then
            HttpContext.Current.Session(MetaData.SessionCurrentLanguageKey) = Cookie.Values(MetaData.SessionCurrentLanguageKey)
            HttpContext.Current.Session(MetaData.SessionCurrentThemeKey) = Cookie.Values(MetaData.SessionCurrentThemeKey)
        Else
            HttpContext.Current.Session(MetaData.SessionCurrentLanguageKey) = Localization.Default_lang
            HttpContext.Current.Session(MetaData.SessionCurrentThemeKey) = Localization.Default_Theme
            
            Cookie = New HttpCookie("LoginCookies")
            Cookie.Values(MetaData.SessionCurrentLanguageKey) = Localization.Default_lang.ToString()
            Cookie.Values(MetaData.SessionCurrentThemeKey) = Localization.Default_Theme.ToString()
            Cookie.Expires = DateTime.Now.AddYears(1)
            Response.Cookies.Add(Cookie)
        End If
    End Sub

    Sub Session_End(ByVal sender As Object, ByVal e As EventArgs)
        Session.RemoveAll()
    End Sub
</script>