using System.ComponentModel;

namespace DiGi.GIS.Enums
{
    /// <summary>
    /// Specifies where the footprint geometry of a building came from - the BDOT10k <c>zrodloDanychGeometrycznych</c> code list (DiGi-Organization/DiGi.GIS#24). Each description is the text of the code list.
    /// </summary>
    public enum BuildingGeometrySource
    {
        /// <summary>
        /// The source is not recorded: the building was not converted from a source that states it, or was stored before it was carried.
        /// </summary>
        [Description("Undefined")] Undefined,

        /// <summary>
        /// The register of land and buildings (Ewidencja Gruntów i Budynków).
        /// </summary>
        [Description("EGiB")] EGiB,

        /// <summary>
        /// The register of utility networks (Geodezyjna Ewidencja Sieci Uzbrojenia Terenu).
        /// </summary>
        [Description("GESUT")] GESUT,

        /// <summary>
        /// The state register of boundaries (Państwowy Rejestr Granic).
        /// </summary>
        [Description("PRG")] PRG,

        /// <summary>
        /// An orthophoto.
        /// </summary>
        [Description("ortofotomapa")] Orthophoto,

        /// <summary>
        /// The 1:500 topographic database (BDOT500).
        /// </summary>
        [Description("BDOT500")] BDOT500,

        /// <summary>
        /// The base map (mapa zasadnicza).
        /// </summary>
        [Description("mapa zasadnicza")] BaseMap,

        /// <summary>
        /// The 1:10 000 topographic map.
        /// </summary>
        [Description("mapa topograficzna 10k")] TopographicMap10k,

        /// <summary>
        /// The 1:10 000 topographic database (BDOT10k).
        /// </summary>
        [Description("BDOT10k")] BDOT10k,

        /// <summary>
        /// The central register of forms of nature protection (Centralny Rejestr Form Ochrony Przyrody).
        /// </summary>
        [Description("Centralny Rejestr Form Ochrony Przyrody")] NatureProtectionRegister,

        /// <summary>
        /// The digital terrain model (Numeryczny Model Terenu).
        /// </summary>
        [Description("NMT")] DTM,

        /// <summary>
        /// A field survey (pomiar terenowy).
        /// </summary>
        [Description("pomiar terenowy")] FieldSurvey,

        /// <summary>
        /// Another source. A BDOT10k object that states no source is also read as this, because the reader starts from it.
        /// </summary>
        [Description("inne")] Other,
    }
}
