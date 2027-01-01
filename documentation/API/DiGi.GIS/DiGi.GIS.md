#### [DiGi\.GIS](DiGi.GIS.Overview.md 'DiGi\.GIS\.Overview')

## DiGi\.GIS Namespace
### Classes

<a name='DiGi.GIS.Convert'></a>

## Convert Class

```csharp
public static class Convert
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Convert
### Methods

<a name='DiGi.GIS.Convert.ToDiGi(thisDiGi.BDL.Classes.UnitYearlyValues)'></a>

## Convert\.ToDiGi\(this UnitYearlyValues\) Method

Converts a [DiGi\.BDL\.Classes\.UnitYearlyValues](https://learn.microsoft.com/en-us/dotnet/api/digi.bdl.classes.unityearlyvalues 'DiGi\.BDL\.Classes\.UnitYearlyValues') instance to a [StatisticalDataCollection](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalDataCollection 'DiGi\.GIS\.Classes\.StatisticalDataCollection')\.

```csharp
public static DiGi.GIS.Classes.StatisticalDataCollection? ToDiGi(this DiGi.BDL.Classes.UnitYearlyValues? unitYearlyValues);
```
#### Parameters

<a name='DiGi.GIS.Convert.ToDiGi(thisDiGi.BDL.Classes.UnitYearlyValues).unitYearlyValues'></a>

`unitYearlyValues` [DiGi\.BDL\.Classes\.UnitYearlyValues](https://learn.microsoft.com/en-us/dotnet/api/digi.bdl.classes.unityearlyvalues 'DiGi\.BDL\.Classes\.UnitYearlyValues')

The yearly values for the unit to be converted\.

#### Returns
[StatisticalDataCollection](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalDataCollection 'DiGi\.GIS\.Classes\.StatisticalDataCollection')  
A [StatisticalDataCollection](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalDataCollection 'DiGi\.GIS\.Classes\.StatisticalDataCollection') containing the data, or `null` if the input is null or a valid unit code cannot be created\.

<a name='DiGi.GIS.Convert.ToDiGi(thisDiGi.BDOT10k.Classes.OT_ADJA_A,System.Nullable_System.Guid_)'></a>

## Convert\.ToDiGi\(this OT\_ADJA\_A, Nullable\<Guid\>\) Method

Converts an [DiGi\.BDOT10k\.Classes\.OT\_ADJA\_A](https://learn.microsoft.com/en-us/dotnet/api/digi.bdot10k.classes.ot_adja_a 'DiGi\.BDOT10k\.Classes\.OT\_ADJA\_A') object to a [AdministrativeDivision](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeDivision 'DiGi\.GIS\.Classes\.AdministrativeDivision') instance\.

```csharp
public static DiGi.GIS.Classes.AdministrativeDivision? ToDiGi(this DiGi.BDOT10k.Classes.OT_ADJA_A? oT_ADJA_A, System.Nullable<System.Guid> guid=null);
```
#### Parameters

<a name='DiGi.GIS.Convert.ToDiGi(thisDiGi.BDOT10k.Classes.OT_ADJA_A,System.Nullable_System.Guid_).oT_ADJA_A'></a>

`oT_ADJA_A` [DiGi\.BDOT10k\.Classes\.OT\_ADJA\_A](https://learn.microsoft.com/en-us/dotnet/api/digi.bdot10k.classes.ot_adja_a 'DiGi\.BDOT10k\.Classes\.OT\_ADJA\_A')

The source [DiGi\.BDOT10k\.Classes\.OT\_ADJA\_A](https://learn.microsoft.com/en-us/dotnet/api/digi.bdot10k.classes.ot_adja_a 'DiGi\.BDOT10k\.Classes\.OT\_ADJA\_A') object to convert\.

<a name='DiGi.GIS.Convert.ToDiGi(thisDiGi.BDOT10k.Classes.OT_ADJA_A,System.Nullable_System.Guid_).guid'></a>

`guid` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

An optional [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid') to assign as the identifier for the resulting administrative division\. If null, a new GUID will be generated\.

#### Returns
[AdministrativeDivision](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeDivision 'DiGi\.GIS\.Classes\.AdministrativeDivision')  
The converted [AdministrativeDivision](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeDivision 'DiGi\.GIS\.Classes\.AdministrativeDivision') instance, or null if the source object is null\.

<a name='DiGi.GIS.Convert.ToDiGi(thisDiGi.BDOT10k.Classes.OT_ADMS_A,System.Nullable_System.Guid_)'></a>

## Convert\.ToDiGi\(this OT\_ADMS\_A, Nullable\<Guid\>\) Method

Converts an [DiGi\.BDOT10k\.Classes\.OT\_ADMS\_A](https://learn.microsoft.com/en-us/dotnet/api/digi.bdot10k.classes.ot_adms_a 'DiGi\.BDOT10k\.Classes\.OT\_ADMS\_A') instance to a [AdministrativeSubdivision](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeSubdivision 'DiGi\.GIS\.Classes\.AdministrativeSubdivision') instance\.

```csharp
public static DiGi.GIS.Classes.AdministrativeSubdivision? ToDiGi(this DiGi.BDOT10k.Classes.OT_ADMS_A? oT_ADMS_A, System.Nullable<System.Guid> guid=null);
```
#### Parameters

<a name='DiGi.GIS.Convert.ToDiGi(thisDiGi.BDOT10k.Classes.OT_ADMS_A,System.Nullable_System.Guid_).oT_ADMS_A'></a>

`oT_ADMS_A` [DiGi\.BDOT10k\.Classes\.OT\_ADMS\_A](https://learn.microsoft.com/en-us/dotnet/api/digi.bdot10k.classes.ot_adms_a 'DiGi\.BDOT10k\.Classes\.OT\_ADMS\_A')

The source [DiGi\.BDOT10k\.Classes\.OT\_ADMS\_A](https://learn.microsoft.com/en-us/dotnet/api/digi.bdot10k.classes.ot_adms_a 'DiGi\.BDOT10k\.Classes\.OT\_ADMS\_A') object to convert\.

<a name='DiGi.GIS.Convert.ToDiGi(thisDiGi.BDOT10k.Classes.OT_ADMS_A,System.Nullable_System.Guid_).guid'></a>

`guid` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

An optional unique identifier for the resulting [AdministrativeSubdivision](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeSubdivision 'DiGi\.GIS\.Classes\.AdministrativeSubdivision')\. If not provided, a new [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid') will be generated\.

#### Returns
[AdministrativeSubdivision](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeSubdivision 'DiGi\.GIS\.Classes\.AdministrativeSubdivision')  
A [AdministrativeSubdivision](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeSubdivision 'DiGi\.GIS\.Classes\.AdministrativeSubdivision') instance if the source object is not null; otherwise, null\.

<a name='DiGi.GIS.Convert.ToDiGi(thisDiGi.BDOT10k.Classes.OT_BUBD_A)'></a>

## Convert\.ToDiGi\(this OT\_BUBD\_A\) Method

Converts an [DiGi\.BDOT10k\.Classes\.OT\_BUBD\_A](https://learn.microsoft.com/en-us/dotnet/api/digi.bdot10k.classes.ot_bubd_a 'DiGi\.BDOT10k\.Classes\.OT\_BUBD\_A') object to a [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D') object\.

```csharp
public static DiGi.GIS.Classes.Building2D? ToDiGi(this DiGi.BDOT10k.Classes.OT_BUBD_A? oT_BUBD_A);
```
#### Parameters

<a name='DiGi.GIS.Convert.ToDiGi(thisDiGi.BDOT10k.Classes.OT_BUBD_A).oT_BUBD_A'></a>

`oT_BUBD_A` [DiGi\.BDOT10k\.Classes\.OT\_BUBD\_A](https://learn.microsoft.com/en-us/dotnet/api/digi.bdot10k.classes.ot_bubd_a 'DiGi\.BDOT10k\.Classes\.OT\_BUBD\_A')

The source [DiGi\.BDOT10k\.Classes\.OT\_BUBD\_A](https://learn.microsoft.com/en-us/dotnet/api/digi.bdot10k.classes.ot_bubd_a 'DiGi\.BDOT10k\.Classes\.OT\_BUBD\_A') object to convert\.

#### Returns
[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')  
A [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D') instance if the input is not null; otherwise, null\.

<a name='DiGi.GIS.Convert.ToDiGi(thisDiGi.BDOT10k.Enums.OT_FunOgolnaBudynku)'></a>

## Convert\.ToDiGi\(this OT\_FunOgolnaBudynku\) Method

Converts an [DiGi\.BDOT10k\.Enums\.OT\_FunOgolnaBudynku](https://learn.microsoft.com/en-us/dotnet/api/digi.bdot10k.enums.ot_funogolnabudynku 'DiGi\.BDOT10k\.Enums\.OT\_FunOgolnaBudynku') enumeration value to its corresponding [BuildingGeneralFunction](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingGeneralFunction 'DiGi\.GIS\.Enums\.BuildingGeneralFunction') equivalent\.

```csharp
public static DiGi.GIS.Enums.BuildingGeneralFunction ToDiGi(this DiGi.BDOT10k.Enums.OT_FunOgolnaBudynku oT_FunOgolnaBudynku);
```
#### Parameters

<a name='DiGi.GIS.Convert.ToDiGi(thisDiGi.BDOT10k.Enums.OT_FunOgolnaBudynku).oT_FunOgolnaBudynku'></a>

`oT_FunOgolnaBudynku` [DiGi\.BDOT10k\.Enums\.OT\_FunOgolnaBudynku](https://learn.microsoft.com/en-us/dotnet/api/digi.bdot10k.enums.ot_funogolnabudynku 'DiGi\.BDOT10k\.Enums\.OT\_FunOgolnaBudynku')

The source building general function value from the OT domain\.

#### Returns
[BuildingGeneralFunction](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingGeneralFunction 'DiGi\.GIS\.Enums\.BuildingGeneralFunction')  
The mapped [BuildingGeneralFunction](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingGeneralFunction 'DiGi\.GIS\.Enums\.BuildingGeneralFunction') value\.

<a name='DiGi.GIS.Convert.ToDiGi(thisDiGi.BDOT10k.Enums.OT_FunSzczegolowaBudynku)'></a>

## Convert\.ToDiGi\(this OT\_FunSzczegolowaBudynku\) Method

Converts an [DiGi\.BDOT10k\.Enums\.OT\_FunSzczegolowaBudynku](https://learn.microsoft.com/en-us/dotnet/api/digi.bdot10k.enums.ot_funszczegolowabudynku 'DiGi\.BDOT10k\.Enums\.OT\_FunSzczegolowaBudynku') instance to a [BuildingSpecificFunction](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingSpecificFunction 'DiGi\.GIS\.Enums\.BuildingSpecificFunction')\.

```csharp
public static DiGi.GIS.Enums.BuildingSpecificFunction ToDiGi(this DiGi.BDOT10k.Enums.OT_FunSzczegolowaBudynku oT_FunSzczegolowaBudynku);
```
#### Parameters

<a name='DiGi.GIS.Convert.ToDiGi(thisDiGi.BDOT10k.Enums.OT_FunSzczegolowaBudynku).oT_FunSzczegolowaBudynku'></a>

`oT_FunSzczegolowaBudynku` [DiGi\.BDOT10k\.Enums\.OT\_FunSzczegolowaBudynku](https://learn.microsoft.com/en-us/dotnet/api/digi.bdot10k.enums.ot_funszczegolowabudynku 'DiGi\.BDOT10k\.Enums\.OT\_FunSzczegolowaBudynku')

The [DiGi\.BDOT10k\.Enums\.OT\_FunSzczegolowaBudynku](https://learn.microsoft.com/en-us/dotnet/api/digi.bdot10k.enums.ot_funszczegolowabudynku 'DiGi\.BDOT10k\.Enums\.OT\_FunSzczegolowaBudynku') instance to convert\.

#### Returns
[BuildingSpecificFunction](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingSpecificFunction 'DiGi\.GIS\.Enums\.BuildingSpecificFunction')  
A [BuildingSpecificFunction](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingSpecificFunction 'DiGi\.GIS\.Enums\.BuildingSpecificFunction') object converted from the source [DiGi\.BDOT10k\.Enums\.OT\_FunSzczegolowaBudynku](https://learn.microsoft.com/en-us/dotnet/api/digi.bdot10k.enums.ot_funszczegolowabudynku 'DiGi\.BDOT10k\.Enums\.OT\_FunSzczegolowaBudynku')\.

<a name='DiGi.GIS.Convert.ToDiGi(thisDiGi.BDOT10k.Enums.OT_KatIstnienia)'></a>

## Convert\.ToDiGi\(this OT\_KatIstnienia\) Method

Converts an [DiGi\.BDOT10k\.Enums\.OT\_KatIstnienia](https://learn.microsoft.com/en-us/dotnet/api/digi.bdot10k.enums.ot_katistnienia 'DiGi\.BDOT10k\.Enums\.OT\_KatIstnienia') enumeration value to its corresponding [BuildingPhase](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingPhase 'DiGi\.GIS\.Enums\.BuildingPhase') value\.

```csharp
public static DiGi.GIS.Enums.BuildingPhase ToDiGi(this DiGi.BDOT10k.Enums.OT_KatIstnienia oT_KatIstnienia);
```
#### Parameters

<a name='DiGi.GIS.Convert.ToDiGi(thisDiGi.BDOT10k.Enums.OT_KatIstnienia).oT_KatIstnienia'></a>

`oT_KatIstnienia` [DiGi\.BDOT10k\.Enums\.OT\_KatIstnienia](https://learn.microsoft.com/en-us/dotnet/api/digi.bdot10k.enums.ot_katistnienia 'DiGi\.BDOT10k\.Enums\.OT\_KatIstnienia')

The source [DiGi\.BDOT10k\.Enums\.OT\_KatIstnienia](https://learn.microsoft.com/en-us/dotnet/api/digi.bdot10k.enums.ot_katistnienia 'DiGi\.BDOT10k\.Enums\.OT\_KatIstnienia') value to convert\.

#### Returns
[BuildingPhase](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingPhase 'DiGi\.GIS\.Enums\.BuildingPhase')  
The equivalent [BuildingPhase](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingPhase 'DiGi\.GIS\.Enums\.BuildingPhase') value\.

<a name='DiGi.GIS.Convert.ToDiGi(thisDiGi.BDOT10k.Enums.OT_RodzajJednostkiAdministracyjnej)'></a>

## Convert\.ToDiGi\(this OT\_RodzajJednostkiAdministracyjnej\) Method

Converts an [DiGi\.BDOT10k\.Enums\.OT\_RodzajJednostkiAdministracyjnej](https://learn.microsoft.com/en-us/dotnet/api/digi.bdot10k.enums.ot_rodzajjednostkiadministracyjnej 'DiGi\.BDOT10k\.Enums\.OT\_RodzajJednostkiAdministracyjnej') value to its corresponding [AdministrativeDivisionType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.AdministrativeDivisionType 'DiGi\.GIS\.Enums\.AdministrativeDivisionType')\.

```csharp
public static DiGi.GIS.Enums.AdministrativeDivisionType ToDiGi(this DiGi.BDOT10k.Enums.OT_RodzajJednostkiAdministracyjnej oT_RodzajJednostkiAdministracyjnej);
```
#### Parameters

<a name='DiGi.GIS.Convert.ToDiGi(thisDiGi.BDOT10k.Enums.OT_RodzajJednostkiAdministracyjnej).oT_RodzajJednostkiAdministracyjnej'></a>

`oT_RodzajJednostkiAdministracyjnej` [DiGi\.BDOT10k\.Enums\.OT\_RodzajJednostkiAdministracyjnej](https://learn.microsoft.com/en-us/dotnet/api/digi.bdot10k.enums.ot_rodzajjednostkiadministracyjnej 'DiGi\.BDOT10k\.Enums\.OT\_RodzajJednostkiAdministracyjnej')

The administrative unit type from the OT source\.

#### Returns
[AdministrativeDivisionType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.AdministrativeDivisionType 'DiGi\.GIS\.Enums\.AdministrativeDivisionType')  
The equivalent [AdministrativeDivisionType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.AdministrativeDivisionType 'DiGi\.GIS\.Enums\.AdministrativeDivisionType')\.

<a name='DiGi.GIS.Convert.ToDiGi(thisDiGi.BDOT10k.Enums.OT_RodzajMiejscowosci)'></a>

## Convert\.ToDiGi\(this OT\_RodzajMiejscowosci\) Method

Converts an [DiGi\.BDOT10k\.Enums\.OT\_RodzajMiejscowosci](https://learn.microsoft.com/en-us/dotnet/api/digi.bdot10k.enums.ot_rodzajmiejscowosci 'DiGi\.BDOT10k\.Enums\.OT\_RodzajMiejscowosci') enumeration value to its corresponding [AdministrativeSubdivisionType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.AdministrativeSubdivisionType 'DiGi\.GIS\.Enums\.AdministrativeSubdivisionType')\.

```csharp
public static DiGi.GIS.Enums.AdministrativeSubdivisionType ToDiGi(this DiGi.BDOT10k.Enums.OT_RodzajMiejscowosci oT_RodzajMiejscowosci);
```
#### Parameters

<a name='DiGi.GIS.Convert.ToDiGi(thisDiGi.BDOT10k.Enums.OT_RodzajMiejscowosci).oT_RodzajMiejscowosci'></a>

`oT_RodzajMiejscowosci` [DiGi\.BDOT10k\.Enums\.OT\_RodzajMiejscowosci](https://learn.microsoft.com/en-us/dotnet/api/digi.bdot10k.enums.ot_rodzajmiejscowosci 'DiGi\.BDOT10k\.Enums\.OT\_RodzajMiejscowosci')

The source locality type from the BDOT10k system\.

#### Returns
[AdministrativeSubdivisionType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.AdministrativeSubdivisionType 'DiGi\.GIS\.Enums\.AdministrativeSubdivisionType')  
The equivalent administrative subdivision type in the DiGi GIS system\.

<a name='DiGi.GIS.Convert.ToDiGi(thisDiGi.BDOT10k.Enums.OT_ZrodloDanych)'></a>

## Convert\.ToDiGi\(this OT\_ZrodloDanych\) Method

Converts an [DiGi\.BDOT10k\.Enums\.OT\_ZrodloDanych](https://learn.microsoft.com/en-us/dotnet/api/digi.bdot10k.enums.ot_zrodlodanych 'DiGi\.BDOT10k\.Enums\.OT\_ZrodloDanych') value to its corresponding [BuildingGeometrySource](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingGeometrySource 'DiGi\.GIS\.Enums\.BuildingGeometrySource') value\.

```csharp
public static DiGi.GIS.Enums.BuildingGeometrySource ToDiGi(this DiGi.BDOT10k.Enums.OT_ZrodloDanych oT_ZrodloDanych);
```
#### Parameters

<a name='DiGi.GIS.Convert.ToDiGi(thisDiGi.BDOT10k.Enums.OT_ZrodloDanych).oT_ZrodloDanych'></a>

`oT_ZrodloDanych` [DiGi\.BDOT10k\.Enums\.OT\_ZrodloDanych](https://learn.microsoft.com/en-us/dotnet/api/digi.bdot10k.enums.ot_zrodlodanych 'DiGi\.BDOT10k\.Enums\.OT\_ZrodloDanych')

The source [DiGi\.BDOT10k\.Enums\.OT\_ZrodloDanych](https://learn.microsoft.com/en-us/dotnet/api/digi.bdot10k.enums.ot_zrodlodanych 'DiGi\.BDOT10k\.Enums\.OT\_ZrodloDanych') value to convert\.

#### Returns
[BuildingGeometrySource](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingGeometrySource 'DiGi\.GIS\.Enums\.BuildingGeometrySource')  
The equivalent [BuildingGeometrySource](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingGeometrySource 'DiGi\.GIS\.Enums\.BuildingGeometrySource') value, or [Undefined](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingGeometrySource.Undefined 'DiGi\.GIS\.Enums\.BuildingGeometrySource\.Undefined') for a value outside the code list\.

<a name='DiGi.GIS.Convert.ToDiGi(thisDiGi.GIS.Classes.AddressPoint)'></a>

## Convert\.ToDiGi\(this AddressPoint\) Method

Converts an [AddressPoint](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AddressPoint 'DiGi\.GIS\.Classes\.AddressPoint') to a [DiGi\.Core\.Classes\.Address](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.address 'DiGi\.Core\.Classes\.Address')\.

The conversion is <b>lossy</b>: the position, the ULIC and SIMC identifiers and the PRG identifier and version are dropped.

The street is `"<street> <house number>"`; without a street it is `"<locality> <house number>"`, the Polish convention for villages without streets.

```csharp
public static DiGi.Core.Classes.Address? ToDiGi(this DiGi.GIS.Classes.AddressPoint? addressPoint);
```
#### Parameters

<a name='DiGi.GIS.Convert.ToDiGi(thisDiGi.GIS.Classes.AddressPoint).addressPoint'></a>

`addressPoint` [AddressPoint](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AddressPoint 'DiGi\.GIS\.Classes\.AddressPoint')

The source address point\.

#### Returns
[DiGi\.Core\.Classes\.Address](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.address 'DiGi\.Core\.Classes\.Address')  
An [DiGi\.Core\.Classes\.Address](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.address 'DiGi\.Core\.Classes\.Address') in Poland; null when the input is null\.

<a name='DiGi.GIS.Convert.ToDiGi(thisDiGi.GIS.Enums.StatisticalUnitType)'></a>

## Convert\.ToDiGi\(this StatisticalUnitType\) Method

Converts a [StatisticalUnitType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.StatisticalUnitType 'DiGi\.GIS\.Enums\.StatisticalUnitType') value to its corresponding [AdministrativeDivisionType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.AdministrativeDivisionType 'DiGi\.GIS\.Enums\.AdministrativeDivisionType'), or null if no mapping exists\.

```csharp
public static System.Nullable<DiGi.GIS.Enums.AdministrativeDivisionType> ToDiGi(this DiGi.GIS.Enums.StatisticalUnitType statisticalUnitType);
```
#### Parameters

<a name='DiGi.GIS.Convert.ToDiGi(thisDiGi.GIS.Enums.StatisticalUnitType).statisticalUnitType'></a>

`statisticalUnitType` [StatisticalUnitType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.StatisticalUnitType 'DiGi\.GIS\.Enums\.StatisticalUnitType')

The statistical unit type to convert\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[AdministrativeDivisionType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.AdministrativeDivisionType 'DiGi\.GIS\.Enums\.AdministrativeDivisionType')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The equivalent [AdministrativeDivisionType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.AdministrativeDivisionType 'DiGi\.GIS\.Enums\.AdministrativeDivisionType') if found; otherwise, null\.

<a name='DiGi.GIS.Convert.ToDiGi(thisDiGi.GML.Classes.LinearRing)'></a>

## Convert\.ToDiGi\(this LinearRing\) Method

Converts a GML LinearRing to a DiGi Polygon2D object\.

```csharp
public static DiGi.Geometry.Planar.Classes.Polygon2D? ToDiGi(this DiGi.GML.Classes.LinearRing? linearRing);
```
#### Parameters

<a name='DiGi.GIS.Convert.ToDiGi(thisDiGi.GML.Classes.LinearRing).linearRing'></a>

`linearRing` [DiGi\.GML\.Classes\.LinearRing](https://learn.microsoft.com/en-us/dotnet/api/digi.gml.classes.linearring 'DiGi\.GML\.Classes\.LinearRing')

The linear ring instance to convert\.

#### Returns
[DiGi\.Geometry\.Planar\.Classes\.Polygon2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygon2d 'DiGi\.Geometry\.Planar\.Classes\.Polygon2D')  
A [DiGi\.Geometry\.Planar\.Classes\.Polygon2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygon2d 'DiGi\.Geometry\.Planar\.Classes\.Polygon2D') object if the conversion is successful; otherwise, null\.

<a name='DiGi.GIS.Convert.ToDiGi(thisDiGi.GML.Classes.Surface)'></a>

## Convert\.ToDiGi\(this Surface\) Method

Converts a GML Surface to a DiGi PolygonalFace2D representation\.

```csharp
public static DiGi.Geometry.Planar.Classes.PolygonalFace2D? ToDiGi(this DiGi.GML.Classes.Surface? surface);
```
#### Parameters

<a name='DiGi.GIS.Convert.ToDiGi(thisDiGi.GML.Classes.Surface).surface'></a>

`surface` [DiGi\.GML\.Classes\.Surface](https://learn.microsoft.com/en-us/dotnet/api/digi.gml.classes.surface 'DiGi\.GML\.Classes\.Surface')

The surface instance to be converted\.

#### Returns
[DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygonalface2d 'DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D')  
A [DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygonalface2d 'DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D') object if the conversion is successful; otherwise, null\.

<a name='DiGi.GIS.Convert.ToDiGi(thisDiGi.PRG.Geometry.Classes.PunktAdresowy)'></a>

## Convert\.ToDiGi\(this PunktAdresowy\) Method

Converts a PRG [DiGi\.PRG\.Geometry\.Classes\.PunktAdresowy](https://learn.microsoft.com/en-us/dotnet/api/digi.prg.geometry.classes.punktadresowy 'DiGi\.PRG\.Geometry\.Classes\.PunktAdresowy') to an [AddressPoint](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AddressPoint 'DiGi\.GIS\.Classes\.AddressPoint')\.

The position is taken as is: it is already easting first, the BDOT10k frame, so it must not be swapped again.

```csharp
public static DiGi.GIS.Classes.AddressPoint? ToDiGi(this DiGi.PRG.Geometry.Classes.PunktAdresowy? punktAdresowy);
```
#### Parameters

<a name='DiGi.GIS.Convert.ToDiGi(thisDiGi.PRG.Geometry.Classes.PunktAdresowy).punktAdresowy'></a>

`punktAdresowy` [DiGi\.PRG\.Geometry\.Classes\.PunktAdresowy](https://learn.microsoft.com/en-us/dotnet/api/digi.prg.geometry.classes.punktadresowy 'DiGi\.PRG\.Geometry\.Classes\.PunktAdresowy')

The source PRG address point, with its street and locality already resolved\.

#### Returns
[AddressPoint](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AddressPoint 'DiGi\.GIS\.Classes\.AddressPoint')  
An [AddressPoint](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AddressPoint 'DiGi\.GIS\.Classes\.AddressPoint'); null when the input is null or has no position\.

<a name='DiGi.GIS.Convert.ToDiGi(thisstring,string,bool,bool,bool)'></a>

## Convert\.ToDiGi\(this string, string, bool, bool, bool\) Method

Converts from geoportal zip GML file to DiGi\.GIS objects\.

```csharp
public static System.Collections.Generic.List<string>? ToDiGi(this string? path_Input, string? directory_Output, bool oT_ADJA_A=true, bool oT_ADMS_A=true, bool oT_BUBD_A=true);
```
#### Parameters

<a name='DiGi.GIS.Convert.ToDiGi(thisstring,string,bool,bool,bool).path_Input'></a>

`path_Input` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path to the source zip GML file\.

<a name='DiGi.GIS.Convert.ToDiGi(thisstring,string,bool,bool,bool).directory_Output'></a>

`directory_Output` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The directory where the converted files will be saved\.

<a name='DiGi.GIS.Convert.ToDiGi(thisstring,string,bool,bool,bool).oT_ADJA_A'></a>

`oT_ADJA_A` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Indicates whether to convert OT\_ADJA\_A\.xml files \(AdministrativeSubdivision\)\.

<a name='DiGi.GIS.Convert.ToDiGi(thisstring,string,bool,bool,bool).oT_ADMS_A'></a>

`oT_ADMS_A` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Indicates whether to convert OT\_ADMS\_A\.xml files \(AdministrativeDivision\)\.

<a name='DiGi.GIS.Convert.ToDiGi(thisstring,string,bool,bool,bool).oT_BUBD_A'></a>

`oT_BUBD_A` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Indicates whether to convert OT\_BUBD\_A\.xml files \(Building2D\)\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
A list of paths to the created output files, or null if the input is invalid or no files were processed\.

<a name='DiGi.GIS.Convert.ToDiGi_OrtoSheet(thisSystem.Xml.Linq.XElement,System.Nullable_System.DateTimeOffset_)'></a>

## Convert\.ToDiGi\_OrtoSheet\(this XElement, Nullable\<DateTimeOffset\>\) Method

Converts one feature of the GUGiK orthophoto index \(an element such as `gugik:SkorowidzOrtofomapy2005`\) to an [OrtoSheet](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet 'DiGi\.GIS\.Classes\.OrtoSheet')\.

<b>Axis order.</b> With `SRSNAME=EPSG:2180` the WFS 1.1.0 response writes every `posList` pair northing first (the official EPSG:2180 axis order); [DiGi\.Geometry\.Planar\.Classes\.Point2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.point2d 'DiGi\.Geometry\.Planar\.Classes\.Point2D') holds easting in X, so each pair is swapped here. Verified 2026-11-03: sheet `N-33-117-D-a-3-4` (latitude about 52.7°) reads `547909 316630`, which is only in Poland as northing 547909, easting 316630.

<b>Date precision</b> is classified by [OrtoSheetDatePrecision\(this Nullable&lt;DateTimeOffset&gt;, string\)](DiGi.GIS.md#DiGi.GIS.Query.OrtoSheetDatePrecision(thisSystem.Nullable_System.DateTimeOffset_,string) 'DiGi\.GIS\.Query\.OrtoSheetDatePrecision\(this System\.Nullable\<System\.DateTimeOffset\>, string\)'): analog-era rows carry a `YYYY-01-01` placeholder in `akt_data`.

The footprint is the exterior ring of the first polygon of `msGeometry`. Every index row is [Standard](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoType.Standard 'DiGi\.GIS\.Enums\.OrtoType\.Standard'): its download is under `/ortofotomapa/`, while true orthophotos are a separate product with their own sheets and downloads (verified 2026-11-03 at Łódź: the 2021-04-11 flight is index sheet `M-34-3-D-b-4-2` at 1:5 000 and true orthophoto sheet `M-34-3-D-b-4-2-3` at 1:2 500). Read those with [ToDiGi\_OrtoSheets\(this string, string, Nullable&lt;DateTimeOffset&gt;\)](DiGi.GIS.md#DiGi.GIS.Convert.ToDiGi_OrtoSheets(thisstring,string,System.Nullable_System.DateTimeOffset_) 'DiGi\.GIS\.Convert\.ToDiGi\_OrtoSheets\(this string, string, System\.Nullable\<System\.DateTimeOffset\>\)').

```csharp
public static DiGi.GIS.Classes.OrtoSheet? ToDiGi_OrtoSheet(this System.Xml.Linq.XElement? xElement, System.Nullable<System.DateTimeOffset> probeDate=null);
```
#### Parameters

<a name='DiGi.GIS.Convert.ToDiGi_OrtoSheet(thisSystem.Xml.Linq.XElement,System.Nullable_System.DateTimeOffset_).xElement'></a>

`xElement` [System\.Xml\.Linq\.XElement](https://learn.microsoft.com/en-us/dotnet/api/system.xml.linq.xelement 'System\.Xml\.Linq\.XElement')

The feature element\.

<a name='DiGi.GIS.Convert.ToDiGi_OrtoSheet(thisSystem.Xml.Linq.XElement,System.Nullable_System.DateTimeOffset_).probeDate'></a>

`probeDate` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The moment the index was read\.

#### Returns
[OrtoSheet](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet 'DiGi\.GIS\.Classes\.OrtoSheet')  
The sheet, or null when the element is missing or carries neither a sheet identifier nor a year\.

<a name='DiGi.GIS.Convert.ToDiGi_OrtoSheets(thisstring,string,System.Nullable_System.DateTimeOffset_)'></a>

## Convert\.ToDiGi\_OrtoSheets\(this string, string, Nullable\<DateTimeOffset\>\) Method

Converts the two `GetFeatureInfo` answers of the true orthophoto WMS for one point \([Url\_TrueOrthoSheets\(this Point2D, string, int\)](DiGi.GIS.md#DiGi.GIS.Query.Url_TrueOrthoSheets(thisDiGi.Geometry.Planar.Classes.Point2D,string,int) 'DiGi\.GIS\.Query\.Url\_TrueOrthoSheets\(this DiGi\.Geometry\.Planar\.Classes\.Point2D, string, int\)')\) to [OrtoSheet](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet 'DiGi\.GIS\.Classes\.OrtoSheet') objects of type [TrueOrtho](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoType.TrueOrtho 'DiGi\.GIS\.Enums\.OrtoType\.TrueOrtho')\.

<b>Attributes</b> come from [html](DiGi.GIS.md#DiGi.GIS.Convert.ToDiGi_OrtoSheets(thisstring,string,System.Nullable_System.DateTimeOffset_).html 'DiGi\.GIS\.Convert\.ToDiGi\_OrtoSheets\(this string, string, System\.Nullable\<System\.DateTimeOffset\>\)\.html') ([TrueOrthoInfoFormatHtml](DiGi.GIS.Constants.md#DiGi.GIS.Constants.WebService.TrueOrthoInfoFormatHtml 'DiGi\.GIS\.Constants\.WebService\.TrueOrthoInfoFormatHtml')), the only format that carries them: its script calls `skor.push({url:"…", godlo:"…", aktualnosc:"…", wielkoscPiksela:"…", ukladWspolrzednych:"…", modulArchiwizacji:"…", zrodloDanych:"…", numerZgloszeniaPracy:"…", aktualnoscRok:"…"})` once per sheet. Values are read as written; an escaped quote inside a value is not expected and is not handled. Colour, sheet completeness, register date and file size are not published and stay null or [Undefined](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoColorMode.Undefined 'DiGi\.GIS\.Enums\.OrtoColorMode\.Undefined').

<b>Footprints</b> come from [gml](DiGi.GIS.md#DiGi.GIS.Convert.ToDiGi_OrtoSheets(thisstring,string,System.Nullable_System.DateTimeOffset_).gml 'DiGi\.GIS\.Convert\.ToDiGi\_OrtoSheets\(this string, string, System\.Nullable\<System\.DateTimeOffset\>\)\.gml') ([TrueOrthoInfoFormatGml](DiGi.GIS.Constants.md#DiGi.GIS.Constants.WebService.TrueOrthoInfoFormatGml 'DiGi\.GIS\.Constants\.WebService\.TrueOrthoInfoFormatGml')), whose `gml:Box` elements list the same sheets in the same order with `gml:coordinates` easting first. They are paired by position, and only when both answers list the same number of sheets; otherwise every footprint is null.

```csharp
public static System.Collections.Generic.List<DiGi.GIS.Classes.OrtoSheet>? ToDiGi_OrtoSheets(this string? html, string? gml, System.Nullable<System.DateTimeOffset> probeDate=null);
```
#### Parameters

<a name='DiGi.GIS.Convert.ToDiGi_OrtoSheets(thisstring,string,System.Nullable_System.DateTimeOffset_).html'></a>

`html` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The HTML answer\.

<a name='DiGi.GIS.Convert.ToDiGi_OrtoSheets(thisstring,string,System.Nullable_System.DateTimeOffset_).gml'></a>

`gml` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The GML answer, or null to leave the footprints null\.

<a name='DiGi.GIS.Convert.ToDiGi_OrtoSheets(thisstring,string,System.Nullable_System.DateTimeOffset_).probeDate'></a>

`probeDate` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The moment the service was read\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[OrtoSheet](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet 'DiGi\.GIS\.Classes\.OrtoSheet')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The sheets in the order of the answer \(empty when no sheet covers the point\), or null when [html](DiGi.GIS.md#DiGi.GIS.Convert.ToDiGi_OrtoSheets(thisstring,string,System.Nullable_System.DateTimeOffset_).html 'DiGi\.GIS\.Convert\.ToDiGi\_OrtoSheets\(this string, string, System\.Nullable\<System\.DateTimeOffset\>\)\.html') is missing or is not the HTML answer \(a service exception, for example\)\.

<a name='DiGi.GIS.Convert.ToDiGi_OrtoSheets(thisSystem.IO.Stream,System.Nullable_System.DateTimeOffset_)'></a>

## Convert\.ToDiGi\_OrtoSheets\(this Stream, Nullable\<DateTimeOffset\>\) Method

Streams the features of a GUGiK orthophoto index WFS response \(a GML `wfs:FeatureCollection`\) as [OrtoSheet](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet 'DiGi\.GIS\.Classes\.OrtoSheet') objects, one feature held as XML at a time\.

[DiGi\.GML\.Query\.FeatureMembers\(System\.String\)](https://learn.microsoft.com/en-us/dotnet/api/digi.gml.query.featuremembers#digi-gml-query-featuremembers(system-string) 'DiGi\.GML\.Query\.FeatureMembers\(System\.String\)') has the same streaming shape but reads a file path and skips feature types no assembly models, and the yearly index typenames are not modelled; this walks the stream directly and hands each feature to [ToDiGi\_OrtoSheet\(this XElement, Nullable&lt;DateTimeOffset&gt;\)](DiGi.GIS.md#DiGi.GIS.Convert.ToDiGi_OrtoSheet(thisSystem.Xml.Linq.XElement,System.Nullable_System.DateTimeOffset_) 'DiGi\.GIS\.Convert\.ToDiGi\_OrtoSheet\(this System\.Xml\.Linq\.XElement, System\.Nullable\<System\.DateTimeOffset\>\)'). Both `gml:featureMember` (one feature) and `gml:featureMembers` (several) are read.

A feature that does not convert is skipped; compare the count with the `RESULTTYPE=hits` answer to detect loss.

```csharp
public static System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.OrtoSheet> ToDiGi_OrtoSheets(this System.IO.Stream? stream, System.Nullable<System.DateTimeOffset> probeDate=null);
```
#### Parameters

<a name='DiGi.GIS.Convert.ToDiGi_OrtoSheets(thisSystem.IO.Stream,System.Nullable_System.DateTimeOffset_).stream'></a>

`stream` [System\.IO\.Stream](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream 'System\.IO\.Stream')

The response stream; it is not disposed\.

<a name='DiGi.GIS.Convert.ToDiGi_OrtoSheets(thisSystem.IO.Stream,System.Nullable_System.DateTimeOffset_).probeDate'></a>

`probeDate` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The moment the index was read\.

#### Returns
[System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[OrtoSheet](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet 'DiGi\.GIS\.Classes\.OrtoSheet')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')  
The sheets in document order; empty when the stream is null or its root is not a feature collection\.

<a name='DiGi.GIS.Convert.ToEPSG2180(thisDiGi.Geometry.Planar.Classes.Polygon2D,ICoordinateTransformation)'></a>

## Convert\.ToEPSG2180\(this Polygon2D, ICoordinateTransformation\) Method

Reprojects a closed curve to EPSG:2180\.

```csharp
public static DiGi.Geometry.Planar.Classes.Polygon2D? ToEPSG2180(this DiGi.Geometry.Planar.Classes.Polygon2D? polygon2D, ICoordinateTransformation? coordinateTransformation);
```
#### Parameters

<a name='DiGi.GIS.Convert.ToEPSG2180(thisDiGi.Geometry.Planar.Classes.Polygon2D,ICoordinateTransformation).polygon2D'></a>

`polygon2D` [DiGi\.Geometry\.Planar\.Classes\.Polygon2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygon2d 'DiGi\.Geometry\.Planar\.Classes\.Polygon2D')

The source closed curve\.

<a name='DiGi.GIS.Convert.ToEPSG2180(thisDiGi.Geometry.Planar.Classes.Polygon2D,ICoordinateTransformation).coordinateTransformation'></a>

`coordinateTransformation` [GeoAPI\.CoordinateSystems\.Transformations\.ICoordinateTransformation](https://learn.microsoft.com/en-us/dotnet/api/geoapi.coordinatesystems.transformations.icoordinatetransformation 'GeoAPI\.CoordinateSystems\.Transformations\.ICoordinateTransformation')

A transformation from [EPSG2180TransformationFromEPSG4326\(\)](DiGi.GIS.md#DiGi.GIS.Create.EPSG2180TransformationFromEPSG4326() 'DiGi\.GIS\.Create\.EPSG2180TransformationFromEPSG4326\(\)') or [EPSG2180TransformationFromEPSG3035\(\)](DiGi.GIS.md#DiGi.GIS.Create.EPSG2180TransformationFromEPSG3035() 'DiGi\.GIS\.Create\.EPSG2180TransformationFromEPSG3035\(\)')\.

#### Returns
[DiGi\.Geometry\.Planar\.Classes\.Polygon2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygon2d 'DiGi\.Geometry\.Planar\.Classes\.Polygon2D')  
The closed curve in EPSG:2180 with the same vertices, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null')\.

### Remarks
DiGi rings are stored open, with no repeated closing vertex, unlike a NetTopologySuite [NetTopologySuite\.Geometries\.LinearRing](https://learn.microsoft.com/en-us/dotnet/api/nettopologysuite.geometries.linearring 'NetTopologySuite\.Geometries\.LinearRing')\. The reprojected points therefore go through `DiGi.Geometry.Planar.Create.Polygon2D`, which is where a repeated closing point is removed and a ring with fewer than three distinct points is refused; the constructor would store whatever it is handed\.

<a name='DiGi.GIS.Convert.ToEPSG2180(thisDiGi.Geometry.Planar.Classes.PolygonalFace2D,ICoordinateTransformation)'></a>

## Convert\.ToEPSG2180\(this PolygonalFace2D, ICoordinateTransformation\) Method

Reprojects a polygonal face to EPSG:2180, keeping its external edge and every internal edge\.

```csharp
public static DiGi.Geometry.Planar.Classes.PolygonalFace2D? ToEPSG2180(this DiGi.Geometry.Planar.Classes.PolygonalFace2D? polygonalFace2D, ICoordinateTransformation? coordinateTransformation);
```
#### Parameters

<a name='DiGi.GIS.Convert.ToEPSG2180(thisDiGi.Geometry.Planar.Classes.PolygonalFace2D,ICoordinateTransformation).polygonalFace2D'></a>

`polygonalFace2D` [DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygonalface2d 'DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D')

The source face\.

<a name='DiGi.GIS.Convert.ToEPSG2180(thisDiGi.Geometry.Planar.Classes.PolygonalFace2D,ICoordinateTransformation).coordinateTransformation'></a>

`coordinateTransformation` [GeoAPI\.CoordinateSystems\.Transformations\.ICoordinateTransformation](https://learn.microsoft.com/en-us/dotnet/api/geoapi.coordinatesystems.transformations.icoordinatetransformation 'GeoAPI\.CoordinateSystems\.Transformations\.ICoordinateTransformation')

A transformation from [EPSG2180TransformationFromEPSG4326\(\)](DiGi.GIS.md#DiGi.GIS.Create.EPSG2180TransformationFromEPSG4326() 'DiGi\.GIS\.Create\.EPSG2180TransformationFromEPSG4326\(\)') or [EPSG2180TransformationFromEPSG3035\(\)](DiGi.GIS.md#DiGi.GIS.Create.EPSG2180TransformationFromEPSG3035() 'DiGi\.GIS\.Create\.EPSG2180TransformationFromEPSG3035\(\)')\.

#### Returns
[DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygonalface2d 'DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D')  
The face in EPSG:2180 with the same number of holes, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null')\.

### Remarks

The face travels as a NetTopologySuite polygon: [DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygonalface2d 'DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D') exposes no public way to build a face from rings - its ring constructors are internal to DiGi.Geometry - and the public `DiGi.Geometry.Planar.Create` factory runs a bounding box, containment and area pass per hole and silently drops every hole that fails containment, which costs time per footprint and breaks the requirement that the ring count survives conversion.

[DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D\.ExternalEdge](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygonalface2d.externaledge 'DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D\.ExternalEdge') and [DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D\.InternalEdges](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygonalface2d.internaledges 'DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D\.InternalEdges') clone through JSON on every read, so this path pays that clone once per face. Where a run converts many footprints, converting the source reader's NetTopologySuite geometry with [ToEPSG2180\(this Polygon, ICoordinateTransformation\)](DiGi.GIS.md#DiGi.GIS.Convert.ToEPSG2180(thisPolygon,ICoordinateTransformation) 'DiGi\.GIS\.Convert\.ToEPSG2180\(this Polygon, ICoordinateTransformation\)') and building the face once afterwards is the cheaper order.

<a name='DiGi.GIS.Convert.ToEPSG2180(thisDiGi.Geometry.Spatial.Classes.Point3D)'></a>

## Convert\.ToEPSG2180\(this Point3D\) Method

Converts a point from geographic coordinates \(EPSG:4326, longitude in X\) to EPSG:2180 \(easting in X\)\.

```csharp
public static DiGi.Geometry.Planar.Classes.Point2D? ToEPSG2180(this DiGi.Geometry.Spatial.Classes.Point3D? point3D);
```
#### Parameters

<a name='DiGi.GIS.Convert.ToEPSG2180(thisDiGi.Geometry.Spatial.Classes.Point3D).point3D'></a>

`point3D` [DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D')

The geographic point\.

#### Returns
[DiGi\.Geometry\.Planar\.Classes\.Point2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.point2d 'DiGi\.Geometry\.Planar\.Classes\.Point2D')  
The EPSG:2180 point, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') when the point is null or an ordinate, of the input or of the result, is not finite\.

### Remarks
This convenience overload builds the transformation on every call\. A loop over many coordinates or footprints takes an [GeoAPI\.CoordinateSystems\.Transformations\.ICoordinateTransformation](https://learn.microsoft.com/en-us/dotnet/api/geoapi.coordinatesystems.transformations.icoordinatetransformation 'GeoAPI\.CoordinateSystems\.Transformations\.ICoordinateTransformation') from [EPSG2180TransformationFromEPSG4326\(\)](DiGi.GIS.md#DiGi.GIS.Create.EPSG2180TransformationFromEPSG4326() 'DiGi\.GIS\.Create\.EPSG2180TransformationFromEPSG4326\(\)') and uses the polygonal overloads in this folder instead\.

<a name='DiGi.GIS.Convert.ToEPSG2180(thisMultiPolygon,ICoordinateTransformation)'></a>

## Convert\.ToEPSG2180\(this MultiPolygon, ICoordinateTransformation\) Method

Reprojects every part of a multi polygon to EPSG:2180, keeping the part count and the ring count of every part\.

```csharp
public static MultiPolygon? ToEPSG2180(this MultiPolygon? multiPolygon, ICoordinateTransformation? coordinateTransformation);
```
#### Parameters

<a name='DiGi.GIS.Convert.ToEPSG2180(thisMultiPolygon,ICoordinateTransformation).multiPolygon'></a>

`multiPolygon` [NetTopologySuite\.Geometries\.MultiPolygon](https://learn.microsoft.com/en-us/dotnet/api/nettopologysuite.geometries.multipolygon 'NetTopologySuite\.Geometries\.MultiPolygon')

The source multi polygon\.

<a name='DiGi.GIS.Convert.ToEPSG2180(thisMultiPolygon,ICoordinateTransformation).coordinateTransformation'></a>

`coordinateTransformation` [GeoAPI\.CoordinateSystems\.Transformations\.ICoordinateTransformation](https://learn.microsoft.com/en-us/dotnet/api/geoapi.coordinatesystems.transformations.icoordinatetransformation 'GeoAPI\.CoordinateSystems\.Transformations\.ICoordinateTransformation')

A transformation from [EPSG2180TransformationFromEPSG4326\(\)](DiGi.GIS.md#DiGi.GIS.Create.EPSG2180TransformationFromEPSG4326() 'DiGi\.GIS\.Create\.EPSG2180TransformationFromEPSG4326\(\)') or [EPSG2180TransformationFromEPSG3035\(\)](DiGi.GIS.md#DiGi.GIS.Create.EPSG2180TransformationFromEPSG3035() 'DiGi\.GIS\.Create\.EPSG2180TransformationFromEPSG3035\(\)')\.

#### Returns
[NetTopologySuite\.Geometries\.MultiPolygon](https://learn.microsoft.com/en-us/dotnet/api/nettopologysuite.geometries.multipolygon 'NetTopologySuite\.Geometries\.MultiPolygon')  
The multi polygon in EPSG:2180, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') when any part cannot be reprojected\.

<a name='DiGi.GIS.Convert.ToEPSG2180(thisPolygon,ICoordinateTransformation)'></a>

## Convert\.ToEPSG2180\(this Polygon, ICoordinateTransformation\) Method

Reprojects a polygon to EPSG:2180 using a transformation the caller built once and holds\.

```csharp
public static Polygon? ToEPSG2180(this Polygon? polygon, ICoordinateTransformation? coordinateTransformation);
```
#### Parameters

<a name='DiGi.GIS.Convert.ToEPSG2180(thisPolygon,ICoordinateTransformation).polygon'></a>

`polygon` [NetTopologySuite\.Geometries\.Polygon](https://learn.microsoft.com/en-us/dotnet/api/nettopologysuite.geometries.polygon 'NetTopologySuite\.Geometries\.Polygon')

The source polygon\.

<a name='DiGi.GIS.Convert.ToEPSG2180(thisPolygon,ICoordinateTransformation).coordinateTransformation'></a>

`coordinateTransformation` [GeoAPI\.CoordinateSystems\.Transformations\.ICoordinateTransformation](https://learn.microsoft.com/en-us/dotnet/api/geoapi.coordinatesystems.transformations.icoordinatetransformation 'GeoAPI\.CoordinateSystems\.Transformations\.ICoordinateTransformation')

A transformation from [EPSG2180TransformationFromEPSG4326\(\)](DiGi.GIS.md#DiGi.GIS.Create.EPSG2180TransformationFromEPSG4326() 'DiGi\.GIS\.Create\.EPSG2180TransformationFromEPSG4326\(\)') or [EPSG2180TransformationFromEPSG3035\(\)](DiGi.GIS.md#DiGi.GIS.Create.EPSG2180TransformationFromEPSG3035() 'DiGi\.GIS\.Create\.EPSG2180TransformationFromEPSG3035\(\)')\.

#### Returns
[NetTopologySuite\.Geometries\.Polygon](https://learn.microsoft.com/en-us/dotnet/api/nettopologysuite.geometries.polygon 'NetTopologySuite\.Geometries\.Polygon')  
The polygon in EPSG:2180 with the same number of rings, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null')\.

### Remarks
The footprint is the unit of failure: one non\-finite vertex, a ring shorter than three distinct vertices, or a vertex that lands outside the Polish domain voids the whole polygon, because a ring with some vertices reprojected is worse than no ring \- it still counts as a feature downstream\. Rings are rebuilt through the factory of the input geometry, so precision model and SRID survive, and every ring is closed by copying the transformed first vertex\.

<a name='DiGi.GIS.Convert.ToEPSG4326(thisDiGi.Geometry.Planar.Classes.BoundingBox2D)'></a>

## Convert\.ToEPSG4326\(this BoundingBox2D\) Method

Converts a 2D bounding box to a 3D bounding box in the EPSG:4326 coordinate system\.

```csharp
public static DiGi.Geometry.Spatial.Classes.BoundingBox3D? ToEPSG4326(this DiGi.Geometry.Planar.Classes.BoundingBox2D? boundingBox2D);
```
#### Parameters

<a name='DiGi.GIS.Convert.ToEPSG4326(thisDiGi.Geometry.Planar.Classes.BoundingBox2D).boundingBox2D'></a>

`boundingBox2D` [DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')

The 2D bounding box to convert\.

#### Returns
[DiGi\.Geometry\.Spatial\.Classes\.BoundingBox3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.boundingbox3d 'DiGi\.Geometry\.Spatial\.Classes\.BoundingBox3D')  
A [DiGi\.Geometry\.Spatial\.Classes\.BoundingBox3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.boundingbox3d 'DiGi\.Geometry\.Spatial\.Classes\.BoundingBox3D') representing the converted coordinates, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') if the input bounding box is null\.

<a name='DiGi.GIS.Convert.ToEPSG4326(thisDiGi.Geometry.Planar.Classes.Point2D)'></a>

## Convert\.ToEPSG4326\(this Point2D\) Method

Converts from EPSG:2180 to EPSG:4326 Coordinate System

```csharp
public static DiGi.Geometry.Spatial.Classes.Point3D? ToEPSG4326(this DiGi.Geometry.Planar.Classes.Point2D? point2D);
```
#### Parameters

<a name='DiGi.GIS.Convert.ToEPSG4326(thisDiGi.Geometry.Planar.Classes.Point2D).point2D'></a>

`point2D` [DiGi\.Geometry\.Planar\.Classes\.Point2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.point2d 'DiGi\.Geometry\.Planar\.Classes\.Point2D')

Point2D in EPSG:2180 Coordinate System

#### Returns
[DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D')  
Point3D in EPSG:4326 Coordinate System

<a name='DiGi.GIS.Convert.ToSystem_Bytes(thisSystem.Collections.Generic.IEnumerable_double_)'></a>

## Convert\.ToSystem\_Bytes\(this IEnumerable\<double\>\) Method

Quantizes shading factors into one byte each, as [ShadingFactors](DiGi.GIS.Classes.md#DiGi.GIS.Classes.SurfaceSolarRadiation.ShadingFactors 'DiGi\.GIS\.Classes\.SurfaceSolarRadiation\.ShadingFactors') stores them\.

Each value is clamped to [0, 1] and mapped to `round(f · 255)`, rounding a midpoint away from zero, so the step is 1/255 and the round-trip error through [ToSystem\_Doubles\(this byte\[\]\)](DiGi.GIS.md#DiGi.GIS.Convert.ToSystem_Doubles(thisbyte[]) 'DiGi\.GIS\.Convert\.ToSystem\_Doubles\(this byte\[\]\)') is at most 0.5/255. NaN maps to 0.

```csharp
public static byte[]? ToSystem_Bytes(this System.Collections.Generic.IEnumerable<double>? shadingFactors);
```
#### Parameters

<a name='DiGi.GIS.Convert.ToSystem_Bytes(thisSystem.Collections.Generic.IEnumerable_double_).shadingFactors'></a>

`shadingFactors` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The shading factors, 0 \(unshaded\) to 1 \(fully shaded\)\.

#### Returns
[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One byte per shading factor, in the same order, or null when [shadingFactors](DiGi.GIS.md#DiGi.GIS.Convert.ToSystem_Bytes(thisSystem.Collections.Generic.IEnumerable_double_).shadingFactors 'DiGi\.GIS\.Convert\.ToSystem\_Bytes\(this System\.Collections\.Generic\.IEnumerable\<double\>\)\.shadingFactors') is null\.

<a name='DiGi.GIS.Convert.ToSystem_Doubles(thisbyte[])'></a>

## Convert\.ToSystem\_Doubles\(this byte\[\]\) Method

Decodes quantized shading factors, as stored in [ShadingFactors](DiGi.GIS.Classes.md#DiGi.GIS.Classes.SurfaceSolarRadiation.ShadingFactors 'DiGi\.GIS\.Classes\.SurfaceSolarRadiation\.ShadingFactors'), back into values from 0 to 1\.

Each byte `b` maps to `b / 255`, the inverse of [ToSystem\_Bytes\(this IEnumerable&lt;double&gt;\)](DiGi.GIS.md#DiGi.GIS.Convert.ToSystem_Bytes(thisSystem.Collections.Generic.IEnumerable_double_) 'DiGi\.GIS\.Convert\.ToSystem\_Bytes\(this System\.Collections\.Generic\.IEnumerable\<double\>\)').

```csharp
public static double[]? ToSystem_Doubles(this byte[]? bytes);
```
#### Parameters

<a name='DiGi.GIS.Convert.ToSystem_Doubles(thisbyte[]).bytes'></a>

`bytes` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The quantized shading factors\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One shading factor per byte, in the same order, or null when [bytes](DiGi.GIS.md#DiGi.GIS.Convert.ToSystem_Doubles(thisbyte[]).bytes 'DiGi\.GIS\.Convert\.ToSystem\_Doubles\(this byte\[\]\)\.bytes') is null\.

<a name='DiGi.GIS.Convert.ToSystem_String(string,string)'></a>

## Convert\.ToSystem\_String\(string, string\) Method

Converts the GIS model reference and areal 2D reference into a formatted system string\.

```csharp
public static string? ToSystem_String(string? gISModelReference, string? areal2DReference);
```
#### Parameters

<a name='DiGi.GIS.Convert.ToSystem_String(string,string).gISModelReference'></a>

`gISModelReference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The GIS model reference identifier\.

<a name='DiGi.GIS.Convert.ToSystem_String(string,string).areal2DReference'></a>

`areal2DReference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The areal 2D reference identifier\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
A formatted string combining the references, or null if the areal 2D reference is null or whitespace\.

<a name='DiGi.GIS.Convert.ToSystem_Strings(thisDiGi.GIS.Classes.OrtoAvailabilityMatrix)'></a>

## Convert\.ToSystem\_Strings\(this OrtoAvailabilityMatrix\) Method

Converts an orthophoto availability matrix to tab\-separated lines, a header first: one row per cell and epoch, with the gap in days to the previous epoch of the cell\.

The gap of a cell's first epoch is empty (left censored); `DaysToProbe` on its last epoch is the right-censored interval up to the probe date. Numbers render with [System\.Globalization\.CultureInfo\.InvariantCulture](https://learn.microsoft.com/en-us/dotnet/api/system.globalization.cultureinfo.invariantculture 'System\.Globalization\.CultureInfo\.InvariantCulture').

```csharp
public static string[]? ToSystem_Strings(this DiGi.GIS.Classes.OrtoAvailabilityMatrix? ortoAvailabilityMatrix);
```
#### Parameters

<a name='DiGi.GIS.Convert.ToSystem_Strings(thisDiGi.GIS.Classes.OrtoAvailabilityMatrix).ortoAvailabilityMatrix'></a>

`ortoAvailabilityMatrix` [OrtoAvailabilityMatrix](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoAvailabilityMatrix 'DiGi\.GIS\.Classes\.OrtoAvailabilityMatrix')

The matrix\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
The lines, or null when the matrix is null\.

<a name='DiGi.GIS.Convert.ToSystem_Strings(thisDiGi.Typology.Classes.Typology)'></a>

## Convert\.ToSystem\_Strings\(this Typology\) Method

Converts the specified typology into an array of strings, where each string represents a row
in a tab\-separated format containing the hierarchy path and associated metadata\.

```csharp
public static string[]? ToSystem_Strings(this DiGi.Typology.Classes.Typology? typology);
```
#### Parameters

<a name='DiGi.GIS.Convert.ToSystem_Strings(thisDiGi.Typology.Classes.Typology).typology'></a>

`typology` [DiGi\.Typology\.Classes\.Typology](https://learn.microsoft.com/en-us/dotnet/api/digi.typology.classes.typology 'DiGi\.Typology\.Classes\.Typology')

The typology instance to convert\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
An array of tab\-separated strings representing the typology structure, or an empty array if no data is found\.

<a name='DiGi.GIS.Convert.ToSystem_Strings(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_)'></a>

## Convert\.ToSystem\_Strings\(this IEnumerable\<OrtoSheet\>\) Method

Converts orthophoto index rows to tab\-separated lines, a header first: the sheet inventory table, one row per registration, with the probe date\.

Numbers render with [System\.Globalization\.CultureInfo\.InvariantCulture](https://learn.microsoft.com/en-us/dotnet/api/system.globalization.cultureinfo.invariantculture 'System\.Globalization\.CultureInfo\.InvariantCulture') and dates as `yyyy-MM-dd` (probe date as ISO 8601 with offset), so a table written on any machine reads the same. Tabs and line breaks inside values are replaced by spaces.

```csharp
public static string[]? ToSystem_Strings(this System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.OrtoSheet?>? ortoSheets);
```
#### Parameters

<a name='DiGi.GIS.Convert.ToSystem_Strings(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_).ortoSheets'></a>

`ortoSheets` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[OrtoSheet](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet 'DiGi\.GIS\.Classes\.OrtoSheet')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The rows; nulls are skipped\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
The lines, or null when the rows are null\.

<a name='DiGi.GIS.Create'></a>

## Create Class

```csharp
public static class Create
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Create
### Methods

<a name='DiGi.GIS.Create.AddressPointMatchResult(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPoint_,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_,double,double)'></a>

## Create\.AddressPointMatchResult\(this IEnumerable\<AddressPoint\>, IEnumerable\<Building2D\>, double, double\) Method

Assigns PRG address points to the building footprints of one county and returns one [AddressPointMatch](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AddressPointMatch 'DiGi\.GIS\.Classes\.AddressPointMatch') per address point, in input order\.

Rules: a point inside a footprint, or on its boundary within [tolerance](DiGi.GIS.md#DiGi.GIS.Create.AddressPointMatchResult(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPoint_,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_,double,double).tolerance 'DiGi\.GIS\.Create\.AddressPointMatchResult\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.AddressPoint\>, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.Building2D\>, double, double\)\.tolerance'), is assigned to it ([Inside](DiGi.GIS.Enums.md#DiGi.GIS.Enums.AddressPointMatchType.Inside 'DiGi\.GIS\.Enums\.AddressPointMatchType\.Inside')); otherwise it is assigned to the nearest footprint within [maxDistance](DiGi.GIS.md#DiGi.GIS.Create.AddressPointMatchResult(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPoint_,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_,double,double).maxDistance 'DiGi\.GIS\.Create\.AddressPointMatchResult\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.AddressPoint\>, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.Building2D\>, double, double\)\.maxDistance') ([Nearest](DiGi.GIS.Enums.md#DiGi.GIS.Enums.AddressPointMatchType.Nearest 'DiGi\.GIS\.Enums\.AddressPointMatchType\.Nearest')); otherwise, or when it has no location, it is reported as [Unmatched](DiGi.GIS.Enums.md#DiGi.GIS.Enums.AddressPointMatchType.Unmatched 'DiGi\.GIS\.Enums\.AddressPointMatchType\.Unmatched'). A point belongs to at most one building; a building receives any number of points.

Ties are deterministic and independent of input order: when the point is inside several (overlapping) footprints, or several footprints lie at distances equal within [tolerance](DiGi.GIS.md#DiGi.GIS.Create.AddressPointMatchResult(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPoint_,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_,double,double).tolerance 'DiGi\.GIS\.Create\.AddressPointMatchResult\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.AddressPoint\>, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.Building2D\>, double, double\)\.tolerance'), the building with the ordinally smallest [Reference](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISGuidObject2D.Reference 'DiGi\.GIS\.Classes\.GISGuidObject2D\.Reference') wins, then the smallest guid.

The matches carry no [CountyId](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AddressPointMatch.CountyId 'DiGi\.GIS\.Classes\.AddressPointMatch\.CountyId'): an assignment runs in memory and never reads the address point table. The county part is filled in by the reads of `AddressPointPostgreSQLConverter`, which take it from the row's `county_id` column.

The footprints are indexed in an NTS [NetTopologySuite\.Index\.Strtree\.STRtree&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/nettopologysuite.index.strtree.strtree-1 'NetTopologySuite\.Index\.Strtree\.STRtree\`1') built inside the call; nothing is cached between calls.

```csharp
public static DiGi.GIS.Classes.AddressPointMatchResult? AddressPointMatchResult(this System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.AddressPoint?>? addressPoints, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.Building2D?>? building2Ds, double maxDistance=10.0, double tolerance=1E-06);
```
#### Parameters

<a name='DiGi.GIS.Create.AddressPointMatchResult(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPoint_,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_,double,double).addressPoints'></a>

`addressPoints` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[AddressPoint](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AddressPoint 'DiGi\.GIS\.Classes\.AddressPoint')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The address points to assign\. Null items are skipped\.

<a name='DiGi.GIS.Create.AddressPointMatchResult(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPoint_,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_,double,double).building2Ds'></a>

`building2Ds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The building footprints, in the same coordinate system as the points \(EPSG:2180\)\. Null buildings and buildings without a footprint are skipped\.

<a name='DiGi.GIS.Create.AddressPointMatchResult(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPoint_,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_,double,double).maxDistance'></a>

`maxDistance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The maximum distance, in m, from a point outside every footprint to the footprint it is assigned to\. The default is 10 m: PRG entrance points usually sit just outside the wall, and 10 m was kept as the confirmed default \(DiGi\.GIS\.PostgreSQL\#104\) rather than re\-measured on a county import\.

<a name='DiGi.GIS.Create.AddressPointMatchResult(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPoint_,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_,double,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance, in m, for the boundary test and for ties\.

#### Returns
[AddressPointMatchResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AddressPointMatchResult 'DiGi\.GIS\.Classes\.AddressPointMatchResult')  
The matches, or null when [addressPoints](DiGi.GIS.md#DiGi.GIS.Create.AddressPointMatchResult(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPoint_,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_,double,double).addressPoints 'DiGi\.GIS\.Create\.AddressPointMatchResult\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.AddressPoint\>, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.Building2D\>, double, double\)\.addressPoints') is null or [maxDistance](DiGi.GIS.md#DiGi.GIS.Create.AddressPointMatchResult(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPoint_,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_,double,double).maxDistance 'DiGi\.GIS\.Create\.AddressPointMatchResult\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.AddressPoint\>, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.Building2D\>, double, double\)\.maxDistance') is negative or not finite\.

<a name='DiGi.GIS.Create.AdministrativeAreal2DGeometryCalculationResult(thisDiGi.GIS.Classes.AdministrativeAreal2D,double)'></a>

## Create\.AdministrativeAreal2DGeometryCalculationResult\(this AdministrativeAreal2D, double\) Method

Calculates the geometry calculation results for the specified administrative areal 2D object\.

```csharp
public static DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult? AdministrativeAreal2DGeometryCalculationResult(this DiGi.GIS.Classes.AdministrativeAreal2D? administrativeAreal2D, double tolerance=1E-06);
```
#### Parameters

<a name='DiGi.GIS.Create.AdministrativeAreal2DGeometryCalculationResult(thisDiGi.GIS.Classes.AdministrativeAreal2D,double).administrativeAreal2D'></a>

`administrativeAreal2D` [AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')

The administrative areal 2D object to calculate results for\.

<a name='DiGi.GIS.Create.AdministrativeAreal2DGeometryCalculationResult(thisDiGi.GIS.Classes.AdministrativeAreal2D,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used in the geometric calculations\.

#### Returns
[AdministrativeAreal2DGeometryCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult 'DiGi\.GIS\.Classes\.AdministrativeAreal2DGeometryCalculationResult')  
An [AdministrativeAreal2DGeometryCalculationResult\(this AdministrativeAreal2D, double\)](DiGi.GIS.md#DiGi.GIS.Create.AdministrativeAreal2DGeometryCalculationResult(thisDiGi.GIS.Classes.AdministrativeAreal2D,double) 'DiGi\.GIS\.Create\.AdministrativeAreal2DGeometryCalculationResult\(this DiGi\.GIS\.Classes\.AdministrativeAreal2D, double\)') containing the calculated geometry data, or null if the input is null or does not have a valid polygonal face\.

<a name='DiGi.GIS.Create.Building2DGeometryCalculationResult(thisDiGi.GIS.Classes.Building2D,double)'></a>

## Create\.Building2DGeometryCalculationResult\(this Building2D, double\) Method

Calculates the 2D geometry results for a given building\.

```csharp
public static DiGi.GIS.Classes.Building2DGeometryCalculationResult? Building2DGeometryCalculationResult(this DiGi.GIS.Classes.Building2D? building2D, double tolerance=1E-06);
```
#### Parameters

<a name='DiGi.GIS.Create.Building2DGeometryCalculationResult(thisDiGi.GIS.Classes.Building2D,double).building2D'></a>

`building2D` [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

The building object to calculate geometry for\.

<a name='DiGi.GIS.Create.Building2DGeometryCalculationResult(thisDiGi.GIS.Classes.Building2D,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The tolerance value used in geometric calculations\.

#### Returns
[Building2DGeometryCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DGeometryCalculationResult 'DiGi\.GIS\.Classes\.Building2DGeometryCalculationResult')  
A [Building2DGeometryCalculationResult\(this Building2D, double\)](DiGi.GIS.md#DiGi.GIS.Create.Building2DGeometryCalculationResult(thisDiGi.GIS.Classes.Building2D,double) 'DiGi\.GIS\.Create\.Building2DGeometryCalculationResult\(this DiGi\.GIS\.Classes\.Building2D, double\)') containing the calculated values, or null if calculation is not possible\.

<a name='DiGi.GIS.Create.EPSG2180LegFactory()'></a>

## Create\.EPSG2180LegFactory\(\) Method

Builds a factory of the ProjNet leg between EPSG:4326 and EPSG:2180 in either direction\.
A factory, not a leg: ProjNET4GeoAPI 1\.4\.1 reverses the steps of a leg in place when asked for its inverse, so every direction needs a leg of its own\.

```csharp
internal static System.Func<bool,IMathTransform> EPSG2180LegFactory();
```

#### Returns
[System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[GeoAPI\.CoordinateSystems\.Transformations\.IMathTransform](https://learn.microsoft.com/en-us/dotnet/api/geoapi.coordinatesystems.transformations.imathtransform 'GeoAPI\.CoordinateSystems\.Transformations\.IMathTransform')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')  
A function returning the source\-to\-target leg for [true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') and the opposite leg for [false](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool')\.

<a name='DiGi.GIS.Create.EPSG2180TransformationFromEPSG3035()'></a>

## Create\.EPSG2180TransformationFromEPSG3035\(\) Method

Creates the transformation from EPSG:3035 \(ETRS89 / LAEA Europe, easting in X\) to EPSG:2180 \(Poland CS92, easting in X\)\.

```csharp
public static ICoordinateTransformation? EPSG2180TransformationFromEPSG3035();
```

#### Returns
[GeoAPI\.CoordinateSystems\.Transformations\.ICoordinateTransformation](https://learn.microsoft.com/en-us/dotnet/api/geoapi.coordinatesystems.transformations.icoordinatetransformation 'GeoAPI\.CoordinateSystems\.Transformations\.ICoordinateTransformation')  
The transformation, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') when it could not be built\.

### Remarks
ProjNET4GeoAPI 1\.4\.1 implements no Lambert Azimuthal Equal Area projection, so this is not a ProjNet transformation: the LAEA leg is computed by [LambertAzimuthalEqualAreaMathTransform](DiGi.GIS.Classes.md#DiGi.GIS.Classes.LambertAzimuthalEqualAreaMathTransform 'DiGi\.GIS\.Classes\.LambertAzimuthalEqualAreaMathTransform') and its geographic output is handed to the ProjNet geographic to EPSG:2180 leg, which is the same leg [EPSG2180TransformationFromEPSG4326\(\)](DiGi.GIS.md#DiGi.GIS.Create.EPSG2180TransformationFromEPSG4326() 'DiGi\.GIS\.Create\.EPSG2180TransformationFromEPSG4326\(\)') uses\. Both coordinate systems are ETRS89, so no datum shift is involved in either leg\.
The geographic to EPSG:2180 leg is rebuilt whenever a direction is reversed, so taking [GeoAPI\.CoordinateSystems\.Transformations\.IMathTransform\.Inverse](https://learn.microsoft.com/en-us/dotnet/api/geoapi.coordinatesystems.transformations.imathtransform.inverse 'GeoAPI\.CoordinateSystems\.Transformations\.IMathTransform\.Inverse') leaves this transformation usable\.

<a name='DiGi.GIS.Create.EPSG2180TransformationFromEPSG4326()'></a>

## Create\.EPSG2180TransformationFromEPSG4326\(\) Method

Creates the transformation from EPSG:4326 \(WGS 84, longitude in X\) to EPSG:2180 \(Poland CS92, easting in X\)\.

```csharp
public static ICoordinateTransformation? EPSG2180TransformationFromEPSG4326();
```

#### Returns
[GeoAPI\.CoordinateSystems\.Transformations\.ICoordinateTransformation](https://learn.microsoft.com/en-us/dotnet/api/geoapi.coordinatesystems.transformations.icoordinatetransformation 'GeoAPI\.CoordinateSystems\.Transformations\.ICoordinateTransformation')  
The transformation, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') when it could not be built\.

### Remarks
Build it once and hold it: constructing a transformation builds the coordinate systems, parses the WKT and resolves the projection, which is the cost the `Convert.ToEPSG2180` overloads take it as a parameter to avoid paying per feature\. Do not keep it in a static field \- a run holds its own\.
No datum shift is applied, so EPSG:4326 coordinates are treated as ETRS89; in Poland the two differ by about a metre, and that difference is invisible to any check that runs both directions through the same library\.
The mathematics is a [DelegatingMathTransform](DiGi.GIS.Classes.md#DiGi.GIS.Classes.DelegatingMathTransform 'DiGi\.GIS\.Classes\.DelegatingMathTransform'), not the ProjNet object itself, because calling `Inverse()` on a ProjNet leg corrupts its forward direction; see that class\.

<a name='DiGi.GIS.Create.GISModelAreal2DReference(System.Collections.Generic.IReadOnlyList_string_)'></a>

## Create\.GISModelAreal2DReference\(IReadOnlyList\<string\>\) Method

Rebuilds a [GISModelAreal2DReference](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelAreal2DReference 'DiGi\.GIS\.Classes\.GISModelAreal2DReference') from the segments of its string form\.

```csharp
public static DiGi.Core.Interfaces.IReference? GISModelAreal2DReference(System.Collections.Generic.IReadOnlyList<string?>? segments);
```
#### Parameters

<a name='DiGi.GIS.Create.GISModelAreal2DReference(System.Collections.Generic.IReadOnlyList_string_).segments'></a>

`segments` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The segments: the GIS model reference, then the areal 2D reference\.

#### Returns
[DiGi\.Core\.Interfaces\.IReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.ireference 'DiGi\.Core\.Interfaces\.IReference')  
The reference, or `null` if the segments do not describe one\.

<a name='DiGi.GIS.Create.GISModelAreal2DReference(thisstring)'></a>

## Create\.GISModelAreal2DReference\(this string\) Method

Parses the `[gISModelReference]areal2DReference` shorthand into a [GISModelAreal2DReference](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelAreal2DReference 'DiGi\.GIS\.Classes\.GISModelAreal2DReference')\.

```csharp
public static DiGi.GIS.Classes.GISModelAreal2DReference? GISModelAreal2DReference(this string reference);
```
#### Parameters

<a name='DiGi.GIS.Create.GISModelAreal2DReference(thisstring).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The shorthand to parse\.

#### Returns
[GISModelAreal2DReference](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelAreal2DReference 'DiGi\.GIS\.Classes\.GISModelAreal2DReference')  
A [GISModelAreal2DReference](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelAreal2DReference 'DiGi\.GIS\.Classes\.GISModelAreal2DReference') object if the input is valid; otherwise, null\.

### Remarks
This is a convenience for hand\-written input and is NOT the inverse of
[ToString\(\)](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelAreal2DReference.ToString() 'DiGi\.GIS\.Classes\.GISModelAreal2DReference\.ToString\(\)') \- that round trip goes through
[DiGi\.Core\.Query\.TryParse\(System\.String,DiGi\.Core\.Interfaces\.IReference@\)](https://learn.microsoft.com/en-us/dotnet/api/digi.core.query.tryparse#digi-core-query-tryparse(system-string-digi-core-interfaces-ireference@) 'DiGi\.Core\.Query\.TryParse\(System\.String,DiGi\.Core\.Interfaces\.IReference@\)') and the segment overload below\. The shorthand
escapes nothing, so it cannot express a reference containing brackets; prefer the round\-trip form when
the string is machine\-generated\.

<a name='DiGi.GIS.Create.GISModelFileGuidObjectReference(System.Collections.Generic.IReadOnlyList_string_)'></a>

## Create\.GISModelFileGuidObjectReference\(IReadOnlyList\<string\>\) Method

Rebuilds a [GISModelFileGuidObjectReference](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelFileGuidObjectReference 'DiGi\.GIS\.Classes\.GISModelFileGuidObjectReference') from the segments of its string form\.

```csharp
public static DiGi.Core.Interfaces.IReference? GISModelFileGuidObjectReference(System.Collections.Generic.IReadOnlyList<string?>? segments);
```
#### Parameters

<a name='DiGi.GIS.Create.GISModelFileGuidObjectReference(System.Collections.Generic.IReadOnlyList_string_).segments'></a>

`segments` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The segments: the nested GIS model file reference, then the nested object reference\.

#### Returns
[DiGi\.Core\.Interfaces\.IReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.ireference 'DiGi\.Core\.Interfaces\.IReference')  
The reference, or `null` if the segments do not describe one\.

<a name='DiGi.GIS.Create.GISModelFileUniqueObjectReference(thisDiGi.GIS.Classes.GISModelFile,DiGi.GIS.Interfaces.IGISGuidObject)'></a>

## Create\.GISModelFileUniqueObjectReference\(this GISModelFile, IGISGuidObject\) Method

Creates a unique object reference for a GIS model file using the provided GUID object\.

```csharp
public static DiGi.GIS.Classes.GISModelFileGuidObjectReference? GISModelFileUniqueObjectReference(this DiGi.GIS.Classes.GISModelFile? gISModelFile, DiGi.GIS.Interfaces.IGISGuidObject? gISGuidObject);
```
#### Parameters

<a name='DiGi.GIS.Create.GISModelFileUniqueObjectReference(thisDiGi.GIS.Classes.GISModelFile,DiGi.GIS.Interfaces.IGISGuidObject).gISModelFile'></a>

`gISModelFile` [GISModelFile](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelFile 'DiGi\.GIS\.Classes\.GISModelFile')

The GIS model file instance\.

<a name='DiGi.GIS.Create.GISModelFileUniqueObjectReference(thisDiGi.GIS.Classes.GISModelFile,DiGi.GIS.Interfaces.IGISGuidObject).gISGuidObject'></a>

`gISGuidObject` [IGISGuidObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISGuidObject 'DiGi\.GIS\.Interfaces\.IGISGuidObject')

The GUID object to be used as a reference\.

#### Returns
[GISModelFileGuidObjectReference](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelFileGuidObjectReference 'DiGi\.GIS\.Classes\.GISModelFileGuidObjectReference')  
A [GISModelFileGuidObjectReference\(IReadOnlyList&lt;string&gt;\)](DiGi.GIS.md#DiGi.GIS.Create.GISModelFileGuidObjectReference(System.Collections.Generic.IReadOnlyList_string_) 'DiGi\.GIS\.Create\.GISModelFileGuidObjectReference\(System\.Collections\.Generic\.IReadOnlyList\<string\>\)') if both inputs and the external reference are valid; otherwise, null\.

<a name='DiGi.GIS.Create.Hash(DiGi.GML.Classes.LinearRing)'></a>

## Create\.Hash\(LinearRing\) Method

Computes a hash value for the specified linear ring\.

```csharp
public static long Hash(DiGi.GML.Classes.LinearRing? linearRing);
```
#### Parameters

<a name='DiGi.GIS.Create.Hash(DiGi.GML.Classes.LinearRing).linearRing'></a>

`linearRing` [DiGi\.GML\.Classes\.LinearRing](https://learn.microsoft.com/en-us/dotnet/api/digi.gml.classes.linearring 'DiGi\.GML\.Classes\.LinearRing')

The linear ring to be hashed\.

#### Returns
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')  
A long integer representing the computed hash of the linear ring; returns 0 if the object is null\.

<a name='DiGi.GIS.Create.Hash(DiGi.GML.Classes.Polygon)'></a>

## Create\.Hash\(Polygon\) Method

Computes a hash value for the specified polygon\.

```csharp
public static long Hash(DiGi.GML.Classes.Polygon? polygon);
```
#### Parameters

<a name='DiGi.GIS.Create.Hash(DiGi.GML.Classes.Polygon).polygon'></a>

`polygon` [DiGi\.GML\.Classes\.Polygon](https://learn.microsoft.com/en-us/dotnet/api/digi.gml.classes.polygon 'DiGi\.GML\.Classes\.Polygon')

The polygon to be hashed\.

#### Returns
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')  
A long integer representing the computed hash of the polygon; returns 0 if the object is null\.

<a name='DiGi.GIS.Create.Hash(string)'></a>

## Create\.Hash\(string\) Method

Computes a hash value for the specified string\.

```csharp
public static long Hash(string? @string);
```
#### Parameters

<a name='DiGi.GIS.Create.Hash(string).string'></a>

`string` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The string to be hashed\.

#### Returns
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')  
A long integer representing the computed hash of the string; returns 0 if the string is null or empty\.

<a name='DiGi.GIS.Create.Hash(System.Collections.Generic.IEnumerable_double_)'></a>

## Create\.Hash\(IEnumerable\<double\>\) Method

Computes a hash value for the specified collection of double\-precision floating\-point numbers\.

```csharp
public static long Hash(System.Collections.Generic.IEnumerable<double>? doubles);
```
#### Parameters

<a name='DiGi.GIS.Create.Hash(System.Collections.Generic.IEnumerable_double_).doubles'></a>

`doubles` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The collection of doubles to be hashed\.

#### Returns
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')  
A long integer representing the computed hash of the collection; returns 0 if the collection is null or empty\.

<a name='DiGi.GIS.Create.Hash(System.Collections.Generic.IEnumerable_long_)'></a>

## Create\.Hash\(IEnumerable\<long\>\) Method

Computes a hash value for the specified collection of long integers\.

```csharp
public static long Hash(System.Collections.Generic.IEnumerable<long>? longs);
```
#### Parameters

<a name='DiGi.GIS.Create.Hash(System.Collections.Generic.IEnumerable_long_).longs'></a>

`longs` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The collection of longs to be hashed\.

#### Returns
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')  
A long integer representing the computed hash of the collection; returns 0 if the collection is null or empty\.

<a name='DiGi.GIS.Create.Hash_T_(System.Collections.Generic.IEnumerable_T_)'></a>

## Create\.Hash\<T\>\(IEnumerable\<T\>\) Method

Computes a hash value for the specified collection of geometry objects\.

```csharp
public static long Hash<T>(System.Collections.Generic.IEnumerable<T>? geometries)
    where T : DiGi.GML.Classes.Geometry;
```
#### Type parameters

<a name='DiGi.GIS.Create.Hash_T_(System.Collections.Generic.IEnumerable_T_).T'></a>

`T`

The type of geometry object, which must derive from [DiGi\.GML\.Classes\.Geometry](https://learn.microsoft.com/en-us/dotnet/api/digi.gml.classes.geometry 'DiGi\.GML\.Classes\.Geometry')\.
#### Parameters

<a name='DiGi.GIS.Create.Hash_T_(System.Collections.Generic.IEnumerable_T_).geometries'></a>

`geometries` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[T](DiGi.GIS.md#DiGi.GIS.Create.Hash_T_(System.Collections.Generic.IEnumerable_T_).T 'DiGi\.GIS\.Create\.Hash\<T\>\(System\.Collections\.Generic\.IEnumerable\<T\>\)\.T')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The collection of geometries to be hashed\.

#### Returns
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')  
A long integer representing the computed hash of the geometry collection; returns 0 if the collection is null or empty\.

<a name='DiGi.GIS.Create.IndexDataFile_TAdministrativeAreal2D_(thisSystem.Collections.Generic.IEnumerable_TAdministrativeAreal2D_)'></a>

## Create\.IndexDataFile\<TAdministrativeAreal2D\>\(this IEnumerable\<TAdministrativeAreal2D\>\) Method

Creates an IndexDataFile from a collection of administrative areal entities\.

```csharp
public static DiGi.GIS.Classes.IndexDataFile? IndexDataFile<TAdministrativeAreal2D>(this System.Collections.Generic.IEnumerable<TAdministrativeAreal2D>? administrativeAreal2Ds)
    where TAdministrativeAreal2D : DiGi.GIS.Classes.AdministrativeAreal2D;
```
#### Type parameters

<a name='DiGi.GIS.Create.IndexDataFile_TAdministrativeAreal2D_(thisSystem.Collections.Generic.IEnumerable_TAdministrativeAreal2D_).TAdministrativeAreal2D'></a>

`TAdministrativeAreal2D`

The type of the administrative areal entity, which must inherit from AdministrativeAreal2D\.
#### Parameters

<a name='DiGi.GIS.Create.IndexDataFile_TAdministrativeAreal2D_(thisSystem.Collections.Generic.IEnumerable_TAdministrativeAreal2D_).administrativeAreal2Ds'></a>

`administrativeAreal2Ds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[TAdministrativeAreal2D](DiGi.GIS.md#DiGi.GIS.Create.IndexDataFile_TAdministrativeAreal2D_(thisSystem.Collections.Generic.IEnumerable_TAdministrativeAreal2D_).TAdministrativeAreal2D 'DiGi\.GIS\.Create\.IndexDataFile\<TAdministrativeAreal2D\>\(this System\.Collections\.Generic\.IEnumerable\<TAdministrativeAreal2D\>\)\.TAdministrativeAreal2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

A collection of administrative areal entities to be indexed\.

#### Returns
[IndexDataFile](DiGi.GIS.Classes.md#DiGi.GIS.Classes.IndexDataFile 'DiGi\.GIS\.Classes\.IndexDataFile')  
An IndexDataFile containing the indexed data, or null if the input collection is null\.

<a name='DiGi.GIS.Create.OrtoAvailabilityMatrix(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,double,double,System.Nullable_System.DateTimeOffset_)'></a>

## Create\.OrtoAvailabilityMatrix\(this IEnumerable\<OrtoSheet\>, double, double, Nullable\<DateTimeOffset\>\) Method

Builds an orthophoto availability matrix over a regular EPSG:2180 grid from index rows: per cell, the distinct epochs and the gaps in days between them\.

The grid is aligned to multiples of [cellSize](DiGi.GIS.md#DiGi.GIS.Create.OrtoAvailabilityMatrix(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,double,double,System.Nullable_System.DateTimeOffset_).cellSize 'DiGi\.GIS\.Create\.OrtoAvailabilityMatrix\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.OrtoSheet\>, double, double, System\.Nullable\<System\.DateTimeOffset\>\)\.cellSize') and spans the footprints. A date counts at a cell when the union of the footprints carrying that date covers at least [coverageFraction](DiGi.GIS.md#DiGi.GIS.Create.OrtoAvailabilityMatrix(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,double,double,System.Nullable_System.DateTimeOffset_).coverageFraction 'DiGi\.GIS\.Create\.OrtoAvailabilityMatrix\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.OrtoSheet\>, double, double, System\.Nullable\<System\.DateTimeOffset\>\)\.coverageFraction') of the cell area — the union, because one 1:5 000 sheet (about 2 km) never covers a 5 km cell on its own while its campaign does; every 1998 cell came out empty under a per-sheet rule. Sheets of one block flown on different days do not add up, so a cell straddling them needs a smaller cell or a lower fraction. Cells no date covers are not emitted.

Duplicates are removed before epochs are formed: the rows are grouped by [OrtoSheetDuplicateGroups\(this IEnumerable&lt;OrtoSheet&gt;\)](DiGi.GIS.md#DiGi.GIS.Query.OrtoSheetDuplicateGroups(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_) 'DiGi\.GIS\.Query\.OrtoSheetDuplicateGroups\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.OrtoSheet\>\)') over the whole input, each group contributes its canonical row once, and rows with the same date at a cell form one epoch (its precision the best of theirs, its pixel size the finest). Rows without a date or footprint are ignored.

The first epoch of a cell is left censored and the last is right censored at the probe date; gaps before 1995 measure index coverage, not necessarily the absence of imagery.

The footprints are indexed in an NTS [NetTopologySuite\.Index\.Strtree\.STRtree&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/nettopologysuite.index.strtree.strtree-1 'NetTopologySuite\.Index\.Strtree\.STRtree\`1') built inside the call; nothing is cached between calls.

```csharp
public static DiGi.GIS.Classes.OrtoAvailabilityMatrix? OrtoAvailabilityMatrix(this System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.OrtoSheet?>? ortoSheets, double cellSize=5000.0, double coverageFraction=0.9, System.Nullable<System.DateTimeOffset> probeDate=null);
```
#### Parameters

<a name='DiGi.GIS.Create.OrtoAvailabilityMatrix(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,double,double,System.Nullable_System.DateTimeOffset_).ortoSheets'></a>

`ortoSheets` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[OrtoSheet](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet 'DiGi\.GIS\.Classes\.OrtoSheet')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The index rows; nulls are ignored\.

<a name='DiGi.GIS.Create.OrtoAvailabilityMatrix(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,double,double,System.Nullable_System.DateTimeOffset_).cellSize'></a>

`cellSize` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The grid cell size in metres\.

<a name='DiGi.GIS.Create.OrtoAvailabilityMatrix(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,double,double,System.Nullable_System.DateTimeOffset_).coverageFraction'></a>

`coverageFraction` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The fraction of a cell a footprint must cover, in \(0, 1\]\.

<a name='DiGi.GIS.Create.OrtoAvailabilityMatrix(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,double,double,System.Nullable_System.DateTimeOffset_).probeDate'></a>

`probeDate` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The moment the index was read; null takes the latest [ProbeDate](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet.ProbeDate 'DiGi\.GIS\.Classes\.OrtoSheet\.ProbeDate') of the rows\.

#### Returns
[OrtoAvailabilityMatrix](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoAvailabilityMatrix 'DiGi\.GIS\.Classes\.OrtoAvailabilityMatrix')  
The matrix, or null when the rows are null, the cell size is not positive or the fraction is outside \(0, 1\]\.

<a name='DiGi.GIS.Create.OrtoData(int,byte[],double,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Nullable_int_)'></a>

## Create\.OrtoData\(int, byte\[\], double, BoundingBox2D, IEnumerable\<OrtoSheet\>, Nullable\<int\>\) Method

Creates the orthophoto data of one image requested from the time\-enabled WMS, dated by the index sheet it shows\.

The acquisition date is that of [AcquisitionOrtoSheet\(this IEnumerable&lt;OrtoSheet&gt;, Point2D, int\)](DiGi.GIS.md#DiGi.GIS.Query.AcquisitionOrtoSheet(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,DiGi.Geometry.Planar.Classes.Point2D,int) 'DiGi\.GIS\.Query\.AcquisitionOrtoSheet\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.OrtoSheet\>, DiGi\.Geometry\.Planar\.Classes\.Point2D, int\)') at the centre of [boundingBox2D](DiGi.GIS.md#DiGi.GIS.Create.OrtoData(int,byte[],double,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Nullable_int_).boundingBox2D 'DiGi\.GIS\.Create\.OrtoData\(int, byte\[\], double, DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.OrtoSheet\>, System\.Nullable\<int\>\)\.boundingBox2D') for [lastYear](DiGi.GIS.md#DiGi.GIS.Create.OrtoData(int,byte[],double,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Nullable_int_).lastYear 'DiGi\.GIS\.Create\.OrtoData\(int, byte\[\], double, DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.OrtoSheet\>, System\.Nullable\<int\>\)\.lastYear'), the last consecutive requested year that returned the same image ([ContentRunEndYears\(this IDictionary&lt;int,byte\[\]&gt;\)](DiGi.GIS.md#DiGi.GIS.Query.ContentRunEndYears(thisSystem.Collections.Generic.IDictionary_int,byte[]_) 'DiGi\.GIS\.Query\.ContentRunEndYears\(this System\.Collections\.Generic\.IDictionary\<int,byte\[\]\>\)')): the WMS can serve a photograph under a year before its sheet's index date. Without [ortoSheets](DiGi.GIS.md#DiGi.GIS.Create.OrtoData(int,byte[],double,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Nullable_int_).ortoSheets 'DiGi\.GIS\.Create\.OrtoData\(int, byte\[\], double, DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.OrtoSheet\>, System\.Nullable\<int\>\)\.ortoSheets'), or when no sheet qualifies, the image is undated ([Undefined](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoDatePrecision.Undefined 'DiGi\.GIS\.Enums\.OrtoDatePrecision\.Undefined')) and keeps only the requested year. The content hash is always set.

```csharp
public static DiGi.GIS.Classes.OrtoData? OrtoData(int year, byte[]? bytes, double scale, DiGi.Geometry.Planar.Classes.BoundingBox2D? boundingBox2D, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.OrtoSheet?>? ortoSheets=null, System.Nullable<int> lastYear=null);
```
#### Parameters

<a name='DiGi.GIS.Create.OrtoData(int,byte[],double,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Nullable_int_).year'></a>

`year` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The year requested from the WMS\.

<a name='DiGi.GIS.Create.OrtoData(int,byte[],double,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Nullable_int_).bytes'></a>

`bytes` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The image\.

<a name='DiGi.GIS.Create.OrtoData(int,byte[],double,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Nullable_int_).scale'></a>

`scale` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The scale factor of the image\.

<a name='DiGi.GIS.Create.OrtoData(int,byte[],double,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Nullable_int_).boundingBox2D'></a>

`boundingBox2D` [DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')

The requested area in EPSG:2180; its top\-left corner is the image location\.

<a name='DiGi.GIS.Create.OrtoData(int,byte[],double,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Nullable_int_).ortoSheets'></a>

`ortoSheets` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[OrtoSheet](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet 'DiGi\.GIS\.Classes\.OrtoSheet')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The orthophoto index sheets of the area, or null to leave the image undated\.

<a name='DiGi.GIS.Create.OrtoData(int,byte[],double,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Nullable_int_).lastYear'></a>

`lastYear` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The last consecutive requested year that returned the same image; null means [year](DiGi.GIS.md#DiGi.GIS.Create.OrtoData(int,byte[],double,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Nullable_int_).year 'DiGi\.GIS\.Create\.OrtoData\(int, byte\[\], double, DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.OrtoSheet\>, System\.Nullable\<int\>\)\.year')\.

#### Returns
[OrtoData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoData 'DiGi\.GIS\.Classes\.OrtoData')  
The orthophoto data, or null when the area is missing\.

<a name='DiGi.GIS.Create.OrtoDatas(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,string,DiGi.Core.Classes.Range_int_,double,bool,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_)'></a>

## Create\.OrtoDatas\(this BoundingBox2D, string, Range\<int\>, double, bool, IEnumerable\<OrtoSheet\>\) Method

Asynchronously retrieves orthophoto data for a specific bounding box and year range\.

```csharp
public static System.Threading.Tasks.Task<DiGi.GIS.Classes.OrtoDatas?> OrtoDatas(this DiGi.Geometry.Planar.Classes.BoundingBox2D? boundingBox2D, string? reference, DiGi.Core.Classes.Range<int>? years, double scale, bool reduce=true, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.OrtoSheet?>? ortoSheets=null);
```
#### Parameters

<a name='DiGi.GIS.Create.OrtoDatas(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,string,DiGi.Core.Classes.Range_int_,double,bool,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_).boundingBox2D'></a>

`boundingBox2D` [DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')

The geographic area to retrieve data for\.

<a name='DiGi.GIS.Create.OrtoDatas(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,string,DiGi.Core.Classes.Range_int_,double,bool,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

A reference string associated with the requested data\.

<a name='DiGi.GIS.Create.OrtoDatas(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,string,DiGi.Core.Classes.Range_int_,double,bool,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_).years'></a>

`years` [DiGi\.Core\.Classes\.Range&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')

The range of years for which to retrieve orthophoto data\.

<a name='DiGi.GIS.Create.OrtoDatas(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,string,DiGi.Core.Classes.Range_int_,double,bool,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_).scale'></a>

`scale` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The scale factor used for the image request\.

<a name='DiGi.GIS.Create.OrtoDatas(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,string,DiGi.Core.Classes.Range_int_,double,bool,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_).reduce'></a>

`reduce` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A value indicating whether to reduce the result set\.

<a name='DiGi.GIS.Create.OrtoDatas(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,string,DiGi.Core.Classes.Range_int_,double,bool,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_).ortoSheets'></a>

`ortoSheets` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[OrtoSheet](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet 'DiGi\.GIS\.Classes\.OrtoSheet')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The orthophoto index sheets of the area, used to date every image by the sheet it shows \([OrtoData\(int, byte\[\], double, BoundingBox2D, IEnumerable&lt;OrtoSheet&gt;, Nullable&lt;int&gt;\)](DiGi.GIS.md#DiGi.GIS.Create.OrtoData(int,byte[],double,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Nullable_int_) 'DiGi\.GIS\.Create\.OrtoData\(int, byte\[\], double, DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.OrtoSheet\>, System\.Nullable\<int\>\)')\); null leaves the images undated\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[OrtoDatas](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatas 'DiGi\.GIS\.Classes\.OrtoDatas')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result contains the OrtoDatas, empty when the area has no imagery, or null when the input is unusable or any year could not be fetched\.

<a name='DiGi.GIS.Create.OrtoDatas(thisDiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool,bool,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_)'></a>

## Create\.OrtoDatas\(this Building2D, Range\<int\>, double, double, bool, bool, IEnumerable\<OrtoSheet\>\) Method

Asynchronously retrieves orthophoto data for a specified building within a given range of years\.

```csharp
public static System.Threading.Tasks.Task<DiGi.GIS.Classes.OrtoDatas?> OrtoDatas(this DiGi.GIS.Classes.Building2D? building2D, DiGi.Core.Classes.Range<int>? years, double offset=5.0, double width=320.0, bool reduce=true, bool squared=false, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.OrtoSheet?>? ortoSheets=null);
```
#### Parameters

<a name='DiGi.GIS.Create.OrtoDatas(thisDiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool,bool,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_).building2D'></a>

`building2D` [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

The building object used to determine the area of interest\.

<a name='DiGi.GIS.Create.OrtoDatas(thisDiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool,bool,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_).years'></a>

`years` [DiGi\.Core\.Classes\.Range&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')

The range of years for which to retrieve orthophoto data\.

<a name='DiGi.GIS.Create.OrtoDatas(thisDiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool,bool,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_).offset'></a>

`offset` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The offset distance to expand the bounding box around the building\.

<a name='DiGi.GIS.Create.OrtoDatas(thisDiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool,bool,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_).width'></a>

`width` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The desired width of the resulting image data\.

<a name='DiGi.GIS.Create.OrtoDatas(thisDiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool,bool,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_).reduce'></a>

`reduce` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A value indicating whether to reduce the result set\.

<a name='DiGi.GIS.Create.OrtoDatas(thisDiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool,bool,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_).squared'></a>

`squared` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A value indicating whether the requested area should be forced into a square shape\.

<a name='DiGi.GIS.Create.OrtoDatas(thisDiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool,bool,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_).ortoSheets'></a>

`ortoSheets` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[OrtoSheet](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet 'DiGi\.GIS\.Classes\.OrtoSheet')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The orthophoto index sheets of the area, used to date every image by the sheet it shows \([OrtoData\(int, byte\[\], double, BoundingBox2D, IEnumerable&lt;OrtoSheet&gt;, Nullable&lt;int&gt;\)](DiGi.GIS.md#DiGi.GIS.Create.OrtoData(int,byte[],double,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Nullable_int_) 'DiGi\.GIS\.Create\.OrtoData\(int, byte\[\], double, DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.OrtoSheet\>, System\.Nullable\<int\>\)')\); null leaves the images undated\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[OrtoDatas](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatas 'DiGi\.GIS\.Classes\.OrtoDatas')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result contains the OrtoDatas, empty when the area has no imagery, or null when the input is unusable or any year could not be fetched\.

<a name='DiGi.GIS.Create.OrtoDatas(thisDiGi.GIS.Classes.OrtoDatas,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,int)'></a>

## Create\.OrtoDatas\(this OrtoDatas, IEnumerable\<OrtoSheet\>, int\) Method

Re\-dates a stored orthophoto series by the orthophoto sheet index: every image is rebuilt with [OrtoData\(int, byte\[\], double, BoundingBox2D, IEnumerable&lt;OrtoSheet&gt;, Nullable&lt;int&gt;\)](DiGi.GIS.md#DiGi.GIS.Create.OrtoData(int,byte[],double,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Nullable_int_) 'DiGi\.GIS\.Create\.OrtoData\(int, byte\[\], double, DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.OrtoSheet\>, System\.Nullable\<int\>\)'), dated against the last year of its run \([OrtoDataRunEndYears\(this OrtoDatas, int\)](DiGi.GIS.md#DiGi.GIS.Query.OrtoDataRunEndYears(thisDiGi.GIS.Classes.OrtoDatas,int) 'DiGi\.GIS\.Query\.OrtoDataRunEndYears\(this DiGi\.GIS\.Classes\.OrtoDatas, int\)')\)\.

Stored series were reduced when they were fetched, so their runs of identical images are gone and [ContentRunEndYears\(this IDictionary&lt;int,byte\[\]&gt;\)](DiGi.GIS.md#DiGi.GIS.Query.ContentRunEndYears(thisSystem.Collections.Generic.IDictionary_int,byte[]_) 'DiGi\.GIS\.Query\.ContentRunEndYears\(this System\.Collections\.Generic\.IDictionary\<int,byte\[\]\>\)') cannot be used; each image is taken to stand for every year up to the next stored image. The area of an image is rebuilt from its location, scale and size ([GetBoundingBox\(GeometryContext\)](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoData.GetBoundingBox(DiGi.GIS.Enums.GeometryContext) 'DiGi\.GIS\.Classes\.OrtoData\.GetBoundingBox\(DiGi\.GIS\.Enums\.GeometryContext\)')); an image whose size cannot be read is kept unchanged.

The result keeps the [Reference](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatas.Reference 'DiGi\.GIS\.Classes\.OrtoDatas\.Reference') and the [DiGi\.Core\.Classes\.GuidObject\.Guid](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject.guid 'DiGi\.Core\.Classes\.GuidObject\.Guid') of the input, and re-dating it again gives the same series.

```csharp
public static DiGi.GIS.Classes.OrtoDatas? OrtoDatas(this DiGi.GIS.Classes.OrtoDatas? ortoDatas, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.OrtoSheet?>? ortoSheets, int lastYear);
```
#### Parameters

<a name='DiGi.GIS.Create.OrtoDatas(thisDiGi.GIS.Classes.OrtoDatas,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,int).ortoDatas'></a>

`ortoDatas` [OrtoDatas](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatas 'DiGi\.GIS\.Classes\.OrtoDatas')

The stored series\.

<a name='DiGi.GIS.Create.OrtoDatas(thisDiGi.GIS.Classes.OrtoDatas,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,int).ortoSheets'></a>

`ortoSheets` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[OrtoSheet](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet 'DiGi\.GIS\.Classes\.OrtoSheet')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The orthophoto index sheets of the area; null leaves every image undated\.

<a name='DiGi.GIS.Create.OrtoDatas(thisDiGi.GIS.Classes.OrtoDatas,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,int).lastYear'></a>

`lastYear` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last year requested when the series was fetched \(`OrtoDatasOptions.Years`\)\.

#### Returns
[OrtoDatas](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatas 'DiGi\.GIS\.Classes\.OrtoDatas')  
The re\-dated series, or null when the input is null\.

<a name='DiGi.GIS.Create.OrtoDatas(thisDiGi.GIS.Classes.OrtoRange,DiGi.Core.Classes.Range_int_,double,bool,bool,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_)'></a>

## Create\.OrtoDatas\(this OrtoRange, Range\<int\>, double, bool, bool, IEnumerable\<OrtoSheet\>\) Method

Asynchronously retrieves orthophoto data based on an existing OrtoRange and a specified year range\.

```csharp
public static System.Threading.Tasks.Task<DiGi.GIS.Classes.OrtoDatas?> OrtoDatas(this DiGi.GIS.Classes.OrtoRange? ortoRange, DiGi.Core.Classes.Range<int>? years, double scale, bool reduce=true, bool squared=false, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.OrtoSheet?>? ortoSheets=null);
```
#### Parameters

<a name='DiGi.GIS.Create.OrtoDatas(thisDiGi.GIS.Classes.OrtoRange,DiGi.Core.Classes.Range_int_,double,bool,bool,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_).ortoRange'></a>

`ortoRange` [OrtoRange](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoRange 'DiGi\.GIS\.Classes\.OrtoRange')

The source range containing the bounding box and unique identifier\.

<a name='DiGi.GIS.Create.OrtoDatas(thisDiGi.GIS.Classes.OrtoRange,DiGi.Core.Classes.Range_int_,double,bool,bool,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_).years'></a>

`years` [DiGi\.Core\.Classes\.Range&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')

The range of years for which to retrieve orthophoto data\.

<a name='DiGi.GIS.Create.OrtoDatas(thisDiGi.GIS.Classes.OrtoRange,DiGi.Core.Classes.Range_int_,double,bool,bool,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_).scale'></a>

`scale` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The scale factor used for the image request\.

<a name='DiGi.GIS.Create.OrtoDatas(thisDiGi.GIS.Classes.OrtoRange,DiGi.Core.Classes.Range_int_,double,bool,bool,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_).reduce'></a>

`reduce` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A value indicating whether to reduce the result set\.

<a name='DiGi.GIS.Create.OrtoDatas(thisDiGi.GIS.Classes.OrtoRange,DiGi.Core.Classes.Range_int_,double,bool,bool,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_).squared'></a>

`squared` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A value indicating whether the requested area should be forced into a square shape\.

<a name='DiGi.GIS.Create.OrtoDatas(thisDiGi.GIS.Classes.OrtoRange,DiGi.Core.Classes.Range_int_,double,bool,bool,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_).ortoSheets'></a>

`ortoSheets` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[OrtoSheet](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet 'DiGi\.GIS\.Classes\.OrtoSheet')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The orthophoto index sheets of the area, used to date every image by the sheet it shows \([OrtoData\(int, byte\[\], double, BoundingBox2D, IEnumerable&lt;OrtoSheet&gt;, Nullable&lt;int&gt;\)](DiGi.GIS.md#DiGi.GIS.Create.OrtoData(int,byte[],double,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Nullable_int_) 'DiGi\.GIS\.Create\.OrtoData\(int, byte\[\], double, DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.OrtoSheet\>, System\.Nullable\<int\>\)')\); null leaves the images undated\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[OrtoDatas](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatas 'DiGi\.GIS\.Classes\.OrtoDatas')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result contains the OrtoDatas, empty when the area has no imagery, or null when the input is unusable or any year could not be fetched\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,DiGi.Core.Classes.Range_int_,double,bool,int,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken)'></a>

## Create\.OrtoDatas\(this HttpClient, BoundingBox2D, string, Range\<int\>, double, bool, int, IEnumerable\<OrtoSheet\>, CancellationToken\) Method

Asynchronously retrieves orthophoto data for a specific bounding box using a provided HttpClient and year range\.

```csharp
public static System.Threading.Tasks.Task<DiGi.GIS.Classes.OrtoDatas?> OrtoDatas(this System.Net.Http.HttpClient httpClient, DiGi.Geometry.Planar.Classes.BoundingBox2D? boundingBox2D, string? reference, DiGi.Core.Classes.Range<int>? years, double scale, bool reduce=true, int initialRequestCount=8, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.OrtoSheet?>? ortoSheets=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,DiGi.Core.Classes.Range_int_,double,bool,int,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The HTTP client used to perform the network requests\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,DiGi.Core.Classes.Range_int_,double,bool,int,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).boundingBox2D'></a>

`boundingBox2D` [DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')

The geographic area to retrieve data for\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,DiGi.Core.Classes.Range_int_,double,bool,int,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

A reference string associated with the requested data\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,DiGi.Core.Classes.Range_int_,double,bool,int,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).years'></a>

`years` [DiGi\.Core\.Classes\.Range&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')

The range of years for which to retrieve orthophoto data\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,DiGi.Core.Classes.Range_int_,double,bool,int,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).scale'></a>

`scale` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The scale factor used for the image request\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,DiGi.Core.Classes.Range_int_,double,bool,int,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).reduce'></a>

`reduce` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A value indicating whether to reduce the result set\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,DiGi.Core.Classes.Range_int_,double,bool,int,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).initialRequestCount'></a>

`initialRequestCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The initial number of requests to perform when querying data\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,DiGi.Core.Classes.Range_int_,double,bool,int,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).ortoSheets'></a>

`ortoSheets` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[OrtoSheet](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet 'DiGi\.GIS\.Classes\.OrtoSheet')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The orthophoto index sheets of the area, used to date every image by the sheet it shows \([OrtoData\(int, byte\[\], double, BoundingBox2D, IEnumerable&lt;OrtoSheet&gt;, Nullable&lt;int&gt;\)](DiGi.GIS.md#DiGi.GIS.Create.OrtoData(int,byte[],double,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Nullable_int_) 'DiGi\.GIS\.Create\.OrtoData\(int, byte\[\], double, DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.OrtoSheet\>, System\.Nullable\<int\>\)')\); null leaves the images undated\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,DiGi.Core.Classes.Range_int_,double,bool,int,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token to monitor for cancellation requests\. A cancel stops the running requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[OrtoDatas](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatas 'DiGi\.GIS\.Classes\.OrtoDatas')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result contains the OrtoDatas, empty when the area has no imagery, or null when the input is unusable or any year could not be fetched\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,DiGi.Core.Classes.Range_int_,double,bool,System.Threading.SemaphoreSlim,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken)'></a>

## Create\.OrtoDatas\(this HttpClient, BoundingBox2D, string, Range\<int\>, double, bool, SemaphoreSlim, IEnumerable\<OrtoSheet\>, CancellationToken\) Method

Asynchronously retrieves orthophoto data for a specific bounding box under a limit of concurrent requests that other reads may share\.

```csharp
public static System.Threading.Tasks.Task<DiGi.GIS.Classes.OrtoDatas?> OrtoDatas(this System.Net.Http.HttpClient httpClient, DiGi.Geometry.Planar.Classes.BoundingBox2D? boundingBox2D, string? reference, DiGi.Core.Classes.Range<int>? years, double scale, bool reduce, System.Threading.SemaphoreSlim? semaphoreSlim, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.OrtoSheet?>? ortoSheets=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,DiGi.Core.Classes.Range_int_,double,bool,System.Threading.SemaphoreSlim,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The HTTP client used to perform the network requests\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,DiGi.Core.Classes.Range_int_,double,bool,System.Threading.SemaphoreSlim,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).boundingBox2D'></a>

`boundingBox2D` [DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')

The geographic area to retrieve data for\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,DiGi.Core.Classes.Range_int_,double,bool,System.Threading.SemaphoreSlim,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

A reference string associated with the requested data\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,DiGi.Core.Classes.Range_int_,double,bool,System.Threading.SemaphoreSlim,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).years'></a>

`years` [DiGi\.Core\.Classes\.Range&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')

The range of years for which to retrieve orthophoto data\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,DiGi.Core.Classes.Range_int_,double,bool,System.Threading.SemaphoreSlim,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).scale'></a>

`scale` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The scale factor used for the image request\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,DiGi.Core.Classes.Range_int_,double,bool,System.Threading.SemaphoreSlim,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).reduce'></a>

`reduce` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A value indicating whether to reduce the result set\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,DiGi.Core.Classes.Range_int_,double,bool,System.Threading.SemaphoreSlim,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).semaphoreSlim'></a>

`semaphoreSlim` [System\.Threading\.SemaphoreSlim](https://learn.microsoft.com/en-us/dotnet/api/system.threading.semaphoreslim 'System\.Threading\.SemaphoreSlim')

The limit of concurrent network requests, shared by every read it is given to; the caller owns it\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,DiGi.Core.Classes.Range_int_,double,bool,System.Threading.SemaphoreSlim,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).ortoSheets'></a>

`ortoSheets` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[OrtoSheet](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet 'DiGi\.GIS\.Classes\.OrtoSheet')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The orthophoto index sheets of the area, used to date every image by the sheet it shows \([OrtoData\(int, byte\[\], double, BoundingBox2D, IEnumerable&lt;OrtoSheet&gt;, Nullable&lt;int&gt;\)](DiGi.GIS.md#DiGi.GIS.Create.OrtoData(int,byte[],double,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Nullable_int_) 'DiGi\.GIS\.Create\.OrtoData\(int, byte\[\], double, DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.OrtoSheet\>, System\.Nullable\<int\>\)')\); null leaves the images undated\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,DiGi.Core.Classes.Range_int_,double,bool,System.Threading.SemaphoreSlim,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token to monitor for cancellation requests\. A cancel stops the running requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[OrtoDatas](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatas 'DiGi\.GIS\.Classes\.OrtoDatas')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result contains the OrtoDatas, empty when the area has no imagery, or null when the input is unusable or any year could not be fetched\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool,bool,int,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken)'></a>

## Create\.OrtoDatas\(this HttpClient, Building2D, Range\<int\>, double, double, bool, bool, int, IEnumerable\<OrtoSheet\>, CancellationToken\) Method

Asynchronously retrieves orthophoto data for a specified building using a provided HttpClient and within a given range of years\.

```csharp
public static System.Threading.Tasks.Task<DiGi.GIS.Classes.OrtoDatas?> OrtoDatas(this System.Net.Http.HttpClient httpClient, DiGi.GIS.Classes.Building2D? building2D, DiGi.Core.Classes.Range<int>? years, double offset=5.0, double width=320.0, bool reduce=true, bool squared=false, int initialRequestCount=8, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.OrtoSheet?>? ortoSheets=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool,bool,int,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The HTTP client used to perform the network requests\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool,bool,int,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).building2D'></a>

`building2D` [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

The building object used to determine the area of interest\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool,bool,int,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).years'></a>

`years` [DiGi\.Core\.Classes\.Range&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')

The range of years for which to retrieve orthophoto data\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool,bool,int,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).offset'></a>

`offset` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The offset distance to expand the bounding box around the building\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool,bool,int,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).width'></a>

`width` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The desired width of the resulting image data\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool,bool,int,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).reduce'></a>

`reduce` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A value indicating whether to reduce the result set\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool,bool,int,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).squared'></a>

`squared` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A value indicating whether the requested area should be forced into a square shape\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool,bool,int,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).initialRequestCount'></a>

`initialRequestCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The initial number of requests to perform when querying data\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool,bool,int,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).ortoSheets'></a>

`ortoSheets` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[OrtoSheet](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet 'DiGi\.GIS\.Classes\.OrtoSheet')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The orthophoto index sheets of the area, used to date every image by the sheet it shows \([OrtoData\(int, byte\[\], double, BoundingBox2D, IEnumerable&lt;OrtoSheet&gt;, Nullable&lt;int&gt;\)](DiGi.GIS.md#DiGi.GIS.Create.OrtoData(int,byte[],double,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Nullable_int_) 'DiGi\.GIS\.Create\.OrtoData\(int, byte\[\], double, DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.OrtoSheet\>, System\.Nullable\<int\>\)')\); null leaves the images undated\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool,bool,int,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token to monitor for cancellation requests\. A cancel stops the running requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[OrtoDatas](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatas 'DiGi\.GIS\.Classes\.OrtoDatas')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result contains the OrtoDatas, empty when the area has no imagery, or null when the input is unusable or any year could not be fetched\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool,bool,System.Threading.SemaphoreSlim,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken)'></a>

## Create\.OrtoDatas\(this HttpClient, Building2D, Range\<int\>, double, double, bool, bool, SemaphoreSlim, IEnumerable\<OrtoSheet\>, CancellationToken\) Method

Asynchronously retrieves orthophoto data for a specified building under a limit of concurrent requests that other buildings may share\.

```csharp
public static System.Threading.Tasks.Task<DiGi.GIS.Classes.OrtoDatas?> OrtoDatas(this System.Net.Http.HttpClient httpClient, DiGi.GIS.Classes.Building2D? building2D, DiGi.Core.Classes.Range<int>? years, double offset, double width, bool reduce, bool squared, System.Threading.SemaphoreSlim? semaphoreSlim, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.OrtoSheet?>? ortoSheets=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool,bool,System.Threading.SemaphoreSlim,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The HTTP client used to perform the network requests\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool,bool,System.Threading.SemaphoreSlim,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).building2D'></a>

`building2D` [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

The building object used to determine the area of interest\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool,bool,System.Threading.SemaphoreSlim,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).years'></a>

`years` [DiGi\.Core\.Classes\.Range&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')

The range of years for which to retrieve orthophoto data\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool,bool,System.Threading.SemaphoreSlim,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).offset'></a>

`offset` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The offset distance to expand the bounding box around the building\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool,bool,System.Threading.SemaphoreSlim,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).width'></a>

`width` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The desired width of the resulting image data\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool,bool,System.Threading.SemaphoreSlim,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).reduce'></a>

`reduce` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A value indicating whether to reduce the result set\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool,bool,System.Threading.SemaphoreSlim,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).squared'></a>

`squared` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A value indicating whether the requested area should be forced into a square shape\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool,bool,System.Threading.SemaphoreSlim,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).semaphoreSlim'></a>

`semaphoreSlim` [System\.Threading\.SemaphoreSlim](https://learn.microsoft.com/en-us/dotnet/api/system.threading.semaphoreslim 'System\.Threading\.SemaphoreSlim')

The limit of concurrent network requests, shared by every read it is given to; the caller owns it\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool,bool,System.Threading.SemaphoreSlim,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).ortoSheets'></a>

`ortoSheets` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[OrtoSheet](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet 'DiGi\.GIS\.Classes\.OrtoSheet')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The orthophoto index sheets of the area, used to date every image by the sheet it shows \([OrtoData\(int, byte\[\], double, BoundingBox2D, IEnumerable&lt;OrtoSheet&gt;, Nullable&lt;int&gt;\)](DiGi.GIS.md#DiGi.GIS.Create.OrtoData(int,byte[],double,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Nullable_int_) 'DiGi\.GIS\.Create\.OrtoData\(int, byte\[\], double, DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.OrtoSheet\>, System\.Nullable\<int\>\)')\); null leaves the images undated\.

<a name='DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool,bool,System.Threading.SemaphoreSlim,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token to monitor for cancellation requests\. A cancel stops the running requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[OrtoDatas](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatas 'DiGi\.GIS\.Classes\.OrtoDatas')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result contains the OrtoDatas, empty when the area has no imagery, or null when the input is unusable or any year could not be fetched\.

<a name='DiGi.GIS.Create.OrtoDatasBatchResultAsync(thisSystem.Net.Http.HttpClient,DiGi.GIS.Classes.OrtoDatasBatch,int,int,System.IProgress_int_,System.Threading.CancellationToken)'></a>

## Create\.OrtoDatasBatchResultAsync\(this HttpClient, OrtoDatasBatch, int, int, IProgress\<int\>, CancellationToken\) Method

Asynchronously fetches the yearly orthophotos of every building of a batch\.

The buildings overlap under one limit of concurrent requests, so the end of one series does not leave the connection idle. Each series is the one [OrtoDatas\(this HttpClient, Building2D, Range&lt;int&gt;, double, double, bool, bool, SemaphoreSlim, IEnumerable&lt;OrtoSheet&gt;, CancellationToken\)](DiGi.GIS.md#DiGi.GIS.Create.OrtoDatas(thisSystem.Net.Http.HttpClient,DiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool,bool,System.Threading.SemaphoreSlim,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,System.Threading.CancellationToken) 'DiGi\.GIS\.Create\.OrtoDatas\(this System\.Net\.Http\.HttpClient, DiGi\.GIS\.Classes\.Building2D, DiGi\.Core\.Classes\.Range\<int\>, double, double, bool, bool, System\.Threading\.SemaphoreSlim, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.OrtoSheet\>, System\.Threading\.CancellationToken\)') gives.

A service that does not answer costs minutes per building in retries. Once [failureCountMax](DiGi.GIS.md#DiGi.GIS.Create.OrtoDatasBatchResultAsync(thisSystem.Net.Http.HttpClient,DiGi.GIS.Classes.OrtoDatasBatch,int,int,System.IProgress_int_,System.Threading.CancellationToken).failureCountMax 'DiGi\.GIS\.Create\.OrtoDatasBatchResultAsync\(this System\.Net\.Http\.HttpClient, DiGi\.GIS\.Classes\.OrtoDatasBatch, int, int, System\.IProgress\<int\>, System\.Threading\.CancellationToken\)\.failureCountMax') buildings failed and none succeeded, the rest of the batch is not tried and is named nowhere in the result.

```csharp
public static System.Threading.Tasks.Task<DiGi.GIS.Classes.OrtoDatasBatchResult?> OrtoDatasBatchResultAsync(this System.Net.Http.HttpClient? httpClient, DiGi.GIS.Classes.OrtoDatasBatch? ortoDatasBatch, int requestCount=8, int failureCountMax=3, System.IProgress<int>? progress=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.Create.OrtoDatasBatchResultAsync(thisSystem.Net.Http.HttpClient,DiGi.GIS.Classes.OrtoDatasBatch,int,int,System.IProgress_int_,System.Threading.CancellationToken).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The HTTP client used to perform the network requests\.

<a name='DiGi.GIS.Create.OrtoDatasBatchResultAsync(thisSystem.Net.Http.HttpClient,DiGi.GIS.Classes.OrtoDatasBatch,int,int,System.IProgress_int_,System.Threading.CancellationToken).ortoDatasBatch'></a>

`ortoDatasBatch` [OrtoDatasBatch](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasBatch 'DiGi\.GIS\.Classes\.OrtoDatasBatch')

The buildings and the image settings\.

<a name='DiGi.GIS.Create.OrtoDatasBatchResultAsync(thisSystem.Net.Http.HttpClient,DiGi.GIS.Classes.OrtoDatasBatch,int,int,System.IProgress_int_,System.Threading.CancellationToken).requestCount'></a>

`requestCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of concurrent requests over all buildings together\.

<a name='DiGi.GIS.Create.OrtoDatasBatchResultAsync(thisSystem.Net.Http.HttpClient,DiGi.GIS.Classes.OrtoDatasBatch,int,int,System.IProgress_int_,System.Threading.CancellationToken).failureCountMax'></a>

`failureCountMax` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of failed buildings, without a single series, after which the batch is given up\.

<a name='DiGi.GIS.Create.OrtoDatasBatchResultAsync(thisSystem.Net.Http.HttpClient,DiGi.GIS.Classes.OrtoDatasBatch,int,int,System.IProgress_int_,System.Threading.CancellationToken).progress'></a>

`progress` [System\.IProgress&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iprogress-1 'System\.IProgress\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iprogress-1 'System\.IProgress\`1')

Told the number of finished buildings after each one\.

<a name='DiGi.GIS.Create.OrtoDatasBatchResultAsync(thisSystem.Net.Http.HttpClient,DiGi.GIS.Classes.OrtoDatasBatch,int,int,System.IProgress_int_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token to monitor for cancellation requests\. A cancel stops the running requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[OrtoDatasBatchResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasBatchResult 'DiGi\.GIS\.Classes\.OrtoDatasBatchResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The result in the order of the batch, or null when the input is unusable\.

<a name='DiGi.GIS.Create.OrtoRanges(DiGi.GIS.Classes.GISModel,System.Collections.Generic.IEnumerable_string_,DiGi.GIS.Classes.OrtoRangeOptions,double)'></a>

## Create\.OrtoRanges\(GISModel, IEnumerable\<string\>, OrtoRangeOptions, double\) Method

Generates a list of ortho ranges based on the provided GIS model and options\.

```csharp
public static System.Collections.Generic.List<DiGi.GIS.Classes.OrtoRange>? OrtoRanges(DiGi.GIS.Classes.GISModel? gISModel, System.Collections.Generic.IEnumerable<string>? references=null, DiGi.GIS.Classes.OrtoRangeOptions? ortoRangeOptions=null, double tolerance=1E-06);
```
#### Parameters

<a name='DiGi.GIS.Create.OrtoRanges(DiGi.GIS.Classes.GISModel,System.Collections.Generic.IEnumerable_string_,DiGi.GIS.Classes.OrtoRangeOptions,double).gISModel'></a>

`gISModel` [GISModel](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModel 'DiGi\.GIS\.Classes\.GISModel')

The GIS model from which building data is retrieved\.

<a name='DiGi.GIS.Create.OrtoRanges(DiGi.GIS.Classes.GISModel,System.Collections.Generic.IEnumerable_string_,DiGi.GIS.Classes.OrtoRangeOptions,double).references'></a>

`references` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

An optional collection of references to filter the buildings included in the calculation\.

<a name='DiGi.GIS.Create.OrtoRanges(DiGi.GIS.Classes.GISModel,System.Collections.Generic.IEnumerable_string_,DiGi.GIS.Classes.OrtoRangeOptions,double).ortoRangeOptions'></a>

`ortoRangeOptions` [OrtoRangeOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoRangeOptions 'DiGi\.GIS\.Classes\.OrtoRangeOptions')

Options specifying the dimensions for the ortho ranges\.

<a name='DiGi.GIS.Create.OrtoRanges(DiGi.GIS.Classes.GISModel,System.Collections.Generic.IEnumerable_string_,DiGi.GIS.Classes.OrtoRangeOptions,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used for range and intersection checks\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[OrtoRange](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoRange 'DiGi\.GIS\.Classes\.OrtoRange')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
A list of [OrtoRange](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoRange 'DiGi\.GIS\.Classes\.OrtoRange') objects if successful; otherwise, null\.

<a name='DiGi.GIS.Create.Reference(string)'></a>

## Create\.Reference\(string\) Method

Sanitizes the provided text to ensure it contains only characters valid for a file name, replacing invalid characters with underscores\.

```csharp
public static string? Reference(string? text);
```
#### Parameters

<a name='DiGi.GIS.Create.Reference(string).text'></a>

`text` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The source text to be sanitized\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
A string containing the sanitized text, or null if the input text is null or empty\.

<a name='DiGi.GIS.Create.StatisticalUnit(thisSystem.Collections.Generic.IEnumerable_DiGi.BDL.Classes.Unit_)'></a>

## Create\.StatisticalUnit\(this IEnumerable\<Unit\>\) Method

Processes a collection of units to determine and create the most appropriate statistical unit based on hierarchy levels and codes\.

```csharp
public static DiGi.GIS.Classes.StatisticalUnit? StatisticalUnit(this System.Collections.Generic.IEnumerable<DiGi.BDL.Classes.Unit>? units);
```
#### Parameters

<a name='DiGi.GIS.Create.StatisticalUnit(thisSystem.Collections.Generic.IEnumerable_DiGi.BDL.Classes.Unit_).units'></a>

`units` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.BDL\.Classes\.Unit](https://learn.microsoft.com/en-us/dotnet/api/digi.bdl.classes.unit 'DiGi\.BDL\.Classes\.Unit')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The collection of units to be processed\.

#### Returns
[StatisticalUnit](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalUnit 'DiGi\.GIS\.Classes\.StatisticalUnit')  
The resulting [StatisticalUnit\(this IEnumerable&lt;Unit&gt;\)](DiGi.GIS.md#DiGi.GIS.Create.StatisticalUnit(thisSystem.Collections.Generic.IEnumerable_DiGi.BDL.Classes.Unit_) 'DiGi\.GIS\.Create\.StatisticalUnit\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.BDL\.Classes\.Unit\>\)') if found; otherwise, null\.

<a name='DiGi.GIS.Create.Typology(thisDiGi.Core.IO.Table.Classes.Table,DiGi.Typology.Classes.ColumnTypologyFilter_DiGi.Core.IO.Table.Classes.Column_,DiGi.Core.IO.Table.Classes.Column,DiGi.Typology.Classes.TypologyItem,bool)'></a>

## Create\.Typology\(this Table, ColumnTypologyFilter\<Column\>, Column, TypologyItem, bool\) Method

Classifies the rows of a table into a typology tree, grouping them by the chained columns of a column typology filter\.

Each level of the chain resolves its column against the table by unique id, so a chain may be declared from the shared column constants: a constant carries no table index, and an index belongs to the table a column was added to rather than to the column itself. The caller's chain is never modified - a new chain is built over the table's own column instances, reusing the rule of each level rather than copying it.

A row whose value resolves to no bucket at a level is excluded from that level's subtree, and from every level below it. A range rule resolves nothing for a null value, a value it cannot convert, and a value outside every declared range, so rows with no value in a range column are absent below that point. A unique value rule buckets nulls instead, under the name "null". There is no catch-all bucket.

With [includeReferences](DiGi.GIS.md#DiGi.GIS.Create.Typology(thisDiGi.Core.IO.Table.Classes.Table,DiGi.Typology.Classes.ColumnTypologyFilter_DiGi.Core.IO.Table.Classes.Column_,DiGi.Core.IO.Table.Classes.Column,DiGi.Typology.Classes.TypologyItem,bool).includeReferences 'DiGi\.GIS\.Create\.Typology\(this DiGi\.Core\.IO\.Table\.Classes\.Table, DiGi\.Typology\.Classes\.ColumnTypologyFilter\<DiGi\.Core\.IO\.Table\.Classes\.Column\>, DiGi\.Core\.IO\.Table\.Classes\.Column, DiGi\.Typology\.Classes\.TypologyItem, bool\)\.includeReferences') set, every node from the matched one up to the root stores the reference, so an ancestor's references are those of its whole subtree. Clear it to solve structure and node metadata only, for a tree whose node to object association is held elsewhere.

A chain this cannot honour in full is refused rather than solved in part: a level naming a column the table does not hold, a level carrying no rule, and a chain linking back on itself all return null, because each would otherwise answer with a tree ending above the level that was asked for.

```csharp
public static DiGi.Typology.Classes.Typology? Typology(this DiGi.Core.IO.Table.Classes.Table? table, DiGi.Typology.Classes.ColumnTypologyFilter<DiGi.Core.IO.Table.Classes.Column>? columnTypologyFilter, DiGi.Core.IO.Table.Classes.Column? column_Reference, DiGi.Typology.Classes.TypologyItem? typologyItem_Root=null, bool includeReferences=true);
```
#### Parameters

<a name='DiGi.GIS.Create.Typology(thisDiGi.Core.IO.Table.Classes.Table,DiGi.Typology.Classes.ColumnTypologyFilter_DiGi.Core.IO.Table.Classes.Column_,DiGi.Core.IO.Table.Classes.Column,DiGi.Typology.Classes.TypologyItem,bool).table'></a>

`table` [DiGi\.Core\.IO\.Table\.Classes\.Table](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.table.classes.table 'DiGi\.Core\.IO\.Table\.Classes\.Table')

The table whose rows are classified\.

<a name='DiGi.GIS.Create.Typology(thisDiGi.Core.IO.Table.Classes.Table,DiGi.Typology.Classes.ColumnTypologyFilter_DiGi.Core.IO.Table.Classes.Column_,DiGi.Core.IO.Table.Classes.Column,DiGi.Typology.Classes.TypologyItem,bool).columnTypologyFilter'></a>

`columnTypologyFilter` [DiGi\.Typology\.Classes\.ColumnTypologyFilter&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.typology.classes.columntypologyfilter-1 'DiGi\.Typology\.Classes\.ColumnTypologyFilter\`1')[DiGi\.Core\.IO\.Table\.Classes\.Column](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.table.classes.column 'DiGi\.Core\.IO\.Table\.Classes\.Column')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.typology.classes.columntypologyfilter-1 'DiGi\.Typology\.Classes\.ColumnTypologyFilter\`1')

The root of the filter chain describing the grouping levels\.

<a name='DiGi.GIS.Create.Typology(thisDiGi.Core.IO.Table.Classes.Table,DiGi.Typology.Classes.ColumnTypologyFilter_DiGi.Core.IO.Table.Classes.Column_,DiGi.Core.IO.Table.Classes.Column,DiGi.Typology.Classes.TypologyItem,bool).column_Reference'></a>

`column_Reference` [DiGi\.Core\.IO\.Table\.Classes\.Column](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.table.classes.column 'DiGi\.Core\.IO\.Table\.Classes\.Column')

The column identifying a row\. Resolved against the table by unique id, and required unless [includeReferences](DiGi.GIS.md#DiGi.GIS.Create.Typology(thisDiGi.Core.IO.Table.Classes.Table,DiGi.Typology.Classes.ColumnTypologyFilter_DiGi.Core.IO.Table.Classes.Column_,DiGi.Core.IO.Table.Classes.Column,DiGi.Typology.Classes.TypologyItem,bool).includeReferences 'DiGi\.GIS\.Create\.Typology\(this DiGi\.Core\.IO\.Table\.Classes\.Table, DiGi\.Typology\.Classes\.ColumnTypologyFilter\<DiGi\.Core\.IO\.Table\.Classes\.Column\>, DiGi\.Core\.IO\.Table\.Classes\.Column, DiGi\.Typology\.Classes\.TypologyItem, bool\)\.includeReferences') is cleared\.

<a name='DiGi.GIS.Create.Typology(thisDiGi.Core.IO.Table.Classes.Table,DiGi.Typology.Classes.ColumnTypologyFilter_DiGi.Core.IO.Table.Classes.Column_,DiGi.Core.IO.Table.Classes.Column,DiGi.Typology.Classes.TypologyItem,bool).typologyItem_Root'></a>

`typologyItem_Root` [DiGi\.Typology\.Classes\.TypologyItem](https://learn.microsoft.com/en-us/dotnet/api/digi.typology.classes.typologyitem 'DiGi\.Typology\.Classes\.TypologyItem')

The item naming the root node\. When null the root is left unnamed\.

<a name='DiGi.GIS.Create.Typology(thisDiGi.Core.IO.Table.Classes.Table,DiGi.Typology.Classes.ColumnTypologyFilter_DiGi.Core.IO.Table.Classes.Column_,DiGi.Core.IO.Table.Classes.Column,DiGi.Typology.Classes.TypologyItem,bool).includeReferences'></a>

`includeReferences` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A value indicating whether the identified references are stored on the nodes\.

#### Returns
[DiGi\.Typology\.Classes\.Typology](https://learn.microsoft.com/en-us/dotnet/api/digi.typology.classes.typology 'DiGi\.Typology\.Classes\.Typology')  
The solved typology, or null when the table or the chain is null, when the chain names no column, when a column named by the chain is absent from the table, when a level of the chain carries no rule, when the chain links back on itself, when a required reference column is absent or unresolvable, or when the solver produces nothing\.

<a name='DiGi.GIS.Create.UnitCode(string)'></a>

## Create\.UnitCode\(string\) Method

Converts a string representation of a unit code into a [UnitCode\(string\)](DiGi.GIS.md#DiGi.GIS.Create.UnitCode(string) 'DiGi\.GIS\.Create\.UnitCode\(string\)') object, ensuring it is padded to 12 digits\.

```csharp
public static DiGi.GIS.Classes.UnitCode? UnitCode(string? code);
```
#### Parameters

<a name='DiGi.GIS.Create.UnitCode(string).code'></a>

`code` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The input string containing the unit code\.

#### Returns
[UnitCode](DiGi.GIS.Classes.md#DiGi.GIS.Classes.UnitCode 'DiGi\.GIS\.Classes\.UnitCode')  
A [UnitCode\(string\)](DiGi.GIS.md#DiGi.GIS.Create.UnitCode(string) 'DiGi\.GIS\.Create\.UnitCode\(string\)') instance if the input is valid and numeric; otherwise, null\.

<a name='DiGi.GIS.Modify'></a>

## Modify Class

```csharp
public static class Modify
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Modify
### Methods

<a name='DiGi.GIS.Modify.AddRange(thisDiGi.GIS.Classes.GISModel,DiGi.GML.Classes.FeatureCollection)'></a>

## Modify\.AddRange\(this GISModel, FeatureCollection\) Method

Adds a range of features from the specified feature collection to the GIS model, filtering for specific geometry types\.

```csharp
public static System.Collections.Generic.List<DiGi.Core.Classes.GuidReference>? AddRange(this DiGi.GIS.Classes.GISModel? gISModel, DiGi.GML.Classes.FeatureCollection? featureCollection);
```
#### Parameters

<a name='DiGi.GIS.Modify.AddRange(thisDiGi.GIS.Classes.GISModel,DiGi.GML.Classes.FeatureCollection).gISModel'></a>

`gISModel` [GISModel](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModel 'DiGi\.GIS\.Classes\.GISModel')

The GIS model instance to which the features should be added\.

<a name='DiGi.GIS.Modify.AddRange(thisDiGi.GIS.Classes.GISModel,DiGi.GML.Classes.FeatureCollection).featureCollection'></a>

`featureCollection` [DiGi\.GML\.Classes\.FeatureCollection](https://learn.microsoft.com/en-us/dotnet/api/digi.gml.classes.featurecollection 'DiGi\.GML\.Classes\.FeatureCollection')

The collection of GML features to process\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Core\.Classes\.GuidReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidreference 'DiGi\.Core\.Classes\.GuidReference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
A list of [DiGi\.Core\.Classes\.GuidReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidreference 'DiGi\.Core\.Classes\.GuidReference') for the successfully updated features, or null if the model or feature collection is null or contains no valid members\.

<a name='DiGi.GIS.Modify.AddRange(thisDiGi.GIS.Classes.GISModel,System.IO.Stream)'></a>

## Modify\.AddRange\(this GISModel, Stream\) Method

Adds a range of features from the specified stream to the GIS model by converting the stream content to GML\.

```csharp
public static System.Collections.Generic.List<DiGi.Core.Classes.GuidReference>? AddRange(this DiGi.GIS.Classes.GISModel? gISModel, System.IO.Stream? stream);
```
#### Parameters

<a name='DiGi.GIS.Modify.AddRange(thisDiGi.GIS.Classes.GISModel,System.IO.Stream).gISModel'></a>

`gISModel` [GISModel](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModel 'DiGi\.GIS\.Classes\.GISModel')

The GIS model instance to which the features should be added\.

<a name='DiGi.GIS.Modify.AddRange(thisDiGi.GIS.Classes.GISModel,System.IO.Stream).stream'></a>

`stream` [System\.IO\.Stream](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream 'System\.IO\.Stream')

The input stream containing the feature data in GML format\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Core\.Classes\.GuidReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidreference 'DiGi\.Core\.Classes\.GuidReference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
A list of [DiGi\.Core\.Classes\.GuidReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidreference 'DiGi\.Core\.Classes\.GuidReference') for the successfully added features, or null if the stream is null or no valid feature collection was found\.

<a name='DiGi.GIS.Modify.AddRange(thisDiGi.GIS.Classes.StatisticalDataCollection,DiGi.BDL.Classes.UnitYearlyValues)'></a>

## Modify\.AddRange\(this StatisticalDataCollection, UnitYearlyValues\) Method

Adds a range of yearly statistical values from the provided unit yearly values to the specified statistical data collection\.

```csharp
public static System.Collections.Generic.List<DiGi.GIS.Classes.StatisticalYearlyDoubleData>? AddRange(this DiGi.GIS.Classes.StatisticalDataCollection? statisticalDataCollection, DiGi.BDL.Classes.UnitYearlyValues? unitYearlyValues);
```
#### Parameters

<a name='DiGi.GIS.Modify.AddRange(thisDiGi.GIS.Classes.StatisticalDataCollection,DiGi.BDL.Classes.UnitYearlyValues).statisticalDataCollection'></a>

`statisticalDataCollection` [StatisticalDataCollection](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalDataCollection 'DiGi\.GIS\.Classes\.StatisticalDataCollection')

The collection where the processed statistical data will be stored\.

<a name='DiGi.GIS.Modify.AddRange(thisDiGi.GIS.Classes.StatisticalDataCollection,DiGi.BDL.Classes.UnitYearlyValues).unitYearlyValues'></a>

`unitYearlyValues` [DiGi\.BDL\.Classes\.UnitYearlyValues](https://learn.microsoft.com/en-us/dotnet/api/digi.bdl.classes.unityearlyvalues 'DiGi\.BDL\.Classes\.UnitYearlyValues')

The source object containing results and yearly values for units\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[StatisticalYearlyDoubleData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalYearlyDoubleData 'DiGi\.GIS\.Classes\.StatisticalYearlyDoubleData')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
A list of [StatisticalYearlyDoubleData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalYearlyDoubleData 'DiGi\.GIS\.Classes\.StatisticalYearlyDoubleData') that were processed, or null if either parameter is null\.

<a name='DiGi.GIS.Modify.AddValue(thisDiGi.GIS.Classes.OrtoDatasFile,DiGi.GIS.Classes.Building2D,DiGi.GIS.Classes.OrtoDatasBuilding2DOptions)'></a>

## Modify\.AddValue\(this OrtoDatasFile, Building2D, OrtoDatasBuilding2DOptions\) Method

Asynchronously adds a value to the specified OrtoDatasFile based on building data and provided options\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Core.Classes.UniqueReference?> AddValue(this DiGi.GIS.Classes.OrtoDatasFile? ortoDatasFile, DiGi.GIS.Classes.Building2D? building2D, DiGi.GIS.Classes.OrtoDatasBuilding2DOptions? ortoDatasBuilding2DOptions=null);
```
#### Parameters

<a name='DiGi.GIS.Modify.AddValue(thisDiGi.GIS.Classes.OrtoDatasFile,DiGi.GIS.Classes.Building2D,DiGi.GIS.Classes.OrtoDatasBuilding2DOptions).ortoDatasFile'></a>

`ortoDatasFile` [OrtoDatasFile](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasFile 'DiGi\.GIS\.Classes\.OrtoDatasFile')

The target file where the generated OrtoDatas value will be added\.

<a name='DiGi.GIS.Modify.AddValue(thisDiGi.GIS.Classes.OrtoDatasFile,DiGi.GIS.Classes.Building2D,DiGi.GIS.Classes.OrtoDatasBuilding2DOptions).building2D'></a>

`building2D` [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

The 2D building object used as a source for creating the OrtoDatas\.

<a name='DiGi.GIS.Modify.AddValue(thisDiGi.GIS.Classes.OrtoDatasFile,DiGi.GIS.Classes.Building2D,DiGi.GIS.Classes.OrtoDatasBuilding2DOptions).ortoDatasBuilding2DOptions'></a>

`ortoDatasBuilding2DOptions` [OrtoDatasBuilding2DOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasBuilding2DOptions 'DiGi\.GIS\.Classes\.OrtoDatasBuilding2DOptions')

Optional settings to configure how the OrtoDatas are generated from the building data\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result contains the unique reference of the added value, or null if the input parameters were null or the creation process failed\.

<a name='DiGi.GIS.Modify.AddValue(thisDiGi.GIS.Classes.OrtoDatasFile,DiGi.GIS.Classes.OrtoRange,DiGi.GIS.Classes.OrtoDatasOrtoRangeOptions)'></a>

## Modify\.AddValue\(this OrtoDatasFile, OrtoRange, OrtoDatasOrtoRangeOptions\) Method

Asynchronously adds a value to the specified OrtoDatasFile based on range data and provided options\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Core.Classes.UniqueReference?> AddValue(this DiGi.GIS.Classes.OrtoDatasFile? ortoDatasFile, DiGi.GIS.Classes.OrtoRange? ortoRange, DiGi.GIS.Classes.OrtoDatasOrtoRangeOptions? ortoDatasOrtoRangeOptions=null);
```
#### Parameters

<a name='DiGi.GIS.Modify.AddValue(thisDiGi.GIS.Classes.OrtoDatasFile,DiGi.GIS.Classes.OrtoRange,DiGi.GIS.Classes.OrtoDatasOrtoRangeOptions).ortoDatasFile'></a>

`ortoDatasFile` [OrtoDatasFile](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasFile 'DiGi\.GIS\.Classes\.OrtoDatasFile')

The target file where the generated OrtoDatas value will be added\.

<a name='DiGi.GIS.Modify.AddValue(thisDiGi.GIS.Classes.OrtoDatasFile,DiGi.GIS.Classes.OrtoRange,DiGi.GIS.Classes.OrtoDatasOrtoRangeOptions).ortoRange'></a>

`ortoRange` [OrtoRange](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoRange 'DiGi\.GIS\.Classes\.OrtoRange')

The range object used as a source for creating the OrtoDatas\.

<a name='DiGi.GIS.Modify.AddValue(thisDiGi.GIS.Classes.OrtoDatasFile,DiGi.GIS.Classes.OrtoRange,DiGi.GIS.Classes.OrtoDatasOrtoRangeOptions).ortoDatasOrtoRangeOptions'></a>

`ortoDatasOrtoRangeOptions` [OrtoDatasOrtoRangeOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasOrtoRangeOptions 'DiGi\.GIS\.Classes\.OrtoDatasOrtoRangeOptions')

Optional settings to configure how the OrtoDatas are generated from the range data\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result contains the unique reference of the added value, or null if the input parameters were null or the creation process failed\.

<a name='DiGi.GIS.Modify.Calculate(thisDiGi.GIS.Classes.GISModel,double)'></a>

## Modify\.Calculate\(this GISModel, double\) Method

Calculates various 2D geometries and occupancy for the provided GIS model based on a specified tolerance\.

```csharp
public static void Calculate(this DiGi.GIS.Classes.GISModel gISModel, double tolerance=1E-06);
```
#### Parameters

<a name='DiGi.GIS.Modify.Calculate(thisDiGi.GIS.Classes.GISModel,double).gISModel'></a>

`gISModel` [GISModel](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModel 'DiGi\.GIS\.Classes\.GISModel')

The GIS model instance to perform calculations on\.

<a name='DiGi.GIS.Modify.Calculate(thisDiGi.GIS.Classes.GISModel,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used during geometry calculations\. Defaults to Core\.Constants\.Tolerance\.Distance\.

<a name='DiGi.GIS.Modify.CalculateAdministrativeAreal2DAdministrativeAreal2Ds(thisDiGi.GIS.Classes.GISModel,double)'></a>

## Modify\.CalculateAdministrativeAreal2DAdministrativeAreal2Ds\(this GISModel, double\) Method

Calculates and updates the relationships between administrative areal 2D objects based on their geometric properties, area sizes, and a specified tolerance\.

```csharp
public static void CalculateAdministrativeAreal2DAdministrativeAreal2Ds(this DiGi.GIS.Classes.GISModel gISModel, double tolerance=1E-06);
```
#### Parameters

<a name='DiGi.GIS.Modify.CalculateAdministrativeAreal2DAdministrativeAreal2Ds(thisDiGi.GIS.Classes.GISModel,double).gISModel'></a>

`gISModel` [GISModel](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModel 'DiGi\.GIS\.Classes\.GISModel')

The GIS model instance containing the administrative areal 2D objects to be processed\.

<a name='DiGi.GIS.Modify.CalculateAdministrativeAreal2DAdministrativeAreal2Ds(thisDiGi.GIS.Classes.GISModel,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used for spatial range calculations\.

<a name='DiGi.GIS.Modify.CalculateAdministrativeAreal2DBuilding2Ds(thisDiGi.GIS.Classes.GISModel,double)'></a>

## Modify\.CalculateAdministrativeAreal2DBuilding2Ds\(this GISModel, double\) Method

Calculates and updates the relationship between administrative areal 2D objects and building 2D objects based on their geometric positions within the GIS model\.

```csharp
public static void CalculateAdministrativeAreal2DBuilding2Ds(this DiGi.GIS.Classes.GISModel? gISModel, double tolerance=1E-06);
```
#### Parameters

<a name='DiGi.GIS.Modify.CalculateAdministrativeAreal2DBuilding2Ds(thisDiGi.GIS.Classes.GISModel,double).gISModel'></a>

`gISModel` [GISModel](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModel 'DiGi\.GIS\.Classes\.GISModel')

The GIS model containing the buildings and administrative areas to be processed\.

<a name='DiGi.GIS.Modify.CalculateAdministrativeAreal2DBuilding2Ds(thisDiGi.GIS.Classes.GISModel,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used for spatial calculations and point\-in\-polygon checks\.

<a name='DiGi.GIS.Modify.CalculateAdministrativeAreal2DGeometries(thisDiGi.GIS.Classes.GISModel,double)'></a>

## Modify\.CalculateAdministrativeAreal2DGeometries\(this GISModel, double\) Method

Calculates the 2D geometries for administrative areal objects within the provided GIS model\.

```csharp
public static void CalculateAdministrativeAreal2DGeometries(this DiGi.GIS.Classes.GISModel gISModel, double tolerance=1E-06);
```
#### Parameters

<a name='DiGi.GIS.Modify.CalculateAdministrativeAreal2DGeometries(thisDiGi.GIS.Classes.GISModel,double).gISModel'></a>

`gISModel` [GISModel](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModel 'DiGi\.GIS\.Classes\.GISModel')

The GIS model containing the administrative areal objects to be processed\.

<a name='DiGi.GIS.Modify.CalculateAdministrativeAreal2DGeometries(thisDiGi.GIS.Classes.GISModel,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used during the geometry calculation process\.

<a name='DiGi.GIS.Modify.CalculateAdministrativeAreal2DStatisticalUnits(thisDiGi.GIS.Classes.GISModel,DiGi.GIS.Classes.StatisticalUnit,System.Collections.Generic.List_DiGi.GIS.Classes.AdministrativeAreal2D_)'></a>

## Modify\.CalculateAdministrativeAreal2DStatisticalUnits\(this GISModel, StatisticalUnit, List\<AdministrativeAreal2D\>\) Method

Calculates the administrative areal 2D statistical units for a specified statistical unit using the provided GIS model\.

```csharp
public static void CalculateAdministrativeAreal2DStatisticalUnits(this DiGi.GIS.Classes.GISModel? gISModel, DiGi.GIS.Classes.StatisticalUnit? statisticalUnit, out System.Collections.Generic.List<DiGi.GIS.Classes.AdministrativeAreal2D>? invalidAdministrativeAreal2Ds);
```
#### Parameters

<a name='DiGi.GIS.Modify.CalculateAdministrativeAreal2DStatisticalUnits(thisDiGi.GIS.Classes.GISModel,DiGi.GIS.Classes.StatisticalUnit,System.Collections.Generic.List_DiGi.GIS.Classes.AdministrativeAreal2D_).gISModel'></a>

`gISModel` [GISModel](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModel 'DiGi\.GIS\.Classes\.GISModel')

The [GISModel](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModel 'DiGi\.GIS\.Classes\.GISModel') instance used to perform the calculations\.

<a name='DiGi.GIS.Modify.CalculateAdministrativeAreal2DStatisticalUnits(thisDiGi.GIS.Classes.GISModel,DiGi.GIS.Classes.StatisticalUnit,System.Collections.Generic.List_DiGi.GIS.Classes.AdministrativeAreal2D_).statisticalUnit'></a>

`statisticalUnit` [StatisticalUnit](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalUnit 'DiGi\.GIS\.Classes\.StatisticalUnit')

The [StatisticalUnit](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalUnit 'DiGi\.GIS\.Classes\.StatisticalUnit') for which the administrative areal 2D units are calculated\.

<a name='DiGi.GIS.Modify.CalculateAdministrativeAreal2DStatisticalUnits(thisDiGi.GIS.Classes.GISModel,DiGi.GIS.Classes.StatisticalUnit,System.Collections.Generic.List_DiGi.GIS.Classes.AdministrativeAreal2D_).invalidAdministrativeAreal2Ds'></a>

`invalidAdministrativeAreal2Ds` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

When this method returns, contains a [System\.Collections\.Generic\.List&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1') of invalid administrative areal 2D units identified during the calculation; otherwise, null\.

<a name='DiGi.GIS.Modify.CalculateBuilding2DGeometries(thisDiGi.GIS.Classes.GISModel,double)'></a>

## Modify\.CalculateBuilding2DGeometries\(this GISModel, double\) Method

Calculates the 2D geometries for all building objects within the provided GIS model\.

```csharp
public static void CalculateBuilding2DGeometries(this DiGi.GIS.Classes.GISModel? gISModel, double tolerance=1E-06);
```
#### Parameters

<a name='DiGi.GIS.Modify.CalculateBuilding2DGeometries(thisDiGi.GIS.Classes.GISModel,double).gISModel'></a>

`gISModel` [GISModel](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModel 'DiGi\.GIS\.Classes\.GISModel')

The GIS model containing the buildings to process\.

<a name='DiGi.GIS.Modify.CalculateBuilding2DGeometries(thisDiGi.GIS.Classes.GISModel,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used during geometry calculation\.

<a name='DiGi.GIS.Modify.CalculateOccupancy(thisDiGi.GIS.Classes.GISModel)'></a>

## Modify\.CalculateOccupancy\(this GISModel\) Method

Calculates the occupancy for the specified [GISModel](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModel 'DiGi\.GIS\.Classes\.GISModel')\.

```csharp
public static void CalculateOccupancy(this DiGi.GIS.Classes.GISModel gISModel);
```
#### Parameters

<a name='DiGi.GIS.Modify.CalculateOccupancy(thisDiGi.GIS.Classes.GISModel).gISModel'></a>

`gISModel` [GISModel](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModel 'DiGi\.GIS\.Classes\.GISModel')

The [GISModel](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModel 'DiGi\.GIS\.Classes\.GISModel') instance to calculate occupancy for\.

<a name='DiGi.GIS.Modify.CalculateOrtoDatas(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_,string,DiGi.GIS.Classes.OrtoDatasBuilding2DOptions,bool)'></a>

## Modify\.CalculateOrtoDatas\(this IEnumerable\<Building2D\>, string, OrtoDatasBuilding2DOptions, bool\) Method

Calculates orthodata for the specified collection of building 2D objects and saves them to the provided path\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.HashSet<DiGi.Core.Classes.GuidReference>?> CalculateOrtoDatas(this System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.Building2D>? building2Ds, string? path, DiGi.GIS.Classes.OrtoDatasBuilding2DOptions? ortoDatasBuilding2DOptions, bool overrideExisting=false);
```
#### Parameters

<a name='DiGi.GIS.Modify.CalculateOrtoDatas(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_,string,DiGi.GIS.Classes.OrtoDatasBuilding2DOptions,bool).building2Ds'></a>

`building2Ds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The collection of Building2D objects to process\.

<a name='DiGi.GIS.Modify.CalculateOrtoDatas(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_,string,DiGi.GIS.Classes.OrtoDatasBuilding2DOptions,bool).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file path where the orthodata should be stored\.

<a name='DiGi.GIS.Modify.CalculateOrtoDatas(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_,string,DiGi.GIS.Classes.OrtoDatasBuilding2DOptions,bool).ortoDatasBuilding2DOptions'></a>

`ortoDatasBuilding2DOptions` [OrtoDatasBuilding2DOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasBuilding2DOptions 'DiGi\.GIS\.Classes\.OrtoDatasBuilding2DOptions')

The options used for calculating orthodata for building 2D objects\.

<a name='DiGi.GIS.Modify.CalculateOrtoDatas(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_,string,DiGi.GIS.Classes.OrtoDatasBuilding2DOptions,bool).overrideExisting'></a>

`overrideExisting` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A value indicating whether to override existing data in the target files\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.HashSet&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[DiGi\.Core\.Classes\.GuidReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidreference 'DiGi\.Core\.Classes\.GuidReference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result contains a set of [DiGi\.Core\.Classes\.GuidReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidreference 'DiGi\.Core\.Classes\.GuidReference') for the processed buildings, or null if the input parameters are invalid\.

<a name='DiGi.GIS.Modify.CalculateOrtoDatas(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoRange_,string,DiGi.GIS.Classes.OrtoDatasOrtoRangeOptions,bool)'></a>

## Modify\.CalculateOrtoDatas\(this IEnumerable\<OrtoRange\>, string, OrtoDatasOrtoRangeOptions, bool\) Method

Calculates orthodata for the specified collection of ortho range objects and saves them to the provided path\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.HashSet<DiGi.Core.Classes.GuidReference>?> CalculateOrtoDatas(this System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.OrtoRange>? ortoRanges, string? path, DiGi.GIS.Classes.OrtoDatasOrtoRangeOptions? ortoDatasOrtoRangeOptions, bool overrideExisting=false);
```
#### Parameters

<a name='DiGi.GIS.Modify.CalculateOrtoDatas(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoRange_,string,DiGi.GIS.Classes.OrtoDatasOrtoRangeOptions,bool).ortoRanges'></a>

`ortoRanges` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[OrtoRange](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoRange 'DiGi\.GIS\.Classes\.OrtoRange')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The collection of OrtoRange objects to process\.

<a name='DiGi.GIS.Modify.CalculateOrtoDatas(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoRange_,string,DiGi.GIS.Classes.OrtoDatasOrtoRangeOptions,bool).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file path where the orthodata should be stored\.

<a name='DiGi.GIS.Modify.CalculateOrtoDatas(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoRange_,string,DiGi.GIS.Classes.OrtoDatasOrtoRangeOptions,bool).ortoDatasOrtoRangeOptions'></a>

`ortoDatasOrtoRangeOptions` [OrtoDatasOrtoRangeOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasOrtoRangeOptions 'DiGi\.GIS\.Classes\.OrtoDatasOrtoRangeOptions')

The options used for calculating orthodata for ortho range objects\.

<a name='DiGi.GIS.Modify.CalculateOrtoDatas(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoRange_,string,DiGi.GIS.Classes.OrtoDatasOrtoRangeOptions,bool).overrideExisting'></a>

`overrideExisting` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A value indicating whether to override existing data in the target files\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.HashSet&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[DiGi\.Core\.Classes\.GuidReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidreference 'DiGi\.Core\.Classes\.GuidReference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result contains a set of [DiGi\.Core\.Classes\.GuidReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidreference 'DiGi\.Core\.Classes\.GuidReference') for the processed ranges, or null if the input parameters are invalid\.

<a name='DiGi.GIS.Modify.Extract(thisDiGi.GIS.Classes.DirectoryExtractOptions)'></a>

## Modify\.Extract\(this DirectoryExtractOptions\) Method

Extracts GIS data from a zip archive and organizes it into directories based on the provided options\.

```csharp
public static bool Extract(this DiGi.GIS.Classes.DirectoryExtractOptions? directoryExtractOptions);
```
#### Parameters

<a name='DiGi.GIS.Modify.Extract(thisDiGi.GIS.Classes.DirectoryExtractOptions).directoryExtractOptions'></a>

`directoryExtractOptions` [DirectoryExtractOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.DirectoryExtractOptions 'DiGi\.GIS\.Classes\.DirectoryExtractOptions')

The options specifying the source path, destination directory, and extraction behavior\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the extraction process was successful; otherwise, false\.

<a name='DiGi.GIS.Modify.UpdateUserYearBuilt(thisDiGi.GIS.Classes.GISModelFile,DiGi.GIS.Classes.Building2D,System.Nullable_short_)'></a>

## Modify\.UpdateUserYearBuilt\(this GISModelFile, Building2D, Nullable\<short\>\) Method

Updates the user\-defined year built for a specific building within a GIS model file\.

```csharp
public static DiGi.Core.Classes.UniqueReference? UpdateUserYearBuilt(this DiGi.GIS.Classes.GISModelFile? gISModelFile, DiGi.GIS.Classes.Building2D? builidng2D, System.Nullable<short> yearBuilt);
```
#### Parameters

<a name='DiGi.GIS.Modify.UpdateUserYearBuilt(thisDiGi.GIS.Classes.GISModelFile,DiGi.GIS.Classes.Building2D,System.Nullable_short_).gISModelFile'></a>

`gISModelFile` [GISModelFile](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelFile 'DiGi\.GIS\.Classes\.GISModelFile')

The GIS model file containing the data path\.

<a name='DiGi.GIS.Modify.UpdateUserYearBuilt(thisDiGi.GIS.Classes.GISModelFile,DiGi.GIS.Classes.Building2D,System.Nullable_short_).builidng2D'></a>

`builidng2D` [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

The 2D building object whose reference is used to identify the record\.

<a name='DiGi.GIS.Modify.UpdateUserYearBuilt(thisDiGi.GIS.Classes.GISModelFile,DiGi.GIS.Classes.Building2D,System.Nullable_short_).yearBuilt'></a>

`yearBuilt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int16](https://learn.microsoft.com/en-us/dotnet/api/system.int16 'System\.Int16')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The new year built value to set; if null, the user\-defined year built is removed\.

#### Returns
[DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference')  
A [DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference') identifying the updated or removed record, or `null` if the operation could not be performed\.

<a name='DiGi.GIS.Modify.Write(thisDiGi.GIS.Classes.Building2D,string,DiGi.Core.Classes.Range_int_)'></a>

## Modify\.Write\(this Building2D, string, Range\<int\>\) Method

Asynchronously writes the image data for a specific building to the specified directory within the given range\.

```csharp
public static System.Threading.Tasks.Task<bool> Write(this DiGi.GIS.Classes.Building2D? building2D, string? directory, DiGi.Core.Classes.Range<int>? range);
```
#### Parameters

<a name='DiGi.GIS.Modify.Write(thisDiGi.GIS.Classes.Building2D,string,DiGi.Core.Classes.Range_int_).building2D'></a>

`building2D` [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

The [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D') object containing the reference and data\.

<a name='DiGi.GIS.Modify.Write(thisDiGi.GIS.Classes.Building2D,string,DiGi.Core.Classes.Range_int_).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The base directory path where the building's folder will be created\.

<a name='DiGi.GIS.Modify.Write(thisDiGi.GIS.Classes.Building2D,string,DiGi.Core.Classes.Range_int_).range'></a>

`range` [DiGi\.Core\.Classes\.Range&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')

The range of image indices to retrieve and save\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the files were written or already existed; otherwise, false\.

<a name='DiGi.GIS.Modify.Write(thisDiGi.GIS.Classes.StatisticalUnit,string,System.Collections.Generic.IEnumerable_DiGi.BDL.Enums.Variable_,DiGi.Core.Classes.Range_int_,string)'></a>

## Modify\.Write\(this StatisticalUnit, string, IEnumerable\<Variable\>, Range\<int\>, string\) Method

Asynchronously writes statistical data for a specific unit to the specified path for a range of years\.

```csharp
public static System.Threading.Tasks.Task<bool> Write(this DiGi.GIS.Classes.StatisticalUnit? statisticalUnit, string? path, System.Collections.Generic.IEnumerable<DiGi.BDL.Enums.Variable>? variables, DiGi.Core.Classes.Range<int>? years, string? clientId=null);
```
#### Parameters

<a name='DiGi.GIS.Modify.Write(thisDiGi.GIS.Classes.StatisticalUnit,string,System.Collections.Generic.IEnumerable_DiGi.BDL.Enums.Variable_,DiGi.Core.Classes.Range_int_,string).statisticalUnit'></a>

`statisticalUnit` [StatisticalUnit](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalUnit 'DiGi\.GIS\.Classes\.StatisticalUnit')

The [StatisticalUnit](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalUnit 'DiGi\.GIS\.Classes\.StatisticalUnit') object containing the unit code\.

<a name='DiGi.GIS.Modify.Write(thisDiGi.GIS.Classes.StatisticalUnit,string,System.Collections.Generic.IEnumerable_DiGi.BDL.Enums.Variable_,DiGi.Core.Classes.Range_int_,string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file path where the statistical data collection is stored\.

<a name='DiGi.GIS.Modify.Write(thisDiGi.GIS.Classes.StatisticalUnit,string,System.Collections.Generic.IEnumerable_DiGi.BDL.Enums.Variable_,DiGi.Core.Classes.Range_int_,string).variables'></a>

`variables` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.BDL\.Enums\.Variable](https://learn.microsoft.com/en-us/dotnet/api/digi.bdl.enums.variable 'DiGi\.BDL\.Enums\.Variable')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The collection of [DiGi\.BDL\.Enums\.Variable](https://learn.microsoft.com/en-us/dotnet/api/digi.bdl.enums.variable 'DiGi\.BDL\.Enums\.Variable') objects to write\.

<a name='DiGi.GIS.Modify.Write(thisDiGi.GIS.Classes.StatisticalUnit,string,System.Collections.Generic.IEnumerable_DiGi.BDL.Enums.Variable_,DiGi.Core.Classes.Range_int_,string).years'></a>

`years` [DiGi\.Core\.Classes\.Range&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')

The range of years for which data should be written\.

<a name='DiGi.GIS.Modify.Write(thisDiGi.GIS.Classes.StatisticalUnit,string,System.Collections.Generic.IEnumerable_DiGi.BDL.Enums.Variable_,DiGi.Core.Classes.Range_int_,string).clientId'></a>

`clientId` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The BDL API client identifier, or null for the anonymous limits \(DiGi\-Organization/DiGi\.GIS\.PostgreSQL\#149\)\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the data was successfully written; otherwise, false\.

<a name='DiGi.GIS.Modify.Write(thisstring,string,System.Collections.Generic.IEnumerable_DiGi.BDL.Enums.Variable_,System.Collections.Generic.IEnumerable_int_,bool,string)'></a>

## Modify\.Write\(this string, string, IEnumerable\<Variable\>, IEnumerable\<int\>, bool, string\) Method

Asynchronously writes statistical data for a given code to the specified collection file\.

```csharp
public static System.Threading.Tasks.Task<bool> Write(this string? code, string? path, System.Collections.Generic.IEnumerable<DiGi.BDL.Enums.Variable>? variables, System.Collections.Generic.IEnumerable<int>? years, bool overrideExisting=false, string? clientId=null);
```
#### Parameters

<a name='DiGi.GIS.Modify.Write(thisstring,string,System.Collections.Generic.IEnumerable_DiGi.BDL.Enums.Variable_,System.Collections.Generic.IEnumerable_int_,bool,string).code'></a>

`code` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The unique identifier code of the statistical unit\.

<a name='DiGi.GIS.Modify.Write(thisstring,string,System.Collections.Generic.IEnumerable_DiGi.BDL.Enums.Variable_,System.Collections.Generic.IEnumerable_int_,bool,string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path to the statistical data collection file\.

<a name='DiGi.GIS.Modify.Write(thisstring,string,System.Collections.Generic.IEnumerable_DiGi.BDL.Enums.Variable_,System.Collections.Generic.IEnumerable_int_,bool,string).variables'></a>

`variables` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.BDL\.Enums\.Variable](https://learn.microsoft.com/en-us/dotnet/api/digi.bdl.enums.variable 'DiGi\.BDL\.Enums\.Variable')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The collection of variables to be processed and written\.

<a name='DiGi.GIS.Modify.Write(thisstring,string,System.Collections.Generic.IEnumerable_DiGi.BDL.Enums.Variable_,System.Collections.Generic.IEnumerable_int_,bool,string).years'></a>

`years` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The list of years for which values should be retrieved and saved\.

<a name='DiGi.GIS.Modify.Write(thisstring,string,System.Collections.Generic.IEnumerable_DiGi.BDL.Enums.Variable_,System.Collections.Generic.IEnumerable_int_,bool,string).overrideExisting'></a>

`overrideExisting` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

If set to true, existing data in the collection will be overwritten; otherwise, only new variables are added\.

<a name='DiGi.GIS.Modify.Write(thisstring,string,System.Collections.Generic.IEnumerable_DiGi.BDL.Enums.Variable_,System.Collections.Generic.IEnumerable_int_,bool,string).clientId'></a>

`clientId` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The BDL API client identifier, or null for the anonymous limits \(DiGi\-Organization/DiGi\.GIS\.PostgreSQL\#149\)\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the file was successfully updated and saved; otherwise, false\.

<a name='DiGi.GIS.Modify.Write(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_,string,DiGi.Core.Classes.Range_int_)'></a>

## Modify\.Write\(this IEnumerable\<Building2D\>, string, Range\<int\>\) Method

Asynchronously writes a collection of building data to the specified directory for a given range\.

```csharp
public static System.Threading.Tasks.Task<bool> Write(this System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.Building2D>? building2Ds, string? directory, DiGi.Core.Classes.Range<int>? range);
```
#### Parameters

<a name='DiGi.GIS.Modify.Write(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_,string,DiGi.Core.Classes.Range_int_).building2Ds'></a>

`building2Ds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The collection of [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D') objects to write\.

<a name='DiGi.GIS.Modify.Write(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_,string,DiGi.Core.Classes.Range_int_).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The target directory path where files will be saved\.

<a name='DiGi.GIS.Modify.Write(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_,string,DiGi.Core.Classes.Range_int_).range'></a>

`range` [DiGi\.Core\.Classes\.Range&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')

The range of indices to process for each building\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the operation completed successfully; otherwise, false\.

<a name='DiGi.GIS.Modify.WriteByVariableAsync(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.StatisticalUnit_,string,System.Collections.Generic.IEnumerable_DiGi.BDL.Enums.Variable_,System.Collections.Generic.IEnumerable_int_,string,bool,System.Func_DiGi.BDL.Enums.Variable,int,System.Threading.Tasks.Task_System.Collections.Generic.Dictionary_string,DiGi.BDL.Classes.UnitYearlyValues___,System.IProgress_long_,System.Threading.CancellationToken)'></a>

## Modify\.WriteByVariableAsync\(this IEnumerable\<StatisticalUnit\>, string, IEnumerable\<Variable\>, IEnumerable\<int\>, string, bool, Func\<Variable,int,Task\<Dictionary\<string,UnitYearlyValues\>\>\>, IProgress\<long\>, CancellationToken\) Method

Writes the BDL values of the given variables for the given statistical units to a statistical data collection file, fetching each variable for a whole unit level at once \(DiGi\-Organization/DiGi\.GIS\.PostgreSQL\#149\)\.

One `data/by-variable` request per page of a level - about 40 for the 4 000 gmina-level units - replaces one request per unit: the per-unit writer sent about 4 700 requests for one missing variable and was stopped by the BDL limits after 8, every later unit failing in silence.

A variable is fetched for a level only when a unit of that level in [statisticalUnits](DiGi.GIS.md#DiGi.GIS.Modify.WriteByVariableAsync(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.StatisticalUnit_,string,System.Collections.Generic.IEnumerable_DiGi.BDL.Enums.Variable_,System.Collections.Generic.IEnumerable_int_,string,bool,System.Func_DiGi.BDL.Enums.Variable,int,System.Threading.Tasks.Task_System.Collections.Generic.Dictionary_string,DiGi.BDL.Classes.UnitYearlyValues___,System.IProgress_long_,System.Threading.CancellationToken).statisticalUnits 'DiGi\.GIS\.Modify\.WriteByVariableAsync\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.StatisticalUnit\>, string, System\.Collections\.Generic\.IEnumerable\<DiGi\.BDL\.Enums\.Variable\>, System\.Collections\.Generic\.IEnumerable\<int\>, string, bool, System\.Func\<DiGi\.BDL\.Enums\.Variable,int,System\.Threading\.Tasks\.Task\<System\.Collections\.Generic\.Dictionary\<string,DiGi\.BDL\.Classes\.UnitYearlyValues\>\>\>, System\.IProgress\<long\>, System\.Threading\.CancellationToken\)\.statisticalUnits') lacks it (always with [overrideExisting](DiGi.GIS.md#DiGi.GIS.Modify.WriteByVariableAsync(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.StatisticalUnit_,string,System.Collections.Generic.IEnumerable_DiGi.BDL.Enums.Variable_,System.Collections.Generic.IEnumerable_int_,string,bool,System.Func_DiGi.BDL.Enums.Variable,int,System.Threading.Tasks.Task_System.Collections.Generic.Dictionary_string,DiGi.BDL.Classes.UnitYearlyValues___,System.IProgress_long_,System.Threading.CancellationToken).overrideExisting 'DiGi\.GIS\.Modify\.WriteByVariableAsync\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.StatisticalUnit\>, string, System\.Collections\.Generic\.IEnumerable\<DiGi\.BDL\.Enums\.Variable\>, System\.Collections\.Generic\.IEnumerable\<int\>, string, bool, System\.Func\<DiGi\.BDL\.Enums\.Variable,int,System\.Threading\.Tasks\.Task\<System\.Collections\.Generic\.Dictionary\<string,DiGi\.BDL\.Classes\.UnitYearlyValues\>\>\>, System\.IProgress\<long\>, System\.Threading\.CancellationToken\)\.overrideExisting')), and - when some unit already holds the variable - only at a level some unit holds it at: the other levels are ones the variable is not published at. Levels go deepest first; within a level the variable the most units lack goes first, so a run the limits stop has filled the most collections (DiGi-Organization/DiGi.GIS.PostgreSQL#149: the census variables, missing from every gmina, came last in the given order and were never reached). A failed fetch is reported, not skipped in silence; after three failures in a row nothing more is requested - a blocked address or an exhausted quota fails every request - and the pairs not attempted are reported as failed too. Only the units given are written; the file is read once and saved once.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<(int CollectionCount,System.Collections.Generic.List<(DiGi.BDL.Enums.Variable Variable,int UnitLevel)> Failures)>> WriteByVariableAsync(this System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.StatisticalUnit>? statisticalUnits, string? path, System.Collections.Generic.IEnumerable<DiGi.BDL.Enums.Variable>? variables, System.Collections.Generic.IEnumerable<int>? years, string? clientId=null, bool overrideExisting=false, System.Func<DiGi.BDL.Enums.Variable,int,System.Threading.Tasks.Task<System.Collections.Generic.Dictionary<string,DiGi.BDL.Classes.UnitYearlyValues>?>>? unitYearlyValuesDictionaryFunc=null, System.IProgress<long>? progress=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.Modify.WriteByVariableAsync(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.StatisticalUnit_,string,System.Collections.Generic.IEnumerable_DiGi.BDL.Enums.Variable_,System.Collections.Generic.IEnumerable_int_,string,bool,System.Func_DiGi.BDL.Enums.Variable,int,System.Threading.Tasks.Task_System.Collections.Generic.Dictionary_string,DiGi.BDL.Classes.UnitYearlyValues___,System.IProgress_long_,System.Threading.CancellationToken).statisticalUnits'></a>

`statisticalUnits` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[StatisticalUnit](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalUnit 'DiGi\.GIS\.Classes\.StatisticalUnit')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The statistical units to write, of any level; a statistical town is skipped\.

<a name='DiGi.GIS.Modify.WriteByVariableAsync(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.StatisticalUnit_,string,System.Collections.Generic.IEnumerable_DiGi.BDL.Enums.Variable_,System.Collections.Generic.IEnumerable_int_,string,bool,System.Func_DiGi.BDL.Enums.Variable,int,System.Threading.Tasks.Task_System.Collections.Generic.Dictionary_string,DiGi.BDL.Classes.UnitYearlyValues___,System.IProgress_long_,System.Threading.CancellationToken).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path to the statistical data collection file\.

<a name='DiGi.GIS.Modify.WriteByVariableAsync(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.StatisticalUnit_,string,System.Collections.Generic.IEnumerable_DiGi.BDL.Enums.Variable_,System.Collections.Generic.IEnumerable_int_,string,bool,System.Func_DiGi.BDL.Enums.Variable,int,System.Threading.Tasks.Task_System.Collections.Generic.Dictionary_string,DiGi.BDL.Classes.UnitYearlyValues___,System.IProgress_long_,System.Threading.CancellationToken).variables'></a>

`variables` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.BDL\.Enums\.Variable](https://learn.microsoft.com/en-us/dotnet/api/digi.bdl.enums.variable 'DiGi\.BDL\.Enums\.Variable')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The variables to write\.

<a name='DiGi.GIS.Modify.WriteByVariableAsync(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.StatisticalUnit_,string,System.Collections.Generic.IEnumerable_DiGi.BDL.Enums.Variable_,System.Collections.Generic.IEnumerable_int_,string,bool,System.Func_DiGi.BDL.Enums.Variable,int,System.Threading.Tasks.Task_System.Collections.Generic.Dictionary_string,DiGi.BDL.Classes.UnitYearlyValues___,System.IProgress_long_,System.Threading.CancellationToken).years'></a>

`years` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The years to retrieve\.

<a name='DiGi.GIS.Modify.WriteByVariableAsync(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.StatisticalUnit_,string,System.Collections.Generic.IEnumerable_DiGi.BDL.Enums.Variable_,System.Collections.Generic.IEnumerable_int_,string,bool,System.Func_DiGi.BDL.Enums.Variable,int,System.Threading.Tasks.Task_System.Collections.Generic.Dictionary_string,DiGi.BDL.Classes.UnitYearlyValues___,System.IProgress_long_,System.Threading.CancellationToken).clientId'></a>

`clientId` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The BDL API client identifier, or null for the anonymous limits\.

<a name='DiGi.GIS.Modify.WriteByVariableAsync(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.StatisticalUnit_,string,System.Collections.Generic.IEnumerable_DiGi.BDL.Enums.Variable_,System.Collections.Generic.IEnumerable_int_,string,bool,System.Func_DiGi.BDL.Enums.Variable,int,System.Threading.Tasks.Task_System.Collections.Generic.Dictionary_string,DiGi.BDL.Classes.UnitYearlyValues___,System.IProgress_long_,System.Threading.CancellationToken).overrideExisting'></a>

`overrideExisting` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True to fetch a variable for a level even when every unit already holds it\.

<a name='DiGi.GIS.Modify.WriteByVariableAsync(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.StatisticalUnit_,string,System.Collections.Generic.IEnumerable_DiGi.BDL.Enums.Variable_,System.Collections.Generic.IEnumerable_int_,string,bool,System.Func_DiGi.BDL.Enums.Variable,int,System.Threading.Tasks.Task_System.Collections.Generic.Dictionary_string,DiGi.BDL.Classes.UnitYearlyValues___,System.IProgress_long_,System.Threading.CancellationToken).unitYearlyValuesDictionaryFunc'></a>

`unitYearlyValuesDictionaryFunc` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[DiGi\.BDL\.Enums\.Variable](https://learn.microsoft.com/en-us/dotnet/api/digi.bdl.enums.variable 'DiGi\.BDL\.Enums\.Variable')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[DiGi\.BDL\.Classes\.UnitYearlyValues](https://learn.microsoft.com/en-us/dotnet/api/digi.bdl.classes.unityearlyvalues 'DiGi\.BDL\.Classes\.UnitYearlyValues')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')

The fetch of one variable for one unit level, keyed by unit id, null on failure; null for `BDL.Create.UnitYearlyValuesDictionary`\.

<a name='DiGi.GIS.Modify.WriteByVariableAsync(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.StatisticalUnit_,string,System.Collections.Generic.IEnumerable_DiGi.BDL.Enums.Variable_,System.Collections.Generic.IEnumerable_int_,string,bool,System.Func_DiGi.BDL.Enums.Variable,int,System.Threading.Tasks.Task_System.Collections.Generic.Dictionary_string,DiGi.BDL.Classes.UnitYearlyValues___,System.IProgress_long_,System.Threading.CancellationToken).progress'></a>

`progress` [System\.IProgress&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iprogress-1 'System\.IProgress\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iprogress-1 'System\.IProgress\`1')

Receives the number of variable and unit level pairs fetched so far, failed ones included\.

<a name='DiGi.GIS.Modify.WriteByVariableAsync(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.StatisticalUnit_,string,System.Collections.Generic.IEnumerable_DiGi.BDL.Enums.Variable_,System.Collections.Generic.IEnumerable_int_,string,bool,System.Func_DiGi.BDL.Enums.Variable,int,System.Threading.Tasks.Task_System.Collections.Generic.Dictionary_string,DiGi.BDL.Classes.UnitYearlyValues___,System.IProgress_long_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

Checked before every fetch; a cancelled run writes nothing\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[DiGi\.BDL\.Enums\.Variable](https://learn.microsoft.com/en-us/dotnet/api/digi.bdl.enums.variable 'DiGi\.BDL\.Enums\.Variable')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of collections written and the variable and unit level pairs that failed or were not attempted; null when the inputs are invalid or the file holds collections it cannot read \(keyed in a former reference format \- see `StorageFile.GetUndecodableEntryNames`\), with nothing fetched\.

<a name='DiGi.GIS.Query'></a>

## Query Class

```csharp
public static class Query
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Query
### Methods

<a name='DiGi.GIS.Query.Accuracy_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_)'></a>

## Query\.Accuracy\<TEnum\>\(this IEnumerable\<TEnum\>, IEnumerable\<TEnum\>\) Method

Returns the overall accuracy of a classification: the share of items whose prediction equals the reference\.

The two sequences are paired by position.

```csharp
public static System.Nullable<double> Accuracy<TEnum>(this System.Collections.Generic.IEnumerable<TEnum>? references, System.Collections.Generic.IEnumerable<TEnum>? predictions)
    where TEnum : struct, System.Enum;
```
#### Type parameters

<a name='DiGi.GIS.Query.Accuracy_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_).TEnum'></a>

`TEnum`

The class enumeration\.
#### Parameters

<a name='DiGi.GIS.Query.Accuracy_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_).references'></a>

`references` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[TEnum](DiGi.GIS.md#DiGi.GIS.Query.Accuracy_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_).TEnum 'DiGi\.GIS\.Query\.Accuracy\<TEnum\>\(this System\.Collections\.Generic\.IEnumerable\<TEnum\>, System\.Collections\.Generic\.IEnumerable\<TEnum\>\)\.TEnum')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The reference \(true\) class of each item\.

<a name='DiGi.GIS.Query.Accuracy_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_).predictions'></a>

`predictions` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[TEnum](DiGi.GIS.md#DiGi.GIS.Query.Accuracy_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_).TEnum 'DiGi\.GIS\.Query\.Accuracy\<TEnum\>\(this System\.Collections\.Generic\.IEnumerable\<TEnum\>, System\.Collections\.Generic\.IEnumerable\<TEnum\>\)\.TEnum')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The predicted class of each item, in the order of [references](DiGi.GIS.md#DiGi.GIS.Query.Accuracy_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_).references 'DiGi\.GIS\.Query\.Accuracy\<TEnum\>\(this System\.Collections\.Generic\.IEnumerable\<TEnum\>, System\.Collections\.Generic\.IEnumerable\<TEnum\>\)\.references')\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The accuracy in \[0, 1\], or null when either sequence is null or empty or their lengths differ\.

<a name='DiGi.GIS.Query.AcquisitionOrtoSheet(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,DiGi.Geometry.Planar.Classes.Point2D,int)'></a>

## Query\.AcquisitionOrtoSheet\(this IEnumerable\<OrtoSheet\>, Point2D, int\) Method

Gets the orthophoto index sheet whose photograph the time\-enabled WMS shows at a location for a requested year: among the standard sheets whose footprint contains the location, the one with the latest date in or before that year\.

For a year with no flight at the location the WMS answers the nearest earlier imagery, so the requested year alone is not the date of the photograph: in county 1465, 257 of 527 probed images fell in a year without a sheet at the point, and one image was served for up to 6 consecutive years (DiGi.GIS#17).

Sheets on the same date are ordered by the finest [PixelSize](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet.PixelSize 'DiGi\.GIS\.Classes\.OrtoSheet\.PixelSize'), then RGB before CIR, the composite the WMS serves. True orthophoto sheets are skipped: the time-enabled WMS does not serve them.

```csharp
public static DiGi.GIS.Classes.OrtoSheet? AcquisitionOrtoSheet(this System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.OrtoSheet?>? ortoSheets, DiGi.Geometry.Planar.Classes.Point2D? point2D, int year);
```
#### Parameters

<a name='DiGi.GIS.Query.AcquisitionOrtoSheet(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,DiGi.Geometry.Planar.Classes.Point2D,int).ortoSheets'></a>

`ortoSheets` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[OrtoSheet](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet 'DiGi\.GIS\.Classes\.OrtoSheet')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The index sheets to search, for example the rows of the location's area; nulls and sheets without a footprint or date are ignored\.

<a name='DiGi.GIS.Query.AcquisitionOrtoSheet(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,DiGi.Geometry.Planar.Classes.Point2D,int).point2D'></a>

`point2D` [DiGi\.Geometry\.Planar\.Classes\.Point2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.point2d 'DiGi\.Geometry\.Planar\.Classes\.Point2D')

The location in EPSG:2180, easting in X\.

<a name='DiGi.GIS.Query.AcquisitionOrtoSheet(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,DiGi.Geometry.Planar.Classes.Point2D,int).year'></a>

`year` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The year to date against: for an image, the last consecutive requested year that returned it \([ContentRunEndYears\(this IDictionary&lt;int,byte\[\]&gt;\)](DiGi.GIS.md#DiGi.GIS.Query.ContentRunEndYears(thisSystem.Collections.Generic.IDictionary_int,byte[]_) 'DiGi\.GIS\.Query\.ContentRunEndYears\(this System\.Collections\.Generic\.IDictionary\<int,byte\[\]\>\)')\), not the first\.

#### Returns
[OrtoSheet](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet 'DiGi\.GIS\.Classes\.OrtoSheet')  
The sheet, or null when no sheet of that year or earlier contains the location\.

<a name='DiGi.GIS.Query.AdministrativeAreal2Ds_UAdministrativeAreal2D_(thisDiGi.GIS.Classes.GISModel,DiGi.GIS.Classes.Building2D)'></a>

## Query\.AdministrativeAreal2Ds\<UAdministrativeAreal2D\>\(this GISModel, Building2D\) Method

Retrieves a list of administrative areal objects associated with the specified building within the GIS model\.

```csharp
public static System.Collections.Generic.List<UAdministrativeAreal2D>? AdministrativeAreal2Ds<UAdministrativeAreal2D>(this DiGi.GIS.Classes.GISModel? gISModel, DiGi.GIS.Classes.Building2D? building2D)
    where UAdministrativeAreal2D : DiGi.GIS.Classes.AdministrativeAreal2D;
```
#### Type parameters

<a name='DiGi.GIS.Query.AdministrativeAreal2Ds_UAdministrativeAreal2D_(thisDiGi.GIS.Classes.GISModel,DiGi.GIS.Classes.Building2D).UAdministrativeAreal2D'></a>

`UAdministrativeAreal2D`

The type of the administrative areal object, which must derive from [AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')\.
#### Parameters

<a name='DiGi.GIS.Query.AdministrativeAreal2Ds_UAdministrativeAreal2D_(thisDiGi.GIS.Classes.GISModel,DiGi.GIS.Classes.Building2D).gISModel'></a>

`gISModel` [GISModel](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModel 'DiGi\.GIS\.Classes\.GISModel')

The GIS model instance used to query relations and objects\.

<a name='DiGi.GIS.Query.AdministrativeAreal2Ds_UAdministrativeAreal2D_(thisDiGi.GIS.Classes.GISModel,DiGi.GIS.Classes.Building2D).building2D'></a>

`building2D` [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

The building object for which associated administrative areals are retrieved\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[UAdministrativeAreal2D](DiGi.GIS.md#DiGi.GIS.Query.AdministrativeAreal2Ds_UAdministrativeAreal2D_(thisDiGi.GIS.Classes.GISModel,DiGi.GIS.Classes.Building2D).UAdministrativeAreal2D 'DiGi\.GIS\.Query\.AdministrativeAreal2Ds\<UAdministrativeAreal2D\>\(this DiGi\.GIS\.Classes\.GISModel, DiGi\.GIS\.Classes\.Building2D\)\.UAdministrativeAreal2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
A list of [UAdministrativeAreal2D](DiGi.GIS.md#DiGi.GIS.Query.AdministrativeAreal2Ds_UAdministrativeAreal2D_(thisDiGi.GIS.Classes.GISModel,DiGi.GIS.Classes.Building2D).UAdministrativeAreal2D 'DiGi\.GIS\.Query\.AdministrativeAreal2Ds\<UAdministrativeAreal2D\>\(this DiGi\.GIS\.Classes\.GISModel, DiGi\.GIS\.Classes\.Building2D\)\.UAdministrativeAreal2D') objects if associations exist; otherwise, null\.

<a name='DiGi.GIS.Query.AdministrativeAreal2DsDictionary_UAdministrativeAreal2D_(thisDiGi.GIS.Classes.GISModel,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_)'></a>

## Query\.AdministrativeAreal2DsDictionary\<UAdministrativeAreal2D\>\(this GISModel, IEnumerable\<Building2D\>\) Method

Retrieves a dictionary mapping building references to their associated administrative areal objects based on the provided GIS model and buildings collection\.

```csharp
public static System.Collections.Generic.Dictionary<DiGi.Core.Classes.GuidReference,System.Collections.Generic.List<UAdministrativeAreal2D>?>? AdministrativeAreal2DsDictionary<UAdministrativeAreal2D>(this DiGi.GIS.Classes.GISModel? gISModel, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.Building2D>? building2Ds)
    where UAdministrativeAreal2D : DiGi.GIS.Classes.AdministrativeAreal2D;
```
#### Type parameters

<a name='DiGi.GIS.Query.AdministrativeAreal2DsDictionary_UAdministrativeAreal2D_(thisDiGi.GIS.Classes.GISModel,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_).UAdministrativeAreal2D'></a>

`UAdministrativeAreal2D`

The type of administrative areal object, which must derive from AdministrativeAreal2D\.
#### Parameters

<a name='DiGi.GIS.Query.AdministrativeAreal2DsDictionary_UAdministrativeAreal2D_(thisDiGi.GIS.Classes.GISModel,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_).gISModel'></a>

`gISModel` [GISModel](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModel 'DiGi\.GIS\.Classes\.GISModel')

The GIS model instance used to retrieve relations and objects\.

<a name='DiGi.GIS.Query.AdministrativeAreal2DsDictionary_UAdministrativeAreal2D_(thisDiGi.GIS.Classes.GISModel,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_).building2Ds'></a>

`building2Ds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The collection of building objects for which the administrative areals are being queried\.

#### Returns
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[DiGi\.Core\.Classes\.GuidReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidreference 'DiGi\.Core\.Classes\.GuidReference')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[UAdministrativeAreal2D](DiGi.GIS.md#DiGi.GIS.Query.AdministrativeAreal2DsDictionary_UAdministrativeAreal2D_(thisDiGi.GIS.Classes.GISModel,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_).UAdministrativeAreal2D 'DiGi\.GIS\.Query\.AdministrativeAreal2DsDictionary\<UAdministrativeAreal2D\>\(this DiGi\.GIS\.Classes\.GISModel, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.Building2D\>\)\.UAdministrativeAreal2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')  
A dictionary mapping each building's unique reference to a list of its associated administrative areal objects, or null if the model or buildings collection is null or empty\.

<a name='DiGi.GIS.Query.AvailableOrtoYears(thisDiGi.GIS.Classes.OrtoAvailability)'></a>

## Query\.AvailableOrtoYears\(this OrtoAvailability\) Method

Gets the distinct years in which an orthophoto was observed at a location, in ascending order — the evidence\-based alternative to the fixed [Years](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasOptions.Years 'DiGi\.GIS\.Classes\.OrtoDatasOptions\.Years') default range\.

Years come from deduplicated epochs, so a year in which the index only re-registered an earlier image does not appear. The list reflects the index, not what the time-enabled WMS serves; the two can drift.

```csharp
public static System.Collections.Generic.List<int>? AvailableOrtoYears(this DiGi.GIS.Classes.OrtoAvailability? ortoAvailability);
```
#### Parameters

<a name='DiGi.GIS.Query.AvailableOrtoYears(thisDiGi.GIS.Classes.OrtoAvailability).ortoAvailability'></a>

`ortoAvailability` [OrtoAvailability](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoAvailability 'DiGi\.GIS\.Classes\.OrtoAvailability')

The matrix cell of the location\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The years, or null when the cell is null\.

<a name='DiGi.GIS.Query.Azimuth(thisDiGi.GIS.Classes.Building2D,DiGi.Geometry.Planar.Classes.Vector2D,double)'></a>

## Query\.Azimuth\(this Building2D, Vector2D, double\) Method

Calculates the azimuth of a building relative to a reference direction\.

```csharp
public static double Azimuth(this DiGi.GIS.Classes.Building2D? builidng2D, DiGi.Geometry.Planar.Classes.Vector2D? referenceDirection=null, double tolerance=1E-06);
```
#### Parameters

<a name='DiGi.GIS.Query.Azimuth(thisDiGi.GIS.Classes.Building2D,DiGi.Geometry.Planar.Classes.Vector2D,double).builidng2D'></a>

`builidng2D` [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

The building for which the azimuth is calculated\.

<a name='DiGi.GIS.Query.Azimuth(thisDiGi.GIS.Classes.Building2D,DiGi.Geometry.Planar.Classes.Vector2D,double).referenceDirection'></a>

`referenceDirection` [DiGi\.Geometry\.Planar\.Classes\.Vector2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.vector2d 'DiGi\.Geometry\.Planar\.Classes\.Vector2D')

The reference direction vector used as the baseline for the angle calculation\. Defaults to WorldY if not provided\.

<a name='DiGi.GIS.Query.Azimuth(thisDiGi.GIS.Classes.Building2D,DiGi.Geometry.Planar.Classes.Vector2D,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used when creating the bounding rectangle of the polygonal face\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')  
The azimuth angle in degrees, ranging from 0 to 360\. Returns double\.NaN if calculations cannot be performed\.

<a name='DiGi.GIS.Query.Building2DOccupancies(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_,uint)'></a>

## Query\.Building2DOccupancies\(this IEnumerable\<Building2D\>, uint\) Method

Distributes the population of a subdivision over its occupied buildings in proportion to their occupancy areas \(see [OccupancyArea\(this Building2D\)](DiGi.GIS.md#DiGi.GIS.Query.OccupancyArea(thisDiGi.GIS.Classes.Building2D) 'DiGi\.GIS\.Query\.OccupancyArea\(this DiGi\.GIS\.Classes\.Building2D\)') and [Occupancies\(this IReadOnlyList&lt;double&gt;, uint\)](DiGi.GIS.md#DiGi.GIS.Query.Occupancies(thisSystem.Collections.Generic.IReadOnlyList_double_,uint) 'DiGi\.GIS\.Query\.Occupancies\(this System\.Collections\.Generic\.IReadOnlyList\<double\>, uint\)')\)\.

Buildings without an occupancy area are left out. The others are ordered by [Reference](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISGuidObject2D.Reference 'DiGi\.GIS\.Classes\.GISGuidObject2D\.Reference') (ordinal, a missing reference first) and then by [DiGi\.Core\.Classes\.GuidObject\.Guid](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject.guid 'DiGi\.Core\.Classes\.GuidObject\.Guid') before the distribution, so the result depends only on the buildings and not on the order in which they are passed or stored.

```csharp
public static System.Collections.Generic.List<System.Tuple<DiGi.GIS.Classes.Building2D,double,uint>> Building2DOccupancies(this System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.Building2D?>? building2Ds, uint occupancy);
```
#### Parameters

<a name='DiGi.GIS.Query.Building2DOccupancies(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_,uint).building2Ds'></a>

`building2Ds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The buildings of the subdivision, in any order\.

<a name='DiGi.GIS.Query.Building2DOccupancies(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_,uint).occupancy'></a>

`occupancy` [System\.UInt32](https://learn.microsoft.com/en-us/dotnet/api/system.uint32 'System\.UInt32')

The population of the subdivision\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Tuple&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.tuple-3 'System\.Tuple\`3')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[,](https://learn.microsoft.com/en-us/dotnet/api/system.tuple-3 'System\.Tuple\`3')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[,](https://learn.microsoft.com/en-us/dotnet/api/system.tuple-3 'System\.Tuple\`3')[System\.UInt32](https://learn.microsoft.com/en-us/dotnet/api/system.uint32 'System\.UInt32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.tuple-3 'System\.Tuple\`3')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
One tuple per occupied building — the building, its occupancy area and its occupancy — in the distribution order, or an empty list when no building has an occupancy area\.

<a name='DiGi.GIS.Query.Building2Ds_UAdministrativeAreal2D_(thisDiGi.GIS.Classes.GISModel,DiGi.Geometry.Planar.Classes.Point2D,System.Collections.Generic.List_UAdministrativeAreal2D_,double,double)'></a>

## Query\.Building2Ds\<UAdministrativeAreal2D\>\(this GISModel, Point2D, List\<UAdministrativeAreal2D\>, double, double\) Method

Retrieves a list of building objects located within administrative areas that encompass the specified point, optionally filtered by distance\.

```csharp
public static System.Collections.Generic.List<DiGi.GIS.Classes.Building2D>? Building2Ds<UAdministrativeAreal2D>(this DiGi.GIS.Classes.GISModel? gISModel, DiGi.Geometry.Planar.Classes.Point2D? point2D, out System.Collections.Generic.List<UAdministrativeAreal2D>? administrativeAreal2Ds, double distance=0.0, double tolerance=1E-06)
    where UAdministrativeAreal2D : DiGi.GIS.Classes.AdministrativeAreal2D;
```
#### Type parameters

<a name='DiGi.GIS.Query.Building2Ds_UAdministrativeAreal2D_(thisDiGi.GIS.Classes.GISModel,DiGi.Geometry.Planar.Classes.Point2D,System.Collections.Generic.List_UAdministrativeAreal2D_,double,double).UAdministrativeAreal2D'></a>

`UAdministrativeAreal2D`

The type of administrative areal object, which must derive from [AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')\.
#### Parameters

<a name='DiGi.GIS.Query.Building2Ds_UAdministrativeAreal2D_(thisDiGi.GIS.Classes.GISModel,DiGi.Geometry.Planar.Classes.Point2D,System.Collections.Generic.List_UAdministrativeAreal2D_,double,double).gISModel'></a>

`gISModel` [GISModel](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModel 'DiGi\.GIS\.Classes\.GISModel')

The GIS model used to perform the query\.

<a name='DiGi.GIS.Query.Building2Ds_UAdministrativeAreal2D_(thisDiGi.GIS.Classes.GISModel,DiGi.Geometry.Planar.Classes.Point2D,System.Collections.Generic.List_UAdministrativeAreal2D_,double,double).point2D'></a>

`point2D` [DiGi\.Geometry\.Planar\.Classes\.Point2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.point2d 'DiGi\.Geometry\.Planar\.Classes\.Point2D')

The point used as the center for the spatial query\.

<a name='DiGi.GIS.Query.Building2Ds_UAdministrativeAreal2D_(thisDiGi.GIS.Classes.GISModel,DiGi.Geometry.Planar.Classes.Point2D,System.Collections.Generic.List_UAdministrativeAreal2D_,double,double).administrativeAreal2Ds'></a>

`administrativeAreal2Ds` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[UAdministrativeAreal2D](DiGi.GIS.md#DiGi.GIS.Query.Building2Ds_UAdministrativeAreal2D_(thisDiGi.GIS.Classes.GISModel,DiGi.Geometry.Planar.Classes.Point2D,System.Collections.Generic.List_UAdministrativeAreal2D_,double,double).UAdministrativeAreal2D 'DiGi\.GIS\.Query\.Building2Ds\<UAdministrativeAreal2D\>\(this DiGi\.GIS\.Classes\.GISModel, DiGi\.Geometry\.Planar\.Classes\.Point2D, System\.Collections\.Generic\.List\<UAdministrativeAreal2D\>, double, double\)\.UAdministrativeAreal2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

When this method returns, contains a list of administrative areal objects that contain the specified point\.

<a name='DiGi.GIS.Query.Building2Ds_UAdministrativeAreal2D_(thisDiGi.GIS.Classes.GISModel,DiGi.Geometry.Planar.Classes.Point2D,System.Collections.Generic.List_UAdministrativeAreal2D_,double,double).distance'></a>

`distance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance from the point to consider for building inclusion\. If 0, only buildings containing the point are considered\.

<a name='DiGi.GIS.Query.Building2Ds_UAdministrativeAreal2D_(thisDiGi.GIS.Classes.GISModel,DiGi.Geometry.Planar.Classes.Point2D,System.Collections.Generic.List_UAdministrativeAreal2D_,double,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The tolerance value used for spatial range calculations\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
A list of [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D') objects found within the matching administrative areas and meeting the distance criteria; otherwise, null if the model or point is null or no administrative areas are found\.

<a name='DiGi.GIS.Query.Building2DYearBuiltPredictionsDictionary(DiGi.GIS.Classes.Building2DYearBuiltPredictionsFile,System.Collections.Generic.IEnumerable_string_)'></a>

## Query\.Building2DYearBuiltPredictionsDictionary\(Building2DYearBuiltPredictionsFile, IEnumerable\<string\>\) Method

Retrieves a dictionary of building 2D year built predictions from a specific prediction file for the given references\.

```csharp
public static System.Collections.Generic.Dictionary<string,DiGi.GIS.Classes.Building2DYearBuiltPredictions>? Building2DYearBuiltPredictionsDictionary(DiGi.GIS.Classes.Building2DYearBuiltPredictionsFile? building2DYearBuiltPredictionsFile, System.Collections.Generic.IEnumerable<string>? references);
```
#### Parameters

<a name='DiGi.GIS.Query.Building2DYearBuiltPredictionsDictionary(DiGi.GIS.Classes.Building2DYearBuiltPredictionsFile,System.Collections.Generic.IEnumerable_string_).building2DYearBuiltPredictionsFile'></a>

`building2DYearBuiltPredictionsFile` [Building2DYearBuiltPredictionsFile](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DYearBuiltPredictionsFile 'DiGi\.GIS\.Classes\.Building2DYearBuiltPredictionsFile')

The prediction file instance to read data from\.

<a name='DiGi.GIS.Query.Building2DYearBuiltPredictionsDictionary(DiGi.GIS.Classes.Building2DYearBuiltPredictionsFile,System.Collections.Generic.IEnumerable_string_).references'></a>

`references` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

A collection of reference strings to look up\.

#### Returns
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[Building2DYearBuiltPredictions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DYearBuiltPredictions 'DiGi\.GIS\.Classes\.Building2DYearBuiltPredictions')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')  
A dictionary mapping unique IDs to building 2D year built predictions, or null if inputs are invalid\.

<a name='DiGi.GIS.Query.Building2DYearBuiltPredictionsDictionary(DiGi.GIS.Classes.GISModelFile,System.Collections.Generic.IEnumerable_string_)'></a>

## Query\.Building2DYearBuiltPredictionsDictionary\(GISModelFile, IEnumerable\<string\>\) Method

Retrieves a dictionary of building 2D year built predictions based on the provided GIS model file and references\.

```csharp
public static System.Collections.Generic.Dictionary<string,DiGi.GIS.Classes.Building2DYearBuiltPredictions>? Building2DYearBuiltPredictionsDictionary(DiGi.GIS.Classes.GISModelFile? gISModelFile, System.Collections.Generic.IEnumerable<string>? references);
```
#### Parameters

<a name='DiGi.GIS.Query.Building2DYearBuiltPredictionsDictionary(DiGi.GIS.Classes.GISModelFile,System.Collections.Generic.IEnumerable_string_).gISModelFile'></a>

`gISModelFile` [GISModelFile](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelFile 'DiGi\.GIS\.Classes\.GISModelFile')

The GIS model file used to determine the location of the prediction data\.

<a name='DiGi.GIS.Query.Building2DYearBuiltPredictionsDictionary(DiGi.GIS.Classes.GISModelFile,System.Collections.Generic.IEnumerable_string_).references'></a>

`references` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

A collection of reference strings to look up\.

#### Returns
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[Building2DYearBuiltPredictions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DYearBuiltPredictions 'DiGi\.GIS\.Classes\.Building2DYearBuiltPredictions')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')  
A dictionary mapping unique IDs to building 2D year built predictions, or null if inputs are invalid or files are missing\.

<a name='DiGi.GIS.Query.Building2DYearBuiltPredictionsDictionary(string,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_)'></a>

## Query\.Building2DYearBuiltPredictionsDictionary\(string, IEnumerable\<Building2D\>\) Method

Retrieves a dictionary of building 2D year built predictions for a set of building objects by searching the specified directory\.

```csharp
public static System.Collections.Generic.Dictionary<DiGi.Core.Classes.GuidReference,DiGi.GIS.Classes.Building2DYearBuiltPredictions>? Building2DYearBuiltPredictionsDictionary(string? directory, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.Building2D>? building2Ds);
```
#### Parameters

<a name='DiGi.GIS.Query.Building2DYearBuiltPredictionsDictionary(string,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The directory path containing the prediction files\.

<a name='DiGi.GIS.Query.Building2DYearBuiltPredictionsDictionary(string,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_).building2Ds'></a>

`building2Ds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

A collection of Building2D objects to retrieve predictions for\.

#### Returns
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[DiGi\.Core\.Classes\.GuidReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidreference 'DiGi\.Core\.Classes\.GuidReference')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[Building2DYearBuiltPredictions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DYearBuiltPredictions 'DiGi\.GIS\.Classes\.Building2DYearBuiltPredictions')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')  
A dictionary mapping GuidReferences to building 2D year built predictions, or null if inputs are invalid\.

<a name='DiGi.GIS.Query.Building2DYearBuiltPredictionsDictionary(string,System.Collections.Generic.IEnumerable_string_)'></a>

## Query\.Building2DYearBuiltPredictionsDictionary\(string, IEnumerable\<string\>\) Method

Retrieves a dictionary of building 2D year built predictions by searching all prediction files within a specified directory for the given references\.

```csharp
public static System.Collections.Generic.Dictionary<string,DiGi.GIS.Classes.Building2DYearBuiltPredictions>? Building2DYearBuiltPredictionsDictionary(string? directory, System.Collections.Generic.IEnumerable<string>? references);
```
#### Parameters

<a name='DiGi.GIS.Query.Building2DYearBuiltPredictionsDictionary(string,System.Collections.Generic.IEnumerable_string_).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The directory path containing the prediction files\.

<a name='DiGi.GIS.Query.Building2DYearBuiltPredictionsDictionary(string,System.Collections.Generic.IEnumerable_string_).references'></a>

`references` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

A collection of reference strings to look up\.

#### Returns
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[Building2DYearBuiltPredictions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DYearBuiltPredictions 'DiGi\.GIS\.Classes\.Building2DYearBuiltPredictions')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')  
A dictionary mapping unique IDs to building 2D year built predictions, or null if inputs are invalid\.

<a name='DiGi.GIS.Query.BytesDictionary(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_int_,double)'></a>

## Query\.BytesDictionary\(this BoundingBox2D, IEnumerable\<int\>, double\) Method

Asynchronously retrieves a dictionary of byte arrays for specified years within a bounding box at a given scale\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.Dictionary<int,byte[]>?> BytesDictionary(this DiGi.Geometry.Planar.Classes.BoundingBox2D? boundingBox2D, System.Collections.Generic.IEnumerable<int>? years, double scale);
```
#### Parameters

<a name='DiGi.GIS.Query.BytesDictionary(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_int_,double).boundingBox2D'></a>

`boundingBox2D` [DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')

The 2D bounding box defining the area of interest\.

<a name='DiGi.GIS.Query.BytesDictionary(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_int_,double).years'></a>

`years` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

A collection of years for which to retrieve data\.

<a name='DiGi.GIS.Query.BytesDictionary(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_int_,double).scale'></a>

`scale` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The scale factor used for the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result contains a dictionary mapping years to their corresponding byte arrays, or null if inputs are invalid or the bounding box area is too small\.

<a name='DiGi.GIS.Query.BytesDictionary(thisDiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool)'></a>

## Query\.BytesDictionary\(this Building2D, Range\<int\>, double, double, bool\) Method

Asynchronously retrieves a dictionary of byte arrays for a range of years based on the provided building's geometry and image parameters\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.Dictionary<int,byte[]>?> BytesDictionary(this DiGi.GIS.Classes.Building2D? building2D, DiGi.Core.Classes.Range<int>? years, double offset=5.0, double width=320.0, bool squared=false);
```
#### Parameters

<a name='DiGi.GIS.Query.BytesDictionary(thisDiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool).building2D'></a>

`building2D` [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

The 2D building object used to determine the area of interest\.

<a name='DiGi.GIS.Query.BytesDictionary(thisDiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool).years'></a>

`years` [DiGi\.Core\.Classes\.Range&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')

The range of years for which to retrieve data\.

<a name='DiGi.GIS.Query.BytesDictionary(thisDiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool).offset'></a>

`offset` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The offset value applied to the image capture\.

<a name='DiGi.GIS.Query.BytesDictionary(thisDiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool).width'></a>

`width` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The desired width of the retrieved images\.

<a name='DiGi.GIS.Query.BytesDictionary(thisDiGi.GIS.Classes.Building2D,DiGi.Core.Classes.Range_int_,double,double,bool).squared'></a>

`squared` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Indicates whether the resulting images should be squared\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result contains a dictionary mapping years to their corresponding byte arrays, or null if the building or range is null\.

<a name='DiGi.GIS.Query.BytesDictionary(thisDiGi.GIS.Classes.Building2D,System.Collections.Generic.IEnumerable_int_,double,double,bool)'></a>

## Query\.BytesDictionary\(this Building2D, IEnumerable\<int\>, double, double, bool\) Method

Asynchronously retrieves a dictionary of byte arrays for specified years based on the provided building's geometry and image parameters\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.Dictionary<int,byte[]>?> BytesDictionary(this DiGi.GIS.Classes.Building2D? building2D, System.Collections.Generic.IEnumerable<int>? years, double offset=5.0, double width=320.0, bool squared=false);
```
#### Parameters

<a name='DiGi.GIS.Query.BytesDictionary(thisDiGi.GIS.Classes.Building2D,System.Collections.Generic.IEnumerable_int_,double,double,bool).building2D'></a>

`building2D` [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

The 2D building object used to determine the area of interest\.

<a name='DiGi.GIS.Query.BytesDictionary(thisDiGi.GIS.Classes.Building2D,System.Collections.Generic.IEnumerable_int_,double,double,bool).years'></a>

`years` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

A collection of years for which to retrieve data\.

<a name='DiGi.GIS.Query.BytesDictionary(thisDiGi.GIS.Classes.Building2D,System.Collections.Generic.IEnumerable_int_,double,double,bool).offset'></a>

`offset` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The offset value applied to the image capture\.

<a name='DiGi.GIS.Query.BytesDictionary(thisDiGi.GIS.Classes.Building2D,System.Collections.Generic.IEnumerable_int_,double,double,bool).width'></a>

`width` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The desired width of the retrieved images\.

<a name='DiGi.GIS.Query.BytesDictionary(thisDiGi.GIS.Classes.Building2D,System.Collections.Generic.IEnumerable_int_,double,double,bool).squared'></a>

`squared` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Indicates whether the resulting images should be squared\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result contains a dictionary mapping years to their corresponding byte arrays, or null if the building or years collection is null\.

<a name='DiGi.GIS.Query.BytesDictionary(thisSystem.Collections.Generic.Dictionary_int,string_)'></a>

## Query\.BytesDictionary\(this Dictionary\<int,string\>\) Method

Asynchronously downloads data from a dictionary of URLs and returns the results as byte arrays\.

Validated like [BytesDictionary\(this HttpClient, Dictionary&lt;int,string&gt;, int, CancellationToken\)](DiGi.GIS.md#DiGi.GIS.Query.BytesDictionary(thisSystem.Net.Http.HttpClient,System.Collections.Generic.Dictionary_int,string_,int,System.Threading.CancellationToken) 'DiGi\.GIS\.Query\.BytesDictionary\(this System\.Net\.Http\.HttpClient, System\.Collections\.Generic\.Dictionary\<int,string\>, int, System\.Threading\.CancellationToken\)').

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.Dictionary<int,byte[]>?> BytesDictionary(this System.Collections.Generic.Dictionary<int,string>? ortoDataUrlDictionary);
```
#### Parameters

<a name='DiGi.GIS.Query.BytesDictionary(thisSystem.Collections.Generic.Dictionary_int,string_).ortoDataUrlDictionary'></a>

`ortoDataUrlDictionary` [System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')

A dictionary mapping years to their respective data source URLs\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result contains a dictionary mapping years to the downloaded images, or null if the input dictionary is null or empty or any year could not be fetched\.

<a name='DiGi.GIS.Query.BytesDictionary(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_int_,double,int,System.Threading.CancellationToken)'></a>

## Query\.BytesDictionary\(this HttpClient, BoundingBox2D, IEnumerable\<int\>, double, int, CancellationToken\) Method

Asynchronously retrieves a dictionary of byte arrays for specified years within a bounding box using a provided HttpClient\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.Dictionary<int,byte[]>?> BytesDictionary(this System.Net.Http.HttpClient httpClient, DiGi.Geometry.Planar.Classes.BoundingBox2D? boundingBox2D, System.Collections.Generic.IEnumerable<int>? years, double scale, int initialRequestCount=8, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.Query.BytesDictionary(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_int_,double,int,System.Threading.CancellationToken).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The HTTP client used to perform the network requests\.

<a name='DiGi.GIS.Query.BytesDictionary(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_int_,double,int,System.Threading.CancellationToken).boundingBox2D'></a>

`boundingBox2D` [DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')

The 2D bounding box defining the area of interest\.

<a name='DiGi.GIS.Query.BytesDictionary(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_int_,double,int,System.Threading.CancellationToken).years'></a>

`years` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

A collection of years for which to retrieve data\.

<a name='DiGi.GIS.Query.BytesDictionary(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_int_,double,int,System.Threading.CancellationToken).scale'></a>

`scale` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The scale factor used for the request\.

<a name='DiGi.GIS.Query.BytesDictionary(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_int_,double,int,System.Threading.CancellationToken).initialRequestCount'></a>

`initialRequestCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The maximum number of concurrent network requests allowed\.

<a name='DiGi.GIS.Query.BytesDictionary(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_int_,double,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token to monitor for cancellation requests\. A cancel stops the running requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result contains a dictionary mapping years to their corresponding byte arrays, or null if inputs are invalid\.

<a name='DiGi.GIS.Query.BytesDictionary(thisSystem.Net.Http.HttpClient,System.Collections.Generic.Dictionary_int,string_,int,System.Threading.CancellationToken)'></a>

## Query\.BytesDictionary\(this HttpClient, Dictionary\<int,string\>, int, CancellationToken\) Method

Asynchronously downloads data from a dictionary of URLs using a provided HttpClient and a concurrency limit\.

The limit counts for this read only; use [BytesDictionary\(this HttpClient, Dictionary&lt;int,string&gt;, SemaphoreSlim, CancellationToken\)](DiGi.GIS.md#DiGi.GIS.Query.BytesDictionary(thisSystem.Net.Http.HttpClient,System.Collections.Generic.Dictionary_int,string_,System.Threading.SemaphoreSlim,System.Threading.CancellationToken) 'DiGi\.GIS\.Query\.BytesDictionary\(this System\.Net\.Http\.HttpClient, System\.Collections\.Generic\.Dictionary\<int,string\>, System\.Threading\.SemaphoreSlim, System\.Threading\.CancellationToken\)') to share one limit between several reads.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.Dictionary<int,byte[]>?> BytesDictionary(this System.Net.Http.HttpClient httpClient, System.Collections.Generic.Dictionary<int,string>? ortoDataUrlDictionary, int initialRequestCount=8, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.Query.BytesDictionary(thisSystem.Net.Http.HttpClient,System.Collections.Generic.Dictionary_int,string_,int,System.Threading.CancellationToken).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The HTTP client used to perform the network requests\.

<a name='DiGi.GIS.Query.BytesDictionary(thisSystem.Net.Http.HttpClient,System.Collections.Generic.Dictionary_int,string_,int,System.Threading.CancellationToken).ortoDataUrlDictionary'></a>

`ortoDataUrlDictionary` [System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')

A dictionary mapping years to their respective data source URLs\.

<a name='DiGi.GIS.Query.BytesDictionary(thisSystem.Net.Http.HttpClient,System.Collections.Generic.Dictionary_int,string_,int,System.Threading.CancellationToken).initialRequestCount'></a>

`initialRequestCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The maximum number of concurrent network requests allowed\.

<a name='DiGi.GIS.Query.BytesDictionary(thisSystem.Net.Http.HttpClient,System.Collections.Generic.Dictionary_int,string_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token to monitor for cancellation requests\. A cancel stops the running requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result contains a dictionary mapping years to the downloaded images, or null if inputs are invalid or any year could not be fetched\.

<a name='DiGi.GIS.Query.BytesDictionary(thisSystem.Net.Http.HttpClient,System.Collections.Generic.Dictionary_int,string_,System.Threading.SemaphoreSlim,System.Threading.CancellationToken)'></a>

## Query\.BytesDictionary\(this HttpClient, Dictionary\<int,string\>, SemaphoreSlim, CancellationToken\) Method

Asynchronously downloads data from a dictionary of URLs using a provided HttpClient and a limit of concurrent requests that other reads may share\.

Every image is fetched with [OrtoImageBytesAsync\(this HttpClient, string, CancellationToken\)](DiGi.GIS.md#DiGi.GIS.Query.OrtoImageBytesAsync(thisSystem.Net.Http.HttpClient,string,System.Threading.CancellationToken) 'DiGi\.GIS\.Query\.OrtoImageBytesAsync\(this System\.Net\.Http\.HttpClient, string, System\.Threading\.CancellationToken\)'). A year that cannot be fetched fails the whole read, and the requests of the other years are stopped.

A year that stays blank is left out of the result when it is before the first imagery or not over yet. Any other blank year fails the whole read: the service repeats the nearest earlier imagery for a year with no flight, so a blank tile there is a fault of the service.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.Dictionary<int,byte[]>?> BytesDictionary(this System.Net.Http.HttpClient httpClient, System.Collections.Generic.Dictionary<int,string>? ortoDataUrlDictionary, System.Threading.SemaphoreSlim? semaphoreSlim, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.Query.BytesDictionary(thisSystem.Net.Http.HttpClient,System.Collections.Generic.Dictionary_int,string_,System.Threading.SemaphoreSlim,System.Threading.CancellationToken).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The HTTP client used to perform the network requests\.

<a name='DiGi.GIS.Query.BytesDictionary(thisSystem.Net.Http.HttpClient,System.Collections.Generic.Dictionary_int,string_,System.Threading.SemaphoreSlim,System.Threading.CancellationToken).ortoDataUrlDictionary'></a>

`ortoDataUrlDictionary` [System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')

A dictionary mapping years to their respective data source URLs\.

<a name='DiGi.GIS.Query.BytesDictionary(thisSystem.Net.Http.HttpClient,System.Collections.Generic.Dictionary_int,string_,System.Threading.SemaphoreSlim,System.Threading.CancellationToken).semaphoreSlim'></a>

`semaphoreSlim` [System\.Threading\.SemaphoreSlim](https://learn.microsoft.com/en-us/dotnet/api/system.threading.semaphoreslim 'System\.Threading\.SemaphoreSlim')

The limit of concurrent network requests, shared by every read it is given to; the caller owns it\.

<a name='DiGi.GIS.Query.BytesDictionary(thisSystem.Net.Http.HttpClient,System.Collections.Generic.Dictionary_int,string_,System.Threading.SemaphoreSlim,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token to monitor for cancellation requests\. A cancel stops the running requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result contains a dictionary mapping years to the downloaded images, or null if inputs are invalid, any year could not be fetched, or a year is blank that must have imagery\.

<a name='DiGi.GIS.Query.CalculatedYearBuilt(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.YearBuiltData_)'></a>

## Query\.CalculatedYearBuilt\(this IEnumerable\<YearBuiltData\>\) Method

Returns the year built to use for a building: the user\-entered year when one exists, otherwise the predicted year\.

The user year takes part only when one was recorded as an exact year, so a building whose user entries are bounds alone falls through to the prediction. Neither holding a value answers null, so a caller leaves the column it would write as it stood.

```csharp
public static System.Nullable<short> CalculatedYearBuilt(this System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.YearBuiltData>? yearBuiltDatas);
```
#### Parameters

<a name='DiGi.GIS.Query.CalculatedYearBuilt(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.YearBuiltData_).yearBuiltDatas'></a>

`yearBuiltDatas` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[YearBuiltData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuiltData 'DiGi\.GIS\.Classes\.YearBuiltData')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The stored year built data of one building, or null\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int16](https://learn.microsoft.com/en-us/dotnet/api/system.int16 'System\.Int16')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The user year when one exists, otherwise the predicted year, otherwise null\.

<a name='DiGi.GIS.Query.CardinalDirection(thisdouble)'></a>

## Query\.CardinalDirection\(this double\) Method

Gets the cardinal direction for a given azimuth angle\.

```csharp
public static DiGi.GIS.Enums.CardinalDirection CardinalDirection(this double azimuth);
```
#### Parameters

<a name='DiGi.GIS.Query.CardinalDirection(thisdouble).azimuth'></a>

`azimuth` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The azimuth angle in degrees, typically ranging from 0 to 360\.

#### Returns
[CardinalDirection](DiGi.GIS.Enums.md#DiGi.GIS.Enums.CardinalDirection 'DiGi\.GIS\.Enums\.CardinalDirection')  
The corresponding [CardinalDirection](DiGi.GIS.Enums.md#DiGi.GIS.Enums.CardinalDirection 'DiGi\.GIS\.Enums\.CardinalDirection') based on the provided azimuth\.

<a name='DiGi.GIS.Query.CensusYearBuilt(thisDiGi.GIS.Classes.StatisticalDataCollection,short,short)'></a>

## Query\.CensusYearBuilt\(this StatisticalDataCollection, short, short\) Method

Returns the census year built of an area: the median construction year of its inhabited dwellings built up to [lastYear](DiGi.GIS.md#DiGi.GIS.Query.CensusYearBuilt(thisDiGi.GIS.Classes.StatisticalDataCollection,short,short).lastYear 'DiGi\.GIS\.Query\.CensusYearBuilt\(this DiGi\.GIS\.Classes\.StatisticalDataCollection, short, short\)\.lastYear'), weighted by dwelling count \(DiGi\-Organization/DiGi\.GIS\#23\)\.

The counts are the NSP 2021 dwellings by construction period: every [DiGi\.BDL\.Enums\.Variable](https://learn.microsoft.com/en-us/dotnet/api/digi.bdl.enums.variable 'DiGi\.BDL\.Enums\.Variable') with a `BDL.Query.YearBuiltRange`, read for [year](DiGi.GIS.md#DiGi.GIS.Query.CensusYearBuilt(thisDiGi.GIS.Classes.StatisticalDataCollection,short,short).year 'DiGi\.GIS\.Query\.CensusYearBuilt\(this DiGi\.GIS\.Classes\.StatisticalDataCollection, short, short\)\.year'). A missing, negative or zero count is skipped. A period starting after [lastYear](DiGi.GIS.md#DiGi.GIS.Query.CensusYearBuilt(thisDiGi.GIS.Classes.StatisticalDataCollection,short,short).lastYear 'DiGi\.GIS\.Query\.CensusYearBuilt\(this DiGi\.GIS\.Classes\.StatisticalDataCollection, short, short\)\.lastYear') is dropped; a period running past it keeps the share of its count that falls up to [lastYear](DiGi.GIS.md#DiGi.GIS.Query.CensusYearBuilt(thisDiGi.GIS.Classes.StatisticalDataCollection,short,short).lastYear 'DiGi\.GIS\.Query\.CensusYearBuilt\(this DiGi\.GIS\.Classes\.StatisticalDataCollection, short, short\)\.lastYear'), the count taken as uniform over the period's years.

The median is interpolated linearly within the period holding half the weight and rounded down. A median that falls in the period open towards the past ("before 1918") has no width to interpolate in and is that period's last year; a median exactly on a period boundary is the last year of the earlier period.

It stands in for a predicted year built that only bounds the year (DiGi-Organization/DiGi.GIS.Analytical#17); the default [lastYear](DiGi.GIS.md#DiGi.GIS.Query.CensusYearBuilt(thisDiGi.GIS.Classes.StatisticalDataCollection,short,short).lastYear 'DiGi\.GIS\.Query\.CensusYearBuilt\(this DiGi\.GIS\.Classes\.StatisticalDataCollection, short, short\)\.lastYear') is [FirstYear](DiGi.GIS.Constants.md#DiGi.GIS.Constants.YearBuiltPrediction.FirstYear 'DiGi\.GIS\.Constants\.YearBuiltPrediction\.FirstYear'), because the predictor dates every building it saw appear after it.

```csharp
public static System.Nullable<short> CensusYearBuilt(this DiGi.GIS.Classes.StatisticalDataCollection? statisticalDataCollection, short lastYear=2008, short year=2021);
```
#### Parameters

<a name='DiGi.GIS.Query.CensusYearBuilt(thisDiGi.GIS.Classes.StatisticalDataCollection,short,short).statisticalDataCollection'></a>

`statisticalDataCollection` [StatisticalDataCollection](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalDataCollection 'DiGi\.GIS\.Classes\.StatisticalDataCollection')

The statistical data of the area's statistical unit\.

<a name='DiGi.GIS.Query.CensusYearBuilt(thisDiGi.GIS.Classes.StatisticalDataCollection,short,short).lastYear'></a>

`lastYear` [System\.Int16](https://learn.microsoft.com/en-us/dotnet/api/system.int16 'System\.Int16')

The last construction year counted\.

<a name='DiGi.GIS.Query.CensusYearBuilt(thisDiGi.GIS.Classes.StatisticalDataCollection,short,short).year'></a>

`year` [System\.Int16](https://learn.microsoft.com/en-us/dotnet/api/system.int16 'System\.Int16')

The year the census counts are read for\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int16](https://learn.microsoft.com/en-us/dotnet/api/system.int16 'System\.Int16')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The census year built, or null when the collection is null or holds no positive count up to [lastYear](DiGi.GIS.md#DiGi.GIS.Query.CensusYearBuilt(thisDiGi.GIS.Classes.StatisticalDataCollection,short,short).lastYear 'DiGi\.GIS\.Query\.CensusYearBuilt\(this DiGi\.GIS\.Classes\.StatisticalDataCollection, short, short\)\.lastYear')\.

<a name='DiGi.GIS.Query.CohenKappa_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_)'></a>

## Query\.CohenKappa\<TEnum\>\(this IEnumerable\<TEnum\>, IEnumerable\<TEnum\>\) Method

Returns Cohen's kappa between two classifications of the same items: κ = \(p\_o − p\_e\) / \(1 − p\_e\)\.

The two sequences are paired by position. p_o is the observed agreement and p_e the agreement expected by chance from the two marginal distributions. When p_e is 1 (both sides use one and the same class for every item) the agreement is complete and 1 is returned.

```csharp
public static System.Nullable<double> CohenKappa<TEnum>(this System.Collections.Generic.IEnumerable<TEnum>? references, System.Collections.Generic.IEnumerable<TEnum>? predictions)
    where TEnum : struct, System.Enum;
```
#### Type parameters

<a name='DiGi.GIS.Query.CohenKappa_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_).TEnum'></a>

`TEnum`

The class enumeration\.
#### Parameters

<a name='DiGi.GIS.Query.CohenKappa_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_).references'></a>

`references` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[TEnum](DiGi.GIS.md#DiGi.GIS.Query.CohenKappa_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_).TEnum 'DiGi\.GIS\.Query\.CohenKappa\<TEnum\>\(this System\.Collections\.Generic\.IEnumerable\<TEnum\>, System\.Collections\.Generic\.IEnumerable\<TEnum\>\)\.TEnum')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The first classification \(reference or first annotator\) of each item\.

<a name='DiGi.GIS.Query.CohenKappa_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_).predictions'></a>

`predictions` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[TEnum](DiGi.GIS.md#DiGi.GIS.Query.CohenKappa_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_).TEnum 'DiGi\.GIS\.Query\.CohenKappa\<TEnum\>\(this System\.Collections\.Generic\.IEnumerable\<TEnum\>, System\.Collections\.Generic\.IEnumerable\<TEnum\>\)\.TEnum')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The second classification \(prediction or second annotator\) of each item, in the order of [references](DiGi.GIS.md#DiGi.GIS.Query.CohenKappa_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_).references 'DiGi\.GIS\.Query\.CohenKappa\<TEnum\>\(this System\.Collections\.Generic\.IEnumerable\<TEnum\>, System\.Collections\.Generic\.IEnumerable\<TEnum\>\)\.references')\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
Kappa in \[\-1, 1\], or null when either sequence is null or empty or their lengths differ\.

<a name='DiGi.GIS.Query.ColumnUniqueIds(thisDiGi.Typology.Classes.ColumnTypologyFilter_DiGi.Core.IO.Table.Classes.Column_)'></a>

## Query\.ColumnUniqueIds\(this ColumnTypologyFilter\<Column\>\) Method

Returns the unique ids of the columns a column typology filter chain groups by, root level first\.

Use it to request exactly the columns a chain needs from a data source, rather than every column the source holds.

A level naming no column contributes nothing, a unique id already collected is not repeated, and a chain that links back to a level it already visited stops there rather than looping.

```csharp
public static System.Collections.Generic.List<string>? ColumnUniqueIds(this DiGi.Typology.Classes.ColumnTypologyFilter<DiGi.Core.IO.Table.Classes.Column>? columnTypologyFilter);
```
#### Parameters

<a name='DiGi.GIS.Query.ColumnUniqueIds(thisDiGi.Typology.Classes.ColumnTypologyFilter_DiGi.Core.IO.Table.Classes.Column_).columnTypologyFilter'></a>

`columnTypologyFilter` [DiGi\.Typology\.Classes\.ColumnTypologyFilter&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.typology.classes.columntypologyfilter-1 'DiGi\.Typology\.Classes\.ColumnTypologyFilter\`1')[DiGi\.Core\.IO\.Table\.Classes\.Column](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.table.classes.column 'DiGi\.Core\.IO\.Table\.Classes\.Column')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.typology.classes.columntypologyfilter-1 'DiGi\.Typology\.Classes\.ColumnTypologyFilter\`1')

The root of the filter chain\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The column unique ids in chain order, or null when the chain is null or names no column at all\.

<a name='DiGi.GIS.Query.ConfusionMatrix_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_)'></a>

## Query\.ConfusionMatrix\<TEnum\>\(this IEnumerable\<TEnum\>, IEnumerable\<TEnum\>\) Method

Returns the confusion matrix of a classification, keyed reference value then predicted value\.

The two sequences are paired by position. Every value that occurs on either side becomes both a row and a column, and missing cells are present with a count of 0, so the matrix is square. Pairs are counted as given; filtering (for example of undefined labels) is left to the caller.

```csharp
public static System.Collections.Generic.Dictionary<TEnum,System.Collections.Generic.Dictionary<TEnum,int>>? ConfusionMatrix<TEnum>(this System.Collections.Generic.IEnumerable<TEnum>? references, System.Collections.Generic.IEnumerable<TEnum>? predictions)
    where TEnum : struct, System.Enum;
```
#### Type parameters

<a name='DiGi.GIS.Query.ConfusionMatrix_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_).TEnum'></a>

`TEnum`

The class enumeration\.
#### Parameters

<a name='DiGi.GIS.Query.ConfusionMatrix_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_).references'></a>

`references` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[TEnum](DiGi.GIS.md#DiGi.GIS.Query.ConfusionMatrix_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_).TEnum 'DiGi\.GIS\.Query\.ConfusionMatrix\<TEnum\>\(this System\.Collections\.Generic\.IEnumerable\<TEnum\>, System\.Collections\.Generic\.IEnumerable\<TEnum\>\)\.TEnum')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The reference \(true\) class of each item\.

<a name='DiGi.GIS.Query.ConfusionMatrix_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_).predictions'></a>

`predictions` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[TEnum](DiGi.GIS.md#DiGi.GIS.Query.ConfusionMatrix_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_).TEnum 'DiGi\.GIS\.Query\.ConfusionMatrix\<TEnum\>\(this System\.Collections\.Generic\.IEnumerable\<TEnum\>, System\.Collections\.Generic\.IEnumerable\<TEnum\>\)\.TEnum')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The predicted class of each item, in the order of [references](DiGi.GIS.md#DiGi.GIS.Query.ConfusionMatrix_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_).references 'DiGi\.GIS\.Query\.ConfusionMatrix\<TEnum\>\(this System\.Collections\.Generic\.IEnumerable\<TEnum\>, System\.Collections\.Generic\.IEnumerable\<TEnum\>\)\.references')\.

#### Returns
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[TEnum](DiGi.GIS.md#DiGi.GIS.Query.ConfusionMatrix_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_).TEnum 'DiGi\.GIS\.Query\.ConfusionMatrix\<TEnum\>\(this System\.Collections\.Generic\.IEnumerable\<TEnum\>, System\.Collections\.Generic\.IEnumerable\<TEnum\>\)\.TEnum')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[TEnum](DiGi.GIS.md#DiGi.GIS.Query.ConfusionMatrix_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_).TEnum 'DiGi\.GIS\.Query\.ConfusionMatrix\<TEnum\>\(this System\.Collections\.Generic\.IEnumerable\<TEnum\>, System\.Collections\.Generic\.IEnumerable\<TEnum\>\)\.TEnum')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')  
The counts keyed reference then prediction, or null when either sequence is null or their lengths differ\.

<a name='DiGi.GIS.Query.Contains(thisDiGi.GIS.Classes.StatisticalDataCollection,DiGi.BDL.Enums.Variable)'></a>

## Query\.Contains\(this StatisticalDataCollection, Variable\) Method

Determines whether the specified statistical data collection contains a record associated with the provided variable\.

```csharp
public static bool Contains(this DiGi.GIS.Classes.StatisticalDataCollection statisticalDataCollection, DiGi.BDL.Enums.Variable variable);
```
#### Parameters

<a name='DiGi.GIS.Query.Contains(thisDiGi.GIS.Classes.StatisticalDataCollection,DiGi.BDL.Enums.Variable).statisticalDataCollection'></a>

`statisticalDataCollection` [StatisticalDataCollection](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalDataCollection 'DiGi\.GIS\.Classes\.StatisticalDataCollection')

The statistical data collection to search\.

<a name='DiGi.GIS.Query.Contains(thisDiGi.GIS.Classes.StatisticalDataCollection,DiGi.BDL.Enums.Variable).variable'></a>

`variable` [DiGi\.BDL\.Enums\.Variable](https://learn.microsoft.com/en-us/dotnet/api/digi.bdl.enums.variable 'DiGi\.BDL\.Enums\.Variable')

The variable used as a reference for searching within the collection\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the collection contains a record matching the variable's reference; otherwise, false\.

<a name='DiGi.GIS.Query.ContentHash(thisbyte[])'></a>

## Query\.ContentHash\(this byte\[\]\) Method

Computes the SHA\-256 of a byte array as lowercase hexadecimal\.

Used to recognise one served orthophoto image behind several requested times. Hash only a response already classified as an image with content: every uniform blank tile of a given size has the same hash.

```csharp
public static string? ContentHash(this byte[]? bytes);
```
#### Parameters

<a name='DiGi.GIS.Query.ContentHash(thisbyte[]).bytes'></a>

`bytes` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The bytes to hash\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The 64\-character hash, or null when the array is null\.

<a name='DiGi.GIS.Query.ContentRunEndYears(thisSystem.Collections.Generic.IDictionary_int,byte[]_)'></a>

## Query\.ContentRunEndYears\(this IDictionary\<int,byte\[\]\>\) Method

Gets, for every requested year, the last year of the run of consecutive requested years that returned the same image\.

This is the year an image is dated against ([AcquisitionOrtoSheet\(this IEnumerable&lt;OrtoSheet&gt;, Point2D, int\)](DiGi.GIS.md#DiGi.GIS.Query.AcquisitionOrtoSheet(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,DiGi.Geometry.Planar.Classes.Point2D,int) 'DiGi\.GIS\.Query\.AcquisitionOrtoSheet\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.OrtoSheet\>, DiGi\.Geometry\.Planar\.Classes\.Point2D, int\)')), not the year it was first requested for. The time-enabled WMS can serve a photograph under a year before the index date of its sheet: in county 1465, 23 of 277 runs began before their sheet's year (for example requests 2006–2010 all answered the sheet filed under 2007, whose index date is a year placeholder; DiGi.GIS#17). Dating by the first year would give such an image the previous sheet's date, while the last year of the run still lies in or after the sheet's year.

The content is compared by [ContentHash\(this byte\[\]\)](DiGi.GIS.md#DiGi.GIS.Query.ContentHash(thisbyte[]) 'DiGi\.GIS\.Query\.ContentHash\(this byte\[\]\)'). A run is broken by a different image or by a year missing from the dictionary.

```csharp
public static System.Collections.Generic.Dictionary<int,int>? ContentRunEndYears(this System.Collections.Generic.IDictionary<int,byte[]>? bytesDictionary);
```
#### Parameters

<a name='DiGi.GIS.Query.ContentRunEndYears(thisSystem.Collections.Generic.IDictionary_int,byte[]_).bytesDictionary'></a>

`bytesDictionary` [System\.Collections\.Generic\.IDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')

The images by requested year\.

#### Returns
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')  
The last year of each year's run, or null when the input is null\.

<a name='DiGi.GIS.Query.Coordinates(thisDiGi.Geometry.Planar.Classes.Point2D)'></a>

## Query\.Coordinates\(this Point2D\) Method

Converts a point from EPSG:2180 to WGS 84 geographic coordinates\.

The converted point carries the longitude as X and the latitude as Y, so the [Coordinates\(this Point2D\)](DiGi.GIS.md#DiGi.GIS.Query.Coordinates(thisDiGi.Geometry.Planar.Classes.Point2D) 'DiGi\.GIS\.Query\.Coordinates\(this DiGi\.Geometry\.Planar\.Classes\.Point2D\)') take the latitude first. This method exists so the latitude/longitude swap lives in one place; callers that only need the converted point call ToEPSG4326.

```csharp
public static DiGi.Core.Classes.Coordinates? Coordinates(this DiGi.Geometry.Planar.Classes.Point2D? point2D);
```
#### Parameters

<a name='DiGi.GIS.Query.Coordinates(thisDiGi.Geometry.Planar.Classes.Point2D).point2D'></a>

`point2D` [DiGi\.Geometry\.Planar\.Classes\.Point2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.point2d 'DiGi\.Geometry\.Planar\.Classes\.Point2D')

The point in the EPSG:2180 coordinate system\.

#### Returns
[DiGi\.Core\.Classes\.Coordinates](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.coordinates 'DiGi\.Core\.Classes\.Coordinates')  
The WGS 84 coordinates of the point, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') if the point is null or the conversion fails\.

<a name='DiGi.GIS.Query.Directory(string,System.Collections.Generic.IEnumerable_string_,bool)'></a>

## Query\.Directory\(string, IEnumerable\<string\>, bool\) Method

Combines a base directory with a collection of directory names to form a full path, optionally verifying if the resulting directory exists on the disk\.

```csharp
public static string? Directory(string? directory, System.Collections.Generic.IEnumerable<string>? directoryNames, bool checkIfExists=false);
```
#### Parameters

<a name='DiGi.GIS.Query.Directory(string,System.Collections.Generic.IEnumerable_string_,bool).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The base directory path\.

<a name='DiGi.GIS.Query.Directory(string,System.Collections.Generic.IEnumerable_string_,bool).directoryNames'></a>

`directoryNames` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

A collection of additional directory names to append to the base path\.

<a name='DiGi.GIS.Query.Directory(string,System.Collections.Generic.IEnumerable_string_,bool).checkIfExists'></a>

`checkIfExists` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A boolean value indicating whether to verify the existence of the combined path; if set to true and the resulting path does not exist, the original base directory is returned\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The combined directory path if successful or valid, otherwise the original directory or null if the base directory is null or whitespace\.

<a name='DiGi.GIS.Query.Directory(thisDiGi.GIS.Classes.DirectoryNamesOptions,string,bool)'></a>

## Query\.Directory\(this DirectoryNamesOptions, string, bool\) Method

Combines a base directory with directory names provided via a [DirectoryNamesOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.DirectoryNamesOptions 'DiGi\.GIS\.Classes\.DirectoryNamesOptions') object, optionally verifying if the resulting directory exists on the disk\.

```csharp
public static string? Directory(this DiGi.GIS.Classes.DirectoryNamesOptions? directoryNamesOptions, string directory, bool checkIfExists=false);
```
#### Parameters

<a name='DiGi.GIS.Query.Directory(thisDiGi.GIS.Classes.DirectoryNamesOptions,string,bool).directoryNamesOptions'></a>

`directoryNamesOptions` [DirectoryNamesOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.DirectoryNamesOptions 'DiGi\.GIS\.Classes\.DirectoryNamesOptions')

The options object containing the list of directory names to append\.

<a name='DiGi.GIS.Query.Directory(thisDiGi.GIS.Classes.DirectoryNamesOptions,string,bool).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The base directory path\.

<a name='DiGi.GIS.Query.Directory(thisDiGi.GIS.Classes.DirectoryNamesOptions,string,bool).checkIfExists'></a>

`checkIfExists` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A boolean value indicating whether to verify the existence of the combined path; if set to true and the resulting path does not exist, the original base directory is returned\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The combined directory path if successful or valid, otherwise the original directory or null if the options object is null\.

<a name='DiGi.GIS.Query.Distance(double,double,double,double)'></a>

## Query\.Distance\(double, double, double, double\) Method

Calculates the great\-circle distance between two points on the Earth's surface using their latitude and longitude coordinates\.

```csharp
public static double Distance(double latitude_1, double longitude_1, double latitude_2, double longitude_2);
```
#### Parameters

<a name='DiGi.GIS.Query.Distance(double,double,double,double).latitude_1'></a>

`latitude_1` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The latitude of the first point in decimal degrees\.

<a name='DiGi.GIS.Query.Distance(double,double,double,double).longitude_1'></a>

`longitude_1` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The longitude of the first point in decimal degrees\.

<a name='DiGi.GIS.Query.Distance(double,double,double,double).latitude_2'></a>

`latitude_2` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The latitude of the second point in decimal degrees\.

<a name='DiGi.GIS.Query.Distance(double,double,double,double).longitude_2'></a>

`longitude_2` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The longitude of the second point in decimal degrees\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')  
The distance between the two points in meters, or [System\.Double\.NaN](https://learn.microsoft.com/en-us/dotnet/api/system.double.nan 'System\.Double\.NaN') if any of the input coordinates are NaN\.

<a name='DiGi.GIS.Query.ElevationAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.Point2D)'></a>

## Query\.ElevationAsync\(this HttpClient, Point2D\) Method

Asynchronously fetches the elevation for a 2D point using an HTTP client\.

The public GUGiK elevation service answers `0` (or `-0`) with HTTP 200 for coordinates outside its terrain model coverage (e.g. over the sea or across national borders) or over water bodies. This is treated as a no-data sentinel and resolved to null rather than a valid sea-level measurement.

```csharp
public static System.Threading.Tasks.Task<DiGi.Geometry.Spatial.Classes.Point3D?> ElevationAsync(this System.Net.Http.HttpClient? httpClient, DiGi.Geometry.Planar.Classes.Point2D? point2D);
```
#### Parameters

<a name='DiGi.GIS.Query.ElevationAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.Point2D).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The HTTP client used to send the request\.

<a name='DiGi.GIS.Query.ElevationAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.Point2D).point2D'></a>

`point2D` [DiGi\.Geometry\.Planar\.Classes\.Point2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.point2d 'DiGi\.Geometry\.Planar\.Classes\.Point2D')

The 2D point for which to retrieve the elevation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A 3D point containing the original 2D coordinates and the fetched elevation, or null if the query fails, parameters are null, or the service answers with the zero no\-data sentinel\.

<a name='DiGi.GIS.Query.ElevationAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.Point2D,int,System.TimeSpan,System.Threading.CancellationToken)'></a>

## Query\.ElevationAsync\(this HttpClient, Point2D, int, TimeSpan, CancellationToken\) Method

Asynchronously fetches the elevation for a 2D point, retrying conditions that are worth retrying\.

Unlike [ElevationAsync\(this HttpClient, Point2D\)](DiGi.GIS.md#DiGi.GIS.Query.ElevationAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.Point2D) 'DiGi\.GIS\.Query\.ElevationAsync\(this System\.Net\.Http\.HttpClient, DiGi\.Geometry\.Planar\.Classes\.Point2D\)'), which gives up on the first failure of any kind, this tells a transient condition apart from a genuine one through [IsTransient\(this HttpStatusCode\)](DiGi.GIS.md#DiGi.GIS.Query.IsTransient(thisSystem.Net.HttpStatusCode) 'DiGi\.GIS\.Query\.IsTransient\(this System\.Net\.HttpStatusCode\)') and sends the request again. That matters when many points are fetched at once: a service answering 429 to a burst would otherwise be recorded as a run of points that have no elevation, and nothing would go back for them.

The public GUGiK elevation service answers `0` (or `-0`) with HTTP 200 for coordinates outside its terrain model coverage or over water bodies. This is treated as a no-data sentinel and resolved to null rather than a valid measurement.

The delay doubles after each attempt, and a `Retry-After` the server sends takes the place of the delay for the attempt that follows it. An answer carrying content that is not a number is a considered answer and is not retried; an empty one is not an answer at all and is.

This path treats [System\.Net\.HttpStatusCode\.InternalServerError](https://learn.microsoft.com/en-us/dotnet/api/system.net.httpstatuscode.internalservererror 'System\.Net\.HttpStatusCode\.InternalServerError') as worth retrying, which the shared [IsTransient\(this HttpStatusCode\)](DiGi.GIS.md#DiGi.GIS.Query.IsTransient(thisSystem.Net.HttpStatusCode) 'DiGi\.GIS\.Query\.IsTransient\(this System\.Net\.HttpStatusCode\)') policy deliberately does not. A public elevation service asked for hundreds of thousands of single points answers 500 to load and answers correctly moments later, and points really were lost to giving up on it.

```csharp
public static System.Threading.Tasks.Task<DiGi.Geometry.Spatial.Classes.Point3D?> ElevationAsync(this System.Net.Http.HttpClient? httpClient, DiGi.Geometry.Planar.Classes.Point2D? point2D, int retryCount, System.TimeSpan retryDelay, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.Query.ElevationAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.Point2D,int,System.TimeSpan,System.Threading.CancellationToken).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The HTTP client used to send the request\.

<a name='DiGi.GIS.Query.ElevationAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.Point2D,int,System.TimeSpan,System.Threading.CancellationToken).point2D'></a>

`point2D` [DiGi\.Geometry\.Planar\.Classes\.Point2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.point2d 'DiGi\.Geometry\.Planar\.Classes\.Point2D')

The 2D point for which to retrieve the elevation\.

<a name='DiGi.GIS.Query.ElevationAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.Point2D,int,System.TimeSpan,System.Threading.CancellationToken).retryCount'></a>

`retryCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of times a transient failure is retried; zero sends the request once\.

<a name='DiGi.GIS.Query.ElevationAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.Point2D,int,System.TimeSpan,System.Threading.CancellationToken).retryDelay'></a>

`retryDelay` [System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

The delay before the first retry, doubling for each attempt after that\.

<a name='DiGi.GIS.Query.ElevationAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.Point2D,int,System.TimeSpan,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A 3D point containing the original 2D coordinates and the fetched elevation, or null if the query fails, parameters are null, or the service answers with the zero no\-data sentinel\.

<a name='DiGi.GIS.Query.ElevationsAsync(thisSystem.Net.Http.HttpClient,System.Collections.Generic.IEnumerable_DiGi.Geometry.Planar.Classes.Point2D_,int)'></a>

## Query\.ElevationsAsync\(this HttpClient, IEnumerable\<Point2D\>, int\) Method

Asynchronously retrieves elevation data for a collection of 2D points with concurrency throttling\.

Points that could not be resolved are left out of the result, so it does not line up with the input. Prefer [ElevationsAsync\(this HttpClient, IReadOnlyList&lt;Point2D&gt;, int, int, TimeSpan, CancellationToken\)](DiGi.GIS.md#DiGi.GIS.Query.ElevationsAsync(thisSystem.Net.Http.HttpClient,System.Collections.Generic.IReadOnlyList_DiGi.Geometry.Planar.Classes.Point2D_,int,int,System.TimeSpan,System.Threading.CancellationToken) 'DiGi\.GIS\.Query\.ElevationsAsync\(this System\.Net\.Http\.HttpClient, System\.Collections\.Generic\.IReadOnlyList\<DiGi\.Geometry\.Planar\.Classes\.Point2D\>, int, int, System\.TimeSpan, System\.Threading\.CancellationToken\)') where each answer has to be matched back to the point it was asked for, or where a failing service should be retried rather than reported as points that have no elevation.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Geometry.Spatial.Classes.Point3D>?> ElevationsAsync(this System.Net.Http.HttpClient? httpClient, System.Collections.Generic.IEnumerable<DiGi.Geometry.Planar.Classes.Point2D>? point2Ds, int maxConcurrentRequests=10);
```
#### Parameters

<a name='DiGi.GIS.Query.ElevationsAsync(thisSystem.Net.Http.HttpClient,System.Collections.Generic.IEnumerable_DiGi.Geometry.Planar.Classes.Point2D_,int).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The HTTP client instance used for sending requests\.

<a name='DiGi.GIS.Query.ElevationsAsync(thisSystem.Net.Http.HttpClient,System.Collections.Generic.IEnumerable_DiGi.Geometry.Planar.Classes.Point2D_,int).point2Ds'></a>

`point2Ds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Geometry\.Planar\.Classes\.Point2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.point2d 'DiGi\.Geometry\.Planar\.Classes\.Point2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The collection of 2D points to query elevation for\.

<a name='DiGi.GIS.Query.ElevationsAsync(thisSystem.Net.Http.HttpClient,System.Collections.Generic.IEnumerable_DiGi.Geometry.Planar.Classes.Point2D_,int).maxConcurrentRequests'></a>

`maxConcurrentRequests` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Maximum number of concurrent HTTP requests allowed\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A list of 3D points containing elevation data, or null if input parameters are null\.

<a name='DiGi.GIS.Query.ElevationsAsync(thisSystem.Net.Http.HttpClient,System.Collections.Generic.IReadOnlyList_DiGi.Geometry.Planar.Classes.Point2D_,int,int,System.TimeSpan,System.Threading.CancellationToken)'></a>

## Query\.ElevationsAsync\(this HttpClient, IReadOnlyList\<Point2D\>, int, int, TimeSpan, CancellationToken\) Method

Asynchronously retrieves elevation data for a list of 2D points, keeping the answers in step with the points they were asked for\.

The result has one entry per input point, at the same position, and holds null wherever the elevation could not be retrieved. A caller can therefore act on the points that failed - count them, report them, come back for them - instead of only seeing that fewer answers arrived than were asked for.

Transient failures are retried through [ElevationAsync\(this HttpClient, Point2D, int, TimeSpan, CancellationToken\)](DiGi.GIS.md#DiGi.GIS.Query.ElevationAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.Point2D,int,System.TimeSpan,System.Threading.CancellationToken) 'DiGi\.GIS\.Query\.ElevationAsync\(this System\.Net\.Http\.HttpClient, DiGi\.Geometry\.Planar\.Classes\.Point2D, int, System\.TimeSpan, System\.Threading\.CancellationToken\)'), with the delay of each request staggered so that a burst rejected all at once does not retry all at once.

Every point is one request, so this holds the whole list in flight against [maxConcurrentRequests](DiGi.GIS.md#DiGi.GIS.Query.ElevationsAsync(thisSystem.Net.Http.HttpClient,System.Collections.Generic.IReadOnlyList_DiGi.Geometry.Planar.Classes.Point2D_,int,int,System.TimeSpan,System.Threading.CancellationToken).maxConcurrentRequests 'DiGi\.GIS\.Query\.ElevationsAsync\(this System\.Net\.Http\.HttpClient, System\.Collections\.Generic\.IReadOnlyList\<DiGi\.Geometry\.Planar\.Classes\.Point2D\>, int, int, System\.TimeSpan, System\.Threading\.CancellationToken\)\.maxConcurrentRequests') and does not divide it up. A caller working through a large area should pass it a batch at a time.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Geometry.Spatial.Classes.Point3D?>?> ElevationsAsync(this System.Net.Http.HttpClient? httpClient, System.Collections.Generic.IReadOnlyList<DiGi.Geometry.Planar.Classes.Point2D>? point2Ds, int maxConcurrentRequests, int retryCount, System.TimeSpan retryDelay, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.Query.ElevationsAsync(thisSystem.Net.Http.HttpClient,System.Collections.Generic.IReadOnlyList_DiGi.Geometry.Planar.Classes.Point2D_,int,int,System.TimeSpan,System.Threading.CancellationToken).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The HTTP client instance used for sending requests\.

<a name='DiGi.GIS.Query.ElevationsAsync(thisSystem.Net.Http.HttpClient,System.Collections.Generic.IReadOnlyList_DiGi.Geometry.Planar.Classes.Point2D_,int,int,System.TimeSpan,System.Threading.CancellationToken).point2Ds'></a>

`point2Ds` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[DiGi\.Geometry\.Planar\.Classes\.Point2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.point2d 'DiGi\.Geometry\.Planar\.Classes\.Point2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The list of 2D points to query elevation for\.

<a name='DiGi.GIS.Query.ElevationsAsync(thisSystem.Net.Http.HttpClient,System.Collections.Generic.IReadOnlyList_DiGi.Geometry.Planar.Classes.Point2D_,int,int,System.TimeSpan,System.Threading.CancellationToken).maxConcurrentRequests'></a>

`maxConcurrentRequests` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Maximum number of concurrent HTTP requests allowed; values below one are treated as one\.

<a name='DiGi.GIS.Query.ElevationsAsync(thisSystem.Net.Http.HttpClient,System.Collections.Generic.IReadOnlyList_DiGi.Geometry.Planar.Classes.Point2D_,int,int,System.TimeSpan,System.Threading.CancellationToken).retryCount'></a>

`retryCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of times a transient failure is retried for each point; zero sends each request once\.

<a name='DiGi.GIS.Query.ElevationsAsync(thisSystem.Net.Http.HttpClient,System.Collections.Generic.IReadOnlyList_DiGi.Geometry.Planar.Classes.Point2D_,int,int,System.TimeSpan,System.Threading.CancellationToken).retryDelay'></a>

`retryDelay` [System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

The delay before the first retry, doubling for each attempt after that\.

<a name='DiGi.GIS.Query.ElevationsAsync(thisSystem.Net.Http.HttpClient,System.Collections.Generic.IReadOnlyList_DiGi.Geometry.Planar.Classes.Point2D_,int,int,System.TimeSpan,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A list of 3D points the same length as the input, holding null at the position of every point that could not be resolved, or null if input parameters are null\.

<a name='DiGi.GIS.Query.EPWFile(thisDiGi.Geometry.Planar.Classes.Point2D,System.Collections.Generic.IEnumerable_DiGi.EPW.Classes.EPWFile_,double)'></a>

## Query\.EPWFile\(this Point2D, IEnumerable\<EPWFile\>, double\) Method

Finds the nearest EPW file based on a given 2D point\.

```csharp
public static DiGi.EPW.Classes.EPWFile? EPWFile(this DiGi.Geometry.Planar.Classes.Point2D? point2D, System.Collections.Generic.IEnumerable<DiGi.EPW.Classes.EPWFile>? ePWFiles, out double distance);
```
#### Parameters

<a name='DiGi.GIS.Query.EPWFile(thisDiGi.Geometry.Planar.Classes.Point2D,System.Collections.Generic.IEnumerable_DiGi.EPW.Classes.EPWFile_,double).point2D'></a>

`point2D` [DiGi\.Geometry\.Planar\.Classes\.Point2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.point2d 'DiGi\.Geometry\.Planar\.Classes\.Point2D')

The source 2D coordinate to search from\.

<a name='DiGi.GIS.Query.EPWFile(thisDiGi.Geometry.Planar.Classes.Point2D,System.Collections.Generic.IEnumerable_DiGi.EPW.Classes.EPWFile_,double).ePWFiles'></a>

`ePWFiles` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.EPW\.Classes\.EPWFile](https://learn.microsoft.com/en-us/dotnet/api/digi.epw.classes.epwfile 'DiGi\.EPW\.Classes\.EPWFile')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

A collection of available EPW files to evaluate\.

<a name='DiGi.GIS.Query.EPWFile(thisDiGi.Geometry.Planar.Classes.Point2D,System.Collections.Generic.IEnumerable_DiGi.EPW.Classes.EPWFile_,double).distance'></a>

`distance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

When this method returns, contains the distance between the input point and the nearest EPW file; otherwise, NaN\.

#### Returns
[DiGi\.EPW\.Classes\.EPWFile](https://learn.microsoft.com/en-us/dotnet/api/digi.epw.classes.epwfile 'DiGi\.EPW\.Classes\.EPWFile')  
The closest [EPWFile\(this Point2D, IEnumerable&lt;EPWFile&gt;, double\)](DiGi.GIS.md#DiGi.GIS.Query.EPWFile(thisDiGi.Geometry.Planar.Classes.Point2D,System.Collections.Generic.IEnumerable_DiGi.EPW.Classes.EPWFile_,double) 'DiGi\.GIS\.Query\.EPWFile\(this DiGi\.Geometry\.Planar\.Classes\.Point2D, System\.Collections\.Generic\.IEnumerable\<DiGi\.EPW\.Classes\.EPWFile\>, double\)') found in the provided collection, or null if no suitable file is found or inputs are invalid\.

<a name='DiGi.GIS.Query.FileName(string,string,string,double)'></a>

## Query\.FileName\(string, string, string, double\) Method

Generates a unique filename by appending an incrementing index until a file that either does not exist or is smaller than the specified maximum size is found\.

```csharp
public static string? FileName(string? directory, string? fileName, string? extension, double maxFileSize);
```
#### Parameters

<a name='DiGi.GIS.Query.FileName(string,string,string,double).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The directory path where the files are located\.

<a name='DiGi.GIS.Query.FileName(string,string,string,double).fileName'></a>

`fileName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The base name of the file\.

<a name='DiGi.GIS.Query.FileName(string,string,string,double).extension'></a>

`extension` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file extension to be appended to the filename\.

<a name='DiGi.GIS.Query.FileName(string,string,string,double).maxFileSize'></a>

`maxFileSize` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The maximum allowable size of the file in bytes\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
A unique filename string if successful; otherwise, null if the directory or fileName is null or whitespace\.

<a name='DiGi.GIS.Query.IsCity(thisDiGi.GIS.Classes.AdministrativeSubdivision)'></a>

## Query\.IsCity\(this AdministrativeSubdivision\) Method

Determines whether the specified administrative subdivision represents a city\.

```csharp
public static bool IsCity(this DiGi.GIS.Classes.AdministrativeSubdivision administrativeSubdivision);
```
#### Parameters

<a name='DiGi.GIS.Query.IsCity(thisDiGi.GIS.Classes.AdministrativeSubdivision).administrativeSubdivision'></a>

`administrativeSubdivision` [AdministrativeSubdivision](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeSubdivision 'DiGi\.GIS\.Classes\.AdministrativeSubdivision')

The administrative subdivision to evaluate\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the administrative subdivision is not null and its type is urban; otherwise, false\.

<a name='DiGi.GIS.Query.IsCity(thisDiGi.GIS.Enums.AdministrativeSubdivisionType)'></a>

## Query\.IsCity\(this AdministrativeSubdivisionType\) Method

Determines whether the specified administrative subdivision type represents a city\.

```csharp
public static bool IsCity(this DiGi.GIS.Enums.AdministrativeSubdivisionType administrativeSubdivisionType);
```
#### Parameters

<a name='DiGi.GIS.Query.IsCity(thisDiGi.GIS.Enums.AdministrativeSubdivisionType).administrativeSubdivisionType'></a>

`administrativeSubdivisionType` [AdministrativeSubdivisionType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.AdministrativeSubdivisionType 'DiGi\.GIS\.Enums\.AdministrativeSubdivisionType')

The administrative subdivision type to evaluate\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the administrative subdivision type is urban; otherwise, false\.

<a name='DiGi.GIS.Query.IsOccupied(thisDiGi.GIS.Classes.Building2D)'></a>

## Query\.IsOccupied\(this Building2D\) Method

Determines whether a building is occupied based on its phase, general function, and specific functions\.

```csharp
public static bool IsOccupied(this DiGi.GIS.Classes.Building2D? building2D);
```
#### Parameters

<a name='DiGi.GIS.Query.IsOccupied(thisDiGi.GIS.Classes.Building2D).building2D'></a>

`building2D` [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

The building object to evaluate\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the building meets all occupancy criteria; otherwise, false\.

<a name='DiGi.GIS.Query.IsOrtoImage(thisbyte[])'></a>

## Query\.IsOrtoImage\(this byte\[\]\) Method

Determines whether a WMS response body is an image \(JPEG or PNG\) rather than an OGC service exception document\.

A service exception arrives with HTTP 200, so the status code says nothing. This is the first of the three classification steps (exception, blank, content hash) and reads only the leading signature bytes.

```csharp
public static bool IsOrtoImage(this byte[]? bytes);
```
#### Parameters

<a name='DiGi.GIS.Query.IsOrtoImage(thisbyte[]).bytes'></a>

`bytes` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The response body\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True for a JPEG or PNG signature; otherwise, false\.

<a name='DiGi.GIS.Query.IsOrtoJpegBlank(thisbyte[])'></a>

## Query\.IsOrtoJpegBlank\(this byte\[\]\) Method

Determines whether an orthophoto JPEG tile is blank, that is of one uniform colour, within [Tolerance](DiGi.GIS.Constants.md#DiGi.GIS.Constants.OrtoBlank.Tolerance 'DiGi\.GIS\.Constants\.OrtoBlank\.Tolerance')\.

This is the second of the three classification steps (exception, blank, content hash) for hosts that carry no image library: see [IsOrtoJpegBlank\(this byte\[\], int\)](DiGi.GIS.md#DiGi.GIS.Query.IsOrtoJpegBlank(thisbyte[],int) 'DiGi\.GIS\.Query\.IsOrtoJpegBlank\(this byte\[\], int\)').

```csharp
public static bool IsOrtoJpegBlank(this byte[]? bytes);
```
#### Parameters

<a name='DiGi.GIS.Query.IsOrtoJpegBlank(thisbyte[]).bytes'></a>

`bytes` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The encoded JPEG tile\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the tile is uniform; false when it has content, is not a baseline JPEG, or cannot be parsed\.

<a name='DiGi.GIS.Query.IsOrtoJpegBlank(thisbyte[],int)'></a>

## Query\.IsOrtoJpegBlank\(this byte\[\], int\) Method

Determines whether an orthophoto JPEG tile is blank, that is of one uniform colour, without decoding pixels\.

The GUGiK WMS answers a missing or flaky epoch with HTTP 200 and a valid uniform white JPEG, so [IsOrtoImage\(this byte\[\]\)](DiGi.GIS.md#DiGi.GIS.Query.IsOrtoImage(thisbyte[]) 'DiGi\.GIS\.Query\.IsOrtoImage\(this byte\[\]\)') cannot tell it from imagery. This check reads only the entropy-coded coefficients of a baseline (SOF0) JPEG: a tile is blank when every AC coefficient of every 8 × 8 block is zero (each block is flat) and, per colour component, the dequantised block means (DC / 8) spread by no more than [tolerance](DiGi.GIS.md#DiGi.GIS.Query.IsOrtoJpegBlank(thisbyte[],int).tolerance 'DiGi\.GIS\.Query\.IsOrtoJpegBlank\(this byte\[\], int\)\.tolerance'). A tile that is only partly empty - a mosaic that includes uncovered ground, filled black by the service - is not blank.

Real imagery is rejected at its first non-flat block, so the cost is a few blocks for content and one pass over the (small) scan for a blank. Progressive, lossless or hierarchical JPEG, PNG, and any malformed stream answer false: an undecidable payload is never classified as blank. The pixel-based `DiGi.GIS.Emgu.CV.Query.IsOrtoBlank` remains the reference where Emgu is available.

```csharp
public static bool IsOrtoJpegBlank(this byte[]? bytes, int tolerance);
```
#### Parameters

<a name='DiGi.GIS.Query.IsOrtoJpegBlank(thisbyte[],int).bytes'></a>

`bytes` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The encoded JPEG tile\.

<a name='DiGi.GIS.Query.IsOrtoJpegBlank(thisbyte[],int).tolerance'></a>

`tolerance` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The largest per\-component spread of the block means, on 0–255, that still counts as uniform\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the tile is uniform; false when it has content, is not a baseline JPEG, or cannot be parsed\.

<a name='DiGi.GIS.Query.IsResidential(thisDiGi.GIS.Classes.Building2D)'></a>

## Query\.IsResidential\(this Building2D\) Method

Determines whether the specified building is a residential building based on its general and specific functions\.

```csharp
public static bool IsResidential(this DiGi.GIS.Classes.Building2D? building2D);
```
#### Parameters

<a name='DiGi.GIS.Query.IsResidential(thisDiGi.GIS.Classes.Building2D).building2D'></a>

`building2D` [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

The building object to evaluate\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the building is identified as residential; otherwise, false\.

<a name='DiGi.GIS.Query.IsTransient(thisSystem.Net.HttpStatusCode)'></a>

## Query\.IsTransient\(this HttpStatusCode\) Method

Determines whether a response status represents a transient condition that is worth retrying\.

Transient means the request may well succeed if sent again unchanged: the gateway lost its upstream (502), the service is unavailable or restarting (503), the gateway timed out waiting (504), the server asked the client to retry (408, 429).

Everything else is treated as a genuine fault and fails on the first attempt. In particular [System\.Net\.HttpStatusCode\.InternalServerError](https://learn.microsoft.com/en-us/dotnet/api/system.net.httpstatuscode.internalservererror 'System\.Net\.HttpStatusCode\.InternalServerError') is NOT transient - retrying only repeats whatever the server already failed at.

This deliberately duplicates `DiGi.WebAPI.Query.IsTransient` rather than calling it. That assembly targets a current .NET and this one targets netstandard2.0, so it cannot be referenced from here. Keep the two in step if either is extended.

```csharp
public static bool IsTransient(this System.Net.HttpStatusCode httpStatusCode);
```
#### Parameters

<a name='DiGi.GIS.Query.IsTransient(thisSystem.Net.HttpStatusCode).httpStatusCode'></a>

`httpStatusCode` [System\.Net\.HttpStatusCode](https://learn.microsoft.com/en-us/dotnet/api/system.net.httpstatuscode 'System\.Net\.HttpStatusCode')

The status returned by the server\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the request should be retried; otherwise, false\.

<a name='DiGi.GIS.Query.IsUrban(thisDiGi.GIS.Enums.MunicipalityType)'></a>

## Query\.IsUrban\(this MunicipalityType\) Method

Determines whether the specified municipality type is considered urban\.

```csharp
public static bool IsUrban(this DiGi.GIS.Enums.MunicipalityType municipalityType);
```
#### Parameters

<a name='DiGi.GIS.Query.IsUrban(thisDiGi.GIS.Enums.MunicipalityType).municipalityType'></a>

`municipalityType` [MunicipalityType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.MunicipalityType 'DiGi\.GIS\.Enums\.MunicipalityType')

The municipality type to evaluate\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the municipality type is urban; otherwise, false\.

<a name='DiGi.GIS.Query.LatestPredictedYearBuilt(string,DiGi.GIS.Classes.Building2D)'></a>

## Query\.LatestPredictedYearBuilt\(string, Building2D\) Method

Retrieves the latest predicted year built for a specific building from a specified directory\.

```csharp
public static System.Nullable<short> LatestPredictedYearBuilt(string? directory, DiGi.GIS.Classes.Building2D? builidng2D);
```
#### Parameters

<a name='DiGi.GIS.Query.LatestPredictedYearBuilt(string,DiGi.GIS.Classes.Building2D).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path to the directory containing the data\.

<a name='DiGi.GIS.Query.LatestPredictedYearBuilt(string,DiGi.GIS.Classes.Building2D).builidng2D'></a>

`builidng2D` [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

The building object to query\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int16](https://learn.microsoft.com/en-us/dotnet/api/system.int16 'System\.Int16')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The latest predicted year built as a short, or null if not found or inputs are invalid\.

<a name='DiGi.GIS.Query.LatestPredictedYearBuilt(thisDiGi.GIS.Classes.GISModelFile,DiGi.GIS.Classes.Building2D)'></a>

## Query\.LatestPredictedYearBuilt\(this GISModelFile, Building2D\) Method

Retrieves the latest predicted year built for a specific building from the GIS model file\.

```csharp
public static System.Nullable<short> LatestPredictedYearBuilt(this DiGi.GIS.Classes.GISModelFile? gISModelFile, DiGi.GIS.Classes.Building2D? builidng2D);
```
#### Parameters

<a name='DiGi.GIS.Query.LatestPredictedYearBuilt(thisDiGi.GIS.Classes.GISModelFile,DiGi.GIS.Classes.Building2D).gISModelFile'></a>

`gISModelFile` [GISModelFile](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelFile 'DiGi\.GIS\.Classes\.GISModelFile')

The GIS model file containing the data\.

<a name='DiGi.GIS.Query.LatestPredictedYearBuilt(thisDiGi.GIS.Classes.GISModelFile,DiGi.GIS.Classes.Building2D).builidng2D'></a>

`builidng2D` [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

The building object to query\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int16](https://learn.microsoft.com/en-us/dotnet/api/system.int16 'System\.Int16')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The latest predicted year built as a short, or null if not found or inputs are invalid\.

<a name='DiGi.GIS.Query.MostFrequentPredictedYearBuilt(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.YearBuiltData_)'></a>

## Query\.MostFrequentPredictedYearBuilt\(this IEnumerable\<YearBuiltData\>\) Method

Returns the most frequent predicted year built across every prediction stored in the given year built data\.

A building may hold several stored records, each carrying several predictions, so the count spans every prediction of every record. The year with the greatest count wins; a count tie goes to the year whose newest prediction is the most recent, and two years sharing both count and recency to the greater year, so a re-run that stores one more prediction is answered deterministically.

Two stored records are two votes by design, so a re-run that stores a second record for the building is a second opinion rather than a duplicate.

```csharp
public static DiGi.GIS.Classes.PredictedYearBuilt? MostFrequentPredictedYearBuilt(this System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.YearBuiltData>? yearBuiltDatas);
```
#### Parameters

<a name='DiGi.GIS.Query.MostFrequentPredictedYearBuilt(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.YearBuiltData_).yearBuiltDatas'></a>

`yearBuiltDatas` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[YearBuiltData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuiltData 'DiGi\.GIS\.Classes\.YearBuiltData')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The stored year built data of one building, or null\.

#### Returns
[PredictedYearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.PredictedYearBuilt 'DiGi\.GIS\.Classes\.PredictedYearBuilt')  
The most frequent prediction, or null when no prediction is stored\.

<a name='DiGi.GIS.Query.MostFrequentUserYearBuilt(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.YearBuiltData_)'></a>

## Query\.MostFrequentUserYearBuilt\(this IEnumerable\<YearBuiltData\>\) Method

Returns the most frequent user\-entered year built across every user entry stored in the given year built data\.

Only entries recorded as an exact year take part in the count; entries recorded as a bound (at or before, after) are bounds rather than years and are skipped. The year with the greatest count wins; a count tie goes to the year whose newest entry is the most recent, a missing timestamp counting as the oldest, and two years sharing both count and recency to the greater year, so a re-run that stores one more entry is answered deterministically.

```csharp
public static DiGi.GIS.Classes.UserYearBuilt? MostFrequentUserYearBuilt(this System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.YearBuiltData>? yearBuiltDatas);
```
#### Parameters

<a name='DiGi.GIS.Query.MostFrequentUserYearBuilt(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.YearBuiltData_).yearBuiltDatas'></a>

`yearBuiltDatas` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[YearBuiltData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuiltData 'DiGi\.GIS\.Classes\.YearBuiltData')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The stored year built data of one building, or null\.

#### Returns
[UserYearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.UserYearBuilt 'DiGi\.GIS\.Classes\.UserYearBuilt')  
The most frequent exact user entry, or null when none is stored\.

<a name='DiGi.GIS.Query.MunicipalityType(thisDiGi.GIS.Classes.StatisticalUnit)'></a>

## Query\.MunicipalityType\(this StatisticalUnit\) Method

Determines the municipality type based on the provided statistical unit\.

```csharp
public static System.Nullable<DiGi.GIS.Enums.MunicipalityType> MunicipalityType(this DiGi.GIS.Classes.StatisticalUnit statisticalUnit);
```
#### Parameters

<a name='DiGi.GIS.Query.MunicipalityType(thisDiGi.GIS.Classes.StatisticalUnit).statisticalUnit'></a>

`statisticalUnit` [StatisticalUnit](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalUnit 'DiGi\.GIS\.Classes\.StatisticalUnit')

The statistical unit to evaluate\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[MunicipalityType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.MunicipalityType 'DiGi\.GIS\.Enums\.MunicipalityType')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The corresponding [MunicipalityType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.MunicipalityType 'DiGi\.GIS\.Enums\.MunicipalityType') if applicable; otherwise, null\.

<a name='DiGi.GIS.Query.MunicipalityType(thisDiGi.GIS.Classes.UnitCode)'></a>

## Query\.MunicipalityType\(this UnitCode\) Method

Determines the municipality type based on the provided unit code\.

```csharp
public static System.Nullable<DiGi.GIS.Enums.MunicipalityType> MunicipalityType(this DiGi.GIS.Classes.UnitCode? unitCode);
```
#### Parameters

<a name='DiGi.GIS.Query.MunicipalityType(thisDiGi.GIS.Classes.UnitCode).unitCode'></a>

`unitCode` [UnitCode](DiGi.GIS.Classes.md#DiGi.GIS.Classes.UnitCode 'DiGi\.GIS\.Classes\.UnitCode')

The unit code to evaluate\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[MunicipalityType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.MunicipalityType 'DiGi\.GIS\.Enums\.MunicipalityType')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The corresponding [MunicipalityType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.MunicipalityType 'DiGi\.GIS\.Enums\.MunicipalityType') if applicable; otherwise, null\.

<a name='DiGi.GIS.Query.Occupancies(thisSystem.Collections.Generic.IReadOnlyList_double_,uint)'></a>

## Query\.Occupancies\(this IReadOnlyList\<double\>, uint\) Method

Distributes the population of a subdivision over its buildings in proportion to their occupancy areas\.

Each building receives `floor(occupancyArea × occupancy / Σ occupancyArea)`, raised to one only when the population is at least the number of buildings. An overshoot is removed one resident at a time from the buildings with the highest occupancy; a remainder is added one resident at a time to buildings drawn uniformly over all buildings (indices 0 … n − 1, with replacement) by a pseudo-random generator seeded with the number of buildings, so the result is reproducible for a given order of [occupancyAreas](DiGi.GIS.md#DiGi.GIS.Query.Occupancies(thisSystem.Collections.Generic.IReadOnlyList_double_,uint).occupancyAreas 'DiGi\.GIS\.Query\.Occupancies\(this System\.Collections\.Generic\.IReadOnlyList\<double\>, uint\)\.occupancyAreas'). The sum of the result always equals [occupancy](DiGi.GIS.md#DiGi.GIS.Query.Occupancies(thisSystem.Collections.Generic.IReadOnlyList_double_,uint).occupancy 'DiGi\.GIS\.Query\.Occupancies\(this System\.Collections\.Generic\.IReadOnlyList\<double\>, uint\)\.occupancy').

```csharp
public static System.Collections.Generic.List<uint> Occupancies(this System.Collections.Generic.IReadOnlyList<double>? occupancyAreas, uint occupancy);
```
#### Parameters

<a name='DiGi.GIS.Query.Occupancies(thisSystem.Collections.Generic.IReadOnlyList_double_,uint).occupancyAreas'></a>

`occupancyAreas` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The occupancy areas of the buildings \(see [OccupancyArea\(this Building2D\)](DiGi.GIS.md#DiGi.GIS.Query.OccupancyArea(thisDiGi.GIS.Classes.Building2D) 'DiGi\.GIS\.Query\.OccupancyArea\(this DiGi\.GIS\.Classes\.Building2D\)')\); every value must be positive\.

<a name='DiGi.GIS.Query.Occupancies(thisSystem.Collections.Generic.IReadOnlyList_double_,uint).occupancy'></a>

`occupancy` [System\.UInt32](https://learn.microsoft.com/en-us/dotnet/api/system.uint32 'System\.UInt32')

The population of the subdivision\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.UInt32](https://learn.microsoft.com/en-us/dotnet/api/system.uint32 'System\.UInt32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The occupancy of each building in the order of [occupancyAreas](DiGi.GIS.md#DiGi.GIS.Query.Occupancies(thisSystem.Collections.Generic.IReadOnlyList_double_,uint).occupancyAreas 'DiGi\.GIS\.Query\.Occupancies\(this System\.Collections\.Generic\.IReadOnlyList\<double\>, uint\)\.occupancyAreas'), or an empty list when there are no areas or their sum is not positive\.

<a name='DiGi.GIS.Query.OccupancyArea(thisDiGi.GIS.Classes.Building2D)'></a>

## Query\.OccupancyArea\(this Building2D\) Method

Gets the occupancy area of a building: the footprint area multiplied by the number of storeys, with a building of zero storeys counted as one storey\.

```csharp
public static System.Nullable<double> OccupancyArea(this DiGi.GIS.Classes.Building2D? building2D);
```
#### Parameters

<a name='DiGi.GIS.Query.OccupancyArea(thisDiGi.GIS.Classes.Building2D).building2D'></a>

`building2D` [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

The building to evaluate\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The occupancy area, or `null` when the building is not occupied \(see [IsOccupied\(this Building2D\)](DiGi.GIS.md#DiGi.GIS.Query.IsOccupied(thisDiGi.GIS.Classes.Building2D) 'DiGi\.GIS\.Query\.IsOccupied\(this DiGi\.GIS\.Classes\.Building2D\)')\), has no footprint, or its footprint area is not positive\.

<a name='DiGi.GIS.Query.OrtoDataRunEndYears(thisDiGi.GIS.Classes.OrtoDatas,int)'></a>

## Query\.OrtoDataRunEndYears\(this OrtoDatas, int\) Method

Gets, for every image of a stored \(reduced\) series, the last requested year of its run: the year before the next image's requested year, or [lastYear](DiGi.GIS.md#DiGi.GIS.Query.OrtoDataRunEndYears(thisDiGi.GIS.Classes.OrtoDatas,int).lastYear 'DiGi\.GIS\.Query\.OrtoDataRunEndYears\(this DiGi\.GIS\.Classes\.OrtoDatas, int\)\.lastYear') for the last image\.

This is the stored-series counterpart of [ContentRunEndYears\(this IDictionary&lt;int,byte\[\]&gt;\)](DiGi.GIS.md#DiGi.GIS.Query.ContentRunEndYears(thisSystem.Collections.Generic.IDictionary_int,byte[]_) 'DiGi\.GIS\.Query\.ContentRunEndYears\(this System\.Collections\.Generic\.IDictionary\<int,byte\[\]\>\)'). [Reduce\(\)](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatas.Reduce() 'DiGi\.GIS\.Classes\.OrtoDatas\.Reduce\(\)') drops consecutive identical images and keeps the first requested year, so a stored image stood for every year up to the next stored one. A requested year that failed to download is indistinguishable from a repeat; its run is then over-long, which can only move the date to a later sheet within the gap.

```csharp
public static System.Collections.Generic.Dictionary<System.DateTime,int>? OrtoDataRunEndYears(this DiGi.GIS.Classes.OrtoDatas? ortoDatas, int lastYear);
```
#### Parameters

<a name='DiGi.GIS.Query.OrtoDataRunEndYears(thisDiGi.GIS.Classes.OrtoDatas,int).ortoDatas'></a>

`ortoDatas` [OrtoDatas](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatas 'DiGi\.GIS\.Classes\.OrtoDatas')

The stored series\.

<a name='DiGi.GIS.Query.OrtoDataRunEndYears(thisDiGi.GIS.Classes.OrtoDatas,int).lastYear'></a>

`lastYear` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last year requested when the series was fetched \(`OrtoDatasOptions.Years`\)\.

#### Returns
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.DateTime](https://learn.microsoft.com/en-us/dotnet/api/system.datetime 'System\.DateTime')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')  
The last year of each image's run by its requested [DateTime](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoData.DateTime 'DiGi\.GIS\.Classes\.OrtoData\.DateTime'), or null when the series is null\.

<a name='DiGi.GIS.Query.OrtoDatas(thisDiGi.GIS.Classes.Building2D,string)'></a>

## Query\.OrtoDatas\(this Building2D, string\) Method

Retrieves the orthodata associated with the specified building from the provided directory\.

```csharp
public static DiGi.GIS.Classes.OrtoDatas? OrtoDatas(this DiGi.GIS.Classes.Building2D? building2D, string? directory);
```
#### Parameters

<a name='DiGi.GIS.Query.OrtoDatas(thisDiGi.GIS.Classes.Building2D,string).building2D'></a>

`building2D` [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

The building for which to retrieve orthodata\.

<a name='DiGi.GIS.Query.OrtoDatas(thisDiGi.GIS.Classes.Building2D,string).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path to the directory containing the orthodata files\.

#### Returns
[OrtoDatas](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatas 'DiGi\.GIS\.Classes\.OrtoDatas')  
The OrtoDatas object if found; otherwise, null\.

<a name='DiGi.GIS.Query.OrtoDatas(thisDiGi.GIS.Classes.OrtoRange,string)'></a>

## Query\.OrtoDatas\(this OrtoRange, string\) Method

Retrieves the orthodata associated with the specified ortho range from the provided directory\.

```csharp
public static DiGi.GIS.Classes.OrtoDatas? OrtoDatas(this DiGi.GIS.Classes.OrtoRange? ortoRange, string? directory);
```
#### Parameters

<a name='DiGi.GIS.Query.OrtoDatas(thisDiGi.GIS.Classes.OrtoRange,string).ortoRange'></a>

`ortoRange` [OrtoRange](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoRange 'DiGi\.GIS\.Classes\.OrtoRange')

The ortho range for which to retrieve orthodata\.

<a name='DiGi.GIS.Query.OrtoDatas(thisDiGi.GIS.Classes.OrtoRange,string).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path to the directory containing the orthodata files\.

#### Returns
[OrtoDatas](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatas 'DiGi\.GIS\.Classes\.OrtoDatas')  
The OrtoDatas object if found; otherwise, null\.

<a name='DiGi.GIS.Query.OrtoDatasBoundingBox2D(thisDiGi.GIS.Classes.Building2D,double,bool)'></a>

## Query\.OrtoDatasBoundingBox2D\(this Building2D, double, bool\) Method

Gets the area the orthophotos of a building show: its extents, widened, and made square when asked\.

```csharp
public static DiGi.Geometry.Planar.Classes.BoundingBox2D? OrtoDatasBoundingBox2D(this DiGi.GIS.Classes.Building2D? building2D, double offset=5.0, bool squared=false);
```
#### Parameters

<a name='DiGi.GIS.Query.OrtoDatasBoundingBox2D(thisDiGi.GIS.Classes.Building2D,double,bool).building2D'></a>

`building2D` [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

The building\.

<a name='DiGi.GIS.Query.OrtoDatasBoundingBox2D(thisDiGi.GIS.Classes.Building2D,double,bool).offset'></a>

`offset` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The offset distance to expand the bounding box around the building\.

<a name='DiGi.GIS.Query.OrtoDatasBoundingBox2D(thisDiGi.GIS.Classes.Building2D,double,bool).squared'></a>

`squared` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A value indicating whether the area should be forced into a square shape\.

#### Returns
[DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')  
The area, or null when the building has no geometry\.

<a name='DiGi.GIS.Query.OrtoDatasDictionary(string,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_)'></a>

## Query\.OrtoDatasDictionary\(string, IEnumerable\<Building2D\>\) Method

Retrieves a dictionary of OrtoDatas for a collection of Building2D objects from files in the specified directory\.

```csharp
public static System.Collections.Generic.Dictionary<DiGi.Core.Classes.GuidReference,DiGi.GIS.Classes.OrtoDatas>? OrtoDatasDictionary(string? directory, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.Building2D>? building2Ds);
```
#### Parameters

<a name='DiGi.GIS.Query.OrtoDatasDictionary(string,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path to the directory containing the OrtoDatas files\.

<a name='DiGi.GIS.Query.OrtoDatasDictionary(string,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_).building2Ds'></a>

`building2Ds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

A collection of Building2D objects used to derive references for lookup\.

#### Returns
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[DiGi\.Core\.Classes\.GuidReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidreference 'DiGi\.Core\.Classes\.GuidReference')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[OrtoDatas](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatas 'DiGi\.GIS\.Classes\.OrtoDatas')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')  
A dictionary where keys are GuidReference objects and values are the associated OrtoDatas objects; returns null if inputs are invalid\.

<a name='DiGi.GIS.Query.OrtoDatasDictionary(string,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_,System.Collections.Generic.Dictionary_DiGi.Core.Classes.GuidReference,string_)'></a>

## Query\.OrtoDatasDictionary\(string, IEnumerable\<Building2D\>, Dictionary\<GuidReference,string\>\) Method

Retrieves a dictionary of OrtoDatas for a collection of Building2D objects from files in the specified directory, and optionally returns the file paths\.

```csharp
public static System.Collections.Generic.Dictionary<DiGi.Core.Classes.GuidReference,DiGi.GIS.Classes.OrtoDatas>? OrtoDatasDictionary(string? directory, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.Building2D>? building2Ds, out System.Collections.Generic.Dictionary<DiGi.Core.Classes.GuidReference,string>? pathDictionary);
```
#### Parameters

<a name='DiGi.GIS.Query.OrtoDatasDictionary(string,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_,System.Collections.Generic.Dictionary_DiGi.Core.Classes.GuidReference,string_).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path to the directory containing the OrtoDatas files\.

<a name='DiGi.GIS.Query.OrtoDatasDictionary(string,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_,System.Collections.Generic.Dictionary_DiGi.Core.Classes.GuidReference,string_).building2Ds'></a>

`building2Ds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

A collection of Building2D objects used to derive references for lookup\.

<a name='DiGi.GIS.Query.OrtoDatasDictionary(string,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_,System.Collections.Generic.Dictionary_DiGi.Core.Classes.GuidReference,string_).pathDictionary'></a>

`pathDictionary` [System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[DiGi\.Core\.Classes\.GuidReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidreference 'DiGi\.Core\.Classes\.GuidReference')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')

When this method returns, contains a dictionary mapping GuidReference keys to their corresponding file paths\.

#### Returns
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[DiGi\.Core\.Classes\.GuidReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidreference 'DiGi\.Core\.Classes\.GuidReference')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[OrtoDatas](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatas 'DiGi\.GIS\.Classes\.OrtoDatas')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')  
A dictionary where keys are GuidReference objects and values are the associated OrtoDatas objects; returns null if inputs are invalid\.

<a name='DiGi.GIS.Query.OrtoDatasDictionary(string,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoRange_)'></a>

## Query\.OrtoDatasDictionary\(string, IEnumerable\<OrtoRange\>\) Method

Retrieves a dictionary of OrtoDatas for a collection of OrtoRange objects from files in the specified directory\.

```csharp
public static System.Collections.Generic.Dictionary<DiGi.Core.Classes.GuidReference,DiGi.GIS.Classes.OrtoDatas>? OrtoDatasDictionary(string? directory, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.OrtoRange>? ortoRanges);
```
#### Parameters

<a name='DiGi.GIS.Query.OrtoDatasDictionary(string,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoRange_).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path to the directory containing the OrtoDatas files\.

<a name='DiGi.GIS.Query.OrtoDatasDictionary(string,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoRange_).ortoRanges'></a>

`ortoRanges` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[OrtoRange](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoRange 'DiGi\.GIS\.Classes\.OrtoRange')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

A collection of OrtoRange objects used to derive references for lookup\.

#### Returns
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[DiGi\.Core\.Classes\.GuidReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidreference 'DiGi\.Core\.Classes\.GuidReference')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[OrtoDatas](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatas 'DiGi\.GIS\.Classes\.OrtoDatas')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')  
A dictionary where keys are GuidReference objects and values are the associated OrtoDatas objects; returns null if inputs are invalid\.

<a name='DiGi.GIS.Query.OrtoDatasDictionary(string,System.Collections.Generic.IEnumerable_string_)'></a>

## Query\.OrtoDatasDictionary\(string, IEnumerable\<string\>\) Method

Retrieves a dictionary of OrtoDatas based on provided references from files in the specified directory\.

```csharp
public static System.Collections.Generic.Dictionary<string,DiGi.GIS.Classes.OrtoDatas>? OrtoDatasDictionary(string? directory, System.Collections.Generic.IEnumerable<string>? references);
```
#### Parameters

<a name='DiGi.GIS.Query.OrtoDatasDictionary(string,System.Collections.Generic.IEnumerable_string_).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path to the directory containing the OrtoDatas files\.

<a name='DiGi.GIS.Query.OrtoDatasDictionary(string,System.Collections.Generic.IEnumerable_string_).references'></a>

`references` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

A collection of reference strings used to identify the required data\.

#### Returns
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[OrtoDatas](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatas 'DiGi\.GIS\.Classes\.OrtoDatas')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')  
A dictionary where keys are unique identifiers and values are the associated OrtoDatas objects; returns null if the directory is invalid or references are null\.

<a name='DiGi.GIS.Query.OrtoDatasDictionary(string,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.Dictionary_string,string_)'></a>

## Query\.OrtoDatasDictionary\(string, IEnumerable\<string\>, Dictionary\<string,string\>\) Method

Retrieves a dictionary of OrtoDatas based on provided references from files in the specified directory, and optionally returns the file paths for each reference\.

```csharp
public static System.Collections.Generic.Dictionary<string,DiGi.GIS.Classes.OrtoDatas>? OrtoDatasDictionary(string? directory, System.Collections.Generic.IEnumerable<string>? references, out System.Collections.Generic.Dictionary<string,string>? pathDictionary);
```
#### Parameters

<a name='DiGi.GIS.Query.OrtoDatasDictionary(string,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.Dictionary_string,string_).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path to the directory containing the OrtoDatas files\.

<a name='DiGi.GIS.Query.OrtoDatasDictionary(string,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.Dictionary_string,string_).references'></a>

`references` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

A collection of reference strings used to identify the required data\.

<a name='DiGi.GIS.Query.OrtoDatasDictionary(string,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.Dictionary_string,string_).pathDictionary'></a>

`pathDictionary` [System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')

When this method returns, contains a dictionary mapping unique identifiers to their corresponding file paths\.

#### Returns
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[OrtoDatas](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatas 'DiGi\.GIS\.Classes\.OrtoDatas')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')  
A dictionary where keys are unique identifiers and values are the associated OrtoDatas objects; returns null if the directory is invalid or references are null\.

<a name='DiGi.GIS.Query.OrtoDatasDirectoryNames_Building2D()'></a>

## Query\.OrtoDatasDirectoryNames\_Building2D\(\) Method

Gets the directory names associated with Building 2D data\.

```csharp
public static string[] OrtoDatasDirectoryNames_Building2D();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
An array of strings containing the directory names for Orto Data and Building 2D\.

<a name='DiGi.GIS.Query.OrtoDatasDirectoryNames_OrtoRange()'></a>

## Query\.OrtoDatasDirectoryNames\_OrtoRange\(\) Method

Gets the directory names associated with Orto Range data\.

```csharp
public static string[] OrtoDatasDirectoryNames_OrtoRange();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
An array of strings containing the directory names for Orto Data and Orto Range\.

<a name='DiGi.GIS.Query.OrtoDatasDirectory_Building2D(string,bool)'></a>

## Query\.OrtoDatasDirectory\_Building2D\(string, bool\) Method

Retrieves the path to the Building 2D Orto data directory\.

```csharp
public static string? OrtoDatasDirectory_Building2D(string? directory, bool checkIfExists=false);
```
#### Parameters

<a name='DiGi.GIS.Query.OrtoDatasDirectory_Building2D(string,bool).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The base directory path\.

<a name='DiGi.GIS.Query.OrtoDatasDirectory_Building2D(string,bool).checkIfExists'></a>

`checkIfExists` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A value indicating whether to check if the directory exists\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The full path to the Building 2D Orto data directory, or null if not found\.

<a name='DiGi.GIS.Query.OrtoDatasDirectory_OrtoRange(string,bool)'></a>

## Query\.OrtoDatasDirectory\_OrtoRange\(string, bool\) Method

Retrieves the path to the Orto Range Orto data directory\.

```csharp
public static string? OrtoDatasDirectory_OrtoRange(string? directory, bool checkIfExists=false);
```
#### Parameters

<a name='DiGi.GIS.Query.OrtoDatasDirectory_OrtoRange(string,bool).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The base directory path\.

<a name='DiGi.GIS.Query.OrtoDatasDirectory_OrtoRange(string,bool).checkIfExists'></a>

`checkIfExists` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A value indicating whether to check if the directory exists\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The full path to the Orto Range Orto data directory, or null if not found\.

<a name='DiGi.GIS.Query.OrtoDataUrlDictionary(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_int_,double)'></a>

## Query\.OrtoDataUrlDictionary\(this BoundingBox2D, IEnumerable\<int\>, double\) Method

Generates a dictionary of orthodata URLs for the specified bounding box and years based on a given scale\.

```csharp
public static System.Collections.Generic.Dictionary<int,string>? OrtoDataUrlDictionary(this DiGi.Geometry.Planar.Classes.BoundingBox2D? boundingBox2D, System.Collections.Generic.IEnumerable<int>? years, double scale);
```
#### Parameters

<a name='DiGi.GIS.Query.OrtoDataUrlDictionary(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_int_,double).boundingBox2D'></a>

`boundingBox2D` [DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')

The bounding box area to query\.

<a name='DiGi.GIS.Query.OrtoDataUrlDictionary(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_int_,double).years'></a>

`years` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

A collection of years for which to retrieve data URLs\.

<a name='DiGi.GIS.Query.OrtoDataUrlDictionary(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_int_,double).scale'></a>

`scale` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The scale factor used to calculate image dimensions\.

#### Returns
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')  
A dictionary mapping years to their corresponding orthodata URLs, or null if the input is invalid or the area is too small\.

<a name='DiGi.GIS.Query.OrtoDataUrlDictionary(thisDiGi.GIS.Classes.Building2D,System.Collections.Generic.IEnumerable_int_,double,double,bool)'></a>

## Query\.OrtoDataUrlDictionary\(this Building2D, IEnumerable\<int\>, double, double, bool\) Method

Generates a dictionary of orthodata URLs for the specified building across multiple years\.

```csharp
public static System.Collections.Generic.Dictionary<int,string>? OrtoDataUrlDictionary(this DiGi.GIS.Classes.Building2D? building2D, System.Collections.Generic.IEnumerable<int>? years, double offset=5.0, double width=320.0, bool squared=false);
```
#### Parameters

<a name='DiGi.GIS.Query.OrtoDataUrlDictionary(thisDiGi.GIS.Classes.Building2D,System.Collections.Generic.IEnumerable_int_,double,double,bool).building2D'></a>

`building2D` [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

The building object to query\.

<a name='DiGi.GIS.Query.OrtoDataUrlDictionary(thisDiGi.GIS.Classes.Building2D,System.Collections.Generic.IEnumerable_int_,double,double,bool).years'></a>

`years` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

A collection of years for which to retrieve data URLs\.

<a name='DiGi.GIS.Query.OrtoDataUrlDictionary(thisDiGi.GIS.Classes.Building2D,System.Collections.Generic.IEnumerable_int_,double,double,bool).offset'></a>

`offset` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The offset distance to expand the bounding box around the building\.

<a name='DiGi.GIS.Query.OrtoDataUrlDictionary(thisDiGi.GIS.Classes.Building2D,System.Collections.Generic.IEnumerable_int_,double,double,bool).width'></a>

`width` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The desired width used to calculate the scale\.

<a name='DiGi.GIS.Query.OrtoDataUrlDictionary(thisDiGi.GIS.Classes.Building2D,System.Collections.Generic.IEnumerable_int_,double,double,bool).squared'></a>

`squared` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether to force the resulting bounding box to be square\.

#### Returns
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')  
A dictionary mapping years to their corresponding orthodata URLs, or null if the building or years are null\.

<a name='DiGi.GIS.Query.OrtoImageBytesAsync(thisSystem.Net.Http.HttpClient,string,System.Threading.CancellationToken)'></a>

## Query\.OrtoImageBytesAsync\(this HttpClient, string, CancellationToken\) Method

Asynchronously fetches one orthophoto image, asking again when the answer is not usable imagery\.

Transient transport failures are retried by [ResponseBytesAsync\(this HttpClient, string, int, TimeSpan, CancellationToken\)](DiGi.GIS.md#DiGi.GIS.Query.ResponseBytesAsync(thisSystem.Net.Http.HttpClient,string,int,System.TimeSpan,System.Threading.CancellationToken) 'DiGi\.GIS\.Query\.ResponseBytesAsync\(this System\.Net\.Http\.HttpClient, string, int, System\.TimeSpan, System\.Threading\.CancellationToken\)'). The GUGiK WMS also reports faults with HTTP 200, as a service exception document or as a uniform white JPEG, so both are asked for again [RefetchCount](DiGi.GIS.Constants.md#DiGi.GIS.Constants.OrtoFetch.RefetchCount 'DiGi\.GIS\.Constants\.OrtoFetch\.RefetchCount') times.

A tile that stays blank is returned as it is, because it is also how the service answers a year it holds no imagery for; check it with [IsOrtoJpegBlank\(this byte\[\]\)](DiGi.GIS.md#DiGi.GIS.Query.IsOrtoJpegBlank(thisbyte[]) 'DiGi\.GIS\.Query\.IsOrtoJpegBlank\(this byte\[\]\)').

```csharp
public static System.Threading.Tasks.Task<byte[]?> OrtoImageBytesAsync(this System.Net.Http.HttpClient? httpClient, string? url, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.Query.OrtoImageBytesAsync(thisSystem.Net.Http.HttpClient,string,System.Threading.CancellationToken).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The HTTP client used to send the request\.

<a name='DiGi.GIS.Query.OrtoImageBytesAsync(thisSystem.Net.Http.HttpClient,string,System.Threading.CancellationToken).url'></a>

`url` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The request URL\.

<a name='DiGi.GIS.Query.OrtoImageBytesAsync(thisSystem.Net.Http.HttpClient,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The image, possibly blank, or null when the arguments are missing, the request fails, or the service never answers with an image\.

<a name='DiGi.GIS.Query.OrtoImageProbesAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,string,System.Collections.Generic.IEnumerable_string_,int,System.Func_byte[],bool_,int,System.TimeSpan,double,System.Threading.CancellationToken)'></a>

## Query\.OrtoImageProbesAsync\(this HttpClient, BoundingBox2D, string, string, IEnumerable\<string\>, int, Func\<byte\[\],bool\>, int, TimeSpan, double, CancellationToken\) Method

Asynchronously probes one tile of a time\-enabled orthophoto WMS at several requested times and classifies every response\.

<b>Order of classification</b> (mandatory): exception ([IsOrtoImage\(this byte\[\]\)](DiGi.GIS.md#DiGi.GIS.Query.IsOrtoImage(thisbyte[]) 'DiGi\.GIS\.Query\.IsOrtoImage\(this byte\[\]\)') false), then blank ([isBlank](DiGi.GIS.md#DiGi.GIS.Query.OrtoImageProbesAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,string,System.Collections.Generic.IEnumerable_string_,int,System.Func_byte[],bool_,int,System.TimeSpan,double,System.Threading.CancellationToken).isBlank 'DiGi\.GIS\.Query\.OrtoImageProbesAsync\(this System\.Net\.Http\.HttpClient, DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D, string, string, System\.Collections\.Generic\.IEnumerable\<string\>, int, System\.Func\<byte\[\],bool\>, int, System\.TimeSpan, double, System\.Threading\.CancellationToken\)\.isBlank')), then the content hash ([ContentHash\(this byte\[\]\)](DiGi.GIS.md#DiGi.GIS.Query.ContentHash(thisbyte[]) 'DiGi\.GIS\.Query\.ContentHash\(this byte\[\]\)')), recorded for images with content only. Every uniform white tile hashes to the same value, so hashing first would report all blank tiles as one duplicated epoch.

<b>Blanks are flaky.</b> One tile once answered blank and then real content minutes later, so a blank is asked for once more, after [retryDelay](DiGi.GIS.md#DiGi.GIS.Query.OrtoImageProbesAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,string,System.Collections.Generic.IEnumerable_string_,int,System.Func_byte[],bool_,int,System.TimeSpan,double,System.Threading.CancellationToken).retryDelay 'DiGi\.GIS\.Query\.OrtoImageProbesAsync\(this System\.Net\.Http\.HttpClient, DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D, string, string, System\.Collections\.Generic\.IEnumerable\<string\>, int, System\.Func\<byte\[\],bool\>, int, System\.TimeSpan, double, System\.Threading\.CancellationToken\)\.retryDelay'), before it is recorded as [Blank](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoImageProbeStatus.Blank 'DiGi\.GIS\.Enums\.OrtoImageProbeStatus\.Blank').

<b>Scale guard.</b> A tile coarser than half of [maxScaleDenominator](DiGi.GIS.md#DiGi.GIS.Query.OrtoImageProbesAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,string,System.Collections.Generic.IEnumerable_string_,int,System.Func_byte[],bool_,int,System.TimeSpan,double,System.Threading.CancellationToken).maxScaleDenominator 'DiGi\.GIS\.Query\.OrtoImageProbesAsync\(this System\.Net\.Http\.HttpClient, DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D, string, string, System\.Collections\.Generic\.IEnumerable\<string\>, int, System\.Func\<byte\[\],bool\>, int, System\.TimeSpan, double, System\.Threading\.CancellationToken\)\.maxScaleDenominator') is refused with [System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException') before anything is sent: above the service limit the answer is a uniform white image with HTTP 200, which would read as "no imagery".

Decoding pixels needs an imaging library, which this netstandard2.0 assembly does not reference; [isBlank](DiGi.GIS.md#DiGi.GIS.Query.OrtoImageProbesAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,string,System.Collections.Generic.IEnumerable_string_,int,System.Func_byte[],bool_,int,System.TimeSpan,double,System.Threading.CancellationToken).isBlank 'DiGi\.GIS\.Query\.OrtoImageProbesAsync\(this System\.Net\.Http\.HttpClient, DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D, string, string, System\.Collections\.Generic\.IEnumerable\<string\>, int, System\.Func\<byte\[\],bool\>, int, System\.TimeSpan, double, System\.Threading\.CancellationToken\)\.isBlank') is supplied by the caller (for example from DiGi.GIS.Emgu.CV). Requests are sent one after another.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.GIS.Classes.OrtoImageProbe>?> OrtoImageProbesAsync(this System.Net.Http.HttpClient? httpClient, DiGi.Geometry.Planar.Classes.BoundingBox2D? boundingBox2D, string? serviceUrl, string? layer, System.Collections.Generic.IEnumerable<string>? times, int width, System.Func<byte[],bool>? isBlank, int retryCount, System.TimeSpan retryDelay, double maxScaleDenominator=47247.02381, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.Query.OrtoImageProbesAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,string,System.Collections.Generic.IEnumerable_string_,int,System.Func_byte[],bool_,int,System.TimeSpan,double,System.Threading.CancellationToken).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The HTTP client used to send the requests\.

<a name='DiGi.GIS.Query.OrtoImageProbesAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,string,System.Collections.Generic.IEnumerable_string_,int,System.Func_byte[],bool_,int,System.TimeSpan,double,System.Threading.CancellationToken).boundingBox2D'></a>

`boundingBox2D` [DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')

The tile in EPSG:2180, easting in X\.

<a name='DiGi.GIS.Query.OrtoImageProbesAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,string,System.Collections.Generic.IEnumerable_string_,int,System.Func_byte[],bool_,int,System.TimeSpan,double,System.Threading.CancellationToken).serviceUrl'></a>

`serviceUrl` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The WMS endpoint\.

<a name='DiGi.GIS.Query.OrtoImageProbesAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,string,System.Collections.Generic.IEnumerable_string_,int,System.Func_byte[],bool_,int,System.TimeSpan,double,System.Threading.CancellationToken).layer'></a>

`layer` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The layer of that endpoint\.

<a name='DiGi.GIS.Query.OrtoImageProbesAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,string,System.Collections.Generic.IEnumerable_string_,int,System.Func_byte[],bool_,int,System.TimeSpan,double,System.Threading.CancellationToken).times'></a>

`times` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The `TIME` values to probe\.

<a name='DiGi.GIS.Query.OrtoImageProbesAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,string,System.Collections.Generic.IEnumerable_string_,int,System.Func_byte[],bool_,int,System.TimeSpan,double,System.Threading.CancellationToken).width'></a>

`width` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The width of the image in pixels; the height follows the aspect ratio of the tile\.

<a name='DiGi.GIS.Query.OrtoImageProbesAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,string,System.Collections.Generic.IEnumerable_string_,int,System.Func_byte[],bool_,int,System.TimeSpan,double,System.Threading.CancellationToken).isBlank'></a>

`isBlank` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

Decides whether an image is of one uniform colour\.

<a name='DiGi.GIS.Query.OrtoImageProbesAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,string,System.Collections.Generic.IEnumerable_string_,int,System.Func_byte[],bool_,int,System.TimeSpan,double,System.Threading.CancellationToken).retryCount'></a>

`retryCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of times a transient failure is retried\.

<a name='DiGi.GIS.Query.OrtoImageProbesAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,string,System.Collections.Generic.IEnumerable_string_,int,System.Func_byte[],bool_,int,System.TimeSpan,double,System.Threading.CancellationToken).retryDelay'></a>

`retryDelay` [System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

The delay before the first retry, and before a blank is asked for again\.

<a name='DiGi.GIS.Query.OrtoImageProbesAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,string,System.Collections.Generic.IEnumerable_string_,int,System.Func_byte[],bool_,int,System.TimeSpan,double,System.Threading.CancellationToken).maxScaleDenominator'></a>

`maxScaleDenominator` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The `MaxScaleDenominator` of the service; tiles must stay at or below half of it\.

<a name='DiGi.GIS.Query.OrtoImageProbesAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,string,System.Collections.Generic.IEnumerable_string_,int,System.Func_byte[],bool_,int,System.TimeSpan,double,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[OrtoImageProbe](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoImageProbe 'DiGi\.GIS\.Classes\.OrtoImageProbe')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
One probe per requested time, in the order given, or null when an argument is missing\.

#### Exceptions

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
The tile is coarser than half of [maxScaleDenominator](DiGi.GIS.md#DiGi.GIS.Query.OrtoImageProbesAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.BoundingBox2D,string,string,System.Collections.Generic.IEnumerable_string_,int,System.Func_byte[],bool_,int,System.TimeSpan,double,System.Threading.CancellationToken).maxScaleDenominator 'DiGi\.GIS\.Query\.OrtoImageProbesAsync\(this System\.Net\.Http\.HttpClient, DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D, string, string, System\.Collections\.Generic\.IEnumerable\<string\>, int, System\.Func\<byte\[\],bool\>, int, System\.TimeSpan, double, System\.Threading\.CancellationToken\)\.maxScaleDenominator')\.

<a name='DiGi.GIS.Query.OrtoImageScaleDenominator(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,int)'></a>

## Query\.OrtoImageScaleDenominator\(this BoundingBox2D, int\) Method

Computes the OGC scale denominator of a WMS tile: its ground resolution divided by the standard rendering pixel size \([StandardRenderingPixelSize](DiGi.GIS.Constants.md#DiGi.GIS.Constants.WebService.StandardRenderingPixelSize 'DiGi\.GIS\.Constants\.WebService\.StandardRenderingPixelSize')\)\.

Above [OrtoMaxScaleDenominator](DiGi.GIS.Constants.md#DiGi.GIS.Constants.WebService.OrtoMaxScaleDenominator 'DiGi\.GIS\.Constants\.WebService\.OrtoMaxScaleDenominator') the orthophoto services answer a uniform white image with HTTP 200 and no exception, which reads as "no imagery here". A 4 km tile at 200 px (scale about 71 400) does exactly that.

```csharp
public static System.Nullable<double> OrtoImageScaleDenominator(this DiGi.Geometry.Planar.Classes.BoundingBox2D? boundingBox2D, int width);
```
#### Parameters

<a name='DiGi.GIS.Query.OrtoImageScaleDenominator(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,int).boundingBox2D'></a>

`boundingBox2D` [DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')

The tile in EPSG:2180, easting in X\.

<a name='DiGi.GIS.Query.OrtoImageScaleDenominator(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,int).width'></a>

`width` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The width of the image in pixels\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The scale denominator, or null when the box is missing or the width is not positive\.

<a name='DiGi.GIS.Query.OrtoLocationKey(thisDiGi.Geometry.Planar.Classes.BoundingBox2D)'></a>

## Query\.OrtoLocationKey\(this BoundingBox2D\) Method

Gets the culture\-invariant key of a location: the minimum corner of its box in EPSG:2180 metres, easting first, as `easting_northing`\.

Rendered with [System\.Globalization\.CultureInfo\.InvariantCulture](https://learn.microsoft.com/en-us/dotnet/api/system.globalization.cultureinfo.invariantculture 'System\.Globalization\.CultureInfo\.InvariantCulture') and the round-trip format, with negative zero folded to zero, so the key a matrix is written under on one machine is the key it is looked up under on any other.

```csharp
public static string? OrtoLocationKey(this DiGi.Geometry.Planar.Classes.BoundingBox2D? boundingBox2D);
```
#### Parameters

<a name='DiGi.GIS.Query.OrtoLocationKey(thisDiGi.Geometry.Planar.Classes.BoundingBox2D).boundingBox2D'></a>

`boundingBox2D` [DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')

The location in EPSG:2180, easting in X\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The key, or null when the box is missing\.

<a name='DiGi.GIS.Query.OrtoObservations(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoData_)'></a>

## Query\.OrtoObservations\(this IEnumerable\<OrtoData\>\) Method

Groups the images of one location into observations: images with the same content are one photograph, whatever year they were requested for\.

The time-enabled WMS repeats the nearest earlier imagery for years with no flight, and [Reduce\(\)](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatas.Reduce() 'DiGi\.GIS\.Classes\.OrtoDatas\.Reduce\(\)') removes only repeats in consecutive years, so the same photograph can still appear twice (A, B, A). The content is compared by [ContentHash](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoData.ContentHash 'DiGi\.GIS\.Classes\.OrtoData\.ContentHash'), or by [ContentHash\(this byte\[\]\)](DiGi.GIS.md#DiGi.GIS.Query.ContentHash(thisbyte[]) 'DiGi\.GIS\.Query\.ContentHash\(this byte\[\]\)') of the bytes when the member is missing (rows stored before it existed).

Within a group the images are ordered by [AcquisitionDate](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoData.AcquisitionDate 'DiGi\.GIS\.Classes\.OrtoData\.AcquisitionDate') (undated last), then by the requested [DateTime](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoData.DateTime 'DiGi\.GIS\.Classes\.OrtoData\.DateTime'); the first image dates the observation. The groups are ordered by their first images in the same way. Images without bytes are ignored.

```csharp
public static System.Collections.Generic.List<System.Collections.Generic.List<DiGi.GIS.Classes.OrtoData>>? OrtoObservations(this System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.OrtoData?>? ortoDatas);
```
#### Parameters

<a name='DiGi.GIS.Query.OrtoObservations(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoData_).ortoDatas'></a>

`ortoDatas` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[OrtoData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoData 'DiGi\.GIS\.Classes\.OrtoData')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The images of one location\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[OrtoData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoData 'DiGi\.GIS\.Classes\.OrtoData')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The observations, or null when the input is null\.

<a name='DiGi.GIS.Query.OrtoObstacles(thisDiGi.GIS.Classes.OrtoSheet,System.Nullable_DiGi.GIS.Enums.OrtoObstacle_)'></a>

## Query\.OrtoObstacles\(this OrtoSheet, Nullable\<OrtoObstacle\>\) Method

Gets the obstacles known for an orthophoto sheet: those its index record implies, combined with any measured on a probed image\.

From the record: [SheetIncomplete](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoObstacle.SheetIncomplete 'DiGi\.GIS\.Enums\.OrtoObstacle\.SheetIncomplete') (not completely filled), [DateYearPrecision](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoObstacle.DateYearPrecision 'DiGi\.GIS\.Enums\.OrtoObstacle\.DateYearPrecision') (year-only date) and [TrueOrthoUnknown](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoObstacle.TrueOrthoUnknown 'DiGi\.GIS\.Enums\.OrtoObstacle\.TrueOrthoUnknown') (type not determined; never set for a sheet read by [ToDiGi\_OrtoSheet\(this XElement, Nullable&lt;DateTimeOffset&gt;\)](DiGi.GIS.md#DiGi.GIS.Convert.ToDiGi_OrtoSheet(thisSystem.Xml.Linq.XElement,System.Nullable_System.DateTimeOffset_) 'DiGi\.GIS\.Convert\.ToDiGi\_OrtoSheet\(this System\.Xml\.Linq\.XElement, System\.Nullable\<System\.DateTimeOffset\>\)') or [TrueOrthoSheetsAsync\(this HttpClient, Point2D, int, TimeSpan, Nullable&lt;DateTimeOffset&gt;, CancellationToken\)](DiGi.GIS.md#DiGi.GIS.Query.TrueOrthoSheetsAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.Point2D,int,System.TimeSpan,System.Nullable_System.DateTimeOffset_,System.Threading.CancellationToken) 'DiGi\.GIS\.Query\.TrueOrthoSheetsAsync\(this System\.Net\.Http\.HttpClient, DiGi\.Geometry\.Planar\.Classes\.Point2D, int, System\.TimeSpan, System\.Nullable\<System\.DateTimeOffset\>, System\.Threading\.CancellationToken\)')). [Unprobed](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoObstacle.Unprobed 'DiGi\.GIS\.Enums\.OrtoObstacle\.Unprobed') is set when [measuredOrtoObstacle](DiGi.GIS.md#DiGi.GIS.Query.OrtoObstacles(thisDiGi.GIS.Classes.OrtoSheet,System.Nullable_DiGi.GIS.Enums.OrtoObstacle_).measuredOrtoObstacle 'DiGi\.GIS\.Query\.OrtoObstacles\(this DiGi\.GIS\.Classes\.OrtoSheet, System\.Nullable\<DiGi\.GIS\.Enums\.OrtoObstacle\>\)\.measuredOrtoObstacle') is null.

```csharp
public static DiGi.GIS.Enums.OrtoObstacle OrtoObstacles(this DiGi.GIS.Classes.OrtoSheet? ortoSheet, System.Nullable<DiGi.GIS.Enums.OrtoObstacle> measuredOrtoObstacle=null);
```
#### Parameters

<a name='DiGi.GIS.Query.OrtoObstacles(thisDiGi.GIS.Classes.OrtoSheet,System.Nullable_DiGi.GIS.Enums.OrtoObstacle_).ortoSheet'></a>

`ortoSheet` [OrtoSheet](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet 'DiGi\.GIS\.Classes\.OrtoSheet')

The sheet\.

<a name='DiGi.GIS.Query.OrtoObstacles(thisDiGi.GIS.Classes.OrtoSheet,System.Nullable_DiGi.GIS.Enums.OrtoObstacle_).measuredOrtoObstacle'></a>

`measuredOrtoObstacle` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[OrtoObstacle](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoObstacle 'DiGi\.GIS\.Enums\.OrtoObstacle')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The obstacles measured on a probed image of the sheet, or null when it was not probed\.

#### Returns
[OrtoObstacle](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoObstacle 'DiGi\.GIS\.Enums\.OrtoObstacle')  
The combined obstacles, or [None](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoObstacle.None 'DiGi\.GIS\.Enums\.OrtoObstacle\.None') when the sheet is null\.

<a name='DiGi.GIS.Query.OrtoSheetBBox(thisDiGi.Geometry.Planar.Classes.BoundingBox2D)'></a>

## Query\.OrtoSheetBBox\(this BoundingBox2D\) Method

Formats a box as the `BBOX` value of an orthophoto index WFS request: `minEasting,minNorthing,maxEasting,maxNorthing`, culture\-invariant, without a CRS suffix\.

Verified 2026-11-03: without a suffix the service reads easting first; with `,EPSG:2180` it reads northing first, and a box in the wrong order matches nothing without any error.

```csharp
public static string? OrtoSheetBBox(this DiGi.Geometry.Planar.Classes.BoundingBox2D? boundingBox2D);
```
#### Parameters

<a name='DiGi.GIS.Query.OrtoSheetBBox(thisDiGi.Geometry.Planar.Classes.BoundingBox2D).boundingBox2D'></a>

`boundingBox2D` [DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')

The box in EPSG:2180, easting in X\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The formatted value, or null when the box is missing\.

<a name='DiGi.GIS.Query.OrtoSheetCountAsync(thisSystem.Net.Http.HttpClient,string,DiGi.Geometry.Planar.Classes.BoundingBox2D,int,System.TimeSpan,System.Threading.CancellationToken)'></a>

## Query\.OrtoSheetCountAsync\(this HttpClient, string, BoundingBox2D, int, TimeSpan, CancellationToken\) Method

Asynchronously asks the orthophoto index WFS how many features a yearly typename holds \(`RESULTTYPE=hits`, attribute `numberOfFeatures`\)\.

Use it to verify a pull: [OrtoSheetsAsync\(this HttpClient, string, BoundingBox2D, int, int, TimeSpan, Nullable&lt;DateTimeOffset&gt;, CancellationToken\)](DiGi.GIS.md#DiGi.GIS.Query.OrtoSheetsAsync(thisSystem.Net.Http.HttpClient,string,DiGi.Geometry.Planar.Classes.BoundingBox2D,int,int,System.TimeSpan,System.Nullable_System.DateTimeOffset_,System.Threading.CancellationToken) 'DiGi\.GIS\.Query\.OrtoSheetsAsync\(this System\.Net\.Http\.HttpClient, string, DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D, int, int, System\.TimeSpan, System\.Nullable\<System\.DateTimeOffset\>, System\.Threading\.CancellationToken\)') returning fewer sheets than this means features were lost.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<int>> OrtoSheetCountAsync(this System.Net.Http.HttpClient? httpClient, string? typeName, DiGi.Geometry.Planar.Classes.BoundingBox2D? boundingBox2D, int retryCount, System.TimeSpan retryDelay, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.Query.OrtoSheetCountAsync(thisSystem.Net.Http.HttpClient,string,DiGi.Geometry.Planar.Classes.BoundingBox2D,int,System.TimeSpan,System.Threading.CancellationToken).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The HTTP client used to send the request\.

<a name='DiGi.GIS.Query.OrtoSheetCountAsync(thisSystem.Net.Http.HttpClient,string,DiGi.Geometry.Planar.Classes.BoundingBox2D,int,System.TimeSpan,System.Threading.CancellationToken).typeName'></a>

`typeName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The yearly typename \([OrtoSheetTypeName\(int\)](DiGi.GIS.md#DiGi.GIS.Query.OrtoSheetTypeName(int) 'DiGi\.GIS\.Query\.OrtoSheetTypeName\(int\)')\)\.

<a name='DiGi.GIS.Query.OrtoSheetCountAsync(thisSystem.Net.Http.HttpClient,string,DiGi.Geometry.Planar.Classes.BoundingBox2D,int,System.TimeSpan,System.Threading.CancellationToken).boundingBox2D'></a>

`boundingBox2D` [DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')

An optional filter box in EPSG:2180, easting in X\.

<a name='DiGi.GIS.Query.OrtoSheetCountAsync(thisSystem.Net.Http.HttpClient,string,DiGi.Geometry.Planar.Classes.BoundingBox2D,int,System.TimeSpan,System.Threading.CancellationToken).retryCount'></a>

`retryCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of times a transient failure is retried\.

<a name='DiGi.GIS.Query.OrtoSheetCountAsync(thisSystem.Net.Http.HttpClient,string,DiGi.Geometry.Planar.Classes.BoundingBox2D,int,System.TimeSpan,System.Threading.CancellationToken).retryDelay'></a>

`retryDelay` [System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

The delay before the first retry, doubling for each attempt after that\.

<a name='DiGi.GIS.Query.OrtoSheetCountAsync(thisSystem.Net.Http.HttpClient,string,DiGi.Geometry.Planar.Classes.BoundingBox2D,int,System.TimeSpan,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The feature count, or null when the request fails or the answer carries no count \(a service exception, for example\)\.

<a name='DiGi.GIS.Query.OrtoSheetDatePrecision(thisSystem.Nullable_System.DateTimeOffset_,string)'></a>

## Query\.OrtoSheetDatePrecision\(this Nullable\<DateTimeOffset\>, string\) Method

Classifies the precision of an orthophoto acquisition date as published by GUGiK\.

Analog-era rows carry a `YYYY-01-01` placeholder, so a 1 January date of an analog source ([source](DiGi.GIS.md#DiGi.GIS.Query.OrtoSheetDatePrecision(thisSystem.Nullable_System.DateTimeOffset_,string).source 'DiGi\.GIS\.Query\.OrtoSheetDatePrecision\(this System\.Nullable\<System\.DateTimeOffset\>, string\)\.source') containing `analog`) is [Year](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoDatePrecision.Year 'DiGi\.GIS\.Enums\.OrtoDatePrecision\.Year'); every other date is [Day](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoDatePrecision.Day 'DiGi\.GIS\.Enums\.OrtoDatePrecision\.Day'). Both the index WFS and the true orthophoto WMS converters classify through this one rule.

```csharp
public static DiGi.GIS.Enums.OrtoDatePrecision OrtoSheetDatePrecision(this System.Nullable<System.DateTimeOffset> date, string? source);
```
#### Parameters

<a name='DiGi.GIS.Query.OrtoSheetDatePrecision(thisSystem.Nullable_System.DateTimeOffset_,string).date'></a>

`date` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The published acquisition date\.

<a name='DiGi.GIS.Query.OrtoSheetDatePrecision(thisSystem.Nullable_System.DateTimeOffset_,string).source'></a>

`source` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The published data source \(`zrodlo_danych`, for example `Zdj. analogowe`\)\.

#### Returns
[OrtoDatePrecision](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoDatePrecision 'DiGi\.GIS\.Enums\.OrtoDatePrecision')  
The precision, or [Undefined](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoDatePrecision.Undefined 'DiGi\.GIS\.Enums\.OrtoDatePrecision\.Undefined') when the date is null\.

<a name='DiGi.GIS.Query.OrtoSheetDuplicateGroups(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_)'></a>

## Query\.OrtoSheetDuplicateGroups\(this IEnumerable\<OrtoSheet\>\) Method

Groups orthophoto index rows that register the same image, within a typename and across typenames\.

Two rows are the same image when either holds (the groups are the union of both):

A — they share a [DownloadUrl](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet.DownloadUrl 'DiGi\.GIS\.Classes\.OrtoSheet\.DownloadUrl') (one physical file).

B — they share [SheetId](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet.SheetId 'DiGi\.GIS\.Classes\.OrtoSheet\.SheetId'), [Date](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet.Date 'DiGi\.GIS\.Classes\.OrtoSheet\.Date'), [PixelSize](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet.PixelSize 'DiGi\.GIS\.Classes\.OrtoSheet\.PixelSize'), [ColorMode](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet.ColorMode 'DiGi\.GIS\.Classes\.OrtoSheet\.ColorMode') and [OrtoType](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet.OrtoType 'DiGi\.GIS\.Classes\.OrtoSheet\.OrtoType'). Each registration of an image gets a fresh file, so rule A alone misses re-registrations: sheet `N-34-139-C-c-1-1` appears twice in 1976 with different files, both black and white at 0.1 m, both registered on 2025-06-02 (324 such groups in the national index of 2026-11-03).

The colour mode is part of the key because one flight is published as a CIR and an RGB composite, two different files: sheet `N-34-138-B-d-1-4` appears twice in 2024, both dated 2024-07-18 at 0.25 m, once CIR and once RGB. Without it 277 043 groups of the national index (2026-11-03, 1 337 341 rows) joined CIR and RGB files, and keeping one canonical row dropped the other product. The type is part of the key so a true orthophoto is never merged with a standard sheet: the two products share sheet identifiers and flights (verified 2026-11-03 in Warsaw: `N-34-138-D-d-2-4` is a standard sheet dated 2025-04-27 and a true orthophoto sheet dated 2025-10-21, the day of standard sheet `7.169.20.05`).

Neither rule merges by sheet identifier alone: the same sheet in 2025 with a different file, date (2025-04-27) and resolution (0.05 m) is a genuine re-acquisition.

Every row is returned in exactly one group, singletons included. Within a group the canonical row comes first: the earliest [Year](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet.Year 'DiGi\.GIS\.Classes\.OrtoSheet\.Year'), then the earliest [RegisterDate](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet.RegisterDate 'DiGi\.GIS\.Classes\.OrtoSheet\.RegisterDate').

```csharp
public static System.Collections.Generic.List<System.Collections.Generic.List<DiGi.GIS.Classes.OrtoSheet>>? OrtoSheetDuplicateGroups(this System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.OrtoSheet?>? ortoSheets);
```
#### Parameters

<a name='DiGi.GIS.Query.OrtoSheetDuplicateGroups(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_).ortoSheets'></a>

`ortoSheets` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[OrtoSheet](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet 'DiGi\.GIS\.Classes\.OrtoSheet')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The rows to group; nulls are ignored\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[OrtoSheet](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet 'DiGi\.GIS\.Classes\.OrtoSheet')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The groups, ordered by their canonical rows, or null when the input is null\.

<a name='DiGi.GIS.Query.OrtoSheetsAsync(thisSystem.Net.Http.HttpClient,string,DiGi.Geometry.Planar.Classes.BoundingBox2D,int,int,System.TimeSpan,System.Nullable_System.DateTimeOffset_,System.Threading.CancellationToken)'></a>

## Query\.OrtoSheetsAsync\(this HttpClient, string, BoundingBox2D, int, int, TimeSpan, Nullable\<DateTimeOffset\>, CancellationToken\) Method

Asynchronously reads every sheet of one yearly orthophoto index typename, page by page\.

Pages are requested one after another (never in parallel) with `STARTINDEX` advancing by [pageSize](DiGi.GIS.md#DiGi.GIS.Query.OrtoSheetsAsync(thisSystem.Net.Http.HttpClient,string,DiGi.Geometry.Planar.Classes.BoundingBox2D,int,int,System.TimeSpan,System.Nullable_System.DateTimeOffset_,System.Threading.CancellationToken).pageSize 'DiGi\.GIS\.Query\.OrtoSheetsAsync\(this System\.Net\.Http\.HttpClient, string, DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D, int, int, System\.TimeSpan, System\.Nullable\<System\.DateTimeOffset\>, System\.Threading\.CancellationToken\)\.pageSize'), until a page carries fewer features than that. A feature that does not convert is skipped (compare with [OrtoSheetCountAsync\(this HttpClient, string, BoundingBox2D, int, TimeSpan, CancellationToken\)](DiGi.GIS.md#DiGi.GIS.Query.OrtoSheetCountAsync(thisSystem.Net.Http.HttpClient,string,DiGi.Geometry.Planar.Classes.BoundingBox2D,int,System.TimeSpan,System.Threading.CancellationToken) 'DiGi\.GIS\.Query\.OrtoSheetCountAsync\(this System\.Net\.Http\.HttpClient, string, DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D, int, System\.TimeSpan, System\.Threading\.CancellationToken\)')) but still counts towards its page.

Nothing is truncated silently. A page that still fails after the retries, or answers something other than a feature collection (a service exception arrives with HTTP 200), makes the whole call return null rather than the pages read so far. A page that starts with the same feature as the page before means the service ignored `STARTINDEX`, and throws [System\.InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception 'System\.InvalidOperationException'), because carrying on would repeat the first page indefinitely.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.GIS.Classes.OrtoSheet>?> OrtoSheetsAsync(this System.Net.Http.HttpClient? httpClient, string? typeName, DiGi.Geometry.Planar.Classes.BoundingBox2D? boundingBox2D, int pageSize, int retryCount, System.TimeSpan retryDelay, System.Nullable<System.DateTimeOffset> probeDate=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.Query.OrtoSheetsAsync(thisSystem.Net.Http.HttpClient,string,DiGi.Geometry.Planar.Classes.BoundingBox2D,int,int,System.TimeSpan,System.Nullable_System.DateTimeOffset_,System.Threading.CancellationToken).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The HTTP client used to send the requests\.

<a name='DiGi.GIS.Query.OrtoSheetsAsync(thisSystem.Net.Http.HttpClient,string,DiGi.Geometry.Planar.Classes.BoundingBox2D,int,int,System.TimeSpan,System.Nullable_System.DateTimeOffset_,System.Threading.CancellationToken).typeName'></a>

`typeName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The yearly typename \([OrtoSheetTypeName\(int\)](DiGi.GIS.md#DiGi.GIS.Query.OrtoSheetTypeName(int) 'DiGi\.GIS\.Query\.OrtoSheetTypeName\(int\)')\)\.

<a name='DiGi.GIS.Query.OrtoSheetsAsync(thisSystem.Net.Http.HttpClient,string,DiGi.Geometry.Planar.Classes.BoundingBox2D,int,int,System.TimeSpan,System.Nullable_System.DateTimeOffset_,System.Threading.CancellationToken).boundingBox2D'></a>

`boundingBox2D` [DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')

An optional filter box in EPSG:2180, easting in X\.

<a name='DiGi.GIS.Query.OrtoSheetsAsync(thisSystem.Net.Http.HttpClient,string,DiGi.Geometry.Planar.Classes.BoundingBox2D,int,int,System.TimeSpan,System.Nullable_System.DateTimeOffset_,System.Threading.CancellationToken).pageSize'></a>

`pageSize` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of features per page \([OrtoSheetPageSize](DiGi.GIS.Constants.md#DiGi.GIS.Constants.WebService.OrtoSheetPageSize 'DiGi\.GIS\.Constants\.WebService\.OrtoSheetPageSize')\)\.

<a name='DiGi.GIS.Query.OrtoSheetsAsync(thisSystem.Net.Http.HttpClient,string,DiGi.Geometry.Planar.Classes.BoundingBox2D,int,int,System.TimeSpan,System.Nullable_System.DateTimeOffset_,System.Threading.CancellationToken).retryCount'></a>

`retryCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of times a transient failure of a page is retried\.

<a name='DiGi.GIS.Query.OrtoSheetsAsync(thisSystem.Net.Http.HttpClient,string,DiGi.Geometry.Planar.Classes.BoundingBox2D,int,int,System.TimeSpan,System.Nullable_System.DateTimeOffset_,System.Threading.CancellationToken).retryDelay'></a>

`retryDelay` [System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

The delay before the first retry, doubling for each attempt after that\.

<a name='DiGi.GIS.Query.OrtoSheetsAsync(thisSystem.Net.Http.HttpClient,string,DiGi.Geometry.Planar.Classes.BoundingBox2D,int,int,System.TimeSpan,System.Nullable_System.DateTimeOffset_,System.Threading.CancellationToken).probeDate'></a>

`probeDate` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The moment recorded on every sheet as the time the index was read; null records the current time\.

<a name='DiGi.GIS.Query.OrtoSheetsAsync(thisSystem.Net.Http.HttpClient,string,DiGi.Geometry.Planar.Classes.BoundingBox2D,int,int,System.TimeSpan,System.Nullable_System.DateTimeOffset_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[OrtoSheet](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet 'DiGi\.GIS\.Classes\.OrtoSheet')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The sheets in service order, or null when the arguments are invalid or a page could not be read\.

#### Exceptions

[System\.InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception 'System\.InvalidOperationException')  
The service answered the same page twice\.

<a name='DiGi.GIS.Query.OrtoSheetTypeName(int)'></a>

## Query\.OrtoSheetTypeName\(int\) Method

Gets the typename of the per\-sheet orthophoto index layer for a year \(`gugik:SkorowidzOrtofomapy2005`\)\.

The index publishes 49 yearly typenames: 1957, 1958, 1961, 1965, 1967, 1969, 1971 to 1973, 1976, 1979, 1980, 1982, 1984, 1987, 1990, 1992 and every year from 1995. A year outside that list answers a service exception, not an empty collection.

```csharp
public static string OrtoSheetTypeName(int year);
```
#### Parameters

<a name='DiGi.GIS.Query.OrtoSheetTypeName(int).year'></a>

`year` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The year\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The typename\.

<a name='DiGi.GIS.Query.OrtoSheetUsability(thisDiGi.GIS.Classes.OrtoSheet,System.Nullable_double_)'></a>

## Query\.OrtoSheetUsability\(this OrtoSheet, Nullable\<double\>\) Method

Scores how well an orthophoto sheet suits building recognition, on \[0, 1\], under rubric version [Version](DiGi.GIS.Constants.md#DiGi.GIS.Constants.OrtoUsability.Version 'DiGi\.GIS\.Constants\.OrtoUsability\.Version')\.

The score is a weighted sum of five factors (weights and values in [OrtoUsability](DiGi.GIS.Constants.md#DiGi.GIS.Constants.OrtoUsability 'DiGi\.GIS\.Constants\.OrtoUsability')): resolution ([PixelSize](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet.PixelSize 'DiGi\.GIS\.Classes\.OrtoSheet\.PixelSize'), linear between knots), orthophoto type, colour mode, source (analog or digital) and clarity.

Clarity is one minus [obstacleFraction](DiGi.GIS.md#DiGi.GIS.Query.OrtoSheetUsability(thisDiGi.GIS.Classes.OrtoSheet,System.Nullable_double_).obstacleFraction 'DiGi\.GIS\.Query\.OrtoSheetUsability\(this DiGi\.GIS\.Classes\.OrtoSheet, System\.Nullable\<double\>\)\.obstacleFraction') when the sheet was probed. Without a probe it falls back to month priors — a leaf-on month (April to October) or a snow-risk month (December to February) costs a fixed amount — which are assumptions, not measurements; [OrtoObstacles\(this OrtoSheet, Nullable&lt;OrtoObstacle&gt;\)](DiGi.GIS.md#DiGi.GIS.Query.OrtoObstacles(thisDiGi.GIS.Classes.OrtoSheet,System.Nullable_DiGi.GIS.Enums.OrtoObstacle_) 'DiGi\.GIS\.Query\.OrtoObstacles\(this DiGi\.GIS\.Classes\.OrtoSheet, System\.Nullable\<DiGi\.GIS\.Enums\.OrtoObstacle\>\)') then reports [Unprobed](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoObstacle.Unprobed 'DiGi\.GIS\.Enums\.OrtoObstacle\.Unprobed').

A sheet the index marks as not completely filled is capped at [SheetIncompleteCap](DiGi.GIS.Constants.md#DiGi.GIS.Constants.OrtoUsability.SheetIncompleteCap 'DiGi\.GIS\.Constants\.OrtoUsability\.SheetIncompleteCap'). A year-precision date does not change the score. The scores are for relative sample selection, not radiometric claims.

```csharp
public static System.Nullable<double> OrtoSheetUsability(this DiGi.GIS.Classes.OrtoSheet? ortoSheet, System.Nullable<double> obstacleFraction=null);
```
#### Parameters

<a name='DiGi.GIS.Query.OrtoSheetUsability(thisDiGi.GIS.Classes.OrtoSheet,System.Nullable_double_).ortoSheet'></a>

`ortoSheet` [OrtoSheet](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet 'DiGi\.GIS\.Classes\.OrtoSheet')

The sheet to score\.

<a name='DiGi.GIS.Query.OrtoSheetUsability(thisDiGi.GIS.Classes.OrtoSheet,System.Nullable_double_).obstacleFraction'></a>

`obstacleFraction` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The measured fraction of the probed image lost to shadow, snow, haze or cloud, or null when the sheet was not probed\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The score, or null when the sheet is null\.

<a name='DiGi.GIS.Query.Precision_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_,TEnum)'></a>

## Query\.Precision\<TEnum\>\(this IEnumerable\<TEnum\>, IEnumerable\<TEnum\>, TEnum\) Method

Returns the precision of one class: of the items predicted as [value](DiGi.GIS.md#DiGi.GIS.Query.Precision_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_,TEnum).value 'DiGi\.GIS\.Query\.Precision\<TEnum\>\(this System\.Collections\.Generic\.IEnumerable\<TEnum\>, System\.Collections\.Generic\.IEnumerable\<TEnum\>, TEnum\)\.value'), the share whose reference is also [value](DiGi.GIS.md#DiGi.GIS.Query.Precision_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_,TEnum).value 'DiGi\.GIS\.Query\.Precision\<TEnum\>\(this System\.Collections\.Generic\.IEnumerable\<TEnum\>, System\.Collections\.Generic\.IEnumerable\<TEnum\>, TEnum\)\.value')\.

The two sequences are paired by position.

```csharp
public static System.Nullable<double> Precision<TEnum>(this System.Collections.Generic.IEnumerable<TEnum>? references, System.Collections.Generic.IEnumerable<TEnum>? predictions, TEnum value)
    where TEnum : struct, System.Enum;
```
#### Type parameters

<a name='DiGi.GIS.Query.Precision_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_,TEnum).TEnum'></a>

`TEnum`

The class enumeration\.
#### Parameters

<a name='DiGi.GIS.Query.Precision_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_,TEnum).references'></a>

`references` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[TEnum](DiGi.GIS.md#DiGi.GIS.Query.Precision_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_,TEnum).TEnum 'DiGi\.GIS\.Query\.Precision\<TEnum\>\(this System\.Collections\.Generic\.IEnumerable\<TEnum\>, System\.Collections\.Generic\.IEnumerable\<TEnum\>, TEnum\)\.TEnum')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The reference \(true\) class of each item\.

<a name='DiGi.GIS.Query.Precision_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_,TEnum).predictions'></a>

`predictions` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[TEnum](DiGi.GIS.md#DiGi.GIS.Query.Precision_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_,TEnum).TEnum 'DiGi\.GIS\.Query\.Precision\<TEnum\>\(this System\.Collections\.Generic\.IEnumerable\<TEnum\>, System\.Collections\.Generic\.IEnumerable\<TEnum\>, TEnum\)\.TEnum')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The predicted class of each item, in the order of [references](DiGi.GIS.md#DiGi.GIS.Query.Precision_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_,TEnum).references 'DiGi\.GIS\.Query\.Precision\<TEnum\>\(this System\.Collections\.Generic\.IEnumerable\<TEnum\>, System\.Collections\.Generic\.IEnumerable\<TEnum\>, TEnum\)\.references')\.

<a name='DiGi.GIS.Query.Precision_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_,TEnum).value'></a>

`value` [TEnum](DiGi.GIS.md#DiGi.GIS.Query.Precision_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_,TEnum).TEnum 'DiGi\.GIS\.Query\.Precision\<TEnum\>\(this System\.Collections\.Generic\.IEnumerable\<TEnum\>, System\.Collections\.Generic\.IEnumerable\<TEnum\>, TEnum\)\.TEnum')

The class to measure\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The precision in \[0, 1\], or null when either sequence is null, their lengths differ, or nothing was predicted as [value](DiGi.GIS.md#DiGi.GIS.Query.Precision_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_,TEnum).value 'DiGi\.GIS\.Query\.Precision\<TEnum\>\(this System\.Collections\.Generic\.IEnumerable\<TEnum\>, System\.Collections\.Generic\.IEnumerable\<TEnum\>, TEnum\)\.value')\.

<a name='DiGi.GIS.Query.Recall_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_,TEnum)'></a>

## Query\.Recall\<TEnum\>\(this IEnumerable\<TEnum\>, IEnumerable\<TEnum\>, TEnum\) Method

Returns the recall of one class: of the items whose reference is [value](DiGi.GIS.md#DiGi.GIS.Query.Recall_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_,TEnum).value 'DiGi\.GIS\.Query\.Recall\<TEnum\>\(this System\.Collections\.Generic\.IEnumerable\<TEnum\>, System\.Collections\.Generic\.IEnumerable\<TEnum\>, TEnum\)\.value'), the share also predicted as [value](DiGi.GIS.md#DiGi.GIS.Query.Recall_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_,TEnum).value 'DiGi\.GIS\.Query\.Recall\<TEnum\>\(this System\.Collections\.Generic\.IEnumerable\<TEnum\>, System\.Collections\.Generic\.IEnumerable\<TEnum\>, TEnum\)\.value')\.

The two sequences are paired by position.

```csharp
public static System.Nullable<double> Recall<TEnum>(this System.Collections.Generic.IEnumerable<TEnum>? references, System.Collections.Generic.IEnumerable<TEnum>? predictions, TEnum value)
    where TEnum : struct, System.Enum;
```
#### Type parameters

<a name='DiGi.GIS.Query.Recall_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_,TEnum).TEnum'></a>

`TEnum`

The class enumeration\.
#### Parameters

<a name='DiGi.GIS.Query.Recall_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_,TEnum).references'></a>

`references` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[TEnum](DiGi.GIS.md#DiGi.GIS.Query.Recall_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_,TEnum).TEnum 'DiGi\.GIS\.Query\.Recall\<TEnum\>\(this System\.Collections\.Generic\.IEnumerable\<TEnum\>, System\.Collections\.Generic\.IEnumerable\<TEnum\>, TEnum\)\.TEnum')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The reference \(true\) class of each item\.

<a name='DiGi.GIS.Query.Recall_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_,TEnum).predictions'></a>

`predictions` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[TEnum](DiGi.GIS.md#DiGi.GIS.Query.Recall_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_,TEnum).TEnum 'DiGi\.GIS\.Query\.Recall\<TEnum\>\(this System\.Collections\.Generic\.IEnumerable\<TEnum\>, System\.Collections\.Generic\.IEnumerable\<TEnum\>, TEnum\)\.TEnum')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The predicted class of each item, in the order of [references](DiGi.GIS.md#DiGi.GIS.Query.Recall_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_,TEnum).references 'DiGi\.GIS\.Query\.Recall\<TEnum\>\(this System\.Collections\.Generic\.IEnumerable\<TEnum\>, System\.Collections\.Generic\.IEnumerable\<TEnum\>, TEnum\)\.references')\.

<a name='DiGi.GIS.Query.Recall_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_,TEnum).value'></a>

`value` [TEnum](DiGi.GIS.md#DiGi.GIS.Query.Recall_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_,TEnum).TEnum 'DiGi\.GIS\.Query\.Recall\<TEnum\>\(this System\.Collections\.Generic\.IEnumerable\<TEnum\>, System\.Collections\.Generic\.IEnumerable\<TEnum\>, TEnum\)\.TEnum')

The class to measure\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The recall in \[0, 1\], or null when either sequence is null, their lengths differ, or no reference is [value](DiGi.GIS.md#DiGi.GIS.Query.Recall_TEnum_(thisSystem.Collections.Generic.IEnumerable_TEnum_,System.Collections.Generic.IEnumerable_TEnum_,TEnum).value 'DiGi\.GIS\.Query\.Recall\<TEnum\>\(this System\.Collections\.Generic\.IEnumerable\<TEnum\>, System\.Collections\.Generic\.IEnumerable\<TEnum\>, TEnum\)\.value')\.

<a name='DiGi.GIS.Query.Reference(thisDiGi.BDOT10k.Classes.OT_ADJA_A)'></a>

## Query\.Reference\(this OT\_ADJA\_A\) Method

Retrieves a reference identifier for the specified OT\_ADJA\_A object\.

```csharp
public static string? Reference(this DiGi.BDOT10k.Classes.OT_ADJA_A? oT_ADJA_A);
```
#### Parameters

<a name='DiGi.GIS.Query.Reference(thisDiGi.BDOT10k.Classes.OT_ADJA_A).oT_ADJA_A'></a>

`oT_ADJA_A` [DiGi\.BDOT10k\.Classes\.OT\_ADJA\_A](https://learn.microsoft.com/en-us/dotnet/api/digi.bdot10k.classes.ot_adja_a 'DiGi\.BDOT10k\.Classes\.OT\_ADJA\_A')

The OT\_ADJA\_A object to retrieve the reference from\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
A string containing the reference identifier, or null if no valid reference could be determined\.

<a name='DiGi.GIS.Query.Reference(thisDiGi.BDOT10k.Classes.OT_ADMS_A)'></a>

## Query\.Reference\(this OT\_ADMS\_A\) Method

Retrieves a reference identifier for the specified OT\_ADMS\_A object\.

```csharp
public static string? Reference(this DiGi.BDOT10k.Classes.OT_ADMS_A? oT_ADMS_A);
```
#### Parameters

<a name='DiGi.GIS.Query.Reference(thisDiGi.BDOT10k.Classes.OT_ADMS_A).oT_ADMS_A'></a>

`oT_ADMS_A` [DiGi\.BDOT10k\.Classes\.OT\_ADMS\_A](https://learn.microsoft.com/en-us/dotnet/api/digi.bdot10k.classes.ot_adms_a 'DiGi\.BDOT10k\.Classes\.OT\_ADMS\_A')

The OT\_ADMS\_A object to retrieve the reference from\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
A string containing the reference identifier, or null if no valid reference could be determined\.

<a name='DiGi.GIS.Query.Reference(thisDiGi.BDOT10k.Classes.OT_BUBD_A)'></a>

## Query\.Reference\(this OT\_BUBD\_A\) Method

Retrieves a reference identifier for the specified OT\_BUBD\_A object\.

```csharp
public static string? Reference(this DiGi.BDOT10k.Classes.OT_BUBD_A? oT_BUBD_A);
```
#### Parameters

<a name='DiGi.GIS.Query.Reference(thisDiGi.BDOT10k.Classes.OT_BUBD_A).oT_BUBD_A'></a>

`oT_BUBD_A` [DiGi\.BDOT10k\.Classes\.OT\_BUBD\_A](https://learn.microsoft.com/en-us/dotnet/api/digi.bdot10k.classes.ot_bubd_a 'DiGi\.BDOT10k\.Classes\.OT\_BUBD\_A')

The OT\_BUBD\_A object to retrieve the reference from\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
A string containing the reference identifier, or null if no valid reference could be determined\.

<a name='DiGi.GIS.Query.Reference(thisDiGi.GML.Classes.Geometry)'></a>

## Query\.Reference\(this Geometry\) Method

Retrieves a reference identifier for the specified geometry object\.

```csharp
public static string? Reference(this DiGi.GML.Classes.Geometry? geometry);
```
#### Parameters

<a name='DiGi.GIS.Query.Reference(thisDiGi.GML.Classes.Geometry).geometry'></a>

`geometry` [DiGi\.GML\.Classes\.Geometry](https://learn.microsoft.com/en-us/dotnet/api/digi.gml.classes.geometry 'DiGi\.GML\.Classes\.Geometry')

The geometry object to retrieve the reference from\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
A string containing the reference identifier, or null if no valid reference could be determined\.

<a name='DiGi.GIS.Query.Reference(thisDiGi.GML.Classes.LinearRing)'></a>

## Query\.Reference\(this LinearRing\) Method

Retrieves a reference identifier for the specified linear ring\.

```csharp
public static string? Reference(this DiGi.GML.Classes.LinearRing? linearRing);
```
#### Parameters

<a name='DiGi.GIS.Query.Reference(thisDiGi.GML.Classes.LinearRing).linearRing'></a>

`linearRing` [DiGi\.GML\.Classes\.LinearRing](https://learn.microsoft.com/en-us/dotnet/api/digi.gml.classes.linearring 'DiGi\.GML\.Classes\.LinearRing')

The linear ring object to retrieve the reference from\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
A string containing the reference identifier, or null if no valid reference could be determined\.

<a name='DiGi.GIS.Query.Reference(thisDiGi.GML.Classes.Polygon)'></a>

## Query\.Reference\(this Polygon\) Method

Retrieves a reference identifier for the specified polygon\.

```csharp
public static string? Reference(this DiGi.GML.Classes.Polygon? polygon);
```
#### Parameters

<a name='DiGi.GIS.Query.Reference(thisDiGi.GML.Classes.Polygon).polygon'></a>

`polygon` [DiGi\.GML\.Classes\.Polygon](https://learn.microsoft.com/en-us/dotnet/api/digi.gml.classes.polygon 'DiGi\.GML\.Classes\.Polygon')

The polygon object to retrieve the reference from\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
A string containing the reference identifier, or null if no valid reference could be determined\.

<a name='DiGi.GIS.Query.ResponseBytesAsync(thisSystem.Net.Http.HttpClient,string,int,System.TimeSpan,System.Threading.CancellationToken)'></a>

## Query\.ResponseBytesAsync\(this HttpClient, string, int, TimeSpan, CancellationToken\) Method

Asynchronously fetches the body of a GET request, retrying transient failures\.

A non-success status is retried only when [IsTransient\(this HttpStatusCode\)](DiGi.GIS.md#DiGi.GIS.Query.IsTransient(thisSystem.Net.HttpStatusCode) 'DiGi\.GIS\.Query\.IsTransient\(this System\.Net\.HttpStatusCode\)') says so; a transport failure or the client's own timeout is retried as well. The delay doubles after each attempt, and a `Retry-After` the server sends takes its place for the attempt that follows, up to a minute. Same policy as [ElevationAsync\(this HttpClient, Point2D, int, TimeSpan, CancellationToken\)](DiGi.GIS.md#DiGi.GIS.Query.ElevationAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.Point2D,int,System.TimeSpan,System.Threading.CancellationToken) 'DiGi\.GIS\.Query\.ElevationAsync\(this System\.Net\.Http\.HttpClient, DiGi\.Geometry\.Planar\.Classes\.Point2D, int, System\.TimeSpan, System\.Threading\.CancellationToken\)'), except that HTTP 500 is not retried.

The body is returned whatever it contains: the GUGiK services answer service exceptions with HTTP 200, so classifying the content is the caller's job.

```csharp
public static System.Threading.Tasks.Task<byte[]?> ResponseBytesAsync(this System.Net.Http.HttpClient? httpClient, string? url, int retryCount, System.TimeSpan retryDelay, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.Query.ResponseBytesAsync(thisSystem.Net.Http.HttpClient,string,int,System.TimeSpan,System.Threading.CancellationToken).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The HTTP client used to send the request\.

<a name='DiGi.GIS.Query.ResponseBytesAsync(thisSystem.Net.Http.HttpClient,string,int,System.TimeSpan,System.Threading.CancellationToken).url'></a>

`url` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The request URL\.

<a name='DiGi.GIS.Query.ResponseBytesAsync(thisSystem.Net.Http.HttpClient,string,int,System.TimeSpan,System.Threading.CancellationToken).retryCount'></a>

`retryCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of times a transient failure is retried; zero sends the request once\.

<a name='DiGi.GIS.Query.ResponseBytesAsync(thisSystem.Net.Http.HttpClient,string,int,System.TimeSpan,System.Threading.CancellationToken).retryDelay'></a>

`retryDelay` [System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

The delay before the first retry, doubling for each attempt after that\.

<a name='DiGi.GIS.Query.ResponseBytesAsync(thisSystem.Net.Http.HttpClient,string,int,System.TimeSpan,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The response body, or null when the arguments are missing or the request still fails after the retries\.

<a name='DiGi.GIS.Query.SettlementType(thisDiGi.GIS.Classes.AdministrativeSubdivision)'></a>

## Query\.SettlementType\(this AdministrativeSubdivision\) Method

Maps an administrative subdivision object to a settlement type based on its type property\.

```csharp
public static DiGi.GIS.Enums.SettlementType SettlementType(this DiGi.GIS.Classes.AdministrativeSubdivision administrativeSubdivision);
```
#### Parameters

<a name='DiGi.GIS.Query.SettlementType(thisDiGi.GIS.Classes.AdministrativeSubdivision).administrativeSubdivision'></a>

`administrativeSubdivision` [AdministrativeSubdivision](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeSubdivision 'DiGi\.GIS\.Classes\.AdministrativeSubdivision')

The administrative subdivision instance\.

#### Returns
[SettlementType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.SettlementType 'DiGi\.GIS\.Enums\.SettlementType')  
The corresponding [SettlementType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.SettlementType 'DiGi\.GIS\.Enums\.SettlementType')\.

<a name='DiGi.GIS.Query.SettlementType(thisDiGi.GIS.Enums.AdministrativeSubdivisionType)'></a>

## Query\.SettlementType\(this AdministrativeSubdivisionType\) Method

Maps an administrative subdivision type to a settlement type\.

```csharp
public static DiGi.GIS.Enums.SettlementType SettlementType(this DiGi.GIS.Enums.AdministrativeSubdivisionType administrativeSubdivisionType);
```
#### Parameters

<a name='DiGi.GIS.Query.SettlementType(thisDiGi.GIS.Enums.AdministrativeSubdivisionType).administrativeSubdivisionType'></a>

`administrativeSubdivisionType` [AdministrativeSubdivisionType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.AdministrativeSubdivisionType 'DiGi\.GIS\.Enums\.AdministrativeSubdivisionType')

The administrative subdivision type to convert\.

#### Returns
[SettlementType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.SettlementType 'DiGi\.GIS\.Enums\.SettlementType')  
The corresponding [SettlementType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.SettlementType 'DiGi\.GIS\.Enums\.SettlementType')\.

<a name='DiGi.GIS.Query.Size(byte[])'></a>

## Query\.Size\(byte\[\]\) Method

Determines the dimensions of an image from its byte array representation, supporting PNG and JPEG formats\.

```csharp
public static DiGi.Core.Classes.Size? Size(byte[]? bytes);
```
#### Parameters

<a name='DiGi.GIS.Query.Size(byte[]).bytes'></a>

`bytes` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The byte array containing the raw image data\.

#### Returns
[DiGi\.Core\.Classes\.Size](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.size 'DiGi\.Core\.Classes\.Size')  
A [Size\(byte\[\]\)](DiGi.GIS.md#DiGi.GIS.Query.Size(byte[]) 'DiGi\.GIS\.Query\.Size\(byte\[\]\)') object containing the width and height if the format is supported and valid; otherwise, `null`\.

<a name='DiGi.GIS.Query.StatisticalData_TStatisticalData_(thisDiGi.GIS.Classes.StatisticalDataCollection,DiGi.BDL.Enums.Variable)'></a>

## Query\.StatisticalData\<TStatisticalData\>\(this StatisticalDataCollection, Variable\) Method

Retrieves a specific statistical data item from the collection based on the provided variable\.

```csharp
public static TStatisticalData? StatisticalData<TStatisticalData>(this DiGi.GIS.Classes.StatisticalDataCollection? statisticalDataCollection, DiGi.BDL.Enums.Variable variable)
    where TStatisticalData : DiGi.GIS.Interfaces.IStatisticalData;
```
#### Type parameters

<a name='DiGi.GIS.Query.StatisticalData_TStatisticalData_(thisDiGi.GIS.Classes.StatisticalDataCollection,DiGi.BDL.Enums.Variable).TStatisticalData'></a>

`TStatisticalData`

The type of statistical data to retrieve, which must implement [IStatisticalData](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IStatisticalData 'DiGi\.GIS\.Interfaces\.IStatisticalData')\.
#### Parameters

<a name='DiGi.GIS.Query.StatisticalData_TStatisticalData_(thisDiGi.GIS.Classes.StatisticalDataCollection,DiGi.BDL.Enums.Variable).statisticalDataCollection'></a>

`statisticalDataCollection` [StatisticalDataCollection](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalDataCollection 'DiGi\.GIS\.Classes\.StatisticalDataCollection')

The collection of statistical data to search within\.

<a name='DiGi.GIS.Query.StatisticalData_TStatisticalData_(thisDiGi.GIS.Classes.StatisticalDataCollection,DiGi.BDL.Enums.Variable).variable'></a>

`variable` [DiGi\.BDL\.Enums\.Variable](https://learn.microsoft.com/en-us/dotnet/api/digi.bdl.enums.variable 'DiGi\.BDL\.Enums\.Variable')

The variable used as a reference key to find the specific statistical data item\.

#### Returns
[TStatisticalData](DiGi.GIS.md#DiGi.GIS.Query.StatisticalData_TStatisticalData_(thisDiGi.GIS.Classes.StatisticalDataCollection,DiGi.BDL.Enums.Variable).TStatisticalData 'DiGi\.GIS\.Query\.StatisticalData\<TStatisticalData\>\(this DiGi\.GIS\.Classes\.StatisticalDataCollection, DiGi\.BDL\.Enums\.Variable\)\.TStatisticalData')  
The found statistical data item of type [TStatisticalData](DiGi.GIS.md#DiGi.GIS.Query.StatisticalData_TStatisticalData_(thisDiGi.GIS.Classes.StatisticalDataCollection,DiGi.BDL.Enums.Variable).TStatisticalData 'DiGi\.GIS\.Query\.StatisticalData\<TStatisticalData\>\(this DiGi\.GIS\.Classes\.StatisticalDataCollection, DiGi\.BDL\.Enums\.Variable\)\.TStatisticalData'), or default if not found or if the collection is null\.

<a name='DiGi.GIS.Query.StatisticalDataCollectionDictionary(DiGi.GIS.Classes.StatisticalDataCollectionFile,System.Collections.Generic.IEnumerable_string_)'></a>

## Query\.StatisticalDataCollectionDictionary\(StatisticalDataCollectionFile, IEnumerable\<string\>\) Method

Creates a dictionary of statistical data collections based on the provided file and a collection of references\.

```csharp
public static System.Collections.Generic.Dictionary<string,DiGi.GIS.Classes.StatisticalDataCollection>? StatisticalDataCollectionDictionary(DiGi.GIS.Classes.StatisticalDataCollectionFile? statisticalDataCollectionFile, System.Collections.Generic.IEnumerable<string>? references);
```
#### Parameters

<a name='DiGi.GIS.Query.StatisticalDataCollectionDictionary(DiGi.GIS.Classes.StatisticalDataCollectionFile,System.Collections.Generic.IEnumerable_string_).statisticalDataCollectionFile'></a>

`statisticalDataCollectionFile` [StatisticalDataCollectionFile](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalDataCollectionFile 'DiGi\.GIS\.Classes\.StatisticalDataCollectionFile')

The statistical data collection file to retrieve data from\.

<a name='DiGi.GIS.Query.StatisticalDataCollectionDictionary(DiGi.GIS.Classes.StatisticalDataCollectionFile,System.Collections.Generic.IEnumerable_string_).references'></a>

`references` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

A collection of string references used to look up the statistical data\.

#### Returns
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[StatisticalDataCollection](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalDataCollection 'DiGi\.GIS\.Classes\.StatisticalDataCollection')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')  
A dictionary mapping reference strings to their corresponding [StatisticalDataCollection](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalDataCollection 'DiGi\.GIS\.Classes\.StatisticalDataCollection'), or null if inputs are invalid\.

<a name='DiGi.GIS.Query.StatisticalDataCollectionDictionary(string,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_)'></a>

## Query\.StatisticalDataCollectionDictionary\(string, IEnumerable\<Building2D\>\) Method

Creates a dictionary of statistical data collections mapped to [DiGi\.Core\.Classes\.GuidReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidreference 'DiGi\.Core\.Classes\.GuidReference') objects derived from the provided building entities\.

```csharp
public static System.Collections.Generic.Dictionary<DiGi.Core.Classes.GuidReference,DiGi.GIS.Classes.StatisticalDataCollection>? StatisticalDataCollectionDictionary(string? directory, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.Building2D>? building2Ds);
```
#### Parameters

<a name='DiGi.GIS.Query.StatisticalDataCollectionDictionary(string,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path to the directory containing statistical data collection files\.

<a name='DiGi.GIS.Query.StatisticalDataCollectionDictionary(string,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_).building2Ds'></a>

`building2Ds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

A collection of [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D') objects used to generate references for lookup\.

#### Returns
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[DiGi\.Core\.Classes\.GuidReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidreference 'DiGi\.Core\.Classes\.GuidReference')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[StatisticalDataCollection](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalDataCollection 'DiGi\.GIS\.Classes\.StatisticalDataCollection')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')  
A dictionary mapping [DiGi\.Core\.Classes\.GuidReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidreference 'DiGi\.Core\.Classes\.GuidReference') to their corresponding [StatisticalDataCollection](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalDataCollection 'DiGi\.GIS\.Classes\.StatisticalDataCollection'), or null if the directory is invalid or building list is null\.

<a name='DiGi.GIS.Query.StatisticalDataCollectionDictionary(string,System.Collections.Generic.IEnumerable_string_)'></a>

## Query\.StatisticalDataCollectionDictionary\(string, IEnumerable\<string\>\) Method

Creates a dictionary of statistical data collections by searching for relevant files within a specified directory using the provided references\.

```csharp
public static System.Collections.Generic.Dictionary<string,DiGi.GIS.Classes.StatisticalDataCollection>? StatisticalDataCollectionDictionary(string? directory, System.Collections.Generic.IEnumerable<string>? references);
```
#### Parameters

<a name='DiGi.GIS.Query.StatisticalDataCollectionDictionary(string,System.Collections.Generic.IEnumerable_string_).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path to the directory containing statistical data collection files\.

<a name='DiGi.GIS.Query.StatisticalDataCollectionDictionary(string,System.Collections.Generic.IEnumerable_string_).references'></a>

`references` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

A collection of string references used to look up the statistical data\.

#### Returns
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[StatisticalDataCollection](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalDataCollection 'DiGi\.GIS\.Classes\.StatisticalDataCollection')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')  
A dictionary mapping reference strings to their corresponding [StatisticalDataCollection](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalDataCollection 'DiGi\.GIS\.Classes\.StatisticalDataCollection'), or null if the directory is invalid or references are null\.

<a name='DiGi.GIS.Query.TrueOrthoSheetsAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.Point2D,int,System.TimeSpan,System.Nullable_System.DateTimeOffset_,System.Threading.CancellationToken)'></a>

## Query\.TrueOrthoSheetsAsync\(this HttpClient, Point2D, int, TimeSpan, Nullable\<DateTimeOffset\>, CancellationToken\) Method

Asynchronously reads the true orthophoto sheets covering a point from the true orthophoto WMS \([TrueOrtho](DiGi.GIS.Constants.md#DiGi.GIS.Constants.WebService.TrueOrtho 'DiGi\.GIS\.Constants\.WebService\.TrueOrtho')\), as [OrtoSheet](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet 'DiGi\.GIS\.Classes\.OrtoSheet') objects of type [TrueOrtho](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoType.TrueOrtho 'DiGi\.GIS\.Enums\.OrtoType\.TrueOrtho')\.

True orthophotos are a product of their own and are not rows of the orthophoto index WFS, which has no true orthophoto feed (its WFS answers `Unauthorized`). Coverage is limited to about a dozen cities (2026-11-03), so most points return an empty list.

Two requests are sent one after the other: the HTML answer for the attributes, then the GML answer for the footprints ([ToDiGi\_OrtoSheets\(this string, string, Nullable&lt;DateTimeOffset&gt;\)](DiGi.GIS.md#DiGi.GIS.Convert.ToDiGi_OrtoSheets(thisstring,string,System.Nullable_System.DateTimeOffset_) 'DiGi\.GIS\.Convert\.ToDiGi\_OrtoSheets\(this string, string, System\.Nullable\<System\.DateTimeOffset\>\)') pairs them). A failed GML request leaves the footprints null rather than failing the call.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.GIS.Classes.OrtoSheet>?> TrueOrthoSheetsAsync(this System.Net.Http.HttpClient? httpClient, DiGi.Geometry.Planar.Classes.Point2D? point2D, int retryCount, System.TimeSpan retryDelay, System.Nullable<System.DateTimeOffset> probeDate=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.Query.TrueOrthoSheetsAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.Point2D,int,System.TimeSpan,System.Nullable_System.DateTimeOffset_,System.Threading.CancellationToken).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The HTTP client used to send the requests\.

<a name='DiGi.GIS.Query.TrueOrthoSheetsAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.Point2D,int,System.TimeSpan,System.Nullable_System.DateTimeOffset_,System.Threading.CancellationToken).point2D'></a>

`point2D` [DiGi\.Geometry\.Planar\.Classes\.Point2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.point2d 'DiGi\.Geometry\.Planar\.Classes\.Point2D')

The point in EPSG:2180, easting in X\.

<a name='DiGi.GIS.Query.TrueOrthoSheetsAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.Point2D,int,System.TimeSpan,System.Nullable_System.DateTimeOffset_,System.Threading.CancellationToken).retryCount'></a>

`retryCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of times a transient failure is retried\.

<a name='DiGi.GIS.Query.TrueOrthoSheetsAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.Point2D,int,System.TimeSpan,System.Nullable_System.DateTimeOffset_,System.Threading.CancellationToken).retryDelay'></a>

`retryDelay` [System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

The delay before the first retry, doubling for each attempt after that\.

<a name='DiGi.GIS.Query.TrueOrthoSheetsAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.Point2D,int,System.TimeSpan,System.Nullable_System.DateTimeOffset_,System.Threading.CancellationToken).probeDate'></a>

`probeDate` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The moment stamped on every sheet; the current UTC time when null\.

<a name='DiGi.GIS.Query.TrueOrthoSheetsAsync(thisSystem.Net.Http.HttpClient,DiGi.Geometry.Planar.Classes.Point2D,int,System.TimeSpan,System.Nullable_System.DateTimeOffset_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[OrtoSheet](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet 'DiGi\.GIS\.Classes\.OrtoSheet')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The sheets covering the point \(empty when there is none\), or null when an argument is missing or the HTML request fails\.

<a name='DiGi.GIS.Query.Url_Elevation(thisDiGi.Geometry.Planar.Classes.Point2D)'></a>

## Query\.Url\_Elevation\(this Point2D\) Method

Generates a URL for querying elevation data for a given 2D point from the GUGiK API\.

The two services read the EPSG:2180 (PL-1992) axes the opposite way round. A [DiGi\.Geometry\.Planar\.Classes\.Point2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.point2d 'DiGi\.Geometry\.Planar\.Classes\.Point2D') holds easting in `X` and northing in `Y`, which is what [Url\_OrtoData\(this BoundingBox2D, int, int, int\)](DiGi.GIS.md#DiGi.GIS.Query.Url_OrtoData(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,int,int,int) 'DiGi\.GIS\.Query\.Url\_OrtoData\(this DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D, int, int, int\)') writes into a WMS bounding box; the `GetHByXY` service of the terrain model instead follows the official PL-1992 axis order and expects `x` to carry the northing and `y` the easting. The two are therefore swapped here.

Passing them the other way round does not fail loudly: outside the coverage of the terrain model the service answers `0`, which parses as a valid elevation and places the building at sea level, and a swapped pair that happens to stay inside the country returns the elevation of a different place altogether.

```csharp
public static string? Url_Elevation(this DiGi.Geometry.Planar.Classes.Point2D? point2D);
```
#### Parameters

<a name='DiGi.GIS.Query.Url_Elevation(thisDiGi.Geometry.Planar.Classes.Point2D).point2D'></a>

`point2D` [DiGi\.Geometry\.Planar\.Classes\.Point2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.point2d 'DiGi\.Geometry\.Planar\.Classes\.Point2D')

The 2D point for which to retrieve elevation\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
A string containing the constructed elevation query URL, or null if the point is null\.

<a name='DiGi.GIS.Query.Url_OrtoData(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,int,double)'></a>

## Query\.Url\_OrtoData\(this BoundingBox2D, int, double\) Method

Generates a URL for orthophoto data based on a bounding box, year, and scale factor\.

```csharp
public static string? Url_OrtoData(this DiGi.Geometry.Planar.Classes.BoundingBox2D? boundingBox2D, int year, double scale);
```
#### Parameters

<a name='DiGi.GIS.Query.Url_OrtoData(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,int,double).boundingBox2D'></a>

`boundingBox2D` [DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')

The bounding box defining the geographic area\.

<a name='DiGi.GIS.Query.Url_OrtoData(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,int,double).year'></a>

`year` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The year of the orthophoto data to retrieve\.

<a name='DiGi.GIS.Query.Url_OrtoData(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,int,double).scale'></a>

`scale` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The scale used to calculate the pixel dimensions of the image\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
A string containing the constructed URL, or null if the bounding box is null\.

<a name='DiGi.GIS.Query.Url_OrtoData(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,int,int,int)'></a>

## Query\.Url\_OrtoData\(this BoundingBox2D, int, int, int\) Method

Generates a URL for orthophoto data based on a bounding box, year, and specific pixel dimensions\.

```csharp
public static string? Url_OrtoData(this DiGi.Geometry.Planar.Classes.BoundingBox2D? boundingBox2D, int year, int width, int height);
```
#### Parameters

<a name='DiGi.GIS.Query.Url_OrtoData(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,int,int,int).boundingBox2D'></a>

`boundingBox2D` [DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')

The bounding box defining the geographic area\.

<a name='DiGi.GIS.Query.Url_OrtoData(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,int,int,int).year'></a>

`year` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The year of the orthophoto data to retrieve\.

<a name='DiGi.GIS.Query.Url_OrtoData(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,int,int,int).width'></a>

`width` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The width of the requested image in pixels\.

<a name='DiGi.GIS.Query.Url_OrtoData(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,int,int,int).height'></a>

`height` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The height of the requested image in pixels\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
A string containing the constructed URL, or null if the bounding box is null\.

<a name='DiGi.GIS.Query.Url_OrtoImage(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,string,string,string,int,int)'></a>

## Query\.Url\_OrtoImage\(this BoundingBox2D, string, string, string, int, int\) Method

Generates a WMS `GetMap` URL for one tile of a time\-enabled orthophoto service\.

Pinned to `VERSION=1.1.0` with an easting-first `BBOX`, the form [Url\_OrtoData\(this BoundingBox2D, int, int, int\)](DiGi.GIS.md#DiGi.GIS.Query.Url_OrtoData(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,int,int,int) 'DiGi\.GIS\.Query\.Url\_OrtoData\(this DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D, int, int, int\)') already uses. WMS 1.3.0 reads EPSG:2180 northing first; do not switch versions without re-probing.

The URL is built whatever the scale. Whether the tile is fine enough for the service to answer with imagery is for [OrtoImageScaleDenominator\(this BoundingBox2D, int\)](DiGi.GIS.md#DiGi.GIS.Query.OrtoImageScaleDenominator(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,int) 'DiGi\.GIS\.Query\.OrtoImageScaleDenominator\(this DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D, int\)') to check.

```csharp
public static string? Url_OrtoImage(this DiGi.Geometry.Planar.Classes.BoundingBox2D? boundingBox2D, string? serviceUrl, string? layer, string? time, int width, int height);
```
#### Parameters

<a name='DiGi.GIS.Query.Url_OrtoImage(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,string,string,string,int,int).boundingBox2D'></a>

`boundingBox2D` [DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')

The tile in EPSG:2180, easting in X\.

<a name='DiGi.GIS.Query.Url_OrtoImage(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,string,string,string,int,int).serviceUrl'></a>

`serviceUrl` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The WMS endpoint \([StandardResolutionTime](DiGi.GIS.Constants.md#DiGi.GIS.Constants.WebService.StandardResolutionTime 'DiGi\.GIS\.Constants\.WebService\.StandardResolutionTime') or [HighResolutionTime](DiGi.GIS.Constants.md#DiGi.GIS.Constants.WebService.HighResolutionTime 'DiGi\.GIS\.Constants\.WebService\.HighResolutionTime')\)\.

<a name='DiGi.GIS.Query.Url_OrtoImage(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,string,string,string,int,int).layer'></a>

`layer` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The layer, which differs per service \([StandardResolutionTimeLayer](DiGi.GIS.Constants.md#DiGi.GIS.Constants.WebService.StandardResolutionTimeLayer 'DiGi\.GIS\.Constants\.WebService\.StandardResolutionTimeLayer'), [HighResolutionTimeLayer](DiGi.GIS.Constants.md#DiGi.GIS.Constants.WebService.HighResolutionTimeLayer 'DiGi\.GIS\.Constants\.WebService\.HighResolutionTimeLayer')\)\.

<a name='DiGi.GIS.Query.Url_OrtoImage(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,string,string,string,int,int).time'></a>

`time` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The `TIME` value: a year, a month \(`yyyy-MM`\) or a day \(`yyyy-MM-dd`\)\.

<a name='DiGi.GIS.Query.Url_OrtoImage(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,string,string,string,int,int).width'></a>

`width` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The width of the image in pixels\.

<a name='DiGi.GIS.Query.Url_OrtoImage(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,string,string,string,int,int).height'></a>

`height` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The height of the image in pixels\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The URL, or null when an argument is missing or a size is not positive\.

<a name='DiGi.GIS.Query.Url_OrtoSheetCount(string,DiGi.Geometry.Planar.Classes.BoundingBox2D)'></a>

## Query\.Url\_OrtoSheetCount\(string, BoundingBox2D\) Method

Generates a WFS `GetFeature` URL with `RESULTTYPE=hits`, which answers only the number of features of a yearly orthophoto index typename \(attribute `numberOfFeatures`\)\.

The `BBOX` uses the same form as [Url\_OrtoSheets\(string, int, int, BoundingBox2D\)](DiGi.GIS.md#DiGi.GIS.Query.Url_OrtoSheets(string,int,int,DiGi.Geometry.Planar.Classes.BoundingBox2D) 'DiGi\.GIS\.Query\.Url\_OrtoSheets\(string, int, int, DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D\)') ([OrtoSheetBBox\(this BoundingBox2D\)](DiGi.GIS.md#DiGi.GIS.Query.OrtoSheetBBox(thisDiGi.Geometry.Planar.Classes.BoundingBox2D) 'DiGi\.GIS\.Query\.OrtoSheetBBox\(this DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D\)')).

```csharp
public static string? Url_OrtoSheetCount(string? typeName, DiGi.Geometry.Planar.Classes.BoundingBox2D? boundingBox2D=null);
```
#### Parameters

<a name='DiGi.GIS.Query.Url_OrtoSheetCount(string,DiGi.Geometry.Planar.Classes.BoundingBox2D).typeName'></a>

`typeName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The yearly typename \([OrtoSheetTypeName\(int\)](DiGi.GIS.md#DiGi.GIS.Query.OrtoSheetTypeName(int) 'DiGi\.GIS\.Query\.OrtoSheetTypeName\(int\)')\)\.

<a name='DiGi.GIS.Query.Url_OrtoSheetCount(string,DiGi.Geometry.Planar.Classes.BoundingBox2D).boundingBox2D'></a>

`boundingBox2D` [DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')

An optional filter box in EPSG:2180, easting in X\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The URL, or null when the typename is empty\.

<a name='DiGi.GIS.Query.Url_OrtoSheets(string,int,int,DiGi.Geometry.Planar.Classes.BoundingBox2D)'></a>

## Query\.Url\_OrtoSheets\(string, int, int, BoundingBox2D\) Method

Generates a WFS `GetFeature` URL for one page of a yearly orthophoto index typename\.

`VERSION=1.1.0` is mandatory: without it the service answers `MissingParameterValue`. Paging uses `MAXFEATURES` and `STARTINDEX`, both honoured by the service.

The `BBOX` is written easting first and without a CRS suffix, which is how the service reads it. Appending `,EPSG:2180` flips the expected order to northing first (the official axis order of EPSG:2180, the same order the response `posList` uses), and an easting-first box then silently matches nothing.

```csharp
public static string? Url_OrtoSheets(string? typeName, int startIndex, int count, DiGi.Geometry.Planar.Classes.BoundingBox2D? boundingBox2D=null);
```
#### Parameters

<a name='DiGi.GIS.Query.Url_OrtoSheets(string,int,int,DiGi.Geometry.Planar.Classes.BoundingBox2D).typeName'></a>

`typeName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The yearly typename \([OrtoSheetTypeName\(int\)](DiGi.GIS.md#DiGi.GIS.Query.OrtoSheetTypeName(int) 'DiGi\.GIS\.Query\.OrtoSheetTypeName\(int\)')\)\.

<a name='DiGi.GIS.Query.Url_OrtoSheets(string,int,int,DiGi.Geometry.Planar.Classes.BoundingBox2D).startIndex'></a>

`startIndex` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The zero\-based index of the first feature of the page\.

<a name='DiGi.GIS.Query.Url_OrtoSheets(string,int,int,DiGi.Geometry.Planar.Classes.BoundingBox2D).count'></a>

`count` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of features of the page\.

<a name='DiGi.GIS.Query.Url_OrtoSheets(string,int,int,DiGi.Geometry.Planar.Classes.BoundingBox2D).boundingBox2D'></a>

`boundingBox2D` [DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')

An optional filter box in EPSG:2180, easting in X\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The URL, or null when the typename is empty, the start index is negative or the count is not positive\.

<a name='DiGi.GIS.Query.Url_TrueOrthoSheets(thisDiGi.Geometry.Planar.Classes.Point2D,string,int)'></a>

## Query\.Url\_TrueOrthoSheets\(this Point2D, string, int\) Method

Generates a WMS `GetFeatureInfo` URL asking the true orthophoto service which index sheets \([TrueOrthoIndexLayer](DiGi.GIS.Constants.md#DiGi.GIS.Constants.WebService.TrueOrthoIndexLayer 'DiGi\.GIS\.Constants\.WebService\.TrueOrthoIndexLayer')\) cover a point\.

The point is the centre of a 101 x 101 pixel image at 1 m per pixel, queried at its centre pixel. Pinned to `VERSION=1.1.0` with an easting-first `BBOX`, as [Url\_OrtoImage\(this BoundingBox2D, string, string, string, int, int\)](DiGi.GIS.md#DiGi.GIS.Query.Url_OrtoImage(thisDiGi.Geometry.Planar.Classes.BoundingBox2D,string,string,string,int,int) 'DiGi\.GIS\.Query\.Url\_OrtoImage\(this DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D, string, string, string, int, int\)').

Only [TrueOrthoInfoFormatHtml](DiGi.GIS.Constants.md#DiGi.GIS.Constants.WebService.TrueOrthoInfoFormatHtml 'DiGi\.GIS\.Constants\.WebService\.TrueOrthoInfoFormatHtml') carries the sheet attributes; [TrueOrthoInfoFormatGml](DiGi.GIS.Constants.md#DiGi.GIS.Constants.WebService.TrueOrthoInfoFormatGml 'DiGi\.GIS\.Constants\.WebService\.TrueOrthoInfoFormatGml') carries the sheet boxes only, in the same order (verified 2026-11-03).

```csharp
public static string? Url_TrueOrthoSheets(this DiGi.Geometry.Planar.Classes.Point2D? point2D, string? infoFormat, int featureCount=50);
```
#### Parameters

<a name='DiGi.GIS.Query.Url_TrueOrthoSheets(thisDiGi.Geometry.Planar.Classes.Point2D,string,int).point2D'></a>

`point2D` [DiGi\.Geometry\.Planar\.Classes\.Point2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.point2d 'DiGi\.Geometry\.Planar\.Classes\.Point2D')

The point in EPSG:2180, easting in X\.

<a name='DiGi.GIS.Query.Url_TrueOrthoSheets(thisDiGi.Geometry.Planar.Classes.Point2D,string,int).infoFormat'></a>

`infoFormat` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The `INFO_FORMAT` value\.

<a name='DiGi.GIS.Query.Url_TrueOrthoSheets(thisDiGi.Geometry.Planar.Classes.Point2D,string,int).featureCount'></a>

`featureCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The maximum number of sheets to return\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The URL, or null when an argument is missing or [featureCount](DiGi.GIS.md#DiGi.GIS.Query.Url_TrueOrthoSheets(thisDiGi.Geometry.Planar.Classes.Point2D,string,int).featureCount 'DiGi\.GIS\.Query\.Url\_TrueOrthoSheets\(this DiGi\.Geometry\.Planar\.Classes\.Point2D, string, int\)\.featureCount') is not positive\.

<a name='DiGi.GIS.Query.UserYearBuilt(string,DiGi.GIS.Classes.Building2D)'></a>

## Query\.UserYearBuilt\(string, Building2D\) Method

Retrieves the user\-defined year built for the specified building using the provided directory path\.

```csharp
public static System.Nullable<short> UserYearBuilt(string? directory, DiGi.GIS.Classes.Building2D? builidng2D);
```
#### Parameters

<a name='DiGi.GIS.Query.UserYearBuilt(string,DiGi.GIS.Classes.Building2D).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The directory path where the data is located\.

<a name='DiGi.GIS.Query.UserYearBuilt(string,DiGi.GIS.Classes.Building2D).builidng2D'></a>

`builidng2D` [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

The 2D building object to retrieve the year built for\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int16](https://learn.microsoft.com/en-us/dotnet/api/system.int16 'System\.Int16')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The user\-defined year built if found; otherwise, null\.

<a name='DiGi.GIS.Query.UserYearBuilt(thisDiGi.GIS.Classes.GISModelFile,DiGi.GIS.Classes.Building2D)'></a>

## Query\.UserYearBuilt\(this GISModelFile, Building2D\) Method

Retrieves the user\-defined year built for the specified building using the provided GIS model file\.

```csharp
public static System.Nullable<short> UserYearBuilt(this DiGi.GIS.Classes.GISModelFile? gISModelFile, DiGi.GIS.Classes.Building2D? builidng2D);
```
#### Parameters

<a name='DiGi.GIS.Query.UserYearBuilt(thisDiGi.GIS.Classes.GISModelFile,DiGi.GIS.Classes.Building2D).gISModelFile'></a>

`gISModelFile` [GISModelFile](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelFile 'DiGi\.GIS\.Classes\.GISModelFile')

The GIS model file containing the data\.

<a name='DiGi.GIS.Query.UserYearBuilt(thisDiGi.GIS.Classes.GISModelFile,DiGi.GIS.Classes.Building2D).builidng2D'></a>

`builidng2D` [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

The 2D building object to retrieve the year built for\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int16](https://learn.microsoft.com/en-us/dotnet/api/system.int16 'System\.Int16')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The user\-defined year built if found; otherwise, null\.

<a name='DiGi.GIS.Query.YearBuiltDataDictionary_TYearBuiltData_(DiGi.GIS.Classes.GISModelFile,System.Collections.Generic.IEnumerable_string_)'></a>

## Query\.YearBuiltDataDictionary\<TYearBuiltData\>\(GISModelFile, IEnumerable\<string\>\) Method

Retrieves a dictionary of year built data associated with the provided references, based on the GIS model file's location\.

```csharp
public static System.Collections.Generic.Dictionary<string,TYearBuiltData>? YearBuiltDataDictionary<TYearBuiltData>(DiGi.GIS.Classes.GISModelFile? gISModelFile, System.Collections.Generic.IEnumerable<string>? references)
    where TYearBuiltData : DiGi.GIS.Interfaces.IYearBuiltData;
```
#### Type parameters

<a name='DiGi.GIS.Query.YearBuiltDataDictionary_TYearBuiltData_(DiGi.GIS.Classes.GISModelFile,System.Collections.Generic.IEnumerable_string_).TYearBuiltData'></a>

`TYearBuiltData`

The type of year built data, which must implement [IYearBuiltData](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IYearBuiltData 'DiGi\.GIS\.Interfaces\.IYearBuiltData')\.
#### Parameters

<a name='DiGi.GIS.Query.YearBuiltDataDictionary_TYearBuiltData_(DiGi.GIS.Classes.GISModelFile,System.Collections.Generic.IEnumerable_string_).gISModelFile'></a>

`gISModelFile` [GISModelFile](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelFile 'DiGi\.GIS\.Classes\.GISModelFile')

The GIS model file used to determine the path for the year built data file\.

<a name='DiGi.GIS.Query.YearBuiltDataDictionary_TYearBuiltData_(DiGi.GIS.Classes.GISModelFile,System.Collections.Generic.IEnumerable_string_).references'></a>

`references` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

A collection of reference strings to look up\.

#### Returns
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[TYearBuiltData](DiGi.GIS.md#DiGi.GIS.Query.YearBuiltDataDictionary_TYearBuiltData_(DiGi.GIS.Classes.GISModelFile,System.Collections.Generic.IEnumerable_string_).TYearBuiltData 'DiGi\.GIS\.Query\.YearBuiltDataDictionary\<TYearBuiltData\>\(DiGi\.GIS\.Classes\.GISModelFile, System\.Collections\.Generic\.IEnumerable\<string\>\)\.TYearBuiltData')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')  
A dictionary mapping references to their corresponding year built data, or null if inputs are invalid or the associated data file is missing\.

<a name='DiGi.GIS.Query.YearBuiltDataDictionary_TYearBuiltData_(DiGi.GIS.Classes.YearBuiltDataFile,System.Collections.Generic.IEnumerable_string_)'></a>

## Query\.YearBuiltDataDictionary\<TYearBuiltData\>\(YearBuiltDataFile, IEnumerable\<string\>\) Method

Retrieves a dictionary of year built data from a specific year built data file for the provided references\.

```csharp
public static System.Collections.Generic.Dictionary<string,TYearBuiltData>? YearBuiltDataDictionary<TYearBuiltData>(DiGi.GIS.Classes.YearBuiltDataFile? yearBuiltDataFile, System.Collections.Generic.IEnumerable<string>? references)
    where TYearBuiltData : DiGi.GIS.Interfaces.IYearBuiltData;
```
#### Type parameters

<a name='DiGi.GIS.Query.YearBuiltDataDictionary_TYearBuiltData_(DiGi.GIS.Classes.YearBuiltDataFile,System.Collections.Generic.IEnumerable_string_).TYearBuiltData'></a>

`TYearBuiltData`

The type of year built data, which must implement [IYearBuiltData](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IYearBuiltData 'DiGi\.GIS\.Interfaces\.IYearBuiltData')\.
#### Parameters

<a name='DiGi.GIS.Query.YearBuiltDataDictionary_TYearBuiltData_(DiGi.GIS.Classes.YearBuiltDataFile,System.Collections.Generic.IEnumerable_string_).yearBuiltDataFile'></a>

`yearBuiltDataFile` [YearBuiltDataFile](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuiltDataFile 'DiGi\.GIS\.Classes\.YearBuiltDataFile')

The year built data file to query\.

<a name='DiGi.GIS.Query.YearBuiltDataDictionary_TYearBuiltData_(DiGi.GIS.Classes.YearBuiltDataFile,System.Collections.Generic.IEnumerable_string_).references'></a>

`references` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

A collection of reference strings to look up\.

#### Returns
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[TYearBuiltData](DiGi.GIS.md#DiGi.GIS.Query.YearBuiltDataDictionary_TYearBuiltData_(DiGi.GIS.Classes.YearBuiltDataFile,System.Collections.Generic.IEnumerable_string_).TYearBuiltData 'DiGi\.GIS\.Query\.YearBuiltDataDictionary\<TYearBuiltData\>\(DiGi\.GIS\.Classes\.YearBuiltDataFile, System\.Collections\.Generic\.IEnumerable\<string\>\)\.TYearBuiltData')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')  
A dictionary mapping references to their corresponding year built data, or null if inputs are invalid\.

<a name='DiGi.GIS.Query.YearBuiltDataDictionary_TYearBuiltData_(string,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_)'></a>

## Query\.YearBuiltDataDictionary\<TYearBuiltData\>\(string, IEnumerable\<Building2D\>\) Method

Retrieves a dictionary of year built data keyed by GuidReference for the provided collection of Building2D objects within the specified directory\.

```csharp
public static System.Collections.Generic.Dictionary<DiGi.Core.Classes.GuidReference,TYearBuiltData>? YearBuiltDataDictionary<TYearBuiltData>(string? directory, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.Building2D>? building2Ds)
    where TYearBuiltData : DiGi.GIS.Interfaces.IYearBuiltData;
```
#### Type parameters

<a name='DiGi.GIS.Query.YearBuiltDataDictionary_TYearBuiltData_(string,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_).TYearBuiltData'></a>

`TYearBuiltData`

The type of year built data, which must implement [IYearBuiltData](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IYearBuiltData 'DiGi\.GIS\.Interfaces\.IYearBuiltData')\.
#### Parameters

<a name='DiGi.GIS.Query.YearBuiltDataDictionary_TYearBuiltData_(string,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The directory where YearBuiltDataFile \(\*\.ybdf\) files are located\.

<a name='DiGi.GIS.Query.YearBuiltDataDictionary_TYearBuiltData_(string,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_).building2Ds'></a>

`building2Ds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

A collection of Building2D objects to retrieve data for\.

#### Returns
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[DiGi\.Core\.Classes\.GuidReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidreference 'DiGi\.Core\.Classes\.GuidReference')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[TYearBuiltData](DiGi.GIS.md#DiGi.GIS.Query.YearBuiltDataDictionary_TYearBuiltData_(string,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_).TYearBuiltData 'DiGi\.GIS\.Query\.YearBuiltDataDictionary\<TYearBuiltData\>\(string, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.Building2D\>\)\.TYearBuiltData')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')  
A dictionary mapping GuidReferences to their corresponding year built data, or null if inputs are invalid\.

<a name='DiGi.GIS.Query.YearBuiltDataDictionary_TYearBuiltData_(string,System.Collections.Generic.IEnumerable_string_)'></a>

## Query\.YearBuiltDataDictionary\<TYearBuiltData\>\(string, IEnumerable\<string\>\) Method

Retrieves a dictionary of year built data by searching all compatible files within the specified directory for the provided references\.

```csharp
public static System.Collections.Generic.Dictionary<string,TYearBuiltData>? YearBuiltDataDictionary<TYearBuiltData>(string? directory, System.Collections.Generic.IEnumerable<string>? references)
    where TYearBuiltData : DiGi.GIS.Interfaces.IYearBuiltData;
```
#### Type parameters

<a name='DiGi.GIS.Query.YearBuiltDataDictionary_TYearBuiltData_(string,System.Collections.Generic.IEnumerable_string_).TYearBuiltData'></a>

`TYearBuiltData`

The type of year built data, which must implement [IYearBuiltData](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IYearBuiltData 'DiGi\.GIS\.Interfaces\.IYearBuiltData')\.
#### Parameters

<a name='DiGi.GIS.Query.YearBuiltDataDictionary_TYearBuiltData_(string,System.Collections.Generic.IEnumerable_string_).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Directory where YearBuiltDataFile \(\*\.ybdf\) is located

<a name='DiGi.GIS.Query.YearBuiltDataDictionary_TYearBuiltData_(string,System.Collections.Generic.IEnumerable_string_).references'></a>

`references` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

Building2D references

#### Returns
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[TYearBuiltData](DiGi.GIS.md#DiGi.GIS.Query.YearBuiltDataDictionary_TYearBuiltData_(string,System.Collections.Generic.IEnumerable_string_).TYearBuiltData 'DiGi\.GIS\.Query\.YearBuiltDataDictionary\<TYearBuiltData\>\(string, System\.Collections\.Generic\.IEnumerable\<string\>\)\.TYearBuiltData')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')  
A dictionary mapping references to their corresponding year built data, or null if the directory is invalid or references are null\.