using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Reflection;
using NFe.Danfe.Html;
using NFe.Danfe.Html.Dominio;

namespace NFe.Danfe.Html.Testes;

[TestClass]
public class EscalaFonteTestes
{
    private const string Html =
        ".a { font-size: 8pt; } .b { --rtc-fs: 6pt; } .c { font-size: var(--rtc-fs, 5pt); } .d { font-size: var(--rtc-fs,5pt); }";

    // O construtor não usa o DanfeNFe; o método é privado, então vai por reflexão.
    private static string Aplicar(double escala)
    {
        var danfe = new DanfeNfeHtml2(null!, escala);
        var metodo = typeof(DanfeNfeHtml2).GetMethod("AplicarEscalaFonte", BindingFlags.Instance | BindingFlags.NonPublic)!;
        return (string) metodo.Invoke(danfe, new object[] {Html})!;
    }

    [TestMethod]
    public void Escala07_EscalaTambemOFallbackDoVar()
    {
        var html = Aplicar(0.7);
        StringAssert.Contains(html, "font-size: 5.6pt");
        StringAssert.Contains(html, "--rtc-fs: 4.2pt");
        StringAssert.Contains(html, "var(--rtc-fs, 3.5pt)");
        StringAssert.Contains(html, "var(--rtc-fs,3.5pt)");
        Assert.IsFalse(html.Contains(", 5pt)") || html.Contains(",5pt)"));
    }

    [TestMethod]
    public void Escala10_NaoAlteraOHtml()
    {
        Assert.AreEqual(Html, Aplicar(1.0));
    }
}

[TestClass]
public class InfComplementarFonteTestes
{
    private static readonly System.Text.RegularExpressions.Regex Fonte = new(@"<span style=""font-size: ([\d.]+)pt"">(palavra\d+)");

    [TestMethod]
    public void Escala07_InfCplSaiComFonteDe6pt()
    {
        var html = NfeFicticia.Html(7, NfeFicticia.Texto(280), 0.7);
        Assert.IsFalse(html.Contains("(CONTINUAÇÃO)"), "280 caracteres cabem no quadro da folha 1");
        var m = Fonte.Match(html);
        Assert.IsTrue(m.Success, "infCpl sem fonte própria");
        Assert.AreEqual(5.95, double.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture), 0.01);
    }

    [TestMethod]
    public void TextoLongo_NaoPerdeNenhumaPalavra()
    {
        var texto = NfeFicticia.Texto(2000);
        var html = NfeFicticia.Html(7, texto, 0.7);
        //O quadro da folha 1 corta o excesso (overflow: hidden): o que não cabe tem de ir para a continuação
        StringAssert.Contains(html, "(CONTINUAÇÃO)");
        foreach (var palavra in texto.Split(' ').Distinct().Take(5).Concat(new[] {texto.Split(' ').Last()}))
            StringAssert.Contains(html, palavra);
        Assert.AreEqual(texto.Split(' ').Length,
                System.Text.RegularExpressions.Regex.Matches(html, @"palavra\d+").Count);
    }
}
