using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Reflection;
using NFe.Danfe.Html;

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
