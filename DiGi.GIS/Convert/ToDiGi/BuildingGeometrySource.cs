using DiGi.BDOT10k.Enums;
using DiGi.GIS.Enums;

namespace DiGi.GIS
{
    public static partial class Convert
    {
        /// <summary>
        /// Converts an <see cref="OT_ZrodloDanych"/> value to its corresponding <see cref="BuildingGeometrySource"/> value.
        /// </summary>
        /// <param name="oT_ZrodloDanych">The source <see cref="OT_ZrodloDanych"/> value to convert.</param>
        /// <returns>The equivalent <see cref="BuildingGeometrySource"/> value, or <see cref="BuildingGeometrySource.Undefined"/> for a value outside the code list.</returns>
        public static BuildingGeometrySource ToDiGi(this OT_ZrodloDanych oT_ZrodloDanych)
        {
            return oT_ZrodloDanych switch
            {
                OT_ZrodloDanych.EGiB => BuildingGeometrySource.EGiB,
                OT_ZrodloDanych.GESUT => BuildingGeometrySource.GESUT,
                OT_ZrodloDanych.PRG => BuildingGeometrySource.PRG,
                OT_ZrodloDanych.ortofotomapa => BuildingGeometrySource.Orthophoto,
                OT_ZrodloDanych.BDOT500 => BuildingGeometrySource.BDOT500,
                OT_ZrodloDanych.mapa_zasadnicza => BuildingGeometrySource.BaseMap,
                OT_ZrodloDanych.mapa_topograficzna_10k => BuildingGeometrySource.TopographicMap10k,
                OT_ZrodloDanych.BDOT10k => BuildingGeometrySource.BDOT10k,
                OT_ZrodloDanych.Centralny_Rejestr_Form_Ochrony_Przyrody => BuildingGeometrySource.NatureProtectionRegister,
                OT_ZrodloDanych.NMT => BuildingGeometrySource.DTM,
                OT_ZrodloDanych.pomiar_terenowy => BuildingGeometrySource.FieldSurvey,
                OT_ZrodloDanych.inne => BuildingGeometrySource.Other,
                _ => BuildingGeometrySource.Undefined,
            };
        }
    }
}
