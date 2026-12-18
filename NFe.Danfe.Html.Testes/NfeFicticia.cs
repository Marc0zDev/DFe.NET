using System.Text;
using NFe.Danfe.Html.Dominio;
using NFe.Danfe.Html.CrossCutting;
using NFe.Utils.NFe;
using NFeClasse = global::NFe.Classes.NFe;

namespace NFe.Danfe.Html.Testes;

/// <summary>NF-e 100% fictícia (empresas, CNPJ e chave inventados) para renderizar o DANFE.</summary>
public static class NfeFicticia
{
    public static string Xml(int itens, string infCpl)
    {
        var det = new StringBuilder();
        for (var i = 1; i <= itens; i++)
            det.Append($@"<det nItem=""{i}""><prod><cProd>P{i:000}</cProd><cEAN>SEM GTIN</cEAN><xProd>PRODUTO FICTICIO DE TESTE NUMERO {i}</xProd><NCM>12345678</NCM><CFOP>5102</CFOP><uCom>UN</uCom><qCom>1.0000</qCom><vUnCom>10.0000000000</vUnCom><vProd>10.00</vProd><cEANTrib>SEM GTIN</cEANTrib><uTrib>UN</uTrib><qTrib>1.0000</qTrib><vUnTrib>10.0000000000</vUnTrib><indTot>1</indTot></prod><imposto><ICMS><ICMSSN102><orig>0</orig><CSOSN>102</CSOSN></ICMSSN102></ICMS><PIS><PISNT><CST>07</CST></PISNT></PIS><COFINS><COFINSNT><CST>07</CST></COFINSNT></COFINS></imposto></det>");
        var total = (itens * 10).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
        return $@"<?xml version=""1.0"" encoding=""utf-8""?>
<NFe xmlns=""http://www.portalfiscal.inf.br/nfe""><infNFe Id=""NFe35000000000000000000550010000000011000000011"" versao=""4.00"">
<ide><cUF>35</cUF><cNF>00000001</cNF><natOp>VENDA FICTICIA</natOp><mod>55</mod><serie>1</serie><nNF>1</nNF><dhEmi>2026-01-10T10:00:00-03:00</dhEmi><tpNF>1</tpNF><idDest>1</idDest><cMunFG>3550308</cMunFG><tpImp>1</tpImp><tpEmis>1</tpEmis><cDV>1</cDV><tpAmb>2</tpAmb><finNFe>1</finNFe><indFinal>1</indFinal><indPres>1</indPres><procEmi>0</procEmi><verProc>teste</verProc></ide>
<emit><CNPJ>00000000000191</CNPJ><xNome>EMPRESA FICTICIA LTDA</xNome><enderEmit><xLgr>RUA DE TESTE</xLgr><nro>1</nro><xBairro>CENTRO</xBairro><cMun>3550308</cMun><xMun>SAO PAULO</xMun><UF>SP</UF><CEP>01000000</CEP></enderEmit><IE>111111111111</IE><CRT>1</CRT></emit>
<dest><CNPJ>11222333000181</CNPJ><xNome>CLIENTE FICTICIO SA</xNome><enderDest><xLgr>AVENIDA DE TESTE</xLgr><nro>2</nro><xBairro>BAIRRO</xBairro><cMun>3550308</cMun><xMun>SAO PAULO</xMun><UF>SP</UF><CEP>02000000</CEP></enderDest><indIEDest>9</indIEDest></dest>
{det}
<total><ICMSTot><vBC>0.00</vBC><vICMS>0.00</vICMS><vICMSDeson>0.00</vICMSDeson><vFCP>0.00</vFCP><vBCST>0.00</vBCST><vST>0.00</vST><vFCPST>0.00</vFCPST><vFCPSTRet>0.00</vFCPSTRet><vProd>{total}</vProd><vFrete>0.00</vFrete><vSeg>0.00</vSeg><vDesc>0.00</vDesc><vII>0.00</vII><vIPI>0.00</vIPI><vIPIDevol>0.00</vIPIDevol><vPIS>0.00</vPIS><vCOFINS>0.00</vCOFINS><vOutro>0.00</vOutro><vNF>{total}</vNF></ICMSTot></total>
<transp><modFrete>0</modFrete><transporta><CNPJ>22333444000181</CNPJ><xNome>TRANSPORTADORA FICTICIA LTDA</xNome><IE>222222222222</IE><xEnder>RUA DO FRETE 3</xEnder><xMun>SAO PAULO</xMun><UF>SP</UF></transporta><vol><qVol>1</qVol><esp>CAIXA</esp><marca>TESTE</marca><nVol>1</nVol><pesoL>1.000</pesoL><pesoB>1.100</pesoB></vol></transp>
<pag><detPag><tPag>01</tPag><vPag>{total}</vPag></detPag></pag>
<infAdic><infCpl>{infCpl}</infCpl></infAdic>
</infNFe></NFe>";
    }

    public static string Html(int itens, string infCpl, double escala)
    {
        var path = Path.Combine(Path.GetTempPath(), "nfe-ficticia-" + Guid.NewGuid().ToString("N") + ".xml");
        File.WriteAllText(path, Xml(itens, infCpl), new UTF8Encoding(false));
        try
        {
            var nfe = new NFeClasse().CarregarDeArquivoXml(path);
            var danfe = new DanfeNFe(nfe, Status.Autorizada, (string?) null, "teste");
            return new DanfeNfeHtml2(danfe, escala).ObterDocHtmlAsync().Result.Html;
        }
        finally { File.Delete(path); }
    }

    /// <summary>Texto fictício com ao menos <paramref name="caracteres" /> caracteres (palavras de tamanhos variados).</summary>
    public static string Texto(int caracteres)
    {
        var sb = new StringBuilder();
        for (var i = 1; sb.Length < caracteres; i++) sb.Append("palavra").Append(i).Append(' ');
        return sb.ToString().TrimEnd();
    }
}
