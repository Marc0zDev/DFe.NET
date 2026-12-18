using System.Collections.Generic;
using System.Xml.Serialization;

namespace NFe.Classes.Informacoes.Detalhe
{
    /// <summary>
    ///     VC05 - Grupo de NF-e de pagamento antecipado referenciada no item
    /// </summary>
    public class gPagAntecipadoItem
    {
        /// <summary>
        ///     VC06 - Grupo de referência de NF-e (1-99)
        /// </summary>
        [XmlElement("gRefNFe")]
        public List<gRefNFe> gRefNFe { get; set; }
    }

    public class gRefNFe
    {
        /// <summary>
        ///     VC07 - Chave de acesso da NF-e referenciada
        /// </summary>
        public string refNFe { get; set; }
    }
}
