#### [DiGi\.GIS](DiGi.GIS.Overview.md 'DiGi\.GIS\.Overview')

## DiGi\.GIS\.Classes Namespace
### Classes

<a name='DiGi.GIS.Classes.AddressPoint'></a>

## AddressPoint Class

Represents a PRG address point: a position in EPSG:2180 with the street, house number, locality and TERYT identifiers it was registered under\.

It keeps the full PRG record, which [DiGi\.Core\.Classes\.Address](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.address 'DiGi\.Core\.Classes\.Address') cannot hold (no house number, no TERYT ids). Use `ToDiGi(this AddressPoint?)` for the lossy conversion to [DiGi\.Core\.Classes\.Address](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.address 'DiGi\.Core\.Classes\.Address').

```csharp
public class AddressPoint : DiGi.Core.Classes.SerializableObject, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → AddressPoint

Implements [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.GIS.Classes.AddressPoint.AddressPoint(DiGi.Geometry.Planar.Classes.Point2D,string,string,string,string,string,string,string,System.Nullable_System.DateTimeOffset_)'></a>

## AddressPoint\(Point2D, string, string, string, string, string, string, string, Nullable\<DateTimeOffset\>\) Constructor

Initializes a new instance of the [AddressPoint](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AddressPoint 'DiGi\.GIS\.Classes\.AddressPoint') class\.

```csharp
public AddressPoint(DiGi.Geometry.Planar.Classes.Point2D? location, string? streetName, string? ulic, string? houseNumber, string? localityName, string? simc, string? postalCode, string? referenceId, System.Nullable<System.DateTimeOffset> version);
```
#### Parameters

<a name='DiGi.GIS.Classes.AddressPoint.AddressPoint(DiGi.Geometry.Planar.Classes.Point2D,string,string,string,string,string,string,string,System.Nullable_System.DateTimeOffset_).location'></a>

`location` [DiGi\.Geometry\.Planar\.Classes\.Point2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.point2d 'DiGi\.Geometry\.Planar\.Classes\.Point2D')

The position of the address point in EPSG:2180 \(easting first\)\.

<a name='DiGi.GIS.Classes.AddressPoint.AddressPoint(DiGi.Geometry.Planar.Classes.Point2D,string,string,string,string,string,string,string,System.Nullable_System.DateTimeOffset_).streetName'></a>

`streetName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The full street name, or null for a locality without streets\.

<a name='DiGi.GIS.Classes.AddressPoint.AddressPoint(DiGi.Geometry.Planar.Classes.Point2D,string,string,string,string,string,string,string,System.Nullable_System.DateTimeOffset_).ulic'></a>

`ulic` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The TERYT ULIC street identifier \(a string, leading zeros are significant\), or null\.

<a name='DiGi.GIS.Classes.AddressPoint.AddressPoint(DiGi.Geometry.Planar.Classes.Point2D,string,string,string,string,string,string,string,System.Nullable_System.DateTimeOffset_).houseNumber'></a>

`houseNumber` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The house number as free text \(for example `6A`, `2/4`\)\.

<a name='DiGi.GIS.Classes.AddressPoint.AddressPoint(DiGi.Geometry.Planar.Classes.Point2D,string,string,string,string,string,string,string,System.Nullable_System.DateTimeOffset_).localityName'></a>

`localityName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The locality name\.

<a name='DiGi.GIS.Classes.AddressPoint.AddressPoint(DiGi.Geometry.Planar.Classes.Point2D,string,string,string,string,string,string,string,System.Nullable_System.DateTimeOffset_).simc'></a>

`simc` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The TERYT SIMC locality identifier \(a string, leading zeros are significant\)\.

<a name='DiGi.GIS.Classes.AddressPoint.AddressPoint(DiGi.Geometry.Planar.Classes.Point2D,string,string,string,string,string,string,string,System.Nullable_System.DateTimeOffset_).postalCode'></a>

`postalCode` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The postal code, or null\.

<a name='DiGi.GIS.Classes.AddressPoint.AddressPoint(DiGi.Geometry.Planar.Classes.Point2D,string,string,string,string,string,string,string,System.Nullable_System.DateTimeOffset_).referenceId'></a>

`referenceId` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The PRG local identifier of the address point\.

<a name='DiGi.GIS.Classes.AddressPoint.AddressPoint(DiGi.Geometry.Planar.Classes.Point2D,string,string,string,string,string,string,string,System.Nullable_System.DateTimeOffset_).version'></a>

`version` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The PRG version of the address point\.

<a name='DiGi.GIS.Classes.AddressPoint.AddressPoint(DiGi.GIS.Classes.AddressPoint)'></a>

## AddressPoint\(AddressPoint\) Constructor

Initializes a new instance of the [AddressPoint](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AddressPoint 'DiGi\.GIS\.Classes\.AddressPoint') class by copying an existing instance\.

```csharp
public AddressPoint(DiGi.GIS.Classes.AddressPoint? addressPoint);
```
#### Parameters

<a name='DiGi.GIS.Classes.AddressPoint.AddressPoint(DiGi.GIS.Classes.AddressPoint).addressPoint'></a>

`addressPoint` [AddressPoint](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AddressPoint 'DiGi\.GIS\.Classes\.AddressPoint')

The source address point to copy from\.

<a name='DiGi.GIS.Classes.AddressPoint.AddressPoint(System.Text.Json.Nodes.JsonObject)'></a>

## AddressPoint\(JsonObject\) Constructor

Initializes a new instance of the [AddressPoint](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AddressPoint 'DiGi\.GIS\.Classes\.AddressPoint') class from a JSON object\.

```csharp
public AddressPoint(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.AddressPoint.AddressPoint(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the address point data\.
### Properties

<a name='DiGi.GIS.Classes.AddressPoint.HouseNumber'></a>

## AddressPoint\.HouseNumber Property

Gets the house number as free text\.

```csharp
public string HouseNumber { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.AddressPoint.LocalityName'></a>

## AddressPoint\.LocalityName Property

Gets the locality name\.

```csharp
public string? LocalityName { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.AddressPoint.Location'></a>

## AddressPoint\.Location Property

Gets a clone of the position in EPSG:2180 \(easting first\)\.

```csharp
public DiGi.Geometry.Planar.Classes.Point2D? Location { get; }
```

#### Property Value
[DiGi\.Geometry\.Planar\.Classes\.Point2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.point2d 'DiGi\.Geometry\.Planar\.Classes\.Point2D')

<a name='DiGi.GIS.Classes.AddressPoint.PostalCode'></a>

## AddressPoint\.PostalCode Property

Gets the postal code\.

```csharp
public string? PostalCode { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.AddressPoint.ReferenceId'></a>

## AddressPoint\.ReferenceId Property

Gets the PRG local identifier of the address point\.

```csharp
public string? ReferenceId { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.AddressPoint.SIMC'></a>

## AddressPoint\.SIMC Property

Gets the TERYT SIMC locality identifier\.

```csharp
public string? SIMC { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.AddressPoint.StreetName'></a>

## AddressPoint\.StreetName Property

Gets the full street name, or null for a locality without streets\.

```csharp
public string? StreetName { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.AddressPoint.ULIC'></a>

## AddressPoint\.ULIC Property

Gets the TERYT ULIC street identifier\.

```csharp
public string? ULIC { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.AddressPoint.Version'></a>

## AddressPoint\.Version Property

Gets the PRG version of the address point\.

```csharp
public System.Nullable<System.DateTimeOffset> Version { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.GIS.Classes.AddressPointMatch'></a>

## AddressPointMatch Class

Represents the assignment of one [AddressPoint](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AddressPoint 'DiGi\.GIS\.Classes\.AddressPoint') to a [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D') footprint, or the report that it has none\.

Created by `Create.AddressPointMatchResult`: one match per address point, so a building can receive any number of points while a point belongs to at most one building.

```csharp
public class AddressPointMatch : DiGi.Core.Classes.SerializableObject, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → AddressPointMatch

Implements [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.GIS.Classes.AddressPointMatch.AddressPointMatch(DiGi.GIS.Classes.AddressPoint,DiGi.GIS.Enums.AddressPointMatchType,string,System.Nullable_System.Guid_,System.Nullable_double_,System.Nullable_int_)'></a>

## AddressPointMatch\(AddressPoint, AddressPointMatchType, string, Nullable\<Guid\>, Nullable\<double\>, Nullable\<int\>\) Constructor

Initializes a new instance of the [AddressPointMatch](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AddressPointMatch 'DiGi\.GIS\.Classes\.AddressPointMatch') class\.

```csharp
public AddressPointMatch(DiGi.GIS.Classes.AddressPoint? addressPoint, DiGi.GIS.Enums.AddressPointMatchType addressPointMatchType, string? reference, System.Nullable<System.Guid> guid, System.Nullable<double> distance, System.Nullable<int> countyId);
```
#### Parameters

<a name='DiGi.GIS.Classes.AddressPointMatch.AddressPointMatch(DiGi.GIS.Classes.AddressPoint,DiGi.GIS.Enums.AddressPointMatchType,string,System.Nullable_System.Guid_,System.Nullable_double_,System.Nullable_int_).addressPoint'></a>

`addressPoint` [AddressPoint](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AddressPoint 'DiGi\.GIS\.Classes\.AddressPoint')

The matched address point\. It is cloned\.

<a name='DiGi.GIS.Classes.AddressPointMatch.AddressPointMatch(DiGi.GIS.Classes.AddressPoint,DiGi.GIS.Enums.AddressPointMatchType,string,System.Nullable_System.Guid_,System.Nullable_double_,System.Nullable_int_).addressPointMatchType'></a>

`addressPointMatchType` [AddressPointMatchType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.AddressPointMatchType 'DiGi\.GIS\.Enums\.AddressPointMatchType')

How the point was assigned\.

<a name='DiGi.GIS.Classes.AddressPointMatch.AddressPointMatch(DiGi.GIS.Classes.AddressPoint,DiGi.GIS.Enums.AddressPointMatchType,string,System.Nullable_System.Guid_,System.Nullable_double_,System.Nullable_int_).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reference of the assigned building, or null when unmatched\.

<a name='DiGi.GIS.Classes.AddressPointMatch.AddressPointMatch(DiGi.GIS.Classes.AddressPoint,DiGi.GIS.Enums.AddressPointMatchType,string,System.Nullable_System.Guid_,System.Nullable_double_,System.Nullable_int_).guid'></a>

`guid` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The guid of the assigned building, or null when unmatched\.

<a name='DiGi.GIS.Classes.AddressPointMatch.AddressPointMatch(DiGi.GIS.Classes.AddressPoint,DiGi.GIS.Enums.AddressPointMatchType,string,System.Nullable_System.Guid_,System.Nullable_double_,System.Nullable_int_).distance'></a>

`distance` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The distance, in m, from the point to the assigned footprint \(0 for [Inside](DiGi.GIS.Enums.md#DiGi.GIS.Enums.AddressPointMatchType.Inside 'DiGi\.GIS\.Enums\.AddressPointMatchType\.Inside')\), or null when unmatched\.

<a name='DiGi.GIS.Classes.AddressPointMatch.AddressPointMatch(DiGi.GIS.Classes.AddressPoint,DiGi.GIS.Enums.AddressPointMatchType,string,System.Nullable_System.Guid_,System.Nullable_double_,System.Nullable_int_).countyId'></a>

`countyId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The county part the match is filed under, or null when it is not known\.

<a name='DiGi.GIS.Classes.AddressPointMatch.AddressPointMatch(DiGi.GIS.Classes.AddressPointMatch)'></a>

## AddressPointMatch\(AddressPointMatch\) Constructor

Initializes a new instance of the [AddressPointMatch](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AddressPointMatch 'DiGi\.GIS\.Classes\.AddressPointMatch') class by copying an existing instance\.

```csharp
public AddressPointMatch(DiGi.GIS.Classes.AddressPointMatch? addressPointMatch);
```
#### Parameters

<a name='DiGi.GIS.Classes.AddressPointMatch.AddressPointMatch(DiGi.GIS.Classes.AddressPointMatch).addressPointMatch'></a>

`addressPointMatch` [AddressPointMatch](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AddressPointMatch 'DiGi\.GIS\.Classes\.AddressPointMatch')

The source match to copy from\.

<a name='DiGi.GIS.Classes.AddressPointMatch.AddressPointMatch(System.Text.Json.Nodes.JsonObject)'></a>

## AddressPointMatch\(JsonObject\) Constructor

Initializes a new instance of the [AddressPointMatch](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AddressPointMatch 'DiGi\.GIS\.Classes\.AddressPointMatch') class from a JSON object\.

```csharp
public AddressPointMatch(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.AddressPointMatch.AddressPointMatch(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the match data\.
### Properties

<a name='DiGi.GIS.Classes.AddressPointMatch.AddressPoint'></a>

## AddressPointMatch\.AddressPoint Property

Gets a clone of the matched address point\.

```csharp
public DiGi.GIS.Classes.AddressPoint? AddressPoint { get; }
```

#### Property Value
[AddressPoint](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AddressPoint 'DiGi\.GIS\.Classes\.AddressPoint')

<a name='DiGi.GIS.Classes.AddressPointMatch.AddressPointMatchType'></a>

## AddressPointMatch\.AddressPointMatchType Property

Gets how the point was assigned; [Undefined](DiGi.GIS.Enums.md#DiGi.GIS.Enums.AddressPointMatchType.Undefined 'DiGi\.GIS\.Enums\.AddressPointMatchType\.Undefined') when the member is missing\.

```csharp
public DiGi.GIS.Enums.AddressPointMatchType AddressPointMatchType { get; }
```

#### Property Value
[AddressPointMatchType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.AddressPointMatchType 'DiGi\.GIS\.Enums\.AddressPointMatchType')

<a name='DiGi.GIS.Classes.AddressPointMatch.CountyId'></a>

## AddressPointMatch\.CountyId Property

Gets the county part the match is filed under: the `county_id` column of the address point row it was read from, or null when the match was not read from the table \(one built by `Create.AddressPointMatchResult`, for instance\) or when the row holds none\.

A county part is one polygon row of a county; a county with disconnected territory has several (`Coding - GIS Administrative Data.md`). The matched building lies in the same part, so this is the partition its building data is read from.

```csharp
public System.Nullable<int> CountyId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.GIS.Classes.AddressPointMatch.Distance'></a>

## AddressPointMatch\.Distance Property

Gets the distance, in m, from the point to the assigned footprint \(0 for [Inside](DiGi.GIS.Enums.md#DiGi.GIS.Enums.AddressPointMatchType.Inside 'DiGi\.GIS\.Enums\.AddressPointMatchType\.Inside')\), or null when unmatched\.

```csharp
public System.Nullable<double> Distance { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.GIS.Classes.AddressPointMatch.Guid'></a>

## AddressPointMatch\.Guid Property

Gets the guid of the assigned building, or null when unmatched\.

```csharp
public System.Nullable<System.Guid> Guid { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.GIS.Classes.AddressPointMatch.Reference'></a>

## AddressPointMatch\.Reference Property

Gets the reference of the assigned building, or null when unmatched\.

```csharp
public string? Reference { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.AddressPointMatchResult'></a>

## AddressPointMatchResult Class

Represents the assignment of a set of PRG address points to building footprints: one [AddressPointMatch](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AddressPointMatch 'DiGi\.GIS\.Classes\.AddressPointMatch') per address point, in input order, with the parameters the assignment used\.

Created by `Create.AddressPointMatchResult`. Unmatched points are kept as [Unmatched](DiGi.GIS.Enums.md#DiGi.GIS.Enums.AddressPointMatchType.Unmatched 'DiGi\.GIS\.Enums\.AddressPointMatchType\.Unmatched') matches, never dropped.

```csharp
public class AddressPointMatchResult : DiGi.Core.Classes.SerializableResult, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → AddressPointMatchResult

Implements [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.GIS.Classes.AddressPointMatchResult.AddressPointMatchResult(DiGi.GIS.Classes.AddressPointMatchResult)'></a>

## AddressPointMatchResult\(AddressPointMatchResult\) Constructor

Initializes a new instance of the [AddressPointMatchResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AddressPointMatchResult 'DiGi\.GIS\.Classes\.AddressPointMatchResult') class by copying an existing instance\.

```csharp
public AddressPointMatchResult(DiGi.GIS.Classes.AddressPointMatchResult? addressPointMatchResult);
```
#### Parameters

<a name='DiGi.GIS.Classes.AddressPointMatchResult.AddressPointMatchResult(DiGi.GIS.Classes.AddressPointMatchResult).addressPointMatchResult'></a>

`addressPointMatchResult` [AddressPointMatchResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AddressPointMatchResult 'DiGi\.GIS\.Classes\.AddressPointMatchResult')

The [AddressPointMatchResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AddressPointMatchResult 'DiGi\.GIS\.Classes\.AddressPointMatchResult') to copy\.

<a name='DiGi.GIS.Classes.AddressPointMatchResult.AddressPointMatchResult(double,double,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPointMatch_)'></a>

## AddressPointMatchResult\(double, double, IEnumerable\<AddressPointMatch\>\) Constructor

Initializes a new instance of the [AddressPointMatchResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AddressPointMatchResult 'DiGi\.GIS\.Classes\.AddressPointMatchResult') class\.

The constructor assigns the values and clones the matches, filtering nulls; the matching itself is done by `Create.AddressPointMatchResult`.

```csharp
public AddressPointMatchResult(double maxDistance, double tolerance, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.AddressPointMatch?>? addressPointMatches);
```
#### Parameters

<a name='DiGi.GIS.Classes.AddressPointMatchResult.AddressPointMatchResult(double,double,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPointMatch_).maxDistance'></a>

`maxDistance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The maximum distance, in m, at which a point outside every footprint was still assigned to the nearest one\.

<a name='DiGi.GIS.Classes.AddressPointMatchResult.AddressPointMatchResult(double,double,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPointMatch_).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance, in m, used for the inside and boundary test and for ties\.

<a name='DiGi.GIS.Classes.AddressPointMatchResult.AddressPointMatchResult(double,double,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPointMatch_).addressPointMatches'></a>

`addressPointMatches` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[AddressPointMatch](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AddressPointMatch 'DiGi\.GIS\.Classes\.AddressPointMatch')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The matches, one per address point\. Each item is cloned and null items are skipped\.

<a name='DiGi.GIS.Classes.AddressPointMatchResult.AddressPointMatchResult(System.Text.Json.Nodes.JsonObject)'></a>

## AddressPointMatchResult\(JsonObject\) Constructor

Initializes a new instance of the [AddressPointMatchResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AddressPointMatchResult 'DiGi\.GIS\.Classes\.AddressPointMatchResult') class from a JSON object\.

```csharp
public AddressPointMatchResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.AddressPointMatchResult.AddressPointMatchResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the result data\.
### Properties

<a name='DiGi.GIS.Classes.AddressPointMatchResult.AddressPointMatches'></a>

## AddressPointMatchResult\.AddressPointMatches Property

Gets clones of the matches, one per address point in input order, or null\.

```csharp
public System.Collections.Generic.List<DiGi.GIS.Classes.AddressPointMatch>? AddressPointMatches { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[AddressPointMatch](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AddressPointMatch 'DiGi\.GIS\.Classes\.AddressPointMatch')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.GIS.Classes.AddressPointMatchResult.MaxDistance'></a>

## AddressPointMatchResult\.MaxDistance Property

Gets the maximum distance, in m, at which a point outside every footprint was still assigned to the nearest one\.

```csharp
public double MaxDistance { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.Classes.AddressPointMatchResult.Tolerance'></a>

## AddressPointMatchResult\.Tolerance Property

Gets the distance tolerance, in m, used for the inside and boundary test and for ties\.

```csharp
public double Tolerance { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.Classes.AdministrativeAreal2D'></a>

## AdministrativeAreal2D Class

Represents an abstract base class for administrative areas in a 2D coordinate system\.

```csharp
public abstract class AdministrativeAreal2D : DiGi.GIS.Classes.Areal2D
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.UniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueobject 'DiGi\.Core\.Classes\.UniqueObject') → [DiGi\.Core\.Classes\.GuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject 'DiGi\.Core\.Classes\.GuidObject') → [GISGuidObject2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISGuidObject2D 'DiGi\.GIS\.Classes\.GISGuidObject2D') → [Areal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Areal2D 'DiGi\.GIS\.Classes\.Areal2D') → AdministrativeAreal2D

Derived  
↳ [AdministrativeDivision](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeDivision 'DiGi\.GIS\.Classes\.AdministrativeDivision')  
↳ [AdministrativeSubdivision](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeSubdivision 'DiGi\.GIS\.Classes\.AdministrativeSubdivision')
### Constructors

<a name='DiGi.GIS.Classes.AdministrativeAreal2D.AdministrativeAreal2D(DiGi.GIS.Classes.AdministrativeAreal2D)'></a>

## AdministrativeAreal2D\(AdministrativeAreal2D\) Constructor

Initializes a new instance of the AdministrativeAreal2D class as a copy of another AdministrativeAreal2D\.

```csharp
public AdministrativeAreal2D(DiGi.GIS.Classes.AdministrativeAreal2D? administrativeArea2D);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeAreal2D.AdministrativeAreal2D(DiGi.GIS.Classes.AdministrativeAreal2D).administrativeArea2D'></a>

`administrativeArea2D` [AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')

The source administrative area instance to copy from\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2D.AdministrativeAreal2D(DiGi.GIS.Classes.AdministrativeAreal2D,string)'></a>

## AdministrativeAreal2D\(AdministrativeAreal2D, string\) Constructor

Initializes a new instance of the AdministrativeAreal2D class as a copy of another AdministrativeAreal2D with a new code\.

```csharp
public AdministrativeAreal2D(DiGi.GIS.Classes.AdministrativeAreal2D? administrativeArea2D, string? code);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeAreal2D.AdministrativeAreal2D(DiGi.GIS.Classes.AdministrativeAreal2D,string).administrativeArea2D'></a>

`administrativeArea2D` [AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')

The source administrative area instance to copy from\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2D.AdministrativeAreal2D(DiGi.GIS.Classes.AdministrativeAreal2D,string).code'></a>

`code` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The new identification code to assign to the copied administrative area\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2D.AdministrativeAreal2D(System.Guid,string,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,string)'></a>

## AdministrativeAreal2D\(Guid, string, string, PolygonalFace2D, string\) Constructor

Initializes a new instance of the AdministrativeAreal2D class\.

```csharp
public AdministrativeAreal2D(System.Guid guid, string? reference, string? code, DiGi.Geometry.Planar.Classes.PolygonalFace2D? polygonalFace2D, string? name);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeAreal2D.AdministrativeAreal2D(System.Guid,string,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,string).guid'></a>

`guid` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The unique identifier for the administrative area\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2D.AdministrativeAreal2D(System.Guid,string,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,string).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reference string associated with the administrative area\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2D.AdministrativeAreal2D(System.Guid,string,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,string).code'></a>

`code` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The identification code of the administrative area\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2D.AdministrativeAreal2D(System.Guid,string,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,string).polygonalFace2D'></a>

`polygonalFace2D` [DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygonalface2d 'DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D')

The polygonal face defining the geometry of the administrative area\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2D.AdministrativeAreal2D(System.Guid,string,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The descriptive name of the administrative area\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2D.AdministrativeAreal2D(System.Text.Json.Nodes.JsonObject)'></a>

## AdministrativeAreal2D\(JsonObject\) Constructor

Initializes a new instance of the AdministrativeAreal2D class from a JSON object\.

```csharp
public AdministrativeAreal2D(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeAreal2D.AdministrativeAreal2D(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the administrative area data\.
### Properties

<a name='DiGi.GIS.Classes.AdministrativeAreal2D.Code'></a>

## AdministrativeAreal2D\.Code Property

Gets the code of the administrative area\.

```csharp
public string? Code { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.AdministrativeAreal2D.Name'></a>

## AdministrativeAreal2D\.Name Property

Gets the name of the administrative area\.

```csharp
public string? Name { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.AdministrativeAreal2DAdministrativeAreal2DsRelation'></a>

## AdministrativeAreal2DAdministrativeAreal2DsRelation Class

Represents a one\-to\-many bidirectional relation between administrative areal 2D entities\.

```csharp
public class AdministrativeAreal2DAdministrativeAreal2DsRelation : DiGi.Core.Relation.Classes.OneToManyBidirectionalRelation<DiGi.GIS.Classes.AdministrativeAreal2D, DiGi.GIS.Classes.AdministrativeAreal2D>, DiGi.GIS.Interfaces.IGISRelation, DiGi.Core.Relation.Interfaces.IRelation, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Relation\.Classes\.Relation](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation 'DiGi\.Core\.Relation\.Classes\.Relation') → [DiGi\.Core\.Relation\.Classes\.Relation&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation-2 'DiGi\.Core\.Relation\.Classes\.Relation\`2')[AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation-2 'DiGi\.Core\.Relation\.Classes\.Relation\`2')[AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation-2 'DiGi\.Core\.Relation\.Classes\.Relation\`2') → [DiGi\.Core\.Relation\.Classes\.OneToManyRelation&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetomanyrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToManyRelation\`2')[AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetomanyrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToManyRelation\`2')[AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetomanyrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToManyRelation\`2') → [DiGi\.Core\.Relation\.Classes\.OneToManyBidirectionalRelation&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetomanybidirectionalrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToManyBidirectionalRelation\`2')[AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetomanybidirectionalrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToManyBidirectionalRelation\`2')[AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetomanybidirectionalrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToManyBidirectionalRelation\`2') → AdministrativeAreal2DAdministrativeAreal2DsRelation

Implements [IGISRelation](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISRelation 'DiGi\.GIS\.Interfaces\.IGISRelation'), [DiGi\.Core\.Relation\.Interfaces\.IRelation](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.interfaces.irelation 'DiGi\.Core\.Relation\.Interfaces\.IRelation'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.GIS.Classes.AdministrativeAreal2DAdministrativeAreal2DsRelation.AdministrativeAreal2DAdministrativeAreal2DsRelation(DiGi.GIS.Classes.AdministrativeAreal2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AdministrativeAreal2D_)'></a>

## AdministrativeAreal2DAdministrativeAreal2DsRelation\(AdministrativeAreal2D, IEnumerable\<AdministrativeAreal2D\>\) Constructor

Initializes a new instance of the [AdministrativeAreal2DAdministrativeAreal2DsRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DAdministrativeAreal2DsRelation 'DiGi\.GIS\.Classes\.AdministrativeAreal2DAdministrativeAreal2DsRelation') class\.

```csharp
public AdministrativeAreal2DAdministrativeAreal2DsRelation(DiGi.GIS.Classes.AdministrativeAreal2D administrativeAreal2D, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.AdministrativeAreal2D> administrativeAreal2Ds);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeAreal2DAdministrativeAreal2DsRelation.AdministrativeAreal2DAdministrativeAreal2DsRelation(DiGi.GIS.Classes.AdministrativeAreal2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AdministrativeAreal2D_).administrativeAreal2D'></a>

`administrativeAreal2D` [AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')

The parent administrative areal 2D entity\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2DAdministrativeAreal2DsRelation.AdministrativeAreal2DAdministrativeAreal2DsRelation(DiGi.GIS.Classes.AdministrativeAreal2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AdministrativeAreal2D_).administrativeAreal2Ds'></a>

`administrativeAreal2Ds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The collection of related administrative areal 2D entities\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2DAdministrativeAreal2DsRelation.AdministrativeAreal2DAdministrativeAreal2DsRelation(DiGi.GIS.Classes.AdministrativeAreal2DAdministrativeAreal2DsRelation)'></a>

## AdministrativeAreal2DAdministrativeAreal2DsRelation\(AdministrativeAreal2DAdministrativeAreal2DsRelation\) Constructor

Initializes a new instance of the [AdministrativeAreal2DAdministrativeAreal2DsRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DAdministrativeAreal2DsRelation 'DiGi\.GIS\.Classes\.AdministrativeAreal2DAdministrativeAreal2DsRelation') class by copying an existing relation\.

```csharp
public AdministrativeAreal2DAdministrativeAreal2DsRelation(DiGi.GIS.Classes.AdministrativeAreal2DAdministrativeAreal2DsRelation administrativeAreal2DAdministrativeAreal2DsRelation);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeAreal2DAdministrativeAreal2DsRelation.AdministrativeAreal2DAdministrativeAreal2DsRelation(DiGi.GIS.Classes.AdministrativeAreal2DAdministrativeAreal2DsRelation).administrativeAreal2DAdministrativeAreal2DsRelation'></a>

`administrativeAreal2DAdministrativeAreal2DsRelation` [AdministrativeAreal2DAdministrativeAreal2DsRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DAdministrativeAreal2DsRelation 'DiGi\.GIS\.Classes\.AdministrativeAreal2DAdministrativeAreal2DsRelation')

The source relation instance to copy\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2DAdministrativeAreal2DsRelation.AdministrativeAreal2DAdministrativeAreal2DsRelation(System.Text.Json.Nodes.JsonObject)'></a>

## AdministrativeAreal2DAdministrativeAreal2DsRelation\(JsonObject\) Constructor

Initializes a new instance of the [AdministrativeAreal2DAdministrativeAreal2DsRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DAdministrativeAreal2DsRelation 'DiGi\.GIS\.Classes\.AdministrativeAreal2DAdministrativeAreal2DsRelation') class from a JSON object\.

```csharp
public AdministrativeAreal2DAdministrativeAreal2DsRelation(System.Text.Json.Nodes.JsonObject jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeAreal2DAdministrativeAreal2DsRelation.AdministrativeAreal2DAdministrativeAreal2DsRelation(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the relation data\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2DBuilding2DsRelation'></a>

## AdministrativeAreal2DBuilding2DsRelation Class

Represents a one\-to\-many bidirectional relation between an administrative areal 2D and building 2D entities\.

```csharp
public class AdministrativeAreal2DBuilding2DsRelation : DiGi.Core.Relation.Classes.OneToManyBidirectionalRelation<DiGi.GIS.Classes.AdministrativeAreal2D, DiGi.GIS.Classes.Building2D>, DiGi.GIS.Interfaces.IGISRelation, DiGi.Core.Relation.Interfaces.IRelation, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Relation\.Classes\.Relation](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation 'DiGi\.Core\.Relation\.Classes\.Relation') → [DiGi\.Core\.Relation\.Classes\.Relation&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation-2 'DiGi\.Core\.Relation\.Classes\.Relation\`2')[AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation-2 'DiGi\.Core\.Relation\.Classes\.Relation\`2')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation-2 'DiGi\.Core\.Relation\.Classes\.Relation\`2') → [DiGi\.Core\.Relation\.Classes\.OneToManyRelation&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetomanyrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToManyRelation\`2')[AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetomanyrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToManyRelation\`2')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetomanyrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToManyRelation\`2') → [DiGi\.Core\.Relation\.Classes\.OneToManyBidirectionalRelation&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetomanybidirectionalrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToManyBidirectionalRelation\`2')[AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetomanybidirectionalrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToManyBidirectionalRelation\`2')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetomanybidirectionalrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToManyBidirectionalRelation\`2') → AdministrativeAreal2DBuilding2DsRelation

Implements [IGISRelation](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISRelation 'DiGi\.GIS\.Interfaces\.IGISRelation'), [DiGi\.Core\.Relation\.Interfaces\.IRelation](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.interfaces.irelation 'DiGi\.Core\.Relation\.Interfaces\.IRelation'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.GIS.Classes.AdministrativeAreal2DBuilding2DsRelation.AdministrativeAreal2DBuilding2DsRelation(DiGi.GIS.Classes.AdministrativeAreal2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_)'></a>

## AdministrativeAreal2DBuilding2DsRelation\(AdministrativeAreal2D, IEnumerable\<Building2D\>\) Constructor

Initializes a new instance of the [AdministrativeAreal2DBuilding2DsRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DBuilding2DsRelation 'DiGi\.GIS\.Classes\.AdministrativeAreal2DBuilding2DsRelation') class\.

```csharp
public AdministrativeAreal2DBuilding2DsRelation(DiGi.GIS.Classes.AdministrativeAreal2D administrativeAreal2D, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.Building2D> building2Ds);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeAreal2DBuilding2DsRelation.AdministrativeAreal2DBuilding2DsRelation(DiGi.GIS.Classes.AdministrativeAreal2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_).administrativeAreal2D'></a>

`administrativeAreal2D` [AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')

The administrative areal 2D entity\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2DBuilding2DsRelation.AdministrativeAreal2DBuilding2DsRelation(DiGi.GIS.Classes.AdministrativeAreal2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_).building2Ds'></a>

`building2Ds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The collection of building 2D entities\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2DBuilding2DsRelation.AdministrativeAreal2DBuilding2DsRelation(DiGi.GIS.Classes.AdministrativeAreal2DBuilding2DsRelation)'></a>

## AdministrativeAreal2DBuilding2DsRelation\(AdministrativeAreal2DBuilding2DsRelation\) Constructor

Initializes a new instance of the [AdministrativeAreal2DBuilding2DsRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DBuilding2DsRelation 'DiGi\.GIS\.Classes\.AdministrativeAreal2DBuilding2DsRelation') class by copying an existing relation\.

```csharp
public AdministrativeAreal2DBuilding2DsRelation(DiGi.GIS.Classes.AdministrativeAreal2DBuilding2DsRelation administrativeAreal2DBuilding2DsRelation);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeAreal2DBuilding2DsRelation.AdministrativeAreal2DBuilding2DsRelation(DiGi.GIS.Classes.AdministrativeAreal2DBuilding2DsRelation).administrativeAreal2DBuilding2DsRelation'></a>

`administrativeAreal2DBuilding2DsRelation` [AdministrativeAreal2DBuilding2DsRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DBuilding2DsRelation 'DiGi\.GIS\.Classes\.AdministrativeAreal2DBuilding2DsRelation')

The source relation to copy from\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2DBuilding2DsRelation.AdministrativeAreal2DBuilding2DsRelation(System.Text.Json.Nodes.JsonObject)'></a>

## AdministrativeAreal2DBuilding2DsRelation\(JsonObject\) Constructor

Initializes a new instance of the [AdministrativeAreal2DBuilding2DsRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DBuilding2DsRelation 'DiGi\.GIS\.Classes\.AdministrativeAreal2DBuilding2DsRelation') class from a JSON object\.

```csharp
public AdministrativeAreal2DBuilding2DsRelation(System.Text.Json.Nodes.JsonObject jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeAreal2DBuilding2DsRelation.AdministrativeAreal2DBuilding2DsRelation(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the relation data\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2DExternalReferenceGuidResult'></a>

## AdministrativeAreal2DExternalReferenceGuidResult Class

Represents a result object that provides the external reference GUID for an administrative areal 2D entity\.

```csharp
public abstract class AdministrativeAreal2DExternalReferenceGuidResult : DiGi.Core.Classes.ExternalReferenceGuidResult<DiGi.GIS.Classes.AdministrativeAreal2D, DiGi.Core.Classes.InstanceRelatedExternalReference>, DiGi.GIS.Interfaces.IGISGuidResult, DiGi.GIS.Interfaces.IGISUniqueResult, DiGi.Core.Interfaces.IUniqueResult, DiGi.Core.Interfaces.ISerializableResult, DiGi.Core.Interfaces.IResult, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IUniqueObject, DiGi.GIS.Interfaces.IGISUniqueObject, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.UniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueobject 'DiGi\.Core\.Classes\.UniqueObject') → [DiGi\.Core\.Classes\.GuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject 'DiGi\.Core\.Classes\.GuidObject') → [DiGi\.Core\.Classes\.GuidResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidresult 'DiGi\.Core\.Classes\.GuidResult') → [DiGi\.Core\.Classes\.GuidResult&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidresult-1 'DiGi\.Core\.Classes\.GuidResult\`1')[AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidresult-1 'DiGi\.Core\.Classes\.GuidResult\`1') → [DiGi\.Core\.Classes\.ExternalReferenceGuidResult&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.externalreferenceguidresult-2 'DiGi\.Core\.Classes\.ExternalReferenceGuidResult\`2')[AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.externalreferenceguidresult-2 'DiGi\.Core\.Classes\.ExternalReferenceGuidResult\`2')[DiGi\.Core\.Classes\.InstanceRelatedExternalReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.instancerelatedexternalreference 'DiGi\.Core\.Classes\.InstanceRelatedExternalReference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.externalreferenceguidresult-2 'DiGi\.Core\.Classes\.ExternalReferenceGuidResult\`2') → AdministrativeAreal2DExternalReferenceGuidResult

Implements [IGISGuidResult](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISGuidResult 'DiGi\.GIS\.Interfaces\.IGISGuidResult'), [IGISUniqueResult](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISUniqueResult 'DiGi\.GIS\.Interfaces\.IGISUniqueResult'), [DiGi\.Core\.Interfaces\.IUniqueResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iuniqueresult 'DiGi\.Core\.Interfaces\.IUniqueResult'), [DiGi\.Core\.Interfaces\.ISerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableresult 'DiGi\.Core\.Interfaces\.ISerializableResult'), [DiGi\.Core\.Interfaces\.IResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iresult 'DiGi\.Core\.Interfaces\.IResult'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IUniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iuniqueobject 'DiGi\.Core\.Interfaces\.IUniqueObject'), [IGISUniqueObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISUniqueObject 'DiGi\.GIS\.Interfaces\.IGISUniqueObject'), [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject')
### Constructors

<a name='DiGi.GIS.Classes.AdministrativeAreal2DExternalReferenceGuidResult.AdministrativeAreal2DExternalReferenceGuidResult(DiGi.Core.Classes.InstanceRelatedExternalReference)'></a>

## AdministrativeAreal2DExternalReferenceGuidResult\(InstanceRelatedExternalReference\) Constructor

Initializes a new instance of the [AdministrativeAreal2DExternalReferenceGuidResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DExternalReferenceGuidResult 'DiGi\.GIS\.Classes\.AdministrativeAreal2DExternalReferenceGuidResult') class using the specified external reference\.

```csharp
public AdministrativeAreal2DExternalReferenceGuidResult(DiGi.Core.Classes.InstanceRelatedExternalReference reference);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeAreal2DExternalReferenceGuidResult.AdministrativeAreal2DExternalReferenceGuidResult(DiGi.Core.Classes.InstanceRelatedExternalReference).reference'></a>

`reference` [DiGi\.Core\.Classes\.InstanceRelatedExternalReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.instancerelatedexternalreference 'DiGi\.Core\.Classes\.InstanceRelatedExternalReference')

The instance\-related external reference to initialize with\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2DExternalReferenceGuidResult.AdministrativeAreal2DExternalReferenceGuidResult(DiGi.GIS.Classes.AdministrativeAreal2DExternalReferenceGuidResult)'></a>

## AdministrativeAreal2DExternalReferenceGuidResult\(AdministrativeAreal2DExternalReferenceGuidResult\) Constructor

Initializes a new instance of the [AdministrativeAreal2DExternalReferenceGuidResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DExternalReferenceGuidResult 'DiGi\.GIS\.Classes\.AdministrativeAreal2DExternalReferenceGuidResult') class by copying another result object\.

```csharp
public AdministrativeAreal2DExternalReferenceGuidResult(DiGi.GIS.Classes.AdministrativeAreal2DExternalReferenceGuidResult administrativeAreal2DExternalReferenceGuidResult);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeAreal2DExternalReferenceGuidResult.AdministrativeAreal2DExternalReferenceGuidResult(DiGi.GIS.Classes.AdministrativeAreal2DExternalReferenceGuidResult).administrativeAreal2DExternalReferenceGuidResult'></a>

`administrativeAreal2DExternalReferenceGuidResult` [AdministrativeAreal2DExternalReferenceGuidResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DExternalReferenceGuidResult 'DiGi\.GIS\.Classes\.AdministrativeAreal2DExternalReferenceGuidResult')

The source result object to copy from\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2DExternalReferenceGuidResult.AdministrativeAreal2DExternalReferenceGuidResult(System.Text.Json.Nodes.JsonObject)'></a>

## AdministrativeAreal2DExternalReferenceGuidResult\(JsonObject\) Constructor

Initializes a new instance of the [AdministrativeAreal2DExternalReferenceGuidResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DExternalReferenceGuidResult 'DiGi\.GIS\.Classes\.AdministrativeAreal2DExternalReferenceGuidResult') class from the specified JSON object\.

```csharp
public AdministrativeAreal2DExternalReferenceGuidResult(System.Text.Json.Nodes.JsonObject jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeAreal2DExternalReferenceGuidResult.AdministrativeAreal2DExternalReferenceGuidResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the data for the result\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult'></a>

## AdministrativeAreal2DGeometryCalculationResult Class

Represents the result of a geometry calculation for an administrative areal 2D object\.

```csharp
public class AdministrativeAreal2DGeometryCalculationResult : DiGi.Core.Classes.GuidResult<DiGi.GIS.Classes.AdministrativeAreal2D>, DiGi.GIS.Interfaces.IGISUniqueResult, DiGi.Core.Interfaces.IUniqueResult, DiGi.Core.Interfaces.ISerializableResult, DiGi.Core.Interfaces.IResult, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IUniqueObject, DiGi.GIS.Interfaces.IGISUniqueObject, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.UniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueobject 'DiGi\.Core\.Classes\.UniqueObject') → [DiGi\.Core\.Classes\.GuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject 'DiGi\.Core\.Classes\.GuidObject') → [DiGi\.Core\.Classes\.GuidResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidresult 'DiGi\.Core\.Classes\.GuidResult') → [DiGi\.Core\.Classes\.GuidResult&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidresult-1 'DiGi\.Core\.Classes\.GuidResult\`1')[AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidresult-1 'DiGi\.Core\.Classes\.GuidResult\`1') → AdministrativeAreal2DGeometryCalculationResult

Implements [IGISUniqueResult](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISUniqueResult 'DiGi\.GIS\.Interfaces\.IGISUniqueResult'), [DiGi\.Core\.Interfaces\.IUniqueResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iuniqueresult 'DiGi\.Core\.Interfaces\.IUniqueResult'), [DiGi\.Core\.Interfaces\.ISerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableresult 'DiGi\.Core\.Interfaces\.ISerializableResult'), [DiGi\.Core\.Interfaces\.IResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iresult 'DiGi\.Core\.Interfaces\.IResult'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IUniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iuniqueobject 'DiGi\.Core\.Interfaces\.IUniqueObject'), [IGISUniqueObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISUniqueObject 'DiGi\.GIS\.Interfaces\.IGISUniqueObject'), [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject')
### Constructors

<a name='DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult.AdministrativeAreal2DGeometryCalculationResult(DiGi.Geometry.Planar.Classes.BoundingBox2D,DiGi.Geometry.Planar.Classes.Rectangle2D,DiGi.Geometry.Planar.Classes.Point2D,DiGi.Geometry.Planar.Classes.Point2D,double,double,double)'></a>

## AdministrativeAreal2DGeometryCalculationResult\(BoundingBox2D, Rectangle2D, Point2D, Point2D, double, double, double\) Constructor

Initializes a new instance of the AdministrativeAreal2DGeometryCalculationResult class

```csharp
public AdministrativeAreal2DGeometryCalculationResult(DiGi.Geometry.Planar.Classes.BoundingBox2D? boundingBox, DiGi.Geometry.Planar.Classes.Rectangle2D? rectangle, DiGi.Geometry.Planar.Classes.Point2D? centroid, DiGi.Geometry.Planar.Classes.Point2D? internalPoint, double thinnessRatio, double rectangularity, double area);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult.AdministrativeAreal2DGeometryCalculationResult(DiGi.Geometry.Planar.Classes.BoundingBox2D,DiGi.Geometry.Planar.Classes.Rectangle2D,DiGi.Geometry.Planar.Classes.Point2D,DiGi.Geometry.Planar.Classes.Point2D,double,double,double).boundingBox'></a>

`boundingBox` [DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')

The bounding box of the administrative area\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult.AdministrativeAreal2DGeometryCalculationResult(DiGi.Geometry.Planar.Classes.BoundingBox2D,DiGi.Geometry.Planar.Classes.Rectangle2D,DiGi.Geometry.Planar.Classes.Point2D,DiGi.Geometry.Planar.Classes.Point2D,double,double,double).rectangle'></a>

`rectangle` [DiGi\.Geometry\.Planar\.Classes\.Rectangle2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.rectangle2d 'DiGi\.Geometry\.Planar\.Classes\.Rectangle2D')

The rectangle representation of the administrative area\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult.AdministrativeAreal2DGeometryCalculationResult(DiGi.Geometry.Planar.Classes.BoundingBox2D,DiGi.Geometry.Planar.Classes.Rectangle2D,DiGi.Geometry.Planar.Classes.Point2D,DiGi.Geometry.Planar.Classes.Point2D,double,double,double).centroid'></a>

`centroid` [DiGi\.Geometry\.Planar\.Classes\.Point2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.point2d 'DiGi\.Geometry\.Planar\.Classes\.Point2D')

The centroid point of the administrative area\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult.AdministrativeAreal2DGeometryCalculationResult(DiGi.Geometry.Planar.Classes.BoundingBox2D,DiGi.Geometry.Planar.Classes.Rectangle2D,DiGi.Geometry.Planar.Classes.Point2D,DiGi.Geometry.Planar.Classes.Point2D,double,double,double).internalPoint'></a>

`internalPoint` [DiGi\.Geometry\.Planar\.Classes\.Point2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.point2d 'DiGi\.Geometry\.Planar\.Classes\.Point2D')

The internal point within the administrative area\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult.AdministrativeAreal2DGeometryCalculationResult(DiGi.Geometry.Planar.Classes.BoundingBox2D,DiGi.Geometry.Planar.Classes.Rectangle2D,DiGi.Geometry.Planar.Classes.Point2D,DiGi.Geometry.Planar.Classes.Point2D,double,double,double).thinnessRatio'></a>

`thinnessRatio` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The thinness ratio of the administrative area\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult.AdministrativeAreal2DGeometryCalculationResult(DiGi.Geometry.Planar.Classes.BoundingBox2D,DiGi.Geometry.Planar.Classes.Rectangle2D,DiGi.Geometry.Planar.Classes.Point2D,DiGi.Geometry.Planar.Classes.Point2D,double,double,double).rectangularity'></a>

`rectangularity` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The rectangularity measure of the administrative area\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult.AdministrativeAreal2DGeometryCalculationResult(DiGi.Geometry.Planar.Classes.BoundingBox2D,DiGi.Geometry.Planar.Classes.Rectangle2D,DiGi.Geometry.Planar.Classes.Point2D,DiGi.Geometry.Planar.Classes.Point2D,double,double,double).area'></a>

`area` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The area of the administrative area\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult.AdministrativeAreal2DGeometryCalculationResult(DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult)'></a>

## AdministrativeAreal2DGeometryCalculationResult\(AdministrativeAreal2DGeometryCalculationResult\) Constructor

Initializes a new instance of the AdministrativeAreal2DGeometryCalculationResult class as a copy

```csharp
public AdministrativeAreal2DGeometryCalculationResult(DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult? administrativeAreal2DGeometryCalculationResult);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult.AdministrativeAreal2DGeometryCalculationResult(DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult).administrativeAreal2DGeometryCalculationResult'></a>

`administrativeAreal2DGeometryCalculationResult` [AdministrativeAreal2DGeometryCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult 'DiGi\.GIS\.Classes\.AdministrativeAreal2DGeometryCalculationResult')

The source result object to copy from\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult.AdministrativeAreal2DGeometryCalculationResult(System.Text.Json.Nodes.JsonObject)'></a>

## AdministrativeAreal2DGeometryCalculationResult\(JsonObject\) Constructor

Initializes a new instance of the AdministrativeAreal2DGeometryCalculationResult class from a JSON object

```csharp
public AdministrativeAreal2DGeometryCalculationResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult.AdministrativeAreal2DGeometryCalculationResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the result data\.
### Properties

<a name='DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult.Area'></a>

## AdministrativeAreal2DGeometryCalculationResult\.Area Property

Gets the area of the administrative area

```csharp
public double Area { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult.BoundingBox'></a>

## AdministrativeAreal2DGeometryCalculationResult\.BoundingBox Property

Gets the bounding box of the administrative area

```csharp
public DiGi.Geometry.Planar.Classes.BoundingBox2D? BoundingBox { get; }
```

#### Property Value
[DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')

<a name='DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult.Centroid'></a>

## AdministrativeAreal2DGeometryCalculationResult\.Centroid Property

Gets the centroid point of the administrative area

```csharp
public DiGi.Geometry.Planar.Classes.Point2D? Centroid { get; }
```

#### Property Value
[DiGi\.Geometry\.Planar\.Classes\.Point2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.point2d 'DiGi\.Geometry\.Planar\.Classes\.Point2D')

<a name='DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult.InternalPoint'></a>

## AdministrativeAreal2DGeometryCalculationResult\.InternalPoint Property

Gets the internal point within the administrative area

```csharp
public DiGi.Geometry.Planar.Classes.Point2D? InternalPoint { get; }
```

#### Property Value
[DiGi\.Geometry\.Planar\.Classes\.Point2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.point2d 'DiGi\.Geometry\.Planar\.Classes\.Point2D')

<a name='DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult.Rectangle2D'></a>

## AdministrativeAreal2DGeometryCalculationResult\.Rectangle2D Property

Gets the rectangle representation of the administrative area

```csharp
public DiGi.Geometry.Planar.Classes.Rectangle2D? Rectangle2D { get; }
```

#### Property Value
[DiGi\.Geometry\.Planar\.Classes\.Rectangle2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.rectangle2d 'DiGi\.Geometry\.Planar\.Classes\.Rectangle2D')

<a name='DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult.Rectangularity'></a>

## AdministrativeAreal2DGeometryCalculationResult\.Rectangularity Property

Gets the rectangularity measure of the administrative area

```csharp
public double Rectangularity { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult.ThinnessRatio'></a>

## AdministrativeAreal2DGeometryCalculationResult\.ThinnessRatio Property

Gets the thinness ratio of the administrative area

```csharp
public double ThinnessRatio { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResultRelation'></a>

## AdministrativeAreal2DGeometryCalculationResultRelation Class

Represents a one\-to\-one directional relation between an administrative areal 2D object and its geometry calculation result\.

```csharp
public class AdministrativeAreal2DGeometryCalculationResultRelation : DiGi.Core.Relation.Classes.OneToOneDirectionalRelation<DiGi.GIS.Classes.AdministrativeAreal2D, DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult>, DiGi.GIS.Interfaces.IGISRelation, DiGi.Core.Relation.Interfaces.IRelation, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Relation\.Classes\.Relation](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation 'DiGi\.Core\.Relation\.Classes\.Relation') → [DiGi\.Core\.Relation\.Classes\.Relation&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation-2 'DiGi\.Core\.Relation\.Classes\.Relation\`2')[AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation-2 'DiGi\.Core\.Relation\.Classes\.Relation\`2')[AdministrativeAreal2DGeometryCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult 'DiGi\.GIS\.Classes\.AdministrativeAreal2DGeometryCalculationResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation-2 'DiGi\.Core\.Relation\.Classes\.Relation\`2') → [DiGi\.Core\.Relation\.Classes\.OneToOneRelation&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetoonerelation-2 'DiGi\.Core\.Relation\.Classes\.OneToOneRelation\`2')[AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetoonerelation-2 'DiGi\.Core\.Relation\.Classes\.OneToOneRelation\`2')[AdministrativeAreal2DGeometryCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult 'DiGi\.GIS\.Classes\.AdministrativeAreal2DGeometryCalculationResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetoonerelation-2 'DiGi\.Core\.Relation\.Classes\.OneToOneRelation\`2') → [DiGi\.Core\.Relation\.Classes\.OneToOneDirectionalRelation&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetoonedirectionalrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToOneDirectionalRelation\`2')[AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetoonedirectionalrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToOneDirectionalRelation\`2')[AdministrativeAreal2DGeometryCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult 'DiGi\.GIS\.Classes\.AdministrativeAreal2DGeometryCalculationResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetoonedirectionalrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToOneDirectionalRelation\`2') → AdministrativeAreal2DGeometryCalculationResultRelation

Implements [IGISRelation](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISRelation 'DiGi\.GIS\.Interfaces\.IGISRelation'), [DiGi\.Core\.Relation\.Interfaces\.IRelation](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.interfaces.irelation 'DiGi\.Core\.Relation\.Interfaces\.IRelation'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResultRelation.AdministrativeAreal2DGeometryCalculationResultRelation(DiGi.GIS.Classes.AdministrativeAreal2D,DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult)'></a>

## AdministrativeAreal2DGeometryCalculationResultRelation\(AdministrativeAreal2D, AdministrativeAreal2DGeometryCalculationResult\) Constructor

Initializes a new instance of the [AdministrativeAreal2DGeometryCalculationResultRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResultRelation 'DiGi\.GIS\.Classes\.AdministrativeAreal2DGeometryCalculationResultRelation') class using the specified source and target objects\.

```csharp
public AdministrativeAreal2DGeometryCalculationResultRelation(DiGi.GIS.Classes.AdministrativeAreal2D administrativeAreal2D, DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult administrativeAreal2DGeometryCalculationResult);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResultRelation.AdministrativeAreal2DGeometryCalculationResultRelation(DiGi.GIS.Classes.AdministrativeAreal2D,DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult).administrativeAreal2D'></a>

`administrativeAreal2D` [AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')

The source administrative areal 2D object\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResultRelation.AdministrativeAreal2DGeometryCalculationResultRelation(DiGi.GIS.Classes.AdministrativeAreal2D,DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult).administrativeAreal2DGeometryCalculationResult'></a>

`administrativeAreal2DGeometryCalculationResult` [AdministrativeAreal2DGeometryCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult 'DiGi\.GIS\.Classes\.AdministrativeAreal2DGeometryCalculationResult')

The target geometry calculation result object\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResultRelation.AdministrativeAreal2DGeometryCalculationResultRelation(DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResultRelation)'></a>

## AdministrativeAreal2DGeometryCalculationResultRelation\(AdministrativeAreal2DGeometryCalculationResultRelation\) Constructor

Initializes a new instance of the [AdministrativeAreal2DGeometryCalculationResultRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResultRelation 'DiGi\.GIS\.Classes\.AdministrativeAreal2DGeometryCalculationResultRelation') class by copying another relation instance\.

```csharp
public AdministrativeAreal2DGeometryCalculationResultRelation(DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResultRelation building2DGeometryCalculationResultRelation);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResultRelation.AdministrativeAreal2DGeometryCalculationResultRelation(DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResultRelation).building2DGeometryCalculationResultRelation'></a>

`building2DGeometryCalculationResultRelation` [AdministrativeAreal2DGeometryCalculationResultRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResultRelation 'DiGi\.GIS\.Classes\.AdministrativeAreal2DGeometryCalculationResultRelation')

The existing relation instance to copy from\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResultRelation.AdministrativeAreal2DGeometryCalculationResultRelation(System.Text.Json.Nodes.JsonObject)'></a>

## AdministrativeAreal2DGeometryCalculationResultRelation\(JsonObject\) Constructor

Initializes a new instance of the [AdministrativeAreal2DGeometryCalculationResultRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResultRelation 'DiGi\.GIS\.Classes\.AdministrativeAreal2DGeometryCalculationResultRelation') class from a JSON object\.

```csharp
public AdministrativeAreal2DGeometryCalculationResultRelation(System.Text.Json.Nodes.JsonObject jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResultRelation.AdministrativeAreal2DGeometryCalculationResultRelation(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the relation data\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2DOccupancyCalculationResultRelation'></a>

## AdministrativeAreal2DOccupancyCalculationResultRelation Class

Represents a one\-to\-one directional relation between an administrative areal 2D and an occupancy calculation result\.

```csharp
public class AdministrativeAreal2DOccupancyCalculationResultRelation : DiGi.Core.Relation.Classes.OneToOneDirectionalRelation<DiGi.GIS.Classes.AdministrativeAreal2D, DiGi.GIS.Classes.OccupancyCalculationResult>, DiGi.GIS.Interfaces.IGISRelation, DiGi.Core.Relation.Interfaces.IRelation, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Relation\.Classes\.Relation](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation 'DiGi\.Core\.Relation\.Classes\.Relation') → [DiGi\.Core\.Relation\.Classes\.Relation&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation-2 'DiGi\.Core\.Relation\.Classes\.Relation\`2')[AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation-2 'DiGi\.Core\.Relation\.Classes\.Relation\`2')[OccupancyCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OccupancyCalculationResult 'DiGi\.GIS\.Classes\.OccupancyCalculationResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation-2 'DiGi\.Core\.Relation\.Classes\.Relation\`2') → [DiGi\.Core\.Relation\.Classes\.OneToOneRelation&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetoonerelation-2 'DiGi\.Core\.Relation\.Classes\.OneToOneRelation\`2')[AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetoonerelation-2 'DiGi\.Core\.Relation\.Classes\.OneToOneRelation\`2')[OccupancyCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OccupancyCalculationResult 'DiGi\.GIS\.Classes\.OccupancyCalculationResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetoonerelation-2 'DiGi\.Core\.Relation\.Classes\.OneToOneRelation\`2') → [DiGi\.Core\.Relation\.Classes\.OneToOneDirectionalRelation&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetoonedirectionalrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToOneDirectionalRelation\`2')[AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetoonedirectionalrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToOneDirectionalRelation\`2')[OccupancyCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OccupancyCalculationResult 'DiGi\.GIS\.Classes\.OccupancyCalculationResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetoonedirectionalrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToOneDirectionalRelation\`2') → AdministrativeAreal2DOccupancyCalculationResultRelation

Implements [IGISRelation](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISRelation 'DiGi\.GIS\.Interfaces\.IGISRelation'), [DiGi\.Core\.Relation\.Interfaces\.IRelation](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.interfaces.irelation 'DiGi\.Core\.Relation\.Interfaces\.IRelation'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.GIS.Classes.AdministrativeAreal2DOccupancyCalculationResultRelation.AdministrativeAreal2DOccupancyCalculationResultRelation(DiGi.GIS.Classes.AdministrativeAreal2D,DiGi.GIS.Classes.OccupancyCalculationResult)'></a>

## AdministrativeAreal2DOccupancyCalculationResultRelation\(AdministrativeAreal2D, OccupancyCalculationResult\) Constructor

Initializes a new instance of the [AdministrativeAreal2DOccupancyCalculationResultRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DOccupancyCalculationResultRelation 'DiGi\.GIS\.Classes\.AdministrativeAreal2DOccupancyCalculationResultRelation') class\.

```csharp
public AdministrativeAreal2DOccupancyCalculationResultRelation(DiGi.GIS.Classes.AdministrativeAreal2D administrativeAreal2D, DiGi.GIS.Classes.OccupancyCalculationResult occupancyCalculationResult);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeAreal2DOccupancyCalculationResultRelation.AdministrativeAreal2DOccupancyCalculationResultRelation(DiGi.GIS.Classes.AdministrativeAreal2D,DiGi.GIS.Classes.OccupancyCalculationResult).administrativeAreal2D'></a>

`administrativeAreal2D` [AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')

The administrative areal 2D entity\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2DOccupancyCalculationResultRelation.AdministrativeAreal2DOccupancyCalculationResultRelation(DiGi.GIS.Classes.AdministrativeAreal2D,DiGi.GIS.Classes.OccupancyCalculationResult).occupancyCalculationResult'></a>

`occupancyCalculationResult` [OccupancyCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OccupancyCalculationResult 'DiGi\.GIS\.Classes\.OccupancyCalculationResult')

The occupancy calculation result entity\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2DOccupancyCalculationResultRelation.AdministrativeAreal2DOccupancyCalculationResultRelation(DiGi.GIS.Classes.AdministrativeAreal2DOccupancyCalculationResultRelation)'></a>

## AdministrativeAreal2DOccupancyCalculationResultRelation\(AdministrativeAreal2DOccupancyCalculationResultRelation\) Constructor

Initializes a new instance of the [AdministrativeAreal2DOccupancyCalculationResultRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DOccupancyCalculationResultRelation 'DiGi\.GIS\.Classes\.AdministrativeAreal2DOccupancyCalculationResultRelation') class by copying another instance\.

```csharp
public AdministrativeAreal2DOccupancyCalculationResultRelation(DiGi.GIS.Classes.AdministrativeAreal2DOccupancyCalculationResultRelation administrativeAreal2DOccupancyCalculationResultRelation);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeAreal2DOccupancyCalculationResultRelation.AdministrativeAreal2DOccupancyCalculationResultRelation(DiGi.GIS.Classes.AdministrativeAreal2DOccupancyCalculationResultRelation).administrativeAreal2DOccupancyCalculationResultRelation'></a>

`administrativeAreal2DOccupancyCalculationResultRelation` [AdministrativeAreal2DOccupancyCalculationResultRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DOccupancyCalculationResultRelation 'DiGi\.GIS\.Classes\.AdministrativeAreal2DOccupancyCalculationResultRelation')

The existing relation instance to copy from\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2DOccupancyCalculationResultRelation.AdministrativeAreal2DOccupancyCalculationResultRelation(System.Text.Json.Nodes.JsonObject)'></a>

## AdministrativeAreal2DOccupancyCalculationResultRelation\(JsonObject\) Constructor

Initializes a new instance of the [AdministrativeAreal2DOccupancyCalculationResultRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DOccupancyCalculationResultRelation 'DiGi\.GIS\.Classes\.AdministrativeAreal2DOccupancyCalculationResultRelation') class from a JSON object\.

```csharp
public AdministrativeAreal2DOccupancyCalculationResultRelation(System.Text.Json.Nodes.JsonObject jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeAreal2DOccupancyCalculationResultRelation.AdministrativeAreal2DOccupancyCalculationResultRelation(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing relation data\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationRelation'></a>

## AdministrativeAreal2DStatisticalUnitsCalculcationRelation Class

Represents a one\-to\-one directional relation between an administrative areal 2D object and its statistical units calculation result\.

```csharp
public class AdministrativeAreal2DStatisticalUnitsCalculcationRelation : DiGi.Core.Relation.Classes.OneToOneDirectionalRelation<DiGi.GIS.Classes.AdministrativeAreal2D, DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationResult>, DiGi.GIS.Interfaces.IGISRelation, DiGi.Core.Relation.Interfaces.IRelation, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Relation\.Classes\.Relation](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation 'DiGi\.Core\.Relation\.Classes\.Relation') → [DiGi\.Core\.Relation\.Classes\.Relation&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation-2 'DiGi\.Core\.Relation\.Classes\.Relation\`2')[AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation-2 'DiGi\.Core\.Relation\.Classes\.Relation\`2')[AdministrativeAreal2DStatisticalUnitsCalculcationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationResult 'DiGi\.GIS\.Classes\.AdministrativeAreal2DStatisticalUnitsCalculcationResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation-2 'DiGi\.Core\.Relation\.Classes\.Relation\`2') → [DiGi\.Core\.Relation\.Classes\.OneToOneRelation&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetoonerelation-2 'DiGi\.Core\.Relation\.Classes\.OneToOneRelation\`2')[AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetoonerelation-2 'DiGi\.Core\.Relation\.Classes\.OneToOneRelation\`2')[AdministrativeAreal2DStatisticalUnitsCalculcationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationResult 'DiGi\.GIS\.Classes\.AdministrativeAreal2DStatisticalUnitsCalculcationResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetoonerelation-2 'DiGi\.Core\.Relation\.Classes\.OneToOneRelation\`2') → [DiGi\.Core\.Relation\.Classes\.OneToOneDirectionalRelation&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetoonedirectionalrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToOneDirectionalRelation\`2')[AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetoonedirectionalrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToOneDirectionalRelation\`2')[AdministrativeAreal2DStatisticalUnitsCalculcationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationResult 'DiGi\.GIS\.Classes\.AdministrativeAreal2DStatisticalUnitsCalculcationResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetoonedirectionalrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToOneDirectionalRelation\`2') → AdministrativeAreal2DStatisticalUnitsCalculcationRelation

Implements [IGISRelation](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISRelation 'DiGi\.GIS\.Interfaces\.IGISRelation'), [DiGi\.Core\.Relation\.Interfaces\.IRelation](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.interfaces.irelation 'DiGi\.Core\.Relation\.Interfaces\.IRelation'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationRelation.AdministrativeAreal2DStatisticalUnitsCalculcationRelation(DiGi.GIS.Classes.AdministrativeAreal2D,DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationResult)'></a>

## AdministrativeAreal2DStatisticalUnitsCalculcationRelation\(AdministrativeAreal2D, AdministrativeAreal2DStatisticalUnitsCalculcationResult\) Constructor

Initializes a new instance of the [AdministrativeAreal2DStatisticalUnitsCalculcationRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationRelation 'DiGi\.GIS\.Classes\.AdministrativeAreal2DStatisticalUnitsCalculcationRelation') class with specified source and target objects\.

```csharp
public AdministrativeAreal2DStatisticalUnitsCalculcationRelation(DiGi.GIS.Classes.AdministrativeAreal2D administrativeAreal2D, DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationResult administrativeAreal2DStatisticalUnitsCalculcationResult);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationRelation.AdministrativeAreal2DStatisticalUnitsCalculcationRelation(DiGi.GIS.Classes.AdministrativeAreal2D,DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationResult).administrativeAreal2D'></a>

`administrativeAreal2D` [AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')

The source administrative areal 2D object\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationRelation.AdministrativeAreal2DStatisticalUnitsCalculcationRelation(DiGi.GIS.Classes.AdministrativeAreal2D,DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationResult).administrativeAreal2DStatisticalUnitsCalculcationResult'></a>

`administrativeAreal2DStatisticalUnitsCalculcationResult` [AdministrativeAreal2DStatisticalUnitsCalculcationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationResult 'DiGi\.GIS\.Classes\.AdministrativeAreal2DStatisticalUnitsCalculcationResult')

The target statistical units calculation result object\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationRelation.AdministrativeAreal2DStatisticalUnitsCalculcationRelation(DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationRelation)'></a>

## AdministrativeAreal2DStatisticalUnitsCalculcationRelation\(AdministrativeAreal2DStatisticalUnitsCalculcationRelation\) Constructor

Initializes a new instance of the [AdministrativeAreal2DStatisticalUnitsCalculcationRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationRelation 'DiGi\.GIS\.Classes\.AdministrativeAreal2DStatisticalUnitsCalculcationRelation') class by copying another instance\.

```csharp
public AdministrativeAreal2DStatisticalUnitsCalculcationRelation(DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationRelation administrativeAreal2DStatisticalUnitsCalculcationRelation);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationRelation.AdministrativeAreal2DStatisticalUnitsCalculcationRelation(DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationRelation).administrativeAreal2DStatisticalUnitsCalculcationRelation'></a>

`administrativeAreal2DStatisticalUnitsCalculcationRelation` [AdministrativeAreal2DStatisticalUnitsCalculcationRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationRelation 'DiGi\.GIS\.Classes\.AdministrativeAreal2DStatisticalUnitsCalculcationRelation')

The existing relation instance to copy from\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationRelation.AdministrativeAreal2DStatisticalUnitsCalculcationRelation(System.Text.Json.Nodes.JsonObject)'></a>

## AdministrativeAreal2DStatisticalUnitsCalculcationRelation\(JsonObject\) Constructor

Initializes a new instance of the [AdministrativeAreal2DStatisticalUnitsCalculcationRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationRelation 'DiGi\.GIS\.Classes\.AdministrativeAreal2DStatisticalUnitsCalculcationRelation') class from a JSON object\.

```csharp
public AdministrativeAreal2DStatisticalUnitsCalculcationRelation(System.Text.Json.Nodes.JsonObject jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationRelation.AdministrativeAreal2DStatisticalUnitsCalculcationRelation(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing relation data\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationResult'></a>

## AdministrativeAreal2DStatisticalUnitsCalculcationResult Class

Represents the result of calculating statistical units for a 2D administrative area\.

```csharp
public class AdministrativeAreal2DStatisticalUnitsCalculcationResult : DiGi.Core.Classes.GuidResult<DiGi.GIS.Classes.AdministrativeAreal2D>, DiGi.GIS.Interfaces.IGISUniqueResult, DiGi.Core.Interfaces.IUniqueResult, DiGi.Core.Interfaces.ISerializableResult, DiGi.Core.Interfaces.IResult, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IUniqueObject, DiGi.GIS.Interfaces.IGISUniqueObject, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.UniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueobject 'DiGi\.Core\.Classes\.UniqueObject') → [DiGi\.Core\.Classes\.GuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject 'DiGi\.Core\.Classes\.GuidObject') → [DiGi\.Core\.Classes\.GuidResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidresult 'DiGi\.Core\.Classes\.GuidResult') → [DiGi\.Core\.Classes\.GuidResult&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidresult-1 'DiGi\.Core\.Classes\.GuidResult\`1')[AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidresult-1 'DiGi\.Core\.Classes\.GuidResult\`1') → AdministrativeAreal2DStatisticalUnitsCalculcationResult

Implements [IGISUniqueResult](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISUniqueResult 'DiGi\.GIS\.Interfaces\.IGISUniqueResult'), [DiGi\.Core\.Interfaces\.IUniqueResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iuniqueresult 'DiGi\.Core\.Interfaces\.IUniqueResult'), [DiGi\.Core\.Interfaces\.ISerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableresult 'DiGi\.Core\.Interfaces\.ISerializableResult'), [DiGi\.Core\.Interfaces\.IResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iresult 'DiGi\.Core\.Interfaces\.IResult'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IUniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iuniqueobject 'DiGi\.Core\.Interfaces\.IUniqueObject'), [IGISUniqueObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISUniqueObject 'DiGi\.GIS\.Interfaces\.IGISUniqueObject'), [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject')
### Constructors

<a name='DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationResult.AdministrativeAreal2DStatisticalUnitsCalculcationResult(DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationResult)'></a>

## AdministrativeAreal2DStatisticalUnitsCalculcationResult\(AdministrativeAreal2DStatisticalUnitsCalculcationResult\) Constructor

Initializes a new instance of the [AdministrativeAreal2DStatisticalUnitsCalculcationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationResult 'DiGi\.GIS\.Classes\.AdministrativeAreal2DStatisticalUnitsCalculcationResult') class by copying another result instance\.

```csharp
public AdministrativeAreal2DStatisticalUnitsCalculcationResult(DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationResult administrativeAreal2DStatisticalUnitsCalculcationResult);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationResult.AdministrativeAreal2DStatisticalUnitsCalculcationResult(DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationResult).administrativeAreal2DStatisticalUnitsCalculcationResult'></a>

`administrativeAreal2DStatisticalUnitsCalculcationResult` [AdministrativeAreal2DStatisticalUnitsCalculcationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationResult 'DiGi\.GIS\.Classes\.AdministrativeAreal2DStatisticalUnitsCalculcationResult')

The source result instance to copy from\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationResult.AdministrativeAreal2DStatisticalUnitsCalculcationResult(System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.StatisticalUnit_)'></a>

## AdministrativeAreal2DStatisticalUnitsCalculcationResult\(IEnumerable\<StatisticalUnit\>\) Constructor

Initializes a new instance of the [AdministrativeAreal2DStatisticalUnitsCalculcationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationResult 'DiGi\.GIS\.Classes\.AdministrativeAreal2DStatisticalUnitsCalculcationResult') class using a collection of statistical units\.

```csharp
public AdministrativeAreal2DStatisticalUnitsCalculcationResult(System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.StatisticalUnit> statisticalUnits);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationResult.AdministrativeAreal2DStatisticalUnitsCalculcationResult(System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.StatisticalUnit_).statisticalUnits'></a>

`statisticalUnits` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[StatisticalUnit](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalUnit 'DiGi\.GIS\.Classes\.StatisticalUnit')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The collection of statistical units to assign\.

<a name='DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationResult.AdministrativeAreal2DStatisticalUnitsCalculcationResult(System.Text.Json.Nodes.JsonObject)'></a>

## AdministrativeAreal2DStatisticalUnitsCalculcationResult\(JsonObject\) Constructor

Initializes a new instance of the [AdministrativeAreal2DStatisticalUnitsCalculcationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationResult 'DiGi\.GIS\.Classes\.AdministrativeAreal2DStatisticalUnitsCalculcationResult') class from a JSON object\.

```csharp
public AdministrativeAreal2DStatisticalUnitsCalculcationResult(System.Text.Json.Nodes.JsonObject jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationResult.AdministrativeAreal2DStatisticalUnitsCalculcationResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the result data\.
### Properties

<a name='DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationResult.StatisticalUnits'></a>

## AdministrativeAreal2DStatisticalUnitsCalculcationResult\.StatisticalUnits Property

Gets or sets the collection of statistical units associated with this calculation result\.

```csharp
public System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.StatisticalUnit> StatisticalUnits { get; private set; }
```

#### Property Value
[System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[StatisticalUnit](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalUnit 'DiGi\.GIS\.Classes\.StatisticalUnit')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

<a name='DiGi.GIS.Classes.AdministrativeDivision'></a>

## AdministrativeDivision Class

Represents an administrative division with a specific type, extending AdministrativeAreal2D

```csharp
public class AdministrativeDivision : DiGi.GIS.Classes.AdministrativeAreal2D
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.UniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueobject 'DiGi\.Core\.Classes\.UniqueObject') → [DiGi\.Core\.Classes\.GuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject 'DiGi\.Core\.Classes\.GuidObject') → [GISGuidObject2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISGuidObject2D 'DiGi\.GIS\.Classes\.GISGuidObject2D') → [Areal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Areal2D 'DiGi\.GIS\.Classes\.Areal2D') → [AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D') → AdministrativeDivision
### Constructors

<a name='DiGi.GIS.Classes.AdministrativeDivision.AdministrativeDivision(DiGi.GIS.Classes.AdministrativeDivision)'></a>

## AdministrativeDivision\(AdministrativeDivision\) Constructor

Initializes a new instance of the AdministrativeDivision class as a deep copy of another AdministrativeDivision

```csharp
public AdministrativeDivision(DiGi.GIS.Classes.AdministrativeDivision? administrativeDivision);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeDivision.AdministrativeDivision(DiGi.GIS.Classes.AdministrativeDivision).administrativeDivision'></a>

`administrativeDivision` [AdministrativeDivision](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeDivision 'DiGi\.GIS\.Classes\.AdministrativeDivision')

The AdministrativeDivision to copy, or null to create an empty instance

<a name='DiGi.GIS.Classes.AdministrativeDivision.AdministrativeDivision(DiGi.GIS.Classes.AdministrativeDivision,string)'></a>

## AdministrativeDivision\(AdministrativeDivision, string\) Constructor

Initializes a new instance of the AdministrativeDivision class as a copy of another AdministrativeDivision with a new code

```csharp
public AdministrativeDivision(DiGi.GIS.Classes.AdministrativeDivision? administrativeDivision, string? code);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeDivision.AdministrativeDivision(DiGi.GIS.Classes.AdministrativeDivision,string).administrativeDivision'></a>

`administrativeDivision` [AdministrativeDivision](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeDivision 'DiGi\.GIS\.Classes\.AdministrativeDivision')

The AdministrativeDivision to copy, or null to create an empty instance

<a name='DiGi.GIS.Classes.AdministrativeDivision.AdministrativeDivision(DiGi.GIS.Classes.AdministrativeDivision,string).code'></a>

`code` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The new code to assign to the copied division

<a name='DiGi.GIS.Classes.AdministrativeDivision.AdministrativeDivision(System.Guid,string,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,DiGi.GIS.Enums.AdministrativeDivisionType,string)'></a>

## AdministrativeDivision\(Guid, string, string, PolygonalFace2D, AdministrativeDivisionType, string\) Constructor

Initializes a new instance of the AdministrativeDivision class with all required properties

```csharp
public AdministrativeDivision(System.Guid guid, string? reference, string? code, DiGi.Geometry.Planar.Classes.PolygonalFace2D? polygonalFace2D, DiGi.GIS.Enums.AdministrativeDivisionType administrativeDivisionType, string name);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeDivision.AdministrativeDivision(System.Guid,string,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,DiGi.GIS.Enums.AdministrativeDivisionType,string).guid'></a>

`guid` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The unique identifier for the division

<a name='DiGi.GIS.Classes.AdministrativeDivision.AdministrativeDivision(System.Guid,string,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,DiGi.GIS.Enums.AdministrativeDivisionType,string).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

An optional reference string

<a name='DiGi.GIS.Classes.AdministrativeDivision.AdministrativeDivision(System.Guid,string,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,DiGi.GIS.Enums.AdministrativeDivisionType,string).code'></a>

`code` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

An optional code for the division

<a name='DiGi.GIS.Classes.AdministrativeDivision.AdministrativeDivision(System.Guid,string,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,DiGi.GIS.Enums.AdministrativeDivisionType,string).polygonalFace2D'></a>

`polygonalFace2D` [DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygonalface2d 'DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D')

The 2D polygonal face geometry

<a name='DiGi.GIS.Classes.AdministrativeDivision.AdministrativeDivision(System.Guid,string,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,DiGi.GIS.Enums.AdministrativeDivisionType,string).administrativeDivisionType'></a>

`administrativeDivisionType` [AdministrativeDivisionType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.AdministrativeDivisionType 'DiGi\.GIS\.Enums\.AdministrativeDivisionType')

The type of the administrative division

<a name='DiGi.GIS.Classes.AdministrativeDivision.AdministrativeDivision(System.Guid,string,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,DiGi.GIS.Enums.AdministrativeDivisionType,string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the division

<a name='DiGi.GIS.Classes.AdministrativeDivision.AdministrativeDivision(System.Text.Json.Nodes.JsonObject)'></a>

## AdministrativeDivision\(JsonObject\) Constructor

Initializes a new instance of the AdministrativeDivision class from a JSON object

```csharp
public AdministrativeDivision(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeDivision.AdministrativeDivision(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the division data
### Properties

<a name='DiGi.GIS.Classes.AdministrativeDivision.AdministrativeDivisionType'></a>

## AdministrativeDivision\.AdministrativeDivisionType Property

Gets the type of this administrative division \(e\.g\., country, voivodeship, county, municipality\)

```csharp
public DiGi.GIS.Enums.AdministrativeDivisionType AdministrativeDivisionType { get; }
```

#### Property Value
[AdministrativeDivisionType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.AdministrativeDivisionType 'DiGi\.GIS\.Enums\.AdministrativeDivisionType')

<a name='DiGi.GIS.Classes.AdministrativeSubdivision'></a>

## AdministrativeSubdivision Class

Represents an administrative subdivision \(e\.g\., city, village, colony\) with optional occupancy data, extending AdministrativeAreal2D

```csharp
public class AdministrativeSubdivision : DiGi.GIS.Classes.AdministrativeAreal2D
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.UniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueobject 'DiGi\.Core\.Classes\.UniqueObject') → [DiGi\.Core\.Classes\.GuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject 'DiGi\.Core\.Classes\.GuidObject') → [GISGuidObject2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISGuidObject2D 'DiGi\.GIS\.Classes\.GISGuidObject2D') → [Areal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Areal2D 'DiGi\.GIS\.Classes\.Areal2D') → [AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D') → AdministrativeSubdivision
### Constructors

<a name='DiGi.GIS.Classes.AdministrativeSubdivision.AdministrativeSubdivision(DiGi.GIS.Classes.AdministrativeSubdivision)'></a>

## AdministrativeSubdivision\(AdministrativeSubdivision\) Constructor

Initializes a new instance of the AdministrativeSubdivision class as a deep copy of another AdministrativeSubdivision

```csharp
public AdministrativeSubdivision(DiGi.GIS.Classes.AdministrativeSubdivision? administrativeSubdivision);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeSubdivision.AdministrativeSubdivision(DiGi.GIS.Classes.AdministrativeSubdivision).administrativeSubdivision'></a>

`administrativeSubdivision` [AdministrativeSubdivision](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeSubdivision 'DiGi\.GIS\.Classes\.AdministrativeSubdivision')

The AdministrativeSubdivision to copy, or null to create an empty instance

<a name='DiGi.GIS.Classes.AdministrativeSubdivision.AdministrativeSubdivision(DiGi.GIS.Classes.AdministrativeSubdivision,string)'></a>

## AdministrativeSubdivision\(AdministrativeSubdivision, string\) Constructor

Initializes a new instance of the AdministrativeSubdivision class as a copy of another AdministrativeSubdivision with a new code

```csharp
public AdministrativeSubdivision(DiGi.GIS.Classes.AdministrativeSubdivision? administrativeSubdivision, string? code);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeSubdivision.AdministrativeSubdivision(DiGi.GIS.Classes.AdministrativeSubdivision,string).administrativeSubdivision'></a>

`administrativeSubdivision` [AdministrativeSubdivision](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeSubdivision 'DiGi\.GIS\.Classes\.AdministrativeSubdivision')

The AdministrativeSubdivision to copy, or null to create an empty instance

<a name='DiGi.GIS.Classes.AdministrativeSubdivision.AdministrativeSubdivision(DiGi.GIS.Classes.AdministrativeSubdivision,string).code'></a>

`code` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The new code to assign to the copied subdivision

<a name='DiGi.GIS.Classes.AdministrativeSubdivision.AdministrativeSubdivision(System.Guid,string,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,DiGi.GIS.Enums.AdministrativeSubdivisionType,string,System.Nullable_uint_)'></a>

## AdministrativeSubdivision\(Guid, string, string, PolygonalFace2D, AdministrativeSubdivisionType, string, Nullable\<uint\>\) Constructor

Initializes a new instance of the AdministrativeSubdivision class with all required properties

```csharp
public AdministrativeSubdivision(System.Guid guid, string? reference, string code, DiGi.Geometry.Planar.Classes.PolygonalFace2D? polygonalFace2D, DiGi.GIS.Enums.AdministrativeSubdivisionType administrativeSubdivisionType, string? name, System.Nullable<uint> occupancy);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeSubdivision.AdministrativeSubdivision(System.Guid,string,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,DiGi.GIS.Enums.AdministrativeSubdivisionType,string,System.Nullable_uint_).guid'></a>

`guid` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The unique identifier for the subdivision

<a name='DiGi.GIS.Classes.AdministrativeSubdivision.AdministrativeSubdivision(System.Guid,string,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,DiGi.GIS.Enums.AdministrativeSubdivisionType,string,System.Nullable_uint_).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

An optional reference string

<a name='DiGi.GIS.Classes.AdministrativeSubdivision.AdministrativeSubdivision(System.Guid,string,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,DiGi.GIS.Enums.AdministrativeSubdivisionType,string,System.Nullable_uint_).code'></a>

`code` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

A code for the subdivision

<a name='DiGi.GIS.Classes.AdministrativeSubdivision.AdministrativeSubdivision(System.Guid,string,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,DiGi.GIS.Enums.AdministrativeSubdivisionType,string,System.Nullable_uint_).polygonalFace2D'></a>

`polygonalFace2D` [DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygonalface2d 'DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D')

The 2D polygonal face geometry

<a name='DiGi.GIS.Classes.AdministrativeSubdivision.AdministrativeSubdivision(System.Guid,string,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,DiGi.GIS.Enums.AdministrativeSubdivisionType,string,System.Nullable_uint_).administrativeSubdivisionType'></a>

`administrativeSubdivisionType` [AdministrativeSubdivisionType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.AdministrativeSubdivisionType 'DiGi\.GIS\.Enums\.AdministrativeSubdivisionType')

The type of the administrative subdivision

<a name='DiGi.GIS.Classes.AdministrativeSubdivision.AdministrativeSubdivision(System.Guid,string,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,DiGi.GIS.Enums.AdministrativeSubdivisionType,string,System.Nullable_uint_).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

An optional name for the subdivision

<a name='DiGi.GIS.Classes.AdministrativeSubdivision.AdministrativeSubdivision(System.Guid,string,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,DiGi.GIS.Enums.AdministrativeSubdivisionType,string,System.Nullable_uint_).occupancy'></a>

`occupancy` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.UInt32](https://learn.microsoft.com/en-us/dotnet/api/system.uint32 'System\.UInt32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

An optional maximum occupancy value

<a name='DiGi.GIS.Classes.AdministrativeSubdivision.AdministrativeSubdivision(System.Text.Json.Nodes.JsonObject)'></a>

## AdministrativeSubdivision\(JsonObject\) Constructor

Initializes a new instance of the AdministrativeSubdivision class from a JSON object

```csharp
public AdministrativeSubdivision(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.AdministrativeSubdivision.AdministrativeSubdivision(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the subdivision data
### Properties

<a name='DiGi.GIS.Classes.AdministrativeSubdivision.AdministrativeSubdivisionType'></a>

## AdministrativeSubdivision\.AdministrativeSubdivisionType Property

Gets the type of this administrative subdivision \(e\.g\., city, village, colony, hamlet\)

```csharp
public DiGi.GIS.Enums.AdministrativeSubdivisionType AdministrativeSubdivisionType { get; }
```

#### Property Value
[AdministrativeSubdivisionType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.AdministrativeSubdivisionType 'DiGi\.GIS\.Enums\.AdministrativeSubdivisionType')

<a name='DiGi.GIS.Classes.AdministrativeSubdivision.Occupancy'></a>

## AdministrativeSubdivision\.Occupancy Property

Gets the maximum occupancy of the subdivision

```csharp
public System.Nullable<uint> Occupancy { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.UInt32](https://learn.microsoft.com/en-us/dotnet/api/system.uint32 'System\.UInt32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.GIS.Classes.Areal2D'></a>

## Areal2D Class

Represents a two\-dimensional areal object within the GIS coordinate system\.

```csharp
public abstract class Areal2D : DiGi.GIS.Classes.GISGuidObject2D
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.UniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueobject 'DiGi\.Core\.Classes\.UniqueObject') → [DiGi\.Core\.Classes\.GuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject 'DiGi\.Core\.Classes\.GuidObject') → [GISGuidObject2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISGuidObject2D 'DiGi\.GIS\.Classes\.GISGuidObject2D') → Areal2D

Derived  
↳ [AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')  
↳ [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')
### Constructors

<a name='DiGi.GIS.Classes.Areal2D.Areal2D(DiGi.GIS.Classes.Areal2D)'></a>

## Areal2D\(Areal2D\) Constructor

Initializes a new instance of the [Areal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Areal2D 'DiGi\.GIS\.Classes\.Areal2D') class by copying an existing [Areal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Areal2D 'DiGi\.GIS\.Classes\.Areal2D') object\.

```csharp
public Areal2D(DiGi.GIS.Classes.Areal2D? areal2D);
```
#### Parameters

<a name='DiGi.GIS.Classes.Areal2D.Areal2D(DiGi.GIS.Classes.Areal2D).areal2D'></a>

`areal2D` [Areal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Areal2D 'DiGi\.GIS\.Classes\.Areal2D')

The source areal object to copy from\.

<a name='DiGi.GIS.Classes.Areal2D.Areal2D(System.Guid,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D)'></a>

## Areal2D\(Guid, string, PolygonalFace2D\) Constructor

Initializes a new instance of the [Areal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Areal2D 'DiGi\.GIS\.Classes\.Areal2D') class\.

```csharp
public Areal2D(System.Guid guid, string? reference, DiGi.Geometry.Planar.Classes.PolygonalFace2D? polygonalFace2D);
```
#### Parameters

<a name='DiGi.GIS.Classes.Areal2D.Areal2D(System.Guid,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D).guid'></a>

`guid` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The unique identifier for the object\.

<a name='DiGi.GIS.Classes.Areal2D.Areal2D(System.Guid,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

An optional reference string associated with the object\.

<a name='DiGi.GIS.Classes.Areal2D.Areal2D(System.Guid,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D).polygonalFace2D'></a>

`polygonalFace2D` [DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygonalface2d 'DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D')

The polygonal face that defines the geometry of the area\.

<a name='DiGi.GIS.Classes.Areal2D.Areal2D(System.Text.Json.Nodes.JsonObject)'></a>

## Areal2D\(JsonObject\) Constructor

Initializes a new instance of the [Areal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Areal2D 'DiGi\.GIS\.Classes\.Areal2D') class using data from a JSON object\.

```csharp
public Areal2D(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.Areal2D.Areal2D(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the initialization data\.
### Properties

<a name='DiGi.GIS.Classes.Areal2D.PolygonalFace2D'></a>

## Areal2D\.PolygonalFace2D Property

Gets the polygonal face associated with this areal object\.

```csharp
public DiGi.Geometry.Planar.Classes.PolygonalFace2D? PolygonalFace2D { get; }
```

#### Property Value
[DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygonalface2d 'DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D')

<a name='DiGi.GIS.Classes.Building2D'></a>

## Building2D Class

Represents a 2D building with storey count, phase, and functional classification, extending Areal2D

```csharp
public class Building2D : DiGi.GIS.Classes.Areal2D
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.UniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueobject 'DiGi\.Core\.Classes\.UniqueObject') → [DiGi\.Core\.Classes\.GuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject 'DiGi\.Core\.Classes\.GuidObject') → [GISGuidObject2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISGuidObject2D 'DiGi\.GIS\.Classes\.GISGuidObject2D') → [Areal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Areal2D 'DiGi\.GIS\.Classes\.Areal2D') → Building2D
### Constructors

<a name='DiGi.GIS.Classes.Building2D.Building2D(DiGi.GIS.Classes.Building2D)'></a>

## Building2D\(Building2D\) Constructor

Initializes a new instance of the Building2D class as a deep copy of another Building2D

```csharp
public Building2D(DiGi.GIS.Classes.Building2D building2D);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2D.Building2D(DiGi.GIS.Classes.Building2D).building2D'></a>

`building2D` [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

The Building2D to copy, or null to create an empty instance

<a name='DiGi.GIS.Classes.Building2D.Building2D(System.Guid,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,ushort,System.Nullable_DiGi.GIS.Enums.BuildingPhase_,System.Nullable_DiGi.GIS.Enums.BuildingGeneralFunction_,System.Collections.Generic.IEnumerable_DiGi.GIS.Enums.BuildingSpecificFunction_)'></a>

## Building2D\(Guid, string, PolygonalFace2D, ushort, Nullable\<BuildingPhase\>, Nullable\<BuildingGeneralFunction\>, IEnumerable\<BuildingSpecificFunction\>\) Constructor

Initializes a new instance of the Building2D class with all required properties and an undefined [GeometrySource](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D.GeometrySource 'DiGi\.GIS\.Classes\.Building2D\.GeometrySource')

```csharp
public Building2D(System.Guid guid, string? reference, DiGi.Geometry.Planar.Classes.PolygonalFace2D? polygonalFace2D, ushort storeys, System.Nullable<DiGi.GIS.Enums.BuildingPhase> buildingPhase, System.Nullable<DiGi.GIS.Enums.BuildingGeneralFunction> buildingGeneralFunction, System.Collections.Generic.IEnumerable<DiGi.GIS.Enums.BuildingSpecificFunction> buildingSpecificFunctions);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2D.Building2D(System.Guid,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,ushort,System.Nullable_DiGi.GIS.Enums.BuildingPhase_,System.Nullable_DiGi.GIS.Enums.BuildingGeneralFunction_,System.Collections.Generic.IEnumerable_DiGi.GIS.Enums.BuildingSpecificFunction_).guid'></a>

`guid` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The unique identifier for the building

<a name='DiGi.GIS.Classes.Building2D.Building2D(System.Guid,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,ushort,System.Nullable_DiGi.GIS.Enums.BuildingPhase_,System.Nullable_DiGi.GIS.Enums.BuildingGeneralFunction_,System.Collections.Generic.IEnumerable_DiGi.GIS.Enums.BuildingSpecificFunction_).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

An optional reference string

<a name='DiGi.GIS.Classes.Building2D.Building2D(System.Guid,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,ushort,System.Nullable_DiGi.GIS.Enums.BuildingPhase_,System.Nullable_DiGi.GIS.Enums.BuildingGeneralFunction_,System.Collections.Generic.IEnumerable_DiGi.GIS.Enums.BuildingSpecificFunction_).polygonalFace2D'></a>

`polygonalFace2D` [DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygonalface2d 'DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D')

The 2D polygonal face geometry

<a name='DiGi.GIS.Classes.Building2D.Building2D(System.Guid,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,ushort,System.Nullable_DiGi.GIS.Enums.BuildingPhase_,System.Nullable_DiGi.GIS.Enums.BuildingGeneralFunction_,System.Collections.Generic.IEnumerable_DiGi.GIS.Enums.BuildingSpecificFunction_).storeys'></a>

`storeys` [System\.UInt16](https://learn.microsoft.com/en-us/dotnet/api/system.uint16 'System\.UInt16')

The number of storeys

<a name='DiGi.GIS.Classes.Building2D.Building2D(System.Guid,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,ushort,System.Nullable_DiGi.GIS.Enums.BuildingPhase_,System.Nullable_DiGi.GIS.Enums.BuildingGeneralFunction_,System.Collections.Generic.IEnumerable_DiGi.GIS.Enums.BuildingSpecificFunction_).buildingPhase'></a>

`buildingPhase` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[BuildingPhase](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingPhase 'DiGi\.GIS\.Enums\.BuildingPhase')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The current phase of the building

<a name='DiGi.GIS.Classes.Building2D.Building2D(System.Guid,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,ushort,System.Nullable_DiGi.GIS.Enums.BuildingPhase_,System.Nullable_DiGi.GIS.Enums.BuildingGeneralFunction_,System.Collections.Generic.IEnumerable_DiGi.GIS.Enums.BuildingSpecificFunction_).buildingGeneralFunction'></a>

`buildingGeneralFunction` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[BuildingGeneralFunction](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingGeneralFunction 'DiGi\.GIS\.Enums\.BuildingGeneralFunction')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The general function of the building

<a name='DiGi.GIS.Classes.Building2D.Building2D(System.Guid,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,ushort,System.Nullable_DiGi.GIS.Enums.BuildingPhase_,System.Nullable_DiGi.GIS.Enums.BuildingGeneralFunction_,System.Collections.Generic.IEnumerable_DiGi.GIS.Enums.BuildingSpecificFunction_).buildingSpecificFunctions'></a>

`buildingSpecificFunctions` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[BuildingSpecificFunction](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingSpecificFunction 'DiGi\.GIS\.Enums\.BuildingSpecificFunction')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The specific functions of the building

<a name='DiGi.GIS.Classes.Building2D.Building2D(System.Guid,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,ushort,System.Nullable_DiGi.GIS.Enums.BuildingPhase_,System.Nullable_DiGi.GIS.Enums.BuildingGeneralFunction_,System.Collections.Generic.IEnumerable_DiGi.GIS.Enums.BuildingSpecificFunction_,DiGi.GIS.Enums.BuildingGeometrySource)'></a>

## Building2D\(Guid, string, PolygonalFace2D, ushort, Nullable\<BuildingPhase\>, Nullable\<BuildingGeneralFunction\>, IEnumerable\<BuildingSpecificFunction\>, BuildingGeometrySource\) Constructor

Initializes a new instance of the Building2D class with all required properties and the source of its footprint geometry

```csharp
public Building2D(System.Guid guid, string? reference, DiGi.Geometry.Planar.Classes.PolygonalFace2D? polygonalFace2D, ushort storeys, System.Nullable<DiGi.GIS.Enums.BuildingPhase> buildingPhase, System.Nullable<DiGi.GIS.Enums.BuildingGeneralFunction> buildingGeneralFunction, System.Collections.Generic.IEnumerable<DiGi.GIS.Enums.BuildingSpecificFunction> buildingSpecificFunctions, DiGi.GIS.Enums.BuildingGeometrySource geometrySource);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2D.Building2D(System.Guid,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,ushort,System.Nullable_DiGi.GIS.Enums.BuildingPhase_,System.Nullable_DiGi.GIS.Enums.BuildingGeneralFunction_,System.Collections.Generic.IEnumerable_DiGi.GIS.Enums.BuildingSpecificFunction_,DiGi.GIS.Enums.BuildingGeometrySource).guid'></a>

`guid` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The unique identifier for the building

<a name='DiGi.GIS.Classes.Building2D.Building2D(System.Guid,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,ushort,System.Nullable_DiGi.GIS.Enums.BuildingPhase_,System.Nullable_DiGi.GIS.Enums.BuildingGeneralFunction_,System.Collections.Generic.IEnumerable_DiGi.GIS.Enums.BuildingSpecificFunction_,DiGi.GIS.Enums.BuildingGeometrySource).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

An optional reference string

<a name='DiGi.GIS.Classes.Building2D.Building2D(System.Guid,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,ushort,System.Nullable_DiGi.GIS.Enums.BuildingPhase_,System.Nullable_DiGi.GIS.Enums.BuildingGeneralFunction_,System.Collections.Generic.IEnumerable_DiGi.GIS.Enums.BuildingSpecificFunction_,DiGi.GIS.Enums.BuildingGeometrySource).polygonalFace2D'></a>

`polygonalFace2D` [DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygonalface2d 'DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D')

The 2D polygonal face geometry

<a name='DiGi.GIS.Classes.Building2D.Building2D(System.Guid,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,ushort,System.Nullable_DiGi.GIS.Enums.BuildingPhase_,System.Nullable_DiGi.GIS.Enums.BuildingGeneralFunction_,System.Collections.Generic.IEnumerable_DiGi.GIS.Enums.BuildingSpecificFunction_,DiGi.GIS.Enums.BuildingGeometrySource).storeys'></a>

`storeys` [System\.UInt16](https://learn.microsoft.com/en-us/dotnet/api/system.uint16 'System\.UInt16')

The number of storeys

<a name='DiGi.GIS.Classes.Building2D.Building2D(System.Guid,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,ushort,System.Nullable_DiGi.GIS.Enums.BuildingPhase_,System.Nullable_DiGi.GIS.Enums.BuildingGeneralFunction_,System.Collections.Generic.IEnumerable_DiGi.GIS.Enums.BuildingSpecificFunction_,DiGi.GIS.Enums.BuildingGeometrySource).buildingPhase'></a>

`buildingPhase` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[BuildingPhase](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingPhase 'DiGi\.GIS\.Enums\.BuildingPhase')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The current phase of the building

<a name='DiGi.GIS.Classes.Building2D.Building2D(System.Guid,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,ushort,System.Nullable_DiGi.GIS.Enums.BuildingPhase_,System.Nullable_DiGi.GIS.Enums.BuildingGeneralFunction_,System.Collections.Generic.IEnumerable_DiGi.GIS.Enums.BuildingSpecificFunction_,DiGi.GIS.Enums.BuildingGeometrySource).buildingGeneralFunction'></a>

`buildingGeneralFunction` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[BuildingGeneralFunction](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingGeneralFunction 'DiGi\.GIS\.Enums\.BuildingGeneralFunction')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The general function of the building

<a name='DiGi.GIS.Classes.Building2D.Building2D(System.Guid,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,ushort,System.Nullable_DiGi.GIS.Enums.BuildingPhase_,System.Nullable_DiGi.GIS.Enums.BuildingGeneralFunction_,System.Collections.Generic.IEnumerable_DiGi.GIS.Enums.BuildingSpecificFunction_,DiGi.GIS.Enums.BuildingGeometrySource).buildingSpecificFunctions'></a>

`buildingSpecificFunctions` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[BuildingSpecificFunction](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingSpecificFunction 'DiGi\.GIS\.Enums\.BuildingSpecificFunction')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The specific functions of the building

<a name='DiGi.GIS.Classes.Building2D.Building2D(System.Guid,string,DiGi.Geometry.Planar.Classes.PolygonalFace2D,ushort,System.Nullable_DiGi.GIS.Enums.BuildingPhase_,System.Nullable_DiGi.GIS.Enums.BuildingGeneralFunction_,System.Collections.Generic.IEnumerable_DiGi.GIS.Enums.BuildingSpecificFunction_,DiGi.GIS.Enums.BuildingGeometrySource).geometrySource'></a>

`geometrySource` [BuildingGeometrySource](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingGeometrySource 'DiGi\.GIS\.Enums\.BuildingGeometrySource')

Where the footprint geometry came from

<a name='DiGi.GIS.Classes.Building2D.Building2D(System.Text.Json.Nodes.JsonObject)'></a>

## Building2D\(JsonObject\) Constructor

Initializes a new instance of the Building2D class from a JSON object

```csharp
public Building2D(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2D.Building2D(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the building data
### Properties

<a name='DiGi.GIS.Classes.Building2D.BuildingGeneralFunction'></a>

## Building2D\.BuildingGeneralFunction Property

Gets the general function of the building \(e\.g\., residential, commercial, industrial, educational\)

```csharp
public System.Nullable<DiGi.GIS.Enums.BuildingGeneralFunction> BuildingGeneralFunction { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[BuildingGeneralFunction](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingGeneralFunction 'DiGi\.GIS\.Enums\.BuildingGeneralFunction')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.GIS.Classes.Building2D.BuildingPhase'></a>

## Building2D\.BuildingPhase Property

Gets the current phase of the building \(e\.g\., occupied, unoccupied, under construction, destroyed\)

```csharp
public System.Nullable<DiGi.GIS.Enums.BuildingPhase> BuildingPhase { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[BuildingPhase](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingPhase 'DiGi\.GIS\.Enums\.BuildingPhase')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.GIS.Classes.Building2D.BuildingSpecificFunctions'></a>

## Building2D\.BuildingSpecificFunctions Property

Gets the set of specific functions for this building \(e\.g\., single\_family\_building, hospital, school\)

```csharp
public System.Collections.Generic.HashSet<DiGi.GIS.Enums.BuildingSpecificFunction> BuildingSpecificFunctions { get; }
```

#### Property Value
[System\.Collections\.Generic\.HashSet&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[BuildingSpecificFunction](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingSpecificFunction 'DiGi\.GIS\.Enums\.BuildingSpecificFunction')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')

<a name='DiGi.GIS.Classes.Building2D.GeometrySource'></a>

## Building2D\.GeometrySource Property

Gets where the footprint geometry of the building came from; [Undefined](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingGeometrySource.Undefined 'DiGi\.GIS\.Enums\.BuildingGeometrySource\.Undefined') when it is not recorded

```csharp
public DiGi.GIS.Enums.BuildingGeometrySource GeometrySource { get; }
```

#### Property Value
[BuildingGeometrySource](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingGeometrySource 'DiGi\.GIS\.Enums\.BuildingGeometrySource')

<a name='DiGi.GIS.Classes.Building2D.Storeys'></a>

## Building2D\.Storeys Property

Gets the number of storeys in the building

```csharp
public ushort Storeys { get; }
```

#### Property Value
[System\.UInt16](https://learn.microsoft.com/en-us/dotnet/api/system.uint16 'System\.UInt16')
### Methods

<a name='DiGi.GIS.Classes.Building2D.Clone()'></a>

## Building2D\.Clone\(\) Method

Creates a deep copy of this Building2D instance

```csharp
public override DiGi.Core.Interfaces.ISerializableObject? Clone();
```

Implements [Clone\(\)](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1.clone 'DiGi\.Core\.Interfaces\.ICloneableObject\`1\.Clone')

#### Returns
[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')  
A new Building2D instance with the same data

<a name='DiGi.GIS.Classes.Building2DConstructionDateCalculationResult'></a>

## Building2DConstructionDateCalculationResult Class

Represents the result of a construction date calculation for a 2D building\.

```csharp
public abstract class Building2DConstructionDateCalculationResult : DiGi.Core.Classes.GuidResult<DiGi.GIS.Classes.Building2D>, DiGi.GIS.Interfaces.IConstructionDateCalculationResult, DiGi.GIS.Interfaces.IGISGuidResult, DiGi.GIS.Interfaces.IGISUniqueResult, DiGi.Core.Interfaces.IUniqueResult, DiGi.Core.Interfaces.ISerializableResult, DiGi.Core.Interfaces.IResult, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IUniqueObject, DiGi.GIS.Interfaces.IGISUniqueObject, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.UniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueobject 'DiGi\.Core\.Classes\.UniqueObject') → [DiGi\.Core\.Classes\.GuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject 'DiGi\.Core\.Classes\.GuidObject') → [DiGi\.Core\.Classes\.GuidResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidresult 'DiGi\.Core\.Classes\.GuidResult') → [DiGi\.Core\.Classes\.GuidResult&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidresult-1 'DiGi\.Core\.Classes\.GuidResult\`1')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidresult-1 'DiGi\.Core\.Classes\.GuidResult\`1') → Building2DConstructionDateCalculationResult

Derived  
↳ [Building2DMachineLearningConstructionDateCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DMachineLearningConstructionDateCalculationResult 'DiGi\.GIS\.Classes\.Building2DMachineLearningConstructionDateCalculationResult')  
↳ [Building2DManualConstructionDateCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DManualConstructionDateCalculationResult 'DiGi\.GIS\.Classes\.Building2DManualConstructionDateCalculationResult')

Implements [IConstructionDateCalculationResult](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IConstructionDateCalculationResult 'DiGi\.GIS\.Interfaces\.IConstructionDateCalculationResult'), [IGISGuidResult](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISGuidResult 'DiGi\.GIS\.Interfaces\.IGISGuidResult'), [IGISUniqueResult](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISUniqueResult 'DiGi\.GIS\.Interfaces\.IGISUniqueResult'), [DiGi\.Core\.Interfaces\.IUniqueResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iuniqueresult 'DiGi\.Core\.Interfaces\.IUniqueResult'), [DiGi\.Core\.Interfaces\.ISerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableresult 'DiGi\.Core\.Interfaces\.ISerializableResult'), [DiGi\.Core\.Interfaces\.IResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iresult 'DiGi\.Core\.Interfaces\.IResult'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IUniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iuniqueobject 'DiGi\.Core\.Interfaces\.IUniqueObject'), [IGISUniqueObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISUniqueObject 'DiGi\.GIS\.Interfaces\.IGISUniqueObject'), [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject')
### Constructors

<a name='DiGi.GIS.Classes.Building2DConstructionDateCalculationResult.Building2DConstructionDateCalculationResult()'></a>

## Building2DConstructionDateCalculationResult\(\) Constructor

Initializes a new instance of the [Building2DConstructionDateCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DConstructionDateCalculationResult 'DiGi\.GIS\.Classes\.Building2DConstructionDateCalculationResult') class\.

```csharp
public Building2DConstructionDateCalculationResult();
```

<a name='DiGi.GIS.Classes.Building2DConstructionDateCalculationResult.Building2DConstructionDateCalculationResult(DiGi.GIS.Classes.Building2DConstructionDateCalculationResult)'></a>

## Building2DConstructionDateCalculationResult\(Building2DConstructionDateCalculationResult\) Constructor

Initializes a new instance of the [Building2DConstructionDateCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DConstructionDateCalculationResult 'DiGi\.GIS\.Classes\.Building2DConstructionDateCalculationResult') class by copying another result instance\.

```csharp
public Building2DConstructionDateCalculationResult(DiGi.GIS.Classes.Building2DConstructionDateCalculationResult? building2DConstructionDateCalculationResult);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DConstructionDateCalculationResult.Building2DConstructionDateCalculationResult(DiGi.GIS.Classes.Building2DConstructionDateCalculationResult).building2DConstructionDateCalculationResult'></a>

`building2DConstructionDateCalculationResult` [Building2DConstructionDateCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DConstructionDateCalculationResult 'DiGi\.GIS\.Classes\.Building2DConstructionDateCalculationResult')

The source calculation result to copy from\.

<a name='DiGi.GIS.Classes.Building2DConstructionDateCalculationResult.Building2DConstructionDateCalculationResult(System.DateTime)'></a>

## Building2DConstructionDateCalculationResult\(DateTime\) Constructor

Initializes a new instance of the [Building2DConstructionDateCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DConstructionDateCalculationResult 'DiGi\.GIS\.Classes\.Building2DConstructionDateCalculationResult') class with a specified date and time\.

```csharp
public Building2DConstructionDateCalculationResult(System.DateTime dateTime);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DConstructionDateCalculationResult.Building2DConstructionDateCalculationResult(System.DateTime).dateTime'></a>

`dateTime` [System\.DateTime](https://learn.microsoft.com/en-us/dotnet/api/system.datetime 'System\.DateTime')

The construction date and time\.

<a name='DiGi.GIS.Classes.Building2DConstructionDateCalculationResult.Building2DConstructionDateCalculationResult(System.Text.Json.Nodes.JsonObject)'></a>

## Building2DConstructionDateCalculationResult\(JsonObject\) Constructor

Initializes a new instance of the [Building2DConstructionDateCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DConstructionDateCalculationResult 'DiGi\.GIS\.Classes\.Building2DConstructionDateCalculationResult') class from a JSON object\.

```csharp
public Building2DConstructionDateCalculationResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DConstructionDateCalculationResult.Building2DConstructionDateCalculationResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the result data\.
### Properties

<a name='DiGi.GIS.Classes.Building2DConstructionDateCalculationResult.DateTime'></a>

## Building2DConstructionDateCalculationResult\.DateTime Property

Gets the calculated construction date and time\.

```csharp
public System.DateTime DateTime { get; }
```

Implements [DateTime](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IConstructionDateCalculationResult.DateTime 'DiGi\.GIS\.Interfaces\.IConstructionDateCalculationResult\.DateTime')

#### Property Value
[System\.DateTime](https://learn.microsoft.com/en-us/dotnet/api/system.datetime 'System\.DateTime')

<a name='DiGi.GIS.Classes.Building2DConstructionDateCalculationResultRelation'></a>

## Building2DConstructionDateCalculationResultRelation Class

Represents a one\-to\-many directional relation between a Building2D entity and its associated Building2DConstructionDateCalculationResult entities\.

```csharp
public class Building2DConstructionDateCalculationResultRelation : DiGi.Core.Relation.Classes.OneToManyDirectionalRelation<DiGi.GIS.Classes.Building2D, DiGi.GIS.Classes.Building2DConstructionDateCalculationResult>, DiGi.GIS.Interfaces.IGISRelation, DiGi.Core.Relation.Interfaces.IRelation, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Relation\.Classes\.Relation](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation 'DiGi\.Core\.Relation\.Classes\.Relation') → [DiGi\.Core\.Relation\.Classes\.Relation&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation-2 'DiGi\.Core\.Relation\.Classes\.Relation\`2')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation-2 'DiGi\.Core\.Relation\.Classes\.Relation\`2')[Building2DConstructionDateCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DConstructionDateCalculationResult 'DiGi\.GIS\.Classes\.Building2DConstructionDateCalculationResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation-2 'DiGi\.Core\.Relation\.Classes\.Relation\`2') → [DiGi\.Core\.Relation\.Classes\.OneToManyRelation&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetomanyrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToManyRelation\`2')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetomanyrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToManyRelation\`2')[Building2DConstructionDateCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DConstructionDateCalculationResult 'DiGi\.GIS\.Classes\.Building2DConstructionDateCalculationResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetomanyrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToManyRelation\`2') → [DiGi\.Core\.Relation\.Classes\.OneToManyDirectionalRelation&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetomanydirectionalrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToManyDirectionalRelation\`2')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetomanydirectionalrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToManyDirectionalRelation\`2')[Building2DConstructionDateCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DConstructionDateCalculationResult 'DiGi\.GIS\.Classes\.Building2DConstructionDateCalculationResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetomanydirectionalrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToManyDirectionalRelation\`2') → Building2DConstructionDateCalculationResultRelation

Implements [IGISRelation](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISRelation 'DiGi\.GIS\.Interfaces\.IGISRelation'), [DiGi\.Core\.Relation\.Interfaces\.IRelation](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.interfaces.irelation 'DiGi\.Core\.Relation\.Interfaces\.IRelation'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.GIS.Classes.Building2DConstructionDateCalculationResultRelation.Building2DConstructionDateCalculationResultRelation(DiGi.GIS.Classes.Building2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2DConstructionDateCalculationResult_)'></a>

## Building2DConstructionDateCalculationResultRelation\(Building2D, IEnumerable\<Building2DConstructionDateCalculationResult\>\) Constructor

Initializes a new instance of the [Building2DConstructionDateCalculationResultRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DConstructionDateCalculationResultRelation 'DiGi\.GIS\.Classes\.Building2DConstructionDateCalculationResultRelation') class with a specific building and a collection of calculation results\.

```csharp
public Building2DConstructionDateCalculationResultRelation(DiGi.GIS.Classes.Building2D building2D, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.Building2DConstructionDateCalculationResult> constructionDateCalculationResults);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DConstructionDateCalculationResultRelation.Building2DConstructionDateCalculationResultRelation(DiGi.GIS.Classes.Building2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2DConstructionDateCalculationResult_).building2D'></a>

`building2D` [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

The parent Building2D entity\.

<a name='DiGi.GIS.Classes.Building2DConstructionDateCalculationResultRelation.Building2DConstructionDateCalculationResultRelation(DiGi.GIS.Classes.Building2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2DConstructionDateCalculationResult_).constructionDateCalculationResults'></a>

`constructionDateCalculationResults` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[Building2DConstructionDateCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DConstructionDateCalculationResult 'DiGi\.GIS\.Classes\.Building2DConstructionDateCalculationResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The collection of associated construction date calculation results\.

<a name='DiGi.GIS.Classes.Building2DConstructionDateCalculationResultRelation.Building2DConstructionDateCalculationResultRelation(DiGi.GIS.Classes.Building2DConstructionDateCalculationResultRelation)'></a>

## Building2DConstructionDateCalculationResultRelation\(Building2DConstructionDateCalculationResultRelation\) Constructor

Initializes a new instance of the [Building2DConstructionDateCalculationResultRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DConstructionDateCalculationResultRelation 'DiGi\.GIS\.Classes\.Building2DConstructionDateCalculationResultRelation') class by copying another instance\.

```csharp
public Building2DConstructionDateCalculationResultRelation(DiGi.GIS.Classes.Building2DConstructionDateCalculationResultRelation building2DConstructionDateCalculationResultRelation);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DConstructionDateCalculationResultRelation.Building2DConstructionDateCalculationResultRelation(DiGi.GIS.Classes.Building2DConstructionDateCalculationResultRelation).building2DConstructionDateCalculationResultRelation'></a>

`building2DConstructionDateCalculationResultRelation` [Building2DConstructionDateCalculationResultRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DConstructionDateCalculationResultRelation 'DiGi\.GIS\.Classes\.Building2DConstructionDateCalculationResultRelation')

The existing relation instance to copy from\.

<a name='DiGi.GIS.Classes.Building2DConstructionDateCalculationResultRelation.Building2DConstructionDateCalculationResultRelation(System.Text.Json.Nodes.JsonObject)'></a>

## Building2DConstructionDateCalculationResultRelation\(JsonObject\) Constructor

Initializes a new instance of the [Building2DConstructionDateCalculationResultRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DConstructionDateCalculationResultRelation 'DiGi\.GIS\.Classes\.Building2DConstructionDateCalculationResultRelation') class from a JSON object\.

```csharp
public Building2DConstructionDateCalculationResultRelation(System.Text.Json.Nodes.JsonObject jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DConstructionDateCalculationResultRelation.Building2DConstructionDateCalculationResultRelation(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing relation data\.

<a name='DiGi.GIS.Classes.Building2DExternalReferenceGuidResult'></a>

## Building2DExternalReferenceGuidResult Class

Represents a result object containing the GUID for an external reference of a 2D building\.

```csharp
public abstract class Building2DExternalReferenceGuidResult : DiGi.Core.Classes.ExternalReferenceGuidResult<DiGi.GIS.Classes.Building2D, DiGi.Core.Classes.InstanceRelatedExternalReference>, DiGi.GIS.Interfaces.IGISGuidResult, DiGi.GIS.Interfaces.IGISUniqueResult, DiGi.Core.Interfaces.IUniqueResult, DiGi.Core.Interfaces.ISerializableResult, DiGi.Core.Interfaces.IResult, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IUniqueObject, DiGi.GIS.Interfaces.IGISUniqueObject, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.UniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueobject 'DiGi\.Core\.Classes\.UniqueObject') → [DiGi\.Core\.Classes\.GuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject 'DiGi\.Core\.Classes\.GuidObject') → [DiGi\.Core\.Classes\.GuidResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidresult 'DiGi\.Core\.Classes\.GuidResult') → [DiGi\.Core\.Classes\.GuidResult&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidresult-1 'DiGi\.Core\.Classes\.GuidResult\`1')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidresult-1 'DiGi\.Core\.Classes\.GuidResult\`1') → [DiGi\.Core\.Classes\.ExternalReferenceGuidResult&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.externalreferenceguidresult-2 'DiGi\.Core\.Classes\.ExternalReferenceGuidResult\`2')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.externalreferenceguidresult-2 'DiGi\.Core\.Classes\.ExternalReferenceGuidResult\`2')[DiGi\.Core\.Classes\.InstanceRelatedExternalReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.instancerelatedexternalreference 'DiGi\.Core\.Classes\.InstanceRelatedExternalReference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.externalreferenceguidresult-2 'DiGi\.Core\.Classes\.ExternalReferenceGuidResult\`2') → Building2DExternalReferenceGuidResult

Implements [IGISGuidResult](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISGuidResult 'DiGi\.GIS\.Interfaces\.IGISGuidResult'), [IGISUniqueResult](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISUniqueResult 'DiGi\.GIS\.Interfaces\.IGISUniqueResult'), [DiGi\.Core\.Interfaces\.IUniqueResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iuniqueresult 'DiGi\.Core\.Interfaces\.IUniqueResult'), [DiGi\.Core\.Interfaces\.ISerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableresult 'DiGi\.Core\.Interfaces\.ISerializableResult'), [DiGi\.Core\.Interfaces\.IResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iresult 'DiGi\.Core\.Interfaces\.IResult'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IUniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iuniqueobject 'DiGi\.Core\.Interfaces\.IUniqueObject'), [IGISUniqueObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISUniqueObject 'DiGi\.GIS\.Interfaces\.IGISUniqueObject'), [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject')
### Constructors

<a name='DiGi.GIS.Classes.Building2DExternalReferenceGuidResult.Building2DExternalReferenceGuidResult(DiGi.Core.Classes.InstanceRelatedExternalReference)'></a>

## Building2DExternalReferenceGuidResult\(InstanceRelatedExternalReference\) Constructor

Initializes a new instance of the [Building2DExternalReferenceGuidResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DExternalReferenceGuidResult 'DiGi\.GIS\.Classes\.Building2DExternalReferenceGuidResult') class using the specified external reference\.

```csharp
public Building2DExternalReferenceGuidResult(DiGi.Core.Classes.InstanceRelatedExternalReference reference);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DExternalReferenceGuidResult.Building2DExternalReferenceGuidResult(DiGi.Core.Classes.InstanceRelatedExternalReference).reference'></a>

`reference` [DiGi\.Core\.Classes\.InstanceRelatedExternalReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.instancerelatedexternalreference 'DiGi\.Core\.Classes\.InstanceRelatedExternalReference')

The external reference used to initialize the result\.

<a name='DiGi.GIS.Classes.Building2DExternalReferenceGuidResult.Building2DExternalReferenceGuidResult(DiGi.GIS.Classes.Building2DExternalReferenceGuidResult)'></a>

## Building2DExternalReferenceGuidResult\(Building2DExternalReferenceGuidResult\) Constructor

Initializes a new instance of the [Building2DExternalReferenceGuidResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DExternalReferenceGuidResult 'DiGi\.GIS\.Classes\.Building2DExternalReferenceGuidResult') class by copying another instance\.

```csharp
public Building2DExternalReferenceGuidResult(DiGi.GIS.Classes.Building2DExternalReferenceGuidResult building2DExternalReferenceGuidResult);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DExternalReferenceGuidResult.Building2DExternalReferenceGuidResult(DiGi.GIS.Classes.Building2DExternalReferenceGuidResult).building2DExternalReferenceGuidResult'></a>

`building2DExternalReferenceGuidResult` [Building2DExternalReferenceGuidResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DExternalReferenceGuidResult 'DiGi\.GIS\.Classes\.Building2DExternalReferenceGuidResult')

The source result instance to copy from\.

<a name='DiGi.GIS.Classes.Building2DExternalReferenceGuidResult.Building2DExternalReferenceGuidResult(System.Text.Json.Nodes.JsonObject)'></a>

## Building2DExternalReferenceGuidResult\(JsonObject\) Constructor

Initializes a new instance of the [Building2DExternalReferenceGuidResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DExternalReferenceGuidResult 'DiGi\.GIS\.Classes\.Building2DExternalReferenceGuidResult') class from the specified JSON object\.

```csharp
public Building2DExternalReferenceGuidResult(System.Text.Json.Nodes.JsonObject jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DExternalReferenceGuidResult.Building2DExternalReferenceGuidResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the result data\.

<a name='DiGi.GIS.Classes.Building2DExternalReferenceUniqueResultRelation'></a>

## Building2DExternalReferenceUniqueResultRelation Class

Represents a one\-to\-many bidirectional relation between a Building2D entity and its unique external reference results\.

```csharp
public class Building2DExternalReferenceUniqueResultRelation : DiGi.Core.Relation.Classes.OneToManyBidirectionalRelation<DiGi.GIS.Classes.Building2D, DiGi.GIS.Classes.Building2DExternalReferenceGuidResult>, DiGi.GIS.Interfaces.IGISRelation, DiGi.Core.Relation.Interfaces.IRelation, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Relation\.Classes\.Relation](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation 'DiGi\.Core\.Relation\.Classes\.Relation') → [DiGi\.Core\.Relation\.Classes\.Relation&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation-2 'DiGi\.Core\.Relation\.Classes\.Relation\`2')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation-2 'DiGi\.Core\.Relation\.Classes\.Relation\`2')[Building2DExternalReferenceGuidResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DExternalReferenceGuidResult 'DiGi\.GIS\.Classes\.Building2DExternalReferenceGuidResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation-2 'DiGi\.Core\.Relation\.Classes\.Relation\`2') → [DiGi\.Core\.Relation\.Classes\.OneToManyRelation&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetomanyrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToManyRelation\`2')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetomanyrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToManyRelation\`2')[Building2DExternalReferenceGuidResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DExternalReferenceGuidResult 'DiGi\.GIS\.Classes\.Building2DExternalReferenceGuidResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetomanyrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToManyRelation\`2') → [DiGi\.Core\.Relation\.Classes\.OneToManyBidirectionalRelation&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetomanybidirectionalrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToManyBidirectionalRelation\`2')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetomanybidirectionalrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToManyBidirectionalRelation\`2')[Building2DExternalReferenceGuidResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DExternalReferenceGuidResult 'DiGi\.GIS\.Classes\.Building2DExternalReferenceGuidResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetomanybidirectionalrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToManyBidirectionalRelation\`2') → Building2DExternalReferenceUniqueResultRelation

Implements [IGISRelation](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISRelation 'DiGi\.GIS\.Interfaces\.IGISRelation'), [DiGi\.Core\.Relation\.Interfaces\.IRelation](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.interfaces.irelation 'DiGi\.Core\.Relation\.Interfaces\.IRelation'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.GIS.Classes.Building2DExternalReferenceUniqueResultRelation.Building2DExternalReferenceUniqueResultRelation(DiGi.GIS.Classes.Building2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2DExternalReferenceGuidResult_)'></a>

## Building2DExternalReferenceUniqueResultRelation\(Building2D, IEnumerable\<Building2DExternalReferenceGuidResult\>\) Constructor

Initializes a new instance of the [Building2DExternalReferenceUniqueResultRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DExternalReferenceUniqueResultRelation 'DiGi\.GIS\.Classes\.Building2DExternalReferenceUniqueResultRelation') class\.

```csharp
public Building2DExternalReferenceUniqueResultRelation(DiGi.GIS.Classes.Building2D building2D, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.Building2DExternalReferenceGuidResult> building2DExternalReferenceUniqueResults);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DExternalReferenceUniqueResultRelation.Building2DExternalReferenceUniqueResultRelation(DiGi.GIS.Classes.Building2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2DExternalReferenceGuidResult_).building2D'></a>

`building2D` [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

The building entity associated with this relation\.

<a name='DiGi.GIS.Classes.Building2DExternalReferenceUniqueResultRelation.Building2DExternalReferenceUniqueResultRelation(DiGi.GIS.Classes.Building2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2DExternalReferenceGuidResult_).building2DExternalReferenceUniqueResults'></a>

`building2DExternalReferenceUniqueResults` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[Building2DExternalReferenceGuidResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DExternalReferenceGuidResult 'DiGi\.GIS\.Classes\.Building2DExternalReferenceGuidResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The collection of unique external reference results associated with the building\.

<a name='DiGi.GIS.Classes.Building2DExternalReferenceUniqueResultRelation.Building2DExternalReferenceUniqueResultRelation(DiGi.GIS.Classes.Building2DExternalReferenceUniqueResultRelation)'></a>

## Building2DExternalReferenceUniqueResultRelation\(Building2DExternalReferenceUniqueResultRelation\) Constructor

Initializes a new instance of the [Building2DExternalReferenceUniqueResultRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DExternalReferenceUniqueResultRelation 'DiGi\.GIS\.Classes\.Building2DExternalReferenceUniqueResultRelation') class by copying an existing relation\.

```csharp
public Building2DExternalReferenceUniqueResultRelation(DiGi.GIS.Classes.Building2DExternalReferenceUniqueResultRelation ortoDatasCalculationResultRelation);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DExternalReferenceUniqueResultRelation.Building2DExternalReferenceUniqueResultRelation(DiGi.GIS.Classes.Building2DExternalReferenceUniqueResultRelation).ortoDatasCalculationResultRelation'></a>

`ortoDatasCalculationResultRelation` [Building2DExternalReferenceUniqueResultRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DExternalReferenceUniqueResultRelation 'DiGi\.GIS\.Classes\.Building2DExternalReferenceUniqueResultRelation')

The source relation to copy from\.

<a name='DiGi.GIS.Classes.Building2DExternalReferenceUniqueResultRelation.Building2DExternalReferenceUniqueResultRelation(System.Text.Json.Nodes.JsonObject)'></a>

## Building2DExternalReferenceUniqueResultRelation\(JsonObject\) Constructor

Initializes a new instance of the [Building2DExternalReferenceUniqueResultRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DExternalReferenceUniqueResultRelation 'DiGi\.GIS\.Classes\.Building2DExternalReferenceUniqueResultRelation') class from a JSON object\.

```csharp
public Building2DExternalReferenceUniqueResultRelation(System.Text.Json.Nodes.JsonObject jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DExternalReferenceUniqueResultRelation.Building2DExternalReferenceUniqueResultRelation(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the relation data\.

<a name='DiGi.GIS.Classes.Building2DGeometryCalculationResult'></a>

## Building2DGeometryCalculationResult Class

Represents the result of geometry calculations for a 2D building\.

```csharp
public class Building2DGeometryCalculationResult : DiGi.Core.Classes.GuidResult<DiGi.GIS.Classes.Building2D>, DiGi.GIS.Interfaces.IGISGuidResult, DiGi.GIS.Interfaces.IGISUniqueResult, DiGi.Core.Interfaces.IUniqueResult, DiGi.Core.Interfaces.ISerializableResult, DiGi.Core.Interfaces.IResult, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IUniqueObject, DiGi.GIS.Interfaces.IGISUniqueObject, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.UniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueobject 'DiGi\.Core\.Classes\.UniqueObject') → [DiGi\.Core\.Classes\.GuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject 'DiGi\.Core\.Classes\.GuidObject') → [DiGi\.Core\.Classes\.GuidResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidresult 'DiGi\.Core\.Classes\.GuidResult') → [DiGi\.Core\.Classes\.GuidResult&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidresult-1 'DiGi\.Core\.Classes\.GuidResult\`1')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidresult-1 'DiGi\.Core\.Classes\.GuidResult\`1') → Building2DGeometryCalculationResult

Implements [IGISGuidResult](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISGuidResult 'DiGi\.GIS\.Interfaces\.IGISGuidResult'), [IGISUniqueResult](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISUniqueResult 'DiGi\.GIS\.Interfaces\.IGISUniqueResult'), [DiGi\.Core\.Interfaces\.IUniqueResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iuniqueresult 'DiGi\.Core\.Interfaces\.IUniqueResult'), [DiGi\.Core\.Interfaces\.ISerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableresult 'DiGi\.Core\.Interfaces\.ISerializableResult'), [DiGi\.Core\.Interfaces\.IResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iresult 'DiGi\.Core\.Interfaces\.IResult'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IUniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iuniqueobject 'DiGi\.Core\.Interfaces\.IUniqueObject'), [IGISUniqueObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISUniqueObject 'DiGi\.GIS\.Interfaces\.IGISUniqueObject'), [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject')
### Constructors

<a name='DiGi.GIS.Classes.Building2DGeometryCalculationResult.Building2DGeometryCalculationResult(DiGi.Geometry.Planar.Classes.BoundingBox2D,DiGi.Geometry.Planar.Classes.Rectangle2D,DiGi.Geometry.Planar.Classes.Point2D,DiGi.Geometry.Planar.Classes.Point2D,double,double,double,double,double,double)'></a>

## Building2DGeometryCalculationResult\(BoundingBox2D, Rectangle2D, Point2D, Point2D, double, double, double, double, double, double\) Constructor

Initializes a new instance of the Building2DGeometryCalculationResult class\.

```csharp
public Building2DGeometryCalculationResult(DiGi.Geometry.Planar.Classes.BoundingBox2D? boundingBox, DiGi.Geometry.Planar.Classes.Rectangle2D? rectangle, DiGi.Geometry.Planar.Classes.Point2D? centroid, DiGi.Geometry.Planar.Classes.Point2D? internalPoint, double thinnessRatio, double rectangularity, double area, double perimeter, double rectangularThinnessRatio, double isoperimetricRatio);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DGeometryCalculationResult.Building2DGeometryCalculationResult(DiGi.Geometry.Planar.Classes.BoundingBox2D,DiGi.Geometry.Planar.Classes.Rectangle2D,DiGi.Geometry.Planar.Classes.Point2D,DiGi.Geometry.Planar.Classes.Point2D,double,double,double,double,double,double).boundingBox'></a>

`boundingBox` [DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')

The bounding box of the building\.

<a name='DiGi.GIS.Classes.Building2DGeometryCalculationResult.Building2DGeometryCalculationResult(DiGi.Geometry.Planar.Classes.BoundingBox2D,DiGi.Geometry.Planar.Classes.Rectangle2D,DiGi.Geometry.Planar.Classes.Point2D,DiGi.Geometry.Planar.Classes.Point2D,double,double,double,double,double,double).rectangle'></a>

`rectangle` [DiGi\.Geometry\.Planar\.Classes\.Rectangle2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.rectangle2d 'DiGi\.Geometry\.Planar\.Classes\.Rectangle2D')

The rectangle representation of the building\.

<a name='DiGi.GIS.Classes.Building2DGeometryCalculationResult.Building2DGeometryCalculationResult(DiGi.Geometry.Planar.Classes.BoundingBox2D,DiGi.Geometry.Planar.Classes.Rectangle2D,DiGi.Geometry.Planar.Classes.Point2D,DiGi.Geometry.Planar.Classes.Point2D,double,double,double,double,double,double).centroid'></a>

`centroid` [DiGi\.Geometry\.Planar\.Classes\.Point2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.point2d 'DiGi\.Geometry\.Planar\.Classes\.Point2D')

The centroid point of the building\.

<a name='DiGi.GIS.Classes.Building2DGeometryCalculationResult.Building2DGeometryCalculationResult(DiGi.Geometry.Planar.Classes.BoundingBox2D,DiGi.Geometry.Planar.Classes.Rectangle2D,DiGi.Geometry.Planar.Classes.Point2D,DiGi.Geometry.Planar.Classes.Point2D,double,double,double,double,double,double).internalPoint'></a>

`internalPoint` [DiGi\.Geometry\.Planar\.Classes\.Point2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.point2d 'DiGi\.Geometry\.Planar\.Classes\.Point2D')

The internal point within the building\.

<a name='DiGi.GIS.Classes.Building2DGeometryCalculationResult.Building2DGeometryCalculationResult(DiGi.Geometry.Planar.Classes.BoundingBox2D,DiGi.Geometry.Planar.Classes.Rectangle2D,DiGi.Geometry.Planar.Classes.Point2D,DiGi.Geometry.Planar.Classes.Point2D,double,double,double,double,double,double).thinnessRatio'></a>

`thinnessRatio` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The thinness ratio of the building\.

<a name='DiGi.GIS.Classes.Building2DGeometryCalculationResult.Building2DGeometryCalculationResult(DiGi.Geometry.Planar.Classes.BoundingBox2D,DiGi.Geometry.Planar.Classes.Rectangle2D,DiGi.Geometry.Planar.Classes.Point2D,DiGi.Geometry.Planar.Classes.Point2D,double,double,double,double,double,double).rectangularity'></a>

`rectangularity` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The rectangularity measure of the building\.

<a name='DiGi.GIS.Classes.Building2DGeometryCalculationResult.Building2DGeometryCalculationResult(DiGi.Geometry.Planar.Classes.BoundingBox2D,DiGi.Geometry.Planar.Classes.Rectangle2D,DiGi.Geometry.Planar.Classes.Point2D,DiGi.Geometry.Planar.Classes.Point2D,double,double,double,double,double,double).area'></a>

`area` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The area of the building\.

<a name='DiGi.GIS.Classes.Building2DGeometryCalculationResult.Building2DGeometryCalculationResult(DiGi.Geometry.Planar.Classes.BoundingBox2D,DiGi.Geometry.Planar.Classes.Rectangle2D,DiGi.Geometry.Planar.Classes.Point2D,DiGi.Geometry.Planar.Classes.Point2D,double,double,double,double,double,double).perimeter'></a>

`perimeter` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The perimeter of the building\.

<a name='DiGi.GIS.Classes.Building2DGeometryCalculationResult.Building2DGeometryCalculationResult(DiGi.Geometry.Planar.Classes.BoundingBox2D,DiGi.Geometry.Planar.Classes.Rectangle2D,DiGi.Geometry.Planar.Classes.Point2D,DiGi.Geometry.Planar.Classes.Point2D,double,double,double,double,double,double).rectangularThinnessRatio'></a>

`rectangularThinnessRatio` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The rectangular thinness ratio of the building\.

<a name='DiGi.GIS.Classes.Building2DGeometryCalculationResult.Building2DGeometryCalculationResult(DiGi.Geometry.Planar.Classes.BoundingBox2D,DiGi.Geometry.Planar.Classes.Rectangle2D,DiGi.Geometry.Planar.Classes.Point2D,DiGi.Geometry.Planar.Classes.Point2D,double,double,double,double,double,double).isoperimetricRatio'></a>

`isoperimetricRatio` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The isoperimetric ratio of the building\.

<a name='DiGi.GIS.Classes.Building2DGeometryCalculationResult.Building2DGeometryCalculationResult(DiGi.GIS.Classes.Building2DGeometryCalculationResult)'></a>

## Building2DGeometryCalculationResult\(Building2DGeometryCalculationResult\) Constructor

Initializes a new instance of the Building2DGeometryCalculationResult class as a copy\.

```csharp
public Building2DGeometryCalculationResult(DiGi.GIS.Classes.Building2DGeometryCalculationResult? building2DGeometryCalculationResult);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DGeometryCalculationResult.Building2DGeometryCalculationResult(DiGi.GIS.Classes.Building2DGeometryCalculationResult).building2DGeometryCalculationResult'></a>

`building2DGeometryCalculationResult` [Building2DGeometryCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DGeometryCalculationResult 'DiGi\.GIS\.Classes\.Building2DGeometryCalculationResult')

The source result object to copy from\.

<a name='DiGi.GIS.Classes.Building2DGeometryCalculationResult.Building2DGeometryCalculationResult(System.Text.Json.Nodes.JsonObject)'></a>

## Building2DGeometryCalculationResult\(JsonObject\) Constructor

Initializes a new instance of the Building2DGeometryCalculationResult class from a JSON object\.

```csharp
public Building2DGeometryCalculationResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DGeometryCalculationResult.Building2DGeometryCalculationResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the calculation result data\.
### Properties

<a name='DiGi.GIS.Classes.Building2DGeometryCalculationResult.Area'></a>

## Building2DGeometryCalculationResult\.Area Property

Gets the area of the building\.

```csharp
public double Area { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.Classes.Building2DGeometryCalculationResult.BoundingBox'></a>

## Building2DGeometryCalculationResult\.BoundingBox Property

Gets the bounding box of the building\.

```csharp
public DiGi.Geometry.Planar.Classes.BoundingBox2D? BoundingBox { get; }
```

#### Property Value
[DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')

<a name='DiGi.GIS.Classes.Building2DGeometryCalculationResult.Centroid'></a>

## Building2DGeometryCalculationResult\.Centroid Property

Gets the centroid point of the building\.

```csharp
public DiGi.Geometry.Planar.Classes.Point2D? Centroid { get; }
```

#### Property Value
[DiGi\.Geometry\.Planar\.Classes\.Point2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.point2d 'DiGi\.Geometry\.Planar\.Classes\.Point2D')

<a name='DiGi.GIS.Classes.Building2DGeometryCalculationResult.InternalPoint'></a>

## Building2DGeometryCalculationResult\.InternalPoint Property

Gets the internal point within the building\.

```csharp
public DiGi.Geometry.Planar.Classes.Point2D? InternalPoint { get; }
```

#### Property Value
[DiGi\.Geometry\.Planar\.Classes\.Point2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.point2d 'DiGi\.Geometry\.Planar\.Classes\.Point2D')

<a name='DiGi.GIS.Classes.Building2DGeometryCalculationResult.IsoperimetricRatio'></a>

## Building2DGeometryCalculationResult\.IsoperimetricRatio Property

Gets the isoperimetric ratio of the building\.

```csharp
public double IsoperimetricRatio { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.Classes.Building2DGeometryCalculationResult.Perimeter'></a>

## Building2DGeometryCalculationResult\.Perimeter Property

Gets the perimeter of the building\.

```csharp
public double Perimeter { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.Classes.Building2DGeometryCalculationResult.Rectangle2D'></a>

## Building2DGeometryCalculationResult\.Rectangle2D Property

Gets the rectangle representation of the building\.

```csharp
public DiGi.Geometry.Planar.Classes.Rectangle2D? Rectangle2D { get; }
```

#### Property Value
[DiGi\.Geometry\.Planar\.Classes\.Rectangle2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.rectangle2d 'DiGi\.Geometry\.Planar\.Classes\.Rectangle2D')

<a name='DiGi.GIS.Classes.Building2DGeometryCalculationResult.Rectangularity'></a>

## Building2DGeometryCalculationResult\.Rectangularity Property

Gets the rectangularity measure of the building\.

```csharp
public double Rectangularity { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.Classes.Building2DGeometryCalculationResult.RectangularThinnessRatio'></a>

## Building2DGeometryCalculationResult\.RectangularThinnessRatio Property

Gets the rectangular thinness ratio of the building\.

```csharp
public double RectangularThinnessRatio { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.Classes.Building2DGeometryCalculationResult.ThinnessRatio'></a>

## Building2DGeometryCalculationResult\.ThinnessRatio Property

Gets the thinness ratio of the building\.

```csharp
public double ThinnessRatio { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.Classes.Building2DGeometryCalculationResultRelation'></a>

## Building2DGeometryCalculationResultRelation Class

Represents a one\-to\-one directional relation between a Building2D entity and its associated Building2DGeometryCalculationResult\.

```csharp
public class Building2DGeometryCalculationResultRelation : DiGi.Core.Relation.Classes.OneToOneDirectionalRelation<DiGi.GIS.Classes.Building2D, DiGi.GIS.Classes.Building2DGeometryCalculationResult>, DiGi.GIS.Interfaces.IGISRelation, DiGi.Core.Relation.Interfaces.IRelation, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Relation\.Classes\.Relation](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation 'DiGi\.Core\.Relation\.Classes\.Relation') → [DiGi\.Core\.Relation\.Classes\.Relation&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation-2 'DiGi\.Core\.Relation\.Classes\.Relation\`2')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation-2 'DiGi\.Core\.Relation\.Classes\.Relation\`2')[Building2DGeometryCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DGeometryCalculationResult 'DiGi\.GIS\.Classes\.Building2DGeometryCalculationResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation-2 'DiGi\.Core\.Relation\.Classes\.Relation\`2') → [DiGi\.Core\.Relation\.Classes\.OneToOneRelation&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetoonerelation-2 'DiGi\.Core\.Relation\.Classes\.OneToOneRelation\`2')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetoonerelation-2 'DiGi\.Core\.Relation\.Classes\.OneToOneRelation\`2')[Building2DGeometryCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DGeometryCalculationResult 'DiGi\.GIS\.Classes\.Building2DGeometryCalculationResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetoonerelation-2 'DiGi\.Core\.Relation\.Classes\.OneToOneRelation\`2') → [DiGi\.Core\.Relation\.Classes\.OneToOneDirectionalRelation&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetoonedirectionalrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToOneDirectionalRelation\`2')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetoonedirectionalrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToOneDirectionalRelation\`2')[Building2DGeometryCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DGeometryCalculationResult 'DiGi\.GIS\.Classes\.Building2DGeometryCalculationResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetoonedirectionalrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToOneDirectionalRelation\`2') → Building2DGeometryCalculationResultRelation

Implements [IGISRelation](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISRelation 'DiGi\.GIS\.Interfaces\.IGISRelation'), [DiGi\.Core\.Relation\.Interfaces\.IRelation](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.interfaces.irelation 'DiGi\.Core\.Relation\.Interfaces\.IRelation'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.GIS.Classes.Building2DGeometryCalculationResultRelation.Building2DGeometryCalculationResultRelation(DiGi.GIS.Classes.Building2D,DiGi.GIS.Classes.Building2DGeometryCalculationResult)'></a>

## Building2DGeometryCalculationResultRelation\(Building2D, Building2DGeometryCalculationResult\) Constructor

Initializes a new instance of the [Building2DGeometryCalculationResultRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DGeometryCalculationResultRelation 'DiGi\.GIS\.Classes\.Building2DGeometryCalculationResultRelation') class with the specified building and geometry calculation result\.

```csharp
public Building2DGeometryCalculationResultRelation(DiGi.GIS.Classes.Building2D building2D, DiGi.GIS.Classes.Building2DGeometryCalculationResult building2DGeometryCalculationResult);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DGeometryCalculationResultRelation.Building2DGeometryCalculationResultRelation(DiGi.GIS.Classes.Building2D,DiGi.GIS.Classes.Building2DGeometryCalculationResult).building2D'></a>

`building2D` [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

The source Building2D entity\.

<a name='DiGi.GIS.Classes.Building2DGeometryCalculationResultRelation.Building2DGeometryCalculationResultRelation(DiGi.GIS.Classes.Building2D,DiGi.GIS.Classes.Building2DGeometryCalculationResult).building2DGeometryCalculationResult'></a>

`building2DGeometryCalculationResult` [Building2DGeometryCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DGeometryCalculationResult 'DiGi\.GIS\.Classes\.Building2DGeometryCalculationResult')

The target Building2DGeometryCalculationResult entity\.

<a name='DiGi.GIS.Classes.Building2DGeometryCalculationResultRelation.Building2DGeometryCalculationResultRelation(DiGi.GIS.Classes.Building2DGeometryCalculationResultRelation)'></a>

## Building2DGeometryCalculationResultRelation\(Building2DGeometryCalculationResultRelation\) Constructor

Initializes a new instance of the [Building2DGeometryCalculationResultRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DGeometryCalculationResultRelation 'DiGi\.GIS\.Classes\.Building2DGeometryCalculationResultRelation') class by copying an existing relation\.

```csharp
public Building2DGeometryCalculationResultRelation(DiGi.GIS.Classes.Building2DGeometryCalculationResultRelation building2DGeometryCalculationResultRelation);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DGeometryCalculationResultRelation.Building2DGeometryCalculationResultRelation(DiGi.GIS.Classes.Building2DGeometryCalculationResultRelation).building2DGeometryCalculationResultRelation'></a>

`building2DGeometryCalculationResultRelation` [Building2DGeometryCalculationResultRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DGeometryCalculationResultRelation 'DiGi\.GIS\.Classes\.Building2DGeometryCalculationResultRelation')

The source relation to copy from\.

<a name='DiGi.GIS.Classes.Building2DGeometryCalculationResultRelation.Building2DGeometryCalculationResultRelation(System.Text.Json.Nodes.JsonObject)'></a>

## Building2DGeometryCalculationResultRelation\(JsonObject\) Constructor

Initializes a new instance of the [Building2DGeometryCalculationResultRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DGeometryCalculationResultRelation 'DiGi\.GIS\.Classes\.Building2DGeometryCalculationResultRelation') class from a JSON object\.

```csharp
public Building2DGeometryCalculationResultRelation(System.Text.Json.Nodes.JsonObject jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DGeometryCalculationResultRelation.Building2DGeometryCalculationResultRelation(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the relation data\.

<a name='DiGi.GIS.Classes.Building2DMachineLearningConstructionDateCalculationResult'></a>

## Building2DMachineLearningConstructionDateCalculationResult Class

Represents the result of a construction date calculation for a 2D building using machine learning\.

```csharp
public class Building2DMachineLearningConstructionDateCalculationResult : DiGi.GIS.Classes.Building2DConstructionDateCalculationResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.UniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueobject 'DiGi\.Core\.Classes\.UniqueObject') → [DiGi\.Core\.Classes\.GuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject 'DiGi\.Core\.Classes\.GuidObject') → [DiGi\.Core\.Classes\.GuidResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidresult 'DiGi\.Core\.Classes\.GuidResult') → [DiGi\.Core\.Classes\.GuidResult&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidresult-1 'DiGi\.Core\.Classes\.GuidResult\`1')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidresult-1 'DiGi\.Core\.Classes\.GuidResult\`1') → [Building2DConstructionDateCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DConstructionDateCalculationResult 'DiGi\.GIS\.Classes\.Building2DConstructionDateCalculationResult') → Building2DMachineLearningConstructionDateCalculationResult
### Constructors

<a name='DiGi.GIS.Classes.Building2DMachineLearningConstructionDateCalculationResult.Building2DMachineLearningConstructionDateCalculationResult()'></a>

## Building2DMachineLearningConstructionDateCalculationResult\(\) Constructor

Initializes a new instance of the [Building2DMachineLearningConstructionDateCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DMachineLearningConstructionDateCalculationResult 'DiGi\.GIS\.Classes\.Building2DMachineLearningConstructionDateCalculationResult') class\.

```csharp
public Building2DMachineLearningConstructionDateCalculationResult();
```

<a name='DiGi.GIS.Classes.Building2DMachineLearningConstructionDateCalculationResult.Building2DMachineLearningConstructionDateCalculationResult(DiGi.GIS.Classes.Building2DMachineLearningConstructionDateCalculationResult)'></a>

## Building2DMachineLearningConstructionDateCalculationResult\(Building2DMachineLearningConstructionDateCalculationResult\) Constructor

Initializes a new instance of the [Building2DMachineLearningConstructionDateCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DMachineLearningConstructionDateCalculationResult 'DiGi\.GIS\.Classes\.Building2DMachineLearningConstructionDateCalculationResult') class by copying another instance\.

```csharp
public Building2DMachineLearningConstructionDateCalculationResult(DiGi.GIS.Classes.Building2DMachineLearningConstructionDateCalculationResult building2DMachineLearningConstructionDateCalculationResult);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DMachineLearningConstructionDateCalculationResult.Building2DMachineLearningConstructionDateCalculationResult(DiGi.GIS.Classes.Building2DMachineLearningConstructionDateCalculationResult).building2DMachineLearningConstructionDateCalculationResult'></a>

`building2DMachineLearningConstructionDateCalculationResult` [Building2DMachineLearningConstructionDateCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DMachineLearningConstructionDateCalculationResult 'DiGi\.GIS\.Classes\.Building2DMachineLearningConstructionDateCalculationResult')

The source instance to copy from\.

<a name='DiGi.GIS.Classes.Building2DMachineLearningConstructionDateCalculationResult.Building2DMachineLearningConstructionDateCalculationResult(System.DateTime)'></a>

## Building2DMachineLearningConstructionDateCalculationResult\(DateTime\) Constructor

Initializes a new instance of the [Building2DMachineLearningConstructionDateCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DMachineLearningConstructionDateCalculationResult 'DiGi\.GIS\.Classes\.Building2DMachineLearningConstructionDateCalculationResult') class with the specified date and time\.

```csharp
public Building2DMachineLearningConstructionDateCalculationResult(System.DateTime dateTime);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DMachineLearningConstructionDateCalculationResult.Building2DMachineLearningConstructionDateCalculationResult(System.DateTime).dateTime'></a>

`dateTime` [System\.DateTime](https://learn.microsoft.com/en-us/dotnet/api/system.datetime 'System\.DateTime')

The construction date and time\.

<a name='DiGi.GIS.Classes.Building2DMachineLearningConstructionDateCalculationResult.Building2DMachineLearningConstructionDateCalculationResult(System.Text.Json.Nodes.JsonObject)'></a>

## Building2DMachineLearningConstructionDateCalculationResult\(JsonObject\) Constructor

Initializes a new instance of the [Building2DMachineLearningConstructionDateCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DMachineLearningConstructionDateCalculationResult 'DiGi\.GIS\.Classes\.Building2DMachineLearningConstructionDateCalculationResult') class from the specified JSON object\.

```csharp
public Building2DMachineLearningConstructionDateCalculationResult(System.Text.Json.Nodes.JsonObject jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DMachineLearningConstructionDateCalculationResult.Building2DMachineLearningConstructionDateCalculationResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the calculation result data\.

<a name='DiGi.GIS.Classes.Building2DManualConstructionDateCalculationResult'></a>

## Building2DManualConstructionDateCalculationResult Class

Represents the result of a manual construction date calculation for a 2D building\.

```csharp
public class Building2DManualConstructionDateCalculationResult : DiGi.GIS.Classes.Building2DConstructionDateCalculationResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.UniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueobject 'DiGi\.Core\.Classes\.UniqueObject') → [DiGi\.Core\.Classes\.GuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject 'DiGi\.Core\.Classes\.GuidObject') → [DiGi\.Core\.Classes\.GuidResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidresult 'DiGi\.Core\.Classes\.GuidResult') → [DiGi\.Core\.Classes\.GuidResult&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidresult-1 'DiGi\.Core\.Classes\.GuidResult\`1')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidresult-1 'DiGi\.Core\.Classes\.GuidResult\`1') → [Building2DConstructionDateCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DConstructionDateCalculationResult 'DiGi\.GIS\.Classes\.Building2DConstructionDateCalculationResult') → Building2DManualConstructionDateCalculationResult
### Constructors

<a name='DiGi.GIS.Classes.Building2DManualConstructionDateCalculationResult.Building2DManualConstructionDateCalculationResult()'></a>

## Building2DManualConstructionDateCalculationResult\(\) Constructor

Initializes a new instance of the [Building2DManualConstructionDateCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DManualConstructionDateCalculationResult 'DiGi\.GIS\.Classes\.Building2DManualConstructionDateCalculationResult') class\.

```csharp
public Building2DManualConstructionDateCalculationResult();
```

<a name='DiGi.GIS.Classes.Building2DManualConstructionDateCalculationResult.Building2DManualConstructionDateCalculationResult(DiGi.GIS.Classes.Building2DManualConstructionDateCalculationResult)'></a>

## Building2DManualConstructionDateCalculationResult\(Building2DManualConstructionDateCalculationResult\) Constructor

Initializes a new instance of the [Building2DManualConstructionDateCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DManualConstructionDateCalculationResult 'DiGi\.GIS\.Classes\.Building2DManualConstructionDateCalculationResult') class by copying an existing instance\.

```csharp
public Building2DManualConstructionDateCalculationResult(DiGi.GIS.Classes.Building2DManualConstructionDateCalculationResult building2DManualConstructionDateCalculationResult);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DManualConstructionDateCalculationResult.Building2DManualConstructionDateCalculationResult(DiGi.GIS.Classes.Building2DManualConstructionDateCalculationResult).building2DManualConstructionDateCalculationResult'></a>

`building2DManualConstructionDateCalculationResult` [Building2DManualConstructionDateCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DManualConstructionDateCalculationResult 'DiGi\.GIS\.Classes\.Building2DManualConstructionDateCalculationResult')

The source instance to copy from\.

<a name='DiGi.GIS.Classes.Building2DManualConstructionDateCalculationResult.Building2DManualConstructionDateCalculationResult(System.DateTime)'></a>

## Building2DManualConstructionDateCalculationResult\(DateTime\) Constructor

Initializes a new instance of the [Building2DManualConstructionDateCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DManualConstructionDateCalculationResult 'DiGi\.GIS\.Classes\.Building2DManualConstructionDateCalculationResult') class using the specified date and time\.

```csharp
public Building2DManualConstructionDateCalculationResult(System.DateTime dateTime);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DManualConstructionDateCalculationResult.Building2DManualConstructionDateCalculationResult(System.DateTime).dateTime'></a>

`dateTime` [System\.DateTime](https://learn.microsoft.com/en-us/dotnet/api/system.datetime 'System\.DateTime')

The date and time to be used for the construction date calculation result\.

<a name='DiGi.GIS.Classes.Building2DManualConstructionDateCalculationResult.Building2DManualConstructionDateCalculationResult(System.Text.Json.Nodes.JsonObject)'></a>

## Building2DManualConstructionDateCalculationResult\(JsonObject\) Constructor

Initializes a new instance of the [Building2DManualConstructionDateCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DManualConstructionDateCalculationResult 'DiGi\.GIS\.Classes\.Building2DManualConstructionDateCalculationResult') class from a JSON object\.

```csharp
public Building2DManualConstructionDateCalculationResult(System.Text.Json.Nodes.JsonObject jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DManualConstructionDateCalculationResult.Building2DManualConstructionDateCalculationResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the construction date calculation result data\.

<a name='DiGi.GIS.Classes.Building2DOccupancyCalculationResultRelation'></a>

## Building2DOccupancyCalculationResultRelation Class

Represents a one\-to\-one directional relation between a Building2D entity and an OccupancyCalculationResult entity\.

```csharp
public class Building2DOccupancyCalculationResultRelation : DiGi.Core.Relation.Classes.OneToOneDirectionalRelation<DiGi.GIS.Classes.Building2D, DiGi.GIS.Classes.OccupancyCalculationResult>, DiGi.GIS.Interfaces.IGISRelation, DiGi.Core.Relation.Interfaces.IRelation, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Relation\.Classes\.Relation](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation 'DiGi\.Core\.Relation\.Classes\.Relation') → [DiGi\.Core\.Relation\.Classes\.Relation&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation-2 'DiGi\.Core\.Relation\.Classes\.Relation\`2')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation-2 'DiGi\.Core\.Relation\.Classes\.Relation\`2')[OccupancyCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OccupancyCalculationResult 'DiGi\.GIS\.Classes\.OccupancyCalculationResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.relation-2 'DiGi\.Core\.Relation\.Classes\.Relation\`2') → [DiGi\.Core\.Relation\.Classes\.OneToOneRelation&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetoonerelation-2 'DiGi\.Core\.Relation\.Classes\.OneToOneRelation\`2')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetoonerelation-2 'DiGi\.Core\.Relation\.Classes\.OneToOneRelation\`2')[OccupancyCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OccupancyCalculationResult 'DiGi\.GIS\.Classes\.OccupancyCalculationResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetoonerelation-2 'DiGi\.Core\.Relation\.Classes\.OneToOneRelation\`2') → [DiGi\.Core\.Relation\.Classes\.OneToOneDirectionalRelation&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetoonedirectionalrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToOneDirectionalRelation\`2')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetoonedirectionalrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToOneDirectionalRelation\`2')[OccupancyCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OccupancyCalculationResult 'DiGi\.GIS\.Classes\.OccupancyCalculationResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.onetoonedirectionalrelation-2 'DiGi\.Core\.Relation\.Classes\.OneToOneDirectionalRelation\`2') → Building2DOccupancyCalculationResultRelation

Implements [IGISRelation](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISRelation 'DiGi\.GIS\.Interfaces\.IGISRelation'), [DiGi\.Core\.Relation\.Interfaces\.IRelation](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.interfaces.irelation 'DiGi\.Core\.Relation\.Interfaces\.IRelation'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.GIS.Classes.Building2DOccupancyCalculationResultRelation.Building2DOccupancyCalculationResultRelation(DiGi.GIS.Classes.Building2D,DiGi.GIS.Classes.OccupancyCalculationResult)'></a>

## Building2DOccupancyCalculationResultRelation\(Building2D, OccupancyCalculationResult\) Constructor

Initializes a new instance of the [Building2DOccupancyCalculationResultRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DOccupancyCalculationResultRelation 'DiGi\.GIS\.Classes\.Building2DOccupancyCalculationResultRelation') class with the specified building and occupancy calculation result\.

```csharp
public Building2DOccupancyCalculationResultRelation(DiGi.GIS.Classes.Building2D building2D, DiGi.GIS.Classes.OccupancyCalculationResult occupancyCalculationResult);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DOccupancyCalculationResultRelation.Building2DOccupancyCalculationResultRelation(DiGi.GIS.Classes.Building2D,DiGi.GIS.Classes.OccupancyCalculationResult).building2D'></a>

`building2D` [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

The Building2D entity involved in the relation\.

<a name='DiGi.GIS.Classes.Building2DOccupancyCalculationResultRelation.Building2DOccupancyCalculationResultRelation(DiGi.GIS.Classes.Building2D,DiGi.GIS.Classes.OccupancyCalculationResult).occupancyCalculationResult'></a>

`occupancyCalculationResult` [OccupancyCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OccupancyCalculationResult 'DiGi\.GIS\.Classes\.OccupancyCalculationResult')

The OccupancyCalculationResult entity involved in the relation\.

<a name='DiGi.GIS.Classes.Building2DOccupancyCalculationResultRelation.Building2DOccupancyCalculationResultRelation(DiGi.GIS.Classes.Building2DOccupancyCalculationResultRelation)'></a>

## Building2DOccupancyCalculationResultRelation\(Building2DOccupancyCalculationResultRelation\) Constructor

Initializes a new instance of the [Building2DOccupancyCalculationResultRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DOccupancyCalculationResultRelation 'DiGi\.GIS\.Classes\.Building2DOccupancyCalculationResultRelation') class by copying an existing relation\.

```csharp
public Building2DOccupancyCalculationResultRelation(DiGi.GIS.Classes.Building2DOccupancyCalculationResultRelation building2DOccupancyCalculationResultRelation);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DOccupancyCalculationResultRelation.Building2DOccupancyCalculationResultRelation(DiGi.GIS.Classes.Building2DOccupancyCalculationResultRelation).building2DOccupancyCalculationResultRelation'></a>

`building2DOccupancyCalculationResultRelation` [Building2DOccupancyCalculationResultRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DOccupancyCalculationResultRelation 'DiGi\.GIS\.Classes\.Building2DOccupancyCalculationResultRelation')

The source relation to copy from\.

<a name='DiGi.GIS.Classes.Building2DOccupancyCalculationResultRelation.Building2DOccupancyCalculationResultRelation(System.Text.Json.Nodes.JsonObject)'></a>

## Building2DOccupancyCalculationResultRelation\(JsonObject\) Constructor

Initializes a new instance of the [Building2DOccupancyCalculationResultRelation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DOccupancyCalculationResultRelation 'DiGi\.GIS\.Classes\.Building2DOccupancyCalculationResultRelation') class using a JSON object\.

```csharp
public Building2DOccupancyCalculationResultRelation(System.Text.Json.Nodes.JsonObject jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DOccupancyCalculationResultRelation.Building2DOccupancyCalculationResultRelation(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the relation data\.

<a name='DiGi.GIS.Classes.Building2DYearBuiltPredictions'></a>

## Building2DYearBuiltPredictions Class

Stores and manages predicted year built data for buildings, extending SerializableObject

```csharp
public class Building2DYearBuiltPredictions : DiGi.Core.Classes.SerializableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → Building2DYearBuiltPredictions
### Constructors

<a name='DiGi.GIS.Classes.Building2DYearBuiltPredictions.Building2DYearBuiltPredictions(DiGi.GIS.Classes.Building2DYearBuiltPredictions)'></a>

## Building2DYearBuiltPredictions\(Building2DYearBuiltPredictions\) Constructor

Initializes a new instance of the Building2DYearBuiltPredictions class by copying another instance

```csharp
public Building2DYearBuiltPredictions(DiGi.GIS.Classes.Building2DYearBuiltPredictions? building2DYearBuiltPredictions);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DYearBuiltPredictions.Building2DYearBuiltPredictions(DiGi.GIS.Classes.Building2DYearBuiltPredictions).building2DYearBuiltPredictions'></a>

`building2DYearBuiltPredictions` [Building2DYearBuiltPredictions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DYearBuiltPredictions 'DiGi\.GIS\.Classes\.Building2DYearBuiltPredictions')

The instance to copy

<a name='DiGi.GIS.Classes.Building2DYearBuiltPredictions.Building2DYearBuiltPredictions(string,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.YearBuiltPrediction_)'></a>

## Building2DYearBuiltPredictions\(string, IEnumerable\<YearBuiltPrediction\>\) Constructor

Initializes a new instance of the Building2DYearBuiltPredictions class with a reference and a collection of year built predictions

```csharp
public Building2DYearBuiltPredictions(string? reference, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.YearBuiltPrediction>? yearBuiltPredictions);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DYearBuiltPredictions.Building2DYearBuiltPredictions(string,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.YearBuiltPrediction_).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

An optional reference string

<a name='DiGi.GIS.Classes.Building2DYearBuiltPredictions.Building2DYearBuiltPredictions(string,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.YearBuiltPrediction_).yearBuiltPredictions'></a>

`yearBuiltPredictions` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[YearBuiltPrediction](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuiltPrediction 'DiGi\.GIS\.Classes\.YearBuiltPrediction')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

An optional collection of YearBuiltPrediction objects

<a name='DiGi.GIS.Classes.Building2DYearBuiltPredictions.Building2DYearBuiltPredictions(System.Text.Json.Nodes.JsonObject)'></a>

## Building2DYearBuiltPredictions\(JsonObject\) Constructor

Initializes a new instance of the Building2DYearBuiltPredictions class from a JSON object

```csharp
public Building2DYearBuiltPredictions(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DYearBuiltPredictions.Building2DYearBuiltPredictions(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to deserialize from
### Properties

<a name='DiGi.GIS.Classes.Building2DYearBuiltPredictions.Reference'></a>

## Building2DYearBuiltPredictions\.Reference Property

Gets the reference string for this building

```csharp
public string? Reference { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.Building2DYearBuiltPredictions.this[ushort]'></a>

## Building2DYearBuiltPredictions\.this\[ushort\] Property

Gets the year built prediction for the specified year\.

```csharp
public DiGi.GIS.Classes.YearBuiltPrediction? this[ushort year] { get; }
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DYearBuiltPredictions.this[ushort].year'></a>

`year` [System\.UInt16](https://learn.microsoft.com/en-us/dotnet/api/system.uint16 'System\.UInt16')

The year to look up\.

#### Property Value
[YearBuiltPrediction](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuiltPrediction 'DiGi\.GIS\.Classes\.YearBuiltPrediction')

<a name='DiGi.GIS.Classes.Building2DYearBuiltPredictions.Years'></a>

## Building2DYearBuiltPredictions\.Years Property

Gets the list of years that have year built predictions

```csharp
public System.Collections.Generic.List<ushort>? Years { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.UInt16](https://learn.microsoft.com/en-us/dotnet/api/system.uint16 'System\.UInt16')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')
### Methods

<a name='DiGi.GIS.Classes.Building2DYearBuiltPredictions.GetYearBuiltPrediction(ushort)'></a>

## Building2DYearBuiltPredictions\.GetYearBuiltPrediction\(ushort\) Method

Gets the year built prediction for the specified year, or the nearest lower year prediction if an exact match is not found\.

```csharp
public DiGi.GIS.Classes.YearBuiltPrediction? GetYearBuiltPrediction(ushort year);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DYearBuiltPredictions.GetYearBuiltPrediction(ushort).year'></a>

`year` [System\.UInt16](https://learn.microsoft.com/en-us/dotnet/api/system.uint16 'System\.UInt16')

The year to look up\.

#### Returns
[YearBuiltPrediction](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuiltPrediction 'DiGi\.GIS\.Classes\.YearBuiltPrediction')  
A [YearBuiltPrediction](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuiltPrediction 'DiGi\.GIS\.Classes\.YearBuiltPrediction') object if a matching or lower value is found; otherwise, null\.

<a name='DiGi.GIS.Classes.Building2DYearBuiltPredictionsFile'></a>

## Building2DYearBuiltPredictionsFile Class

Represents a file storage for Building2DYearBuiltPredictions data

```csharp
public class Building2DYearBuiltPredictionsFile : DiGi.Core.IO.File.Classes.StorageFile<DiGi.GIS.Classes.Building2DYearBuiltPredictions>, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.IO\.File\.Classes\.File](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.file.classes.file 'DiGi\.Core\.IO\.File\.Classes\.File') → [DiGi\.Core\.IO\.File\.Classes\.StorageFile&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.file.classes.storagefile-1 'DiGi\.Core\.IO\.File\.Classes\.StorageFile\`1')[Building2DYearBuiltPredictions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DYearBuiltPredictions 'DiGi\.GIS\.Classes\.Building2DYearBuiltPredictions')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.file.classes.storagefile-1 'DiGi\.Core\.IO\.File\.Classes\.StorageFile\`1') → Building2DYearBuiltPredictionsFile

Implements [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.GIS.Classes.Building2DYearBuiltPredictionsFile.Building2DYearBuiltPredictionsFile(DiGi.GIS.Classes.Building2DYearBuiltPredictionsFile)'></a>

## Building2DYearBuiltPredictionsFile\(Building2DYearBuiltPredictionsFile\) Constructor

Initializes a new instance of the Building2DYearBuiltPredictionsFile class by copying another instance

```csharp
public Building2DYearBuiltPredictionsFile(DiGi.GIS.Classes.Building2DYearBuiltPredictionsFile? building2DYearBuiltPredictionsFile);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DYearBuiltPredictionsFile.Building2DYearBuiltPredictionsFile(DiGi.GIS.Classes.Building2DYearBuiltPredictionsFile).building2DYearBuiltPredictionsFile'></a>

`building2DYearBuiltPredictionsFile` [Building2DYearBuiltPredictionsFile](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DYearBuiltPredictionsFile 'DiGi\.GIS\.Classes\.Building2DYearBuiltPredictionsFile')

The instance to copy

<a name='DiGi.GIS.Classes.Building2DYearBuiltPredictionsFile.Building2DYearBuiltPredictionsFile(string)'></a>

## Building2DYearBuiltPredictionsFile\(string\) Constructor

Initializes a new instance of the Building2DYearBuiltPredictionsFile class with the specified file path

```csharp
public Building2DYearBuiltPredictionsFile(string? path);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DYearBuiltPredictionsFile.Building2DYearBuiltPredictionsFile(string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file path

<a name='DiGi.GIS.Classes.Building2DYearBuiltPredictionsFile.Building2DYearBuiltPredictionsFile(System.Text.Json.Nodes.JsonObject)'></a>

## Building2DYearBuiltPredictionsFile\(JsonObject\) Constructor

Initializes a new instance of the Building2DYearBuiltPredictionsFile class from a JSON object

```csharp
public Building2DYearBuiltPredictionsFile(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DYearBuiltPredictionsFile.Building2DYearBuiltPredictionsFile(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to deserialize from
### Methods

<a name='DiGi.GIS.Classes.Building2DYearBuiltPredictionsFile.GetUniqueReference(DiGi.GIS.Classes.Building2DYearBuiltPredictions)'></a>

## Building2DYearBuiltPredictionsFile\.GetUniqueReference\(Building2DYearBuiltPredictions\) Method

Gets the unique reference for the specified building year built predictions

```csharp
public override DiGi.Core.Classes.UniqueReference? GetUniqueReference(DiGi.GIS.Classes.Building2DYearBuiltPredictions? building2DYearBuiltPredictions);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DYearBuiltPredictionsFile.GetUniqueReference(DiGi.GIS.Classes.Building2DYearBuiltPredictions).building2DYearBuiltPredictions'></a>

`building2DYearBuiltPredictions` [Building2DYearBuiltPredictions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DYearBuiltPredictions 'DiGi\.GIS\.Classes\.Building2DYearBuiltPredictions')

The building year built predictions to get the reference for

#### Returns
[DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference')  
The unique reference associated with the provided object, or null if the object is null\.

<a name='DiGi.GIS.Classes.Building2DYearBuiltPredictionsFile.GetUniqueReference(string)'></a>

## Building2DYearBuiltPredictionsFile\.GetUniqueReference\(string\) Method

Gets the unique reference for the specified reference string

```csharp
public static DiGi.Core.Classes.UniqueReference? GetUniqueReference(string? reference);
```
#### Parameters

<a name='DiGi.GIS.Classes.Building2DYearBuiltPredictionsFile.GetUniqueReference(string).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reference string

#### Returns
[DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference')  
The unique reference created from the reference string, or null if the reference is null\.

<a name='DiGi.GIS.Classes.BuildingShapeLabel'></a>

## BuildingShapeLabel Class

Represents one annotator's manual building shape label of one [BuildingShapeSampleItem](DiGi.GIS.Classes.md#DiGi.GIS.Classes.BuildingShapeSampleItem 'DiGi\.GIS\.Classes\.BuildingShapeSampleItem')\.

One label is kept per sample item and interpreter; labelling the item again replaces it. The interpreter and timestamp are stamped by the server from the session, never supplied by the client.

```csharp
public class BuildingShapeLabel : DiGi.Core.Classes.SerializableObject, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → BuildingShapeLabel

Implements [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.GIS.Classes.BuildingShapeLabel.BuildingShapeLabel(DiGi.GIS.Classes.BuildingShapeLabel)'></a>

## BuildingShapeLabel\(BuildingShapeLabel\) Constructor

Initializes a new instance of the [BuildingShapeLabel](DiGi.GIS.Classes.md#DiGi.GIS.Classes.BuildingShapeLabel 'DiGi\.GIS\.Classes\.BuildingShapeLabel') class by copying an existing instance\.

```csharp
public BuildingShapeLabel(DiGi.GIS.Classes.BuildingShapeLabel? buildingShapeLabel);
```
#### Parameters

<a name='DiGi.GIS.Classes.BuildingShapeLabel.BuildingShapeLabel(DiGi.GIS.Classes.BuildingShapeLabel).buildingShapeLabel'></a>

`buildingShapeLabel` [BuildingShapeLabel](DiGi.GIS.Classes.md#DiGi.GIS.Classes.BuildingShapeLabel 'DiGi\.GIS\.Classes\.BuildingShapeLabel')

The source label to copy from\.

<a name='DiGi.GIS.Classes.BuildingShapeLabel.BuildingShapeLabel(string,int,string,DiGi.GIS.Enums.BuildingShape,string,string,System.DateTimeOffset)'></a>

## BuildingShapeLabel\(string, int, string, BuildingShape, string, string, DateTimeOffset\) Constructor

Initializes a new instance of the [BuildingShapeLabel](DiGi.GIS.Classes.md#DiGi.GIS.Classes.BuildingShapeLabel 'DiGi\.GIS\.Classes\.BuildingShapeLabel') class\.

```csharp
public BuildingShapeLabel(string? sampleKey, int countyId, string? reference, DiGi.GIS.Enums.BuildingShape buildingShape, string? interpreter, string? note, System.DateTimeOffset dateTime);
```
#### Parameters

<a name='DiGi.GIS.Classes.BuildingShapeLabel.BuildingShapeLabel(string,int,string,DiGi.GIS.Enums.BuildingShape,string,string,System.DateTimeOffset).sampleKey'></a>

`sampleKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The identity of the sample the labelled item belongs to\.

<a name='DiGi.GIS.Classes.BuildingShapeLabel.BuildingShapeLabel(string,int,string,DiGi.GIS.Enums.BuildingShape,string,string,System.DateTimeOffset).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The county id \(not code\) of the part holding the footprint\.

<a name='DiGi.GIS.Classes.BuildingShapeLabel.BuildingShapeLabel(string,int,string,DiGi.GIS.Enums.BuildingShape,string,string,System.DateTimeOffset).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The building reference, unique only within [countyId](DiGi.GIS.Classes.md#DiGi.GIS.Classes.BuildingShapeLabel.BuildingShapeLabel(string,int,string,DiGi.GIS.Enums.BuildingShape,string,string,System.DateTimeOffset).countyId 'DiGi\.GIS\.Classes\.BuildingShapeLabel\.BuildingShapeLabel\(string, int, string, DiGi\.GIS\.Enums\.BuildingShape, string, string, System\.DateTimeOffset\)\.countyId')\.

<a name='DiGi.GIS.Classes.BuildingShapeLabel.BuildingShapeLabel(string,int,string,DiGi.GIS.Enums.BuildingShape,string,string,System.DateTimeOffset).buildingShape'></a>

`buildingShape` [BuildingShape](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingShape 'DiGi\.GIS\.Enums\.BuildingShape')

The label; [Undefined](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingShape.Undefined 'DiGi\.GIS\.Enums\.BuildingShape\.Undefined') means the annotator could not classify the footprint\.

<a name='DiGi.GIS.Classes.BuildingShapeLabel.BuildingShapeLabel(string,int,string,DiGi.GIS.Enums.BuildingShape,string,string,System.DateTimeOffset).interpreter'></a>

`interpreter` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Who recorded the label\.

<a name='DiGi.GIS.Classes.BuildingShapeLabel.BuildingShapeLabel(string,int,string,DiGi.GIS.Enums.BuildingShape,string,string,System.DateTimeOffset).note'></a>

`note` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

An optional free\-text note\.

<a name='DiGi.GIS.Classes.BuildingShapeLabel.BuildingShapeLabel(string,int,string,DiGi.GIS.Enums.BuildingShape,string,string,System.DateTimeOffset).dateTime'></a>

`dateTime` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

When the label was recorded \(UTC\)\.

<a name='DiGi.GIS.Classes.BuildingShapeLabel.BuildingShapeLabel(System.Text.Json.Nodes.JsonObject)'></a>

## BuildingShapeLabel\(JsonObject\) Constructor

Initializes a new instance of the [BuildingShapeLabel](DiGi.GIS.Classes.md#DiGi.GIS.Classes.BuildingShapeLabel 'DiGi\.GIS\.Classes\.BuildingShapeLabel') class from a JSON object\.

```csharp
public BuildingShapeLabel(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.BuildingShapeLabel.BuildingShapeLabel(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the label data\.
### Properties

<a name='DiGi.GIS.Classes.BuildingShapeLabel.BuildingShape'></a>

## BuildingShapeLabel\.BuildingShape Property

Gets the label; [Undefined](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingShape.Undefined 'DiGi\.GIS\.Enums\.BuildingShape\.Undefined') means the annotator could not classify the footprint\.

```csharp
public DiGi.GIS.Enums.BuildingShape BuildingShape { get; }
```

#### Property Value
[BuildingShape](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingShape 'DiGi\.GIS\.Enums\.BuildingShape')

<a name='DiGi.GIS.Classes.BuildingShapeLabel.CountyId'></a>

## BuildingShapeLabel\.CountyId Property

Gets the county id \(not code\) of the part holding the footprint\.

```csharp
public int CountyId { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.Classes.BuildingShapeLabel.DateTime'></a>

## BuildingShapeLabel\.DateTime Property

Gets when the label was recorded \(UTC\)\.

```csharp
public System.DateTimeOffset DateTime { get; }
```

#### Property Value
[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

<a name='DiGi.GIS.Classes.BuildingShapeLabel.Interpreter'></a>

## BuildingShapeLabel\.Interpreter Property

Gets who recorded the label\.

```csharp
public string? Interpreter { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.BuildingShapeLabel.Note'></a>

## BuildingShapeLabel\.Note Property

Gets the optional free\-text note\.

```csharp
public string? Note { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.BuildingShapeLabel.Reference'></a>

## BuildingShapeLabel\.Reference Property

Gets the building reference, unique only within [CountyId](DiGi.GIS.Classes.md#DiGi.GIS.Classes.BuildingShapeLabel.CountyId 'DiGi\.GIS\.Classes\.BuildingShapeLabel\.CountyId')\.

```csharp
public string? Reference { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.BuildingShapeLabel.SampleKey'></a>

## BuildingShapeLabel\.SampleKey Property

Gets the identity of the sample the labelled item belongs to\.

```csharp
public string? SampleKey { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.BuildingShapeSampleItem'></a>

## BuildingShapeSampleItem Class

Represents one footprint of a fixed, ordered building shape labelling sample, together with the [BuildingShapeSolver](DiGi.GIS.Classes.md#DiGi.GIS.Classes.BuildingShapeSolver 'DiGi\.GIS\.Classes\.BuildingShapeSolver') result it was drawn under\.

Every annotator labels the items of one sample in the same [Ordinal](DiGi.GIS.Classes.md#DiGi.GIS.Classes.BuildingShapeSampleItem.Ordinal 'DiGi\.GIS\.Classes\.BuildingShapeSampleItem\.Ordinal') order, which inter-annotator agreement (Cohen's kappa) requires. A [Reference](DiGi.GIS.Classes.md#DiGi.GIS.Classes.BuildingShapeSampleItem.Reference 'DiGi\.GIS\.Classes\.BuildingShapeSampleItem\.Reference') is unique only within its [CountyId](DiGi.GIS.Classes.md#DiGi.GIS.Classes.BuildingShapeSampleItem.CountyId 'DiGi\.GIS\.Classes\.BuildingShapeSampleItem\.CountyId').

```csharp
public class BuildingShapeSampleItem : DiGi.Core.Classes.SerializableObject, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → BuildingShapeSampleItem

Implements [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.GIS.Classes.BuildingShapeSampleItem.BuildingShapeSampleItem(DiGi.GIS.Classes.BuildingShapeSampleItem)'></a>

## BuildingShapeSampleItem\(BuildingShapeSampleItem\) Constructor

Initializes a new instance of the [BuildingShapeSampleItem](DiGi.GIS.Classes.md#DiGi.GIS.Classes.BuildingShapeSampleItem 'DiGi\.GIS\.Classes\.BuildingShapeSampleItem') class by copying an existing instance\.

```csharp
public BuildingShapeSampleItem(DiGi.GIS.Classes.BuildingShapeSampleItem? buildingShapeSampleItem);
```
#### Parameters

<a name='DiGi.GIS.Classes.BuildingShapeSampleItem.BuildingShapeSampleItem(DiGi.GIS.Classes.BuildingShapeSampleItem).buildingShapeSampleItem'></a>

`buildingShapeSampleItem` [BuildingShapeSampleItem](DiGi.GIS.Classes.md#DiGi.GIS.Classes.BuildingShapeSampleItem 'DiGi\.GIS\.Classes\.BuildingShapeSampleItem')

The source item to copy from\.

<a name='DiGi.GIS.Classes.BuildingShapeSampleItem.BuildingShapeSampleItem(string,int,int,string,DiGi.GIS.Enums.BuildingShape)'></a>

## BuildingShapeSampleItem\(string, int, int, string, BuildingShape\) Constructor

Initializes a new instance of the [BuildingShapeSampleItem](DiGi.GIS.Classes.md#DiGi.GIS.Classes.BuildingShapeSampleItem 'DiGi\.GIS\.Classes\.BuildingShapeSampleItem') class\.

```csharp
public BuildingShapeSampleItem(string? sampleKey, int ordinal, int countyId, string? reference, DiGi.GIS.Enums.BuildingShape solverShape);
```
#### Parameters

<a name='DiGi.GIS.Classes.BuildingShapeSampleItem.BuildingShapeSampleItem(string,int,int,string,DiGi.GIS.Enums.BuildingShape).sampleKey'></a>

`sampleKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The identity of the sample the item belongs to\.

<a name='DiGi.GIS.Classes.BuildingShapeSampleItem.BuildingShapeSampleItem(string,int,int,string,DiGi.GIS.Enums.BuildingShape).ordinal'></a>

`ordinal` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The zero\-based position of the item in the labelling order of the sample\.

<a name='DiGi.GIS.Classes.BuildingShapeSampleItem.BuildingShapeSampleItem(string,int,int,string,DiGi.GIS.Enums.BuildingShape).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The county id \(not code\) of the part holding the footprint\.

<a name='DiGi.GIS.Classes.BuildingShapeSampleItem.BuildingShapeSampleItem(string,int,int,string,DiGi.GIS.Enums.BuildingShape).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The building reference, unique only within [countyId](DiGi.GIS.Classes.md#DiGi.GIS.Classes.BuildingShapeSampleItem.BuildingShapeSampleItem(string,int,int,string,DiGi.GIS.Enums.BuildingShape).countyId 'DiGi\.GIS\.Classes\.BuildingShapeSampleItem\.BuildingShapeSampleItem\(string, int, int, string, DiGi\.GIS\.Enums\.BuildingShape\)\.countyId')\.

<a name='DiGi.GIS.Classes.BuildingShapeSampleItem.BuildingShapeSampleItem(string,int,int,string,DiGi.GIS.Enums.BuildingShape).solverShape'></a>

`solverShape` [BuildingShape](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingShape 'DiGi\.GIS\.Enums\.BuildingShape')

The [BuildingShapeSolver](DiGi.GIS.Classes.md#DiGi.GIS.Classes.BuildingShapeSolver 'DiGi\.GIS\.Classes\.BuildingShapeSolver') result with default thresholds at sampling time\.

<a name='DiGi.GIS.Classes.BuildingShapeSampleItem.BuildingShapeSampleItem(System.Text.Json.Nodes.JsonObject)'></a>

## BuildingShapeSampleItem\(JsonObject\) Constructor

Initializes a new instance of the [BuildingShapeSampleItem](DiGi.GIS.Classes.md#DiGi.GIS.Classes.BuildingShapeSampleItem 'DiGi\.GIS\.Classes\.BuildingShapeSampleItem') class from a JSON object\.

```csharp
public BuildingShapeSampleItem(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.BuildingShapeSampleItem.BuildingShapeSampleItem(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the item data\.
### Properties

<a name='DiGi.GIS.Classes.BuildingShapeSampleItem.CountyId'></a>

## BuildingShapeSampleItem\.CountyId Property

Gets the county id \(not code\) of the part holding the footprint\.

```csharp
public int CountyId { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.Classes.BuildingShapeSampleItem.Ordinal'></a>

## BuildingShapeSampleItem\.Ordinal Property

Gets the zero\-based position of the item in the labelling order of the sample\.

```csharp
public int Ordinal { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.Classes.BuildingShapeSampleItem.Reference'></a>

## BuildingShapeSampleItem\.Reference Property

Gets the building reference, unique only within [CountyId](DiGi.GIS.Classes.md#DiGi.GIS.Classes.BuildingShapeSampleItem.CountyId 'DiGi\.GIS\.Classes\.BuildingShapeSampleItem\.CountyId')\.

```csharp
public string? Reference { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.BuildingShapeSampleItem.SampleKey'></a>

## BuildingShapeSampleItem\.SampleKey Property

Gets the identity of the sample the item belongs to\.

```csharp
public string? SampleKey { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.BuildingShapeSampleItem.SolverShape'></a>

## BuildingShapeSampleItem\.SolverShape Property

Gets the [BuildingShapeSolver](DiGi.GIS.Classes.md#DiGi.GIS.Classes.BuildingShapeSolver 'DiGi\.GIS\.Classes\.BuildingShapeSolver') result with default thresholds at sampling time\. It is never shown to an annotator before labelling\.

```csharp
public DiGi.GIS.Enums.BuildingShape SolverShape { get; }
```

#### Property Value
[BuildingShape](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingShape 'DiGi\.GIS\.Enums\.BuildingShape')

<a name='DiGi.GIS.Classes.BuildingShapeSolver'></a>

## BuildingShapeSolver Class

Provides functionality to solve and determine the geometric shape of a building based on its 2D representation\.

```csharp
public class BuildingShapeSolver : DiGi.Core.Interfaces.IOneToOneSolver<DiGi.GIS.Classes.Building2D, DiGi.GIS.Enums.BuildingShape>, DiGi.Core.Interfaces.ISolver, DiGi.Core.Interfaces.IEvaluator
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → BuildingShapeSolver

Implements [DiGi\.Core\.Interfaces\.IOneToOneSolver&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.ionetoonesolver-2 'DiGi\.Core\.Interfaces\.IOneToOneSolver\`2')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.ionetoonesolver-2 'DiGi\.Core\.Interfaces\.IOneToOneSolver\`2')[BuildingShape](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingShape 'DiGi\.GIS\.Enums\.BuildingShape')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.ionetoonesolver-2 'DiGi\.Core\.Interfaces\.IOneToOneSolver\`2'), [DiGi\.Core\.Interfaces\.ISolver](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.isolver 'DiGi\.Core\.Interfaces\.ISolver'), [DiGi\.Core\.Interfaces\.IEvaluator](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.ievaluator 'DiGi\.Core\.Interfaces\.IEvaluator')
### Constructors

<a name='DiGi.GIS.Classes.BuildingShapeSolver.BuildingShapeSolver(double,double,double,double,double,double,double,double)'></a>

## BuildingShapeSolver\(double, double, double, double, double, double, double, double\) Constructor

Initializes a new instance of the [BuildingShapeSolver](DiGi.GIS.Classes.md#DiGi.GIS.Classes.BuildingShapeSolver 'DiGi\.GIS\.Classes\.BuildingShapeSolver') class\.

```csharp
public BuildingShapeSolver(double offset=1.0, double thinnessRatio=0.9, double microTolerance=1E-06, double macroTolerance=0.001, double areaFactor=0.5, double aspectRatioFactor=0.3, double rectangleThinnessRatioFactor=0.2, double scoreFactor=0.7);
```
#### Parameters

<a name='DiGi.GIS.Classes.BuildingShapeSolver.BuildingShapeSolver(double,double,double,double,double,double,double,double).offset'></a>

`offset` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The offset value used during geometry calculations\. Must be greater than zero\.

<a name='DiGi.GIS.Classes.BuildingShapeSolver.BuildingShapeSolver(double,double,double,double,double,double,double,double).thinnessRatio'></a>

`thinnessRatio` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The ratio threshold used to determine thinness and shape classification\. Must be within the range \(0, 1\]\.

<a name='DiGi.GIS.Classes.BuildingShapeSolver.BuildingShapeSolver(double,double,double,double,double,double,double,double).microTolerance'></a>

`microTolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The micro\-level distance tolerance for geometric operations\. Must be greater than zero\.

<a name='DiGi.GIS.Classes.BuildingShapeSolver.BuildingShapeSolver(double,double,double,double,double,double,double,double).macroTolerance'></a>

`macroTolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The macro\-level distance tolerance for geometric operations\. Must be greater than zero\.

<a name='DiGi.GIS.Classes.BuildingShapeSolver.BuildingShapeSolver(double,double,double,double,double,double,double,double).areaFactor'></a>

`areaFactor` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The weight applied to a candidate notch's normalized area when scoring notch significance\. Must be finite and non\-negative\.

<a name='DiGi.GIS.Classes.BuildingShapeSolver.BuildingShapeSolver(double,double,double,double,double,double,double,double).aspectRatioFactor'></a>

`aspectRatioFactor` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The weight applied to a candidate notch's aspect ratio when scoring notch significance\. Must be finite and non\-negative\.

<a name='DiGi.GIS.Classes.BuildingShapeSolver.BuildingShapeSolver(double,double,double,double,double,double,double,double).rectangleThinnessRatioFactor'></a>

`rectangleThinnessRatioFactor` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The weight applied to a candidate notch's rectangular thinness ratio when scoring notch significance\. Must be finite and non\-negative\.

<a name='DiGi.GIS.Classes.BuildingShapeSolver.BuildingShapeSolver(double,double,double,double,double,double,double,double).scoreFactor'></a>

`scoreFactor` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The fraction of the highest notch score used as the cut\-off for retaining notches\. Must be within the range \(0, 1\]\.

#### Exceptions

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
Thrown when any argument falls outside its permitted range\.
### Properties

<a name='DiGi.GIS.Classes.BuildingShapeSolver.Input'></a>

## BuildingShapeSolver\.Input Property

Gets or sets the input building geometry to be analyzed\.

```csharp
public DiGi.GIS.Classes.Building2D? Input { set; }
```

Implements [Input](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.ionetoonesolver-2.input 'DiGi\.Core\.Interfaces\.IOneToOneSolver\`2\.Input')

#### Property Value
[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

<a name='DiGi.GIS.Classes.BuildingShapeSolver.Output'></a>

## BuildingShapeSolver\.Output Property

Gets the determined shape of the building after solving\.

```csharp
public DiGi.GIS.Enums.BuildingShape Output { get; }
```

Implements [Output](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.ionetoonesolver-2.output 'DiGi\.Core\.Interfaces\.IOneToOneSolver\`2\.Output')

#### Property Value
[BuildingShape](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingShape 'DiGi\.GIS\.Enums\.BuildingShape')
### Methods

<a name='DiGi.GIS.Classes.BuildingShapeSolver.FallbackShape(bool,double,double)'></a>

## BuildingShapeSolver\.FallbackShape\(bool, double, double\) Method

Resolves the shape for a footprint whose external edge fills its bounding rectangle and produced no significant notches\.

```csharp
private DiGi.GIS.Enums.BuildingShape FallbackShape(bool hasHoles, double squareThinnessRatio, double rectangleThinnessRatio);
```
#### Parameters

<a name='DiGi.GIS.Classes.BuildingShapeSolver.FallbackShape(bool,double,double).hasHoles'></a>

`hasHoles` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Indicates whether the footprint encloses one or more internal edges \(courtyards\)\.

<a name='DiGi.GIS.Classes.BuildingShapeSolver.FallbackShape(bool,double,double).squareThinnessRatio'></a>

`squareThinnessRatio` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The square thinness ratio of the external edge\.

<a name='DiGi.GIS.Classes.BuildingShapeSolver.FallbackShape(bool,double,double).rectangleThinnessRatio'></a>

`rectangleThinnessRatio` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The rectangular thinness ratio of the external edge\.

#### Returns
[BuildingShape](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingShape 'DiGi\.GIS\.Enums\.BuildingShape')  
The resolved [BuildingShape](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingShape 'DiGi\.GIS\.Enums\.BuildingShape')\.

<a name='DiGi.GIS.Classes.BuildingShapeSolver.Solve()'></a>

## BuildingShapeSolver\.Solve\(\) Method

Analyzes the input building geometry and determines its corresponding [BuildingShape](DiGi.GIS.Enums.md#DiGi.GIS.Enums.BuildingShape 'DiGi\.GIS\.Enums\.BuildingShape')\.

```csharp
public bool Solve();
```

Implements [Solve\(\)](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.isolver.solve 'DiGi\.Core\.Interfaces\.ISolver\.Solve')

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if a shape was successfully determined; otherwise, false\.

<a name='DiGi.GIS.Classes.BuildingSolarRadiationResult'></a>

## BuildingSolarRadiationResult Class

Represents the stored solar radiation of one building: one [SurfaceSolarRadiation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.SurfaceSolarRadiation 'DiGi\.GIS\.Classes\.SurfaceSolarRadiation') per receiving surface, keyed by the solved building model, the neighbour radius and the solver version\.

The key is `(CountyId, BuildingModelId, Radius, SolverVersion)`. The weather members ([WeatherSourceType](DiGi.GIS.Classes.md#DiGi.GIS.Classes.BuildingSolarRadiationResult.WeatherSourceType 'DiGi\.GIS\.Classes\.BuildingSolarRadiationResult\.WeatherSourceType'), [WeatherSourceId](DiGi.GIS.Classes.md#DiGi.GIS.Classes.BuildingSolarRadiationResult.WeatherSourceId 'DiGi\.GIS\.Classes\.BuildingSolarRadiationResult\.WeatherSourceId'), [WeatherPeriodStart](DiGi.GIS.Classes.md#DiGi.GIS.Classes.BuildingSolarRadiationResult.WeatherPeriodStart 'DiGi\.GIS\.Classes\.BuildingSolarRadiationResult\.WeatherPeriodStart'), [WeatherPeriodEnd](DiGi.GIS.Classes.md#DiGi.GIS.Classes.BuildingSolarRadiationResult.WeatherPeriodEnd 'DiGi\.GIS\.Classes\.BuildingSolarRadiationResult\.WeatherPeriodEnd')) describe the stored summary values only, not the key: the hourly shading factors are weather-independent, so a summary for another weather source is rebuilt from them without a new solve.

```csharp
public class BuildingSolarRadiationResult : DiGi.Core.Classes.SerializableResult, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → BuildingSolarRadiationResult

Implements [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.GIS.Classes.BuildingSolarRadiationResult.BuildingSolarRadiationResult(DiGi.GIS.Classes.BuildingSolarRadiationResult)'></a>

## BuildingSolarRadiationResult\(BuildingSolarRadiationResult\) Constructor

Initializes a new instance of the [BuildingSolarRadiationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.BuildingSolarRadiationResult 'DiGi\.GIS\.Classes\.BuildingSolarRadiationResult') class by copying an existing instance\.

```csharp
public BuildingSolarRadiationResult(DiGi.GIS.Classes.BuildingSolarRadiationResult? buildingSolarRadiationResult);
```
#### Parameters

<a name='DiGi.GIS.Classes.BuildingSolarRadiationResult.BuildingSolarRadiationResult(DiGi.GIS.Classes.BuildingSolarRadiationResult).buildingSolarRadiationResult'></a>

`buildingSolarRadiationResult` [BuildingSolarRadiationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.BuildingSolarRadiationResult 'DiGi\.GIS\.Classes\.BuildingSolarRadiationResult')

The [BuildingSolarRadiationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.BuildingSolarRadiationResult 'DiGi\.GIS\.Classes\.BuildingSolarRadiationResult') to copy\.

<a name='DiGi.GIS.Classes.BuildingSolarRadiationResult.BuildingSolarRadiationResult(string,int,long,double,int,DiGi.GIS.Enums.WeatherSourceType,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,string,System.Nullable_System.DateTimeOffset_,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.SurfaceSolarRadiation_)'></a>

## BuildingSolarRadiationResult\(string, int, long, double, int, WeatherSourceType, string, Nullable\<DateTimeOffset\>, Nullable\<DateTimeOffset\>, string, Nullable\<DateTimeOffset\>, IEnumerable\<SurfaceSolarRadiation\>\) Constructor

Initializes a new instance of the [BuildingSolarRadiationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.BuildingSolarRadiationResult 'DiGi\.GIS\.Classes\.BuildingSolarRadiationResult') class\.

The constructor assigns the values and clones the surfaces, filtering nulls; it does not validate them. The write endpoint validates a result before storing it.

```csharp
public BuildingSolarRadiationResult(string? reference, int countyId, long buildingModelId, double radius, int solverVersion, DiGi.GIS.Enums.WeatherSourceType weatherSourceType, string? weatherSourceId, System.Nullable<System.DateTimeOffset> weatherPeriodStart, System.Nullable<System.DateTimeOffset> weatherPeriodEnd, string? userEmail, System.Nullable<System.DateTimeOffset> createdAt, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.SurfaceSolarRadiation?>? surfaceSolarRadiations);
```
#### Parameters

<a name='DiGi.GIS.Classes.BuildingSolarRadiationResult.BuildingSolarRadiationResult(string,int,long,double,int,DiGi.GIS.Enums.WeatherSourceType,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,string,System.Nullable_System.DateTimeOffset_,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.SurfaceSolarRadiation_).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The `building_2d` reference of the building\.

<a name='DiGi.GIS.Classes.BuildingSolarRadiationResult.BuildingSolarRadiationResult(string,int,long,double,int,DiGi.GIS.Enums.WeatherSourceType,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,string,System.Nullable_System.DateTimeOffset_,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.SurfaceSolarRadiation_).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The id of the county part the building is filed under\.

<a name='DiGi.GIS.Classes.BuildingSolarRadiationResult.BuildingSolarRadiationResult(string,int,long,double,int,DiGi.GIS.Enums.WeatherSourceType,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,string,System.Nullable_System.DateTimeOffset_,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.SurfaceSolarRadiation_).buildingModelId'></a>

`buildingModelId` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The id of the solved building model; a regenerated model has a new id\.

<a name='DiGi.GIS.Classes.BuildingSolarRadiationResult.BuildingSolarRadiationResult(string,int,long,double,int,DiGi.GIS.Enums.WeatherSourceType,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,string,System.Nullable_System.DateTimeOffset_,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.SurfaceSolarRadiation_).radius'></a>

`radius` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The neighbour radius, in m, as rounded by the producer \(0\.1 m\) so that it compares exactly\.

<a name='DiGi.GIS.Classes.BuildingSolarRadiationResult.BuildingSolarRadiationResult(string,int,long,double,int,DiGi.GIS.Enums.WeatherSourceType,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,string,System.Nullable_System.DateTimeOffset_,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.SurfaceSolarRadiation_).solverVersion'></a>

`solverVersion` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The version of the solver, its options and the aggregation that produced the shading factors\.

<a name='DiGi.GIS.Classes.BuildingSolarRadiationResult.BuildingSolarRadiationResult(string,int,long,double,int,DiGi.GIS.Enums.WeatherSourceType,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,string,System.Nullable_System.DateTimeOffset_,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.SurfaceSolarRadiation_).weatherSourceType'></a>

`weatherSourceType` [WeatherSourceType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.WeatherSourceType 'DiGi\.GIS\.Enums\.WeatherSourceType')

The kind of weather data the summary values were calculated from\.

<a name='DiGi.GIS.Classes.BuildingSolarRadiationResult.BuildingSolarRadiationResult(string,int,long,double,int,DiGi.GIS.Enums.WeatherSourceType,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,string,System.Nullable_System.DateTimeOffset_,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.SurfaceSolarRadiation_).weatherSourceId'></a>

`weatherSourceId` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The id of the weather source, as an invariant string: the `epw_file` id for [EPW](DiGi.GIS.Enums.md#DiGi.GIS.Enums.WeatherSourceType.EPW 'DiGi\.GIS\.Enums\.WeatherSourceType\.EPW'), the provider or station id for [Live](DiGi.GIS.Enums.md#DiGi.GIS.Enums.WeatherSourceType.Live 'DiGi\.GIS\.Enums\.WeatherSourceType\.Live')\.

<a name='DiGi.GIS.Classes.BuildingSolarRadiationResult.BuildingSolarRadiationResult(string,int,long,double,int,DiGi.GIS.Enums.WeatherSourceType,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,string,System.Nullable_System.DateTimeOffset_,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.SurfaceSolarRadiation_).weatherPeriodStart'></a>

`weatherPeriodStart` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The start of the weather period the summary covers, or null together with [weatherPeriodEnd](DiGi.GIS.Classes.md#DiGi.GIS.Classes.BuildingSolarRadiationResult.BuildingSolarRadiationResult(string,int,long,double,int,DiGi.GIS.Enums.WeatherSourceType,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,string,System.Nullable_System.DateTimeOffset_,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.SurfaceSolarRadiation_).weatherPeriodEnd 'DiGi\.GIS\.Classes\.BuildingSolarRadiationResult\.BuildingSolarRadiationResult\(string, int, long, double, int, DiGi\.GIS\.Enums\.WeatherSourceType, string, System\.Nullable\<System\.DateTimeOffset\>, System\.Nullable\<System\.DateTimeOffset\>, string, System\.Nullable\<System\.DateTimeOffset\>, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.SurfaceSolarRadiation\>\)\.weatherPeriodEnd') for a typical year\.

<a name='DiGi.GIS.Classes.BuildingSolarRadiationResult.BuildingSolarRadiationResult(string,int,long,double,int,DiGi.GIS.Enums.WeatherSourceType,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,string,System.Nullable_System.DateTimeOffset_,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.SurfaceSolarRadiation_).weatherPeriodEnd'></a>

`weatherPeriodEnd` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The end of the weather period the summary covers, or null together with [weatherPeriodStart](DiGi.GIS.Classes.md#DiGi.GIS.Classes.BuildingSolarRadiationResult.BuildingSolarRadiationResult(string,int,long,double,int,DiGi.GIS.Enums.WeatherSourceType,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,string,System.Nullable_System.DateTimeOffset_,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.SurfaceSolarRadiation_).weatherPeriodStart 'DiGi\.GIS\.Classes\.BuildingSolarRadiationResult\.BuildingSolarRadiationResult\(string, int, long, double, int, DiGi\.GIS\.Enums\.WeatherSourceType, string, System\.Nullable\<System\.DateTimeOffset\>, System\.Nullable\<System\.DateTimeOffset\>, string, System\.Nullable\<System\.DateTimeOffset\>, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.SurfaceSolarRadiation\>\)\.weatherPeriodStart') for a typical year\.

<a name='DiGi.GIS.Classes.BuildingSolarRadiationResult.BuildingSolarRadiationResult(string,int,long,double,int,DiGi.GIS.Enums.WeatherSourceType,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,string,System.Nullable_System.DateTimeOffset_,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.SurfaceSolarRadiation_).userEmail'></a>

`userEmail` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the signed\-in user who stored the result\. The server sets it from the user's token, never from a client\.

<a name='DiGi.GIS.Classes.BuildingSolarRadiationResult.BuildingSolarRadiationResult(string,int,long,double,int,DiGi.GIS.Enums.WeatherSourceType,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,string,System.Nullable_System.DateTimeOffset_,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.SurfaceSolarRadiation_).createdAt'></a>

`createdAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

When the result was stored\.

<a name='DiGi.GIS.Classes.BuildingSolarRadiationResult.BuildingSolarRadiationResult(string,int,long,double,int,DiGi.GIS.Enums.WeatherSourceType,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,string,System.Nullable_System.DateTimeOffset_,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.SurfaceSolarRadiation_).surfaceSolarRadiations'></a>

`surfaceSolarRadiations` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[SurfaceSolarRadiation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.SurfaceSolarRadiation 'DiGi\.GIS\.Classes\.SurfaceSolarRadiation')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The stored radiation of each receiving surface\. Each item is cloned and null items are skipped\.

<a name='DiGi.GIS.Classes.BuildingSolarRadiationResult.BuildingSolarRadiationResult(System.Text.Json.Nodes.JsonObject)'></a>

## BuildingSolarRadiationResult\(JsonObject\) Constructor

Initializes a new instance of the [BuildingSolarRadiationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.BuildingSolarRadiationResult 'DiGi\.GIS\.Classes\.BuildingSolarRadiationResult') class from a JSON object\.

```csharp
public BuildingSolarRadiationResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.BuildingSolarRadiationResult.BuildingSolarRadiationResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the building solar radiation data\.
### Properties

<a name='DiGi.GIS.Classes.BuildingSolarRadiationResult.BuildingModelId'></a>

## BuildingSolarRadiationResult\.BuildingModelId Property

Gets the id of the solved building model; a regenerated model has a new id, so its stored result no longer matches\.

```csharp
public long BuildingModelId { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.GIS.Classes.BuildingSolarRadiationResult.CountyId'></a>

## BuildingSolarRadiationResult\.CountyId Property

Gets the id of the county part the building is filed under\.

```csharp
public int CountyId { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.Classes.BuildingSolarRadiationResult.CreatedAt'></a>

## BuildingSolarRadiationResult\.CreatedAt Property

Gets when the result was stored, or null\.

```csharp
public System.Nullable<System.DateTimeOffset> CreatedAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.GIS.Classes.BuildingSolarRadiationResult.Radius'></a>

## BuildingSolarRadiationResult\.Radius Property

Gets the neighbour radius, in m, as rounded by the producer \(0\.1 m\) so that it compares exactly\.

```csharp
public double Radius { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.Classes.BuildingSolarRadiationResult.Reference'></a>

## BuildingSolarRadiationResult\.Reference Property

Gets the `building_2d` reference of the building\.

```csharp
public string? Reference { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.BuildingSolarRadiationResult.SolverVersion'></a>

## BuildingSolarRadiationResult\.SolverVersion Property

Gets the version of the solver, its options and the aggregation that produced the shading factors\. A stored result with an older version no longer matches\.

```csharp
public int SolverVersion { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.Classes.BuildingSolarRadiationResult.SurfaceSolarRadiations'></a>

## BuildingSolarRadiationResult\.SurfaceSolarRadiations Property

Gets clones of the stored radiation of each receiving surface, or null\.

```csharp
public System.Collections.Generic.List<DiGi.GIS.Classes.SurfaceSolarRadiation>? SurfaceSolarRadiations { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[SurfaceSolarRadiation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.SurfaceSolarRadiation 'DiGi\.GIS\.Classes\.SurfaceSolarRadiation')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.GIS.Classes.BuildingSolarRadiationResult.UserEmail'></a>

## BuildingSolarRadiationResult\.UserEmail Property

Gets the email of the signed\-in user who stored the result, or null\. The server sets it from the user's token, never from a client\.

```csharp
public string? UserEmail { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.BuildingSolarRadiationResult.WeatherPeriodEnd'></a>

## BuildingSolarRadiationResult\.WeatherPeriodEnd Property

Gets the end of the weather period the summary covers, or null \(together with [WeatherPeriodStart](DiGi.GIS.Classes.md#DiGi.GIS.Classes.BuildingSolarRadiationResult.WeatherPeriodStart 'DiGi\.GIS\.Classes\.BuildingSolarRadiationResult\.WeatherPeriodStart')\) for a typical year\.

```csharp
public System.Nullable<System.DateTimeOffset> WeatherPeriodEnd { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.GIS.Classes.BuildingSolarRadiationResult.WeatherPeriodStart'></a>

## BuildingSolarRadiationResult\.WeatherPeriodStart Property

Gets the start of the weather period the summary covers, or null \(together with [WeatherPeriodEnd](DiGi.GIS.Classes.md#DiGi.GIS.Classes.BuildingSolarRadiationResult.WeatherPeriodEnd 'DiGi\.GIS\.Classes\.BuildingSolarRadiationResult\.WeatherPeriodEnd')\) for a typical year\.

```csharp
public System.Nullable<System.DateTimeOffset> WeatherPeriodStart { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.GIS.Classes.BuildingSolarRadiationResult.WeatherSourceId'></a>

## BuildingSolarRadiationResult\.WeatherSourceId Property

Gets the id of the weather source, as an invariant string: the `epw_file` id for [EPW](DiGi.GIS.Enums.md#DiGi.GIS.Enums.WeatherSourceType.EPW 'DiGi\.GIS\.Enums\.WeatherSourceType\.EPW'), the provider or station id for [Live](DiGi.GIS.Enums.md#DiGi.GIS.Enums.WeatherSourceType.Live 'DiGi\.GIS\.Enums\.WeatherSourceType\.Live')\.

```csharp
public string? WeatherSourceId { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.BuildingSolarRadiationResult.WeatherSourceType'></a>

## BuildingSolarRadiationResult\.WeatherSourceType Property

Gets the kind of weather data the summary values were calculated from; [Undefined](DiGi.GIS.Enums.md#DiGi.GIS.Enums.WeatherSourceType.Undefined 'DiGi\.GIS\.Enums\.WeatherSourceType\.Undefined') when the member is missing\.

```csharp
public DiGi.GIS.Enums.WeatherSourceType WeatherSourceType { get; }
```

#### Property Value
[WeatherSourceType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.WeatherSourceType 'DiGi\.GIS\.Enums\.WeatherSourceType')

<a name='DiGi.GIS.Classes.ComparisonTableConversionOptions'></a>

## ComparisonTableConversionOptions Class

Provides options for the conversion of comparison tables\.

```csharp
public class ComparisonTableConversionOptions : DiGi.GIS.Classes.TableConversionOptions
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableOptions](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableoptions 'DiGi\.Core\.Classes\.SerializableOptions') → [TableConversionOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.TableConversionOptions 'DiGi\.GIS\.Classes\.TableConversionOptions') → ComparisonTableConversionOptions
### Constructors

<a name='DiGi.GIS.Classes.ComparisonTableConversionOptions.ComparisonTableConversionOptions()'></a>

## ComparisonTableConversionOptions\(\) Constructor

Initializes a new instance of the [ComparisonTableConversionOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.ComparisonTableConversionOptions 'DiGi\.GIS\.Classes\.ComparisonTableConversionOptions') class\.

```csharp
public ComparisonTableConversionOptions();
```

<a name='DiGi.GIS.Classes.ComparisonTableConversionOptions.ComparisonTableConversionOptions(DiGi.GIS.Classes.ComparisonTableConversionOptions)'></a>

## ComparisonTableConversionOptions\(ComparisonTableConversionOptions\) Constructor

Initializes a new instance of the [ComparisonTableConversionOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.ComparisonTableConversionOptions 'DiGi\.GIS\.Classes\.ComparisonTableConversionOptions') class using an existing instance of options\.

```csharp
public ComparisonTableConversionOptions(DiGi.GIS.Classes.ComparisonTableConversionOptions comparisonTableConversionOptions);
```
#### Parameters

<a name='DiGi.GIS.Classes.ComparisonTableConversionOptions.ComparisonTableConversionOptions(DiGi.GIS.Classes.ComparisonTableConversionOptions).comparisonTableConversionOptions'></a>

`comparisonTableConversionOptions` [ComparisonTableConversionOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.ComparisonTableConversionOptions 'DiGi\.GIS\.Classes\.ComparisonTableConversionOptions')

The source conversion options to copy values from\.

<a name='DiGi.GIS.Classes.ComparisonTableConversionOptions.ComparisonTableConversionOptions(System.Text.Json.Nodes.JsonObject)'></a>

## ComparisonTableConversionOptions\(JsonObject\) Constructor

Initializes a new instance of the [ComparisonTableConversionOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.ComparisonTableConversionOptions 'DiGi\.GIS\.Classes\.ComparisonTableConversionOptions') class from a JSON object\.

```csharp
public ComparisonTableConversionOptions(System.Text.Json.Nodes.JsonObject jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.ComparisonTableConversionOptions.ComparisonTableConversionOptions(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the conversion options\.
### Properties

<a name='DiGi.GIS.Classes.ComparisonTableConversionOptions.IncludeOrtoDatasComparison'></a>

## ComparisonTableConversionOptions\.IncludeOrtoDatasComparison Property

Gets or sets a value indicating whether to include orthodata comparisons in the table conversion\.

```csharp
public bool IncludeOrtoDatasComparison { get; set; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.GIS.Classes.DelegatingMathTransform'></a>

## DelegatingMathTransform Class

Hands a ProjNet mathematics object to a caller without handing over the object ProjNet damages when its direction is reversed\.

```csharp
internal sealed class DelegatingMathTransform
```

Inheritance [ProjNet\.CoordinateSystems\.Transformations\.MathTransform](https://learn.microsoft.com/en-us/dotnet/api/projnet.coordinatesystems.transformations.mathtransform 'ProjNet\.CoordinateSystems\.Transformations\.MathTransform') → DelegatingMathTransform

### Remarks

ProjNET4GeoAPI 1.4.1 `ConcatenatedTransform.Inverse()` reverses the list of steps inside the instance it is called on instead of copying it, so the forward direction of a held transformation stops working afterwards and returns nonsense without reporting anything: on this machine, transforming the Warsaw pair through a leg that had once been passed to [Inverse\(\)](DiGi.GIS.Classes.md#DiGi.GIS.Classes.DelegatingMathTransform.Inverse() 'DiGi\.GIS\.Classes\.DelegatingMathTransform\.Inverse\(\)') produced (12.335876698571296, 47.6742301256117) in place of (630388.5747769627, 489307.7984585427).
A conversion holds its transformation for a whole run, so that is silent corruption of every feature converted after the first call to [Inverse\(\)](DiGi.GIS.Classes.md#DiGi.GIS.Classes.DelegatingMathTransform.Inverse() 'DiGi\.GIS\.Classes\.DelegatingMathTransform\.Inverse\(\)').

This wrapper therefore keeps the direction of a leg fixed and builds a fresh, correctly oriented leg whenever the opposite direction is asked for, which is why the Create methods hand over a factory rather than a leg. [Invert\(\)](DiGi.GIS.Classes.md#DiGi.GIS.Classes.DelegatingMathTransform.Invert() 'DiGi\.GIS\.Classes\.DelegatingMathTransform\.Invert\(\)') is refused outright: it would reverse the wrapped leg in place for the same reason.
### Constructors

<a name='DiGi.GIS.Classes.DelegatingMathTransform.DelegatingMathTransform(System.Func_bool,IMathTransform_,bool)'></a>

## DelegatingMathTransform\(Func\<bool,IMathTransform\>, bool\) Constructor

Initializes a new instance of the [DelegatingMathTransform](DiGi.GIS.Classes.md#DiGi.GIS.Classes.DelegatingMathTransform 'DiGi\.GIS\.Classes\.DelegatingMathTransform') class, building the leg for the requested direction once\.

```csharp
internal DelegatingMathTransform(System.Func<bool,IMathTransform> legFactory, bool toTarget);
```
#### Parameters

<a name='DiGi.GIS.Classes.DelegatingMathTransform.DelegatingMathTransform(System.Func_bool,IMathTransform_,bool).legFactory'></a>

`legFactory` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[GeoAPI\.CoordinateSystems\.Transformations\.IMathTransform](https://learn.microsoft.com/en-us/dotnet/api/geoapi.coordinatesystems.transformations.imathtransform 'GeoAPI\.CoordinateSystems\.Transformations\.IMathTransform')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

Builds a fresh ProjNet leg; [true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') asks for the source\-to\-target direction, [false](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') for the opposite one\.

<a name='DiGi.GIS.Classes.DelegatingMathTransform.DelegatingMathTransform(System.Func_bool,IMathTransform_,bool).toTarget'></a>

`toTarget` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The direction of this instance\.
### Properties

<a name='DiGi.GIS.Classes.DelegatingMathTransform.DimSource'></a>

## DelegatingMathTransform\.DimSource Property

Gets the number of source ordinates of the wrapped leg\.

```csharp
public override int DimSource { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.Classes.DelegatingMathTransform.DimTarget'></a>

## DelegatingMathTransform\.DimTarget Property

Gets the number of target ordinates of the wrapped leg\.

```csharp
public override int DimTarget { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.Classes.DelegatingMathTransform.WKT'></a>

## DelegatingMathTransform\.WKT Property

Gets the well\-known text of the wrapped leg\.

```csharp
public override string WKT { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.DelegatingMathTransform.XML'></a>

## DelegatingMathTransform\.XML Property

Gets the XML form of the wrapped leg\.

```csharp
public override string XML { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Methods

<a name='DiGi.GIS.Classes.DelegatingMathTransform.Inverse()'></a>

## DelegatingMathTransform\.Inverse\(\) Method

Returns a new instance over a freshly built leg in the opposite direction, leaving this instance and the leg it wraps untouched\.

```csharp
public override IMathTransform Inverse();
```

#### Returns
[GeoAPI\.CoordinateSystems\.Transformations\.IMathTransform](https://learn.microsoft.com/en-us/dotnet/api/geoapi.coordinatesystems.transformations.imathtransform 'GeoAPI\.CoordinateSystems\.Transformations\.IMathTransform')  
The opposite direction\.

<a name='DiGi.GIS.Classes.DelegatingMathTransform.Invert()'></a>

## DelegatingMathTransform\.Invert\(\) Method

Not supported: reversing in place is exactly what corrupts a held ProjNet leg\.

```csharp
public override void Invert();
```

<a name='DiGi.GIS.Classes.DelegatingMathTransform.Transform(double[])'></a>

## DelegatingMathTransform\.Transform\(double\[\]\) Method

Converts one coordinate pair through the wrapped leg\.

```csharp
public override double[] Transform(double[] point);
```
#### Parameters

<a name='DiGi.GIS.Classes.DelegatingMathTransform.Transform(double[]).point'></a>

`point` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The source ordinates\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
The converted ordinates\.

<a name='DiGi.GIS.Classes.DirectoryExtractOptions'></a>

## DirectoryExtractOptions Class

Provides options for directory extraction processes, specifying source and destination paths along with file and directory naming conventions\.

```csharp
public class DirectoryExtractOptions : DiGi.GIS.Classes.ExtractOptions
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableOptions](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableoptions 'DiGi\.Core\.Classes\.SerializableOptions') → [ExtractOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.ExtractOptions 'DiGi\.GIS\.Classes\.ExtractOptions') → DirectoryExtractOptions
### Constructors

<a name='DiGi.GIS.Classes.DirectoryExtractOptions.DirectoryExtractOptions()'></a>

## DirectoryExtractOptions\(\) Constructor

Initializes a new instance of the [DirectoryExtractOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.DirectoryExtractOptions 'DiGi\.GIS\.Classes\.DirectoryExtractOptions') class\.

```csharp
public DirectoryExtractOptions();
```

<a name='DiGi.GIS.Classes.DirectoryExtractOptions.DirectoryExtractOptions(string,string)'></a>

## DirectoryExtractOptions\(string, string\) Constructor

Initializes a new instance of the [DirectoryExtractOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.DirectoryExtractOptions 'DiGi\.GIS\.Classes\.DirectoryExtractOptions') class with specified source and destination paths\.

```csharp
public DirectoryExtractOptions(string? sourcePath, string? destionationDirectory);
```
#### Parameters

<a name='DiGi.GIS.Classes.DirectoryExtractOptions.DirectoryExtractOptions(string,string).sourcePath'></a>

`sourcePath` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path to the source directory\.

<a name='DiGi.GIS.Classes.DirectoryExtractOptions.DirectoryExtractOptions(string,string).destionationDirectory'></a>

`destionationDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path to the destination directory\.

<a name='DiGi.GIS.Classes.DirectoryExtractOptions.DirectoryExtractOptions(System.Text.Json.Nodes.JsonObject)'></a>

## DirectoryExtractOptions\(JsonObject\) Constructor

Initializes a new instance of the [DirectoryExtractOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.DirectoryExtractOptions 'DiGi\.GIS\.Classes\.DirectoryExtractOptions') class using a JSON object\.

```csharp
public DirectoryExtractOptions(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.DirectoryExtractOptions.DirectoryExtractOptions(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject') containing the configuration options\.
### Properties

<a name='DiGi.GIS.Classes.DirectoryExtractOptions.AdministrativeAreal2DFileName'></a>

## DirectoryExtractOptions\.AdministrativeAreal2DFileName Property

Gets or sets the file name used for Administrative Areal 2D data extraction\.

```csharp
public string AdministrativeAreal2DFileName { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.DirectoryExtractOptions.AdministrativeArealsDirectoryName'></a>

## DirectoryExtractOptions\.AdministrativeArealsDirectoryName Property

Gets or sets the directory name used for storing Administrative Areals data\.

```csharp
public string AdministrativeArealsDirectoryName { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.DirectoryExtractOptions.Building2DFileName'></a>

## DirectoryExtractOptions\.Building2DFileName Property

Gets or sets the file name used for Building 2D data extraction\.

```csharp
public string Building2DFileName { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.DirectoryExtractOptions.BuildingsDirectoryName'></a>

## DirectoryExtractOptions\.BuildingsDirectoryName Property

Gets or sets the directory name used for storing Buildings data\.

```csharp
public string BuildingsDirectoryName { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.DirectoryExtractOptions.DestionationDirectory'></a>

## DirectoryExtractOptions\.DestionationDirectory Property

Gets or sets the path to the destination directory where extracted data will be stored\.

```csharp
public string? DestionationDirectory { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.DirectoryExtractOptions.SourcePath'></a>

## DirectoryExtractOptions\.SourcePath Property

Gets or sets the path to the source directory from which data is extracted\.

```csharp
public string? SourcePath { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.DirectoryExtractOptions.UpdateExisting'></a>

## DirectoryExtractOptions\.UpdateExisting Property

Gets or sets a value indicating whether existing files in the destination directory should be updated\.

```csharp
public bool UpdateExisting { get; set; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.GIS.Classes.DirectoryNamesOptions'></a>

## DirectoryNamesOptions Class

Provides options for specifying directory names\.

```csharp
public abstract class DirectoryNamesOptions : DiGi.Core.Classes.SerializableOptions
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableOptions](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableoptions 'DiGi\.Core\.Classes\.SerializableOptions') → DirectoryNamesOptions

Derived  
↳ [OrtoDatasOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasOptions 'DiGi\.GIS\.Classes\.OrtoDatasOptions')
### Constructors

<a name='DiGi.GIS.Classes.DirectoryNamesOptions.DirectoryNamesOptions()'></a>

## DirectoryNamesOptions\(\) Constructor

Initializes a new instance of the [DirectoryNamesOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.DirectoryNamesOptions 'DiGi\.GIS\.Classes\.DirectoryNamesOptions') class\.

```csharp
public DirectoryNamesOptions();
```

<a name='DiGi.GIS.Classes.DirectoryNamesOptions.DirectoryNamesOptions(DiGi.GIS.Classes.DirectoryNamesOptions)'></a>

## DirectoryNamesOptions\(DirectoryNamesOptions\) Constructor

Initializes a new instance of the [DirectoryNamesOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.DirectoryNamesOptions 'DiGi\.GIS\.Classes\.DirectoryNamesOptions') class based on an existing [DirectoryNamesOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.DirectoryNamesOptions 'DiGi\.GIS\.Classes\.DirectoryNamesOptions') instance\.

```csharp
public DirectoryNamesOptions(DiGi.GIS.Classes.DirectoryNamesOptions? directoryNamesOptions);
```
#### Parameters

<a name='DiGi.GIS.Classes.DirectoryNamesOptions.DirectoryNamesOptions(DiGi.GIS.Classes.DirectoryNamesOptions).directoryNamesOptions'></a>

`directoryNamesOptions` [DirectoryNamesOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.DirectoryNamesOptions 'DiGi\.GIS\.Classes\.DirectoryNamesOptions')

The source options to copy from\.

<a name='DiGi.GIS.Classes.DirectoryNamesOptions.DirectoryNamesOptions(System.Text.Json.Nodes.JsonObject)'></a>

## DirectoryNamesOptions\(JsonObject\) Constructor

Initializes a new instance of the [DirectoryNamesOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.DirectoryNamesOptions 'DiGi\.GIS\.Classes\.DirectoryNamesOptions') class from a JSON object\.

```csharp
public DirectoryNamesOptions(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.DirectoryNamesOptions.DirectoryNamesOptions(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the options data\.
### Properties

<a name='DiGi.GIS.Classes.DirectoryNamesOptions.DirectoryNames'></a>

## DirectoryNamesOptions\.DirectoryNames Property

Gets or sets the array of directory names\.

```csharp
public string[]? DirectoryNames { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

<a name='DiGi.GIS.Classes.DirectorySource'></a>

## DirectorySource Class

Represents a source that operates from a directory path

```csharp
public class DirectorySource : DiGi.GIS.Classes.Source, DiGi.GIS.Interfaces.ISource, DiGi.GIS.Interfaces.IGISUniqueObject, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IUniqueObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.UniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueobject 'DiGi\.Core\.Classes\.UniqueObject') → [DiGi\.Core\.Classes\.GuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject 'DiGi\.Core\.Classes\.GuidObject') → [Source](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Source 'DiGi\.GIS\.Classes\.Source') → DirectorySource

Implements [ISource](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.ISource 'DiGi\.GIS\.Interfaces\.ISource'), [IGISUniqueObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISUniqueObject 'DiGi\.GIS\.Interfaces\.IGISUniqueObject'), [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IUniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iuniqueobject 'DiGi\.Core\.Interfaces\.IUniqueObject')
### Constructors

<a name='DiGi.GIS.Classes.DirectorySource.DirectorySource(DiGi.GIS.Classes.DirectorySource)'></a>

## DirectorySource\(DirectorySource\) Constructor

Initializes a new instance of the DirectorySource class as a copy

```csharp
public DirectorySource(DiGi.GIS.Classes.DirectorySource? directorySource);
```
#### Parameters

<a name='DiGi.GIS.Classes.DirectorySource.DirectorySource(DiGi.GIS.Classes.DirectorySource).directorySource'></a>

`directorySource` [DirectorySource](DiGi.GIS.Classes.md#DiGi.GIS.Classes.DirectorySource 'DiGi\.GIS\.Classes\.DirectorySource')

The DirectorySource instance to copy from\.

<a name='DiGi.GIS.Classes.DirectorySource.DirectorySource(string)'></a>

## DirectorySource\(string\) Constructor

Initializes a new instance of the DirectorySource class

```csharp
public DirectorySource(string? directory);
```
#### Parameters

<a name='DiGi.GIS.Classes.DirectorySource.DirectorySource(string).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path to the directory\.

<a name='DiGi.GIS.Classes.DirectorySource.DirectorySource(System.Text.Json.Nodes.JsonObject)'></a>

## DirectorySource\(JsonObject\) Constructor

Initializes a new instance of the DirectorySource class from a JSON object

```csharp
public DirectorySource(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.DirectorySource.DirectorySource(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object used to initialize the instance\.
### Fields

<a name='DiGi.GIS.Classes.DirectorySource.directory'></a>

## DirectorySource\.directory Field

The internal storage for the directory path\.

```csharp
public string? directory;
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Properties

<a name='DiGi.GIS.Classes.DirectorySource.Directory'></a>

## DirectorySource\.Directory Property

Directory path

```csharp
public string? Directory { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.EPSG2180Transformation'></a>

## EPSG2180Transformation Class

An EPSG:2180 coordinate transformation that also carries the Polish domain bounding box, so a conversion can refuse a footprint that landed outside the country instead of returning plausible nonsense\.

```csharp
internal sealed class EPSG2180Transformation
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [GeoAPI\.CoordinateSystems\.Transformations\.ICoordinateTransformation](https://learn.microsoft.com/en-us/dotnet/api/geoapi.coordinatesystems.transformations.icoordinatetransformation 'GeoAPI\.CoordinateSystems\.Transformations\.ICoordinateTransformation') → EPSG2180Transformation

### Remarks

[ProjNet\.CoordinateSystems\.Transformations\.CoordinateTransformation](https://learn.microsoft.com/en-us/dotnet/api/projnet.coordinatesystems.transformations.coordinatetransformation 'ProjNet\.CoordinateSystems\.Transformations\.CoordinateTransformation') cannot be constructed by this library - its only constructor is internal in ProjNET4GeoAPI 1.4.1 - so the handle the caller holds is this type.
            It is internal, which keeps the stateful projection engine off the public anemic surface, and immutable: built once, safe to share across the threads of one run.

A transformation taken from ProjNet directly, rather than from [EPSG2180TransformationFromEPSG4326\(\)](DiGi.GIS.md#DiGi.GIS.Create.EPSG2180TransformationFromEPSG4326() 'DiGi\.GIS\.Create\.EPSG2180TransformationFromEPSG4326\(\)') or [EPSG2180TransformationFromEPSG3035\(\)](DiGi.GIS.md#DiGi.GIS.Create.EPSG2180TransformationFromEPSG3035() 'DiGi\.GIS\.Create\.EPSG2180TransformationFromEPSG3035\(\)'), still converts; it simply carries no domain, so only the finite-ordinate guard applies to it.
### Properties

<a name='DiGi.GIS.Classes.EPSG2180Transformation.AreaOfUse'></a>

## EPSG2180Transformation\.AreaOfUse Property

Gets the area of use, empty as ProjNet itself reports it for a transformation built from two coordinate systems\.

```csharp
public string AreaOfUse { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.EPSG2180Transformation.Authority'></a>

## EPSG2180Transformation\.Authority Property

Gets the authority of the target coordinate system\.

```csharp
public string Authority { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.EPSG2180Transformation.AuthorityCode'></a>

## EPSG2180Transformation\.AuthorityCode Property

Gets the code of the target coordinate system, EPSG:2180\.

```csharp
public long AuthorityCode { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.GIS.Classes.EPSG2180Transformation.MathTransform'></a>

## EPSG2180Transformation\.MathTransform Property

Gets the mathematics of the conversion: [LambertAzimuthalEqualAreaMathTransform](DiGi.GIS.Classes.md#DiGi.GIS.Classes.LambertAzimuthalEqualAreaMathTransform 'DiGi\.GIS\.Classes\.LambertAzimuthalEqualAreaMathTransform') for an EPSG:3035 source, the ProjNet transverse Mercator leg for an EPSG:4326 source\.

```csharp
public IMathTransform MathTransform { get; }
```

#### Property Value
[GeoAPI\.CoordinateSystems\.Transformations\.IMathTransform](https://learn.microsoft.com/en-us/dotnet/api/geoapi.coordinatesystems.transformations.imathtransform 'GeoAPI\.CoordinateSystems\.Transformations\.IMathTransform')

<a name='DiGi.GIS.Classes.EPSG2180Transformation.Name'></a>

## EPSG2180Transformation\.Name Property

Gets the name of the conversion\.

```csharp
public string Name { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.EPSG2180Transformation.Remarks'></a>

## EPSG2180Transformation\.Remarks Property

Gets the remarks stating what the conversion does and does not do, in particular that no datum shift is applied\.

```csharp
public string Remarks { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.EPSG2180Transformation.SourceCS'></a>

## EPSG2180Transformation\.SourceCS Property

Gets the source coordinate system\.

```csharp
public ICoordinateSystem SourceCS { get; }
```

#### Property Value
[GeoAPI\.CoordinateSystems\.ICoordinateSystem](https://learn.microsoft.com/en-us/dotnet/api/geoapi.coordinatesystems.icoordinatesystem 'GeoAPI\.CoordinateSystems\.ICoordinateSystem')

<a name='DiGi.GIS.Classes.EPSG2180Transformation.TargetCS'></a>

## EPSG2180Transformation\.TargetCS Property

Gets the target coordinate system, EPSG:2180\.

```csharp
public ICoordinateSystem TargetCS { get; }
```

#### Property Value
[GeoAPI\.CoordinateSystems\.ICoordinateSystem](https://learn.microsoft.com/en-us/dotnet/api/geoapi.coordinatesystems.icoordinatesystem 'GeoAPI\.CoordinateSystems\.ICoordinateSystem')

<a name='DiGi.GIS.Classes.EPSG2180Transformation.TransformType'></a>

## EPSG2180Transformation\.TransformType Property

Gets the operation type: both supported sources share the ETRS89 datum with EPSG:2180, so this is a conversion, not a transformation\.

```csharp
public TransformType TransformType { get; }
```

#### Property Value
[GeoAPI\.CoordinateSystems\.Transformations\.TransformType](https://learn.microsoft.com/en-us/dotnet/api/geoapi.coordinatesystems.transformations.transformtype 'GeoAPI\.CoordinateSystems\.Transformations\.TransformType')
### Methods

<a name='DiGi.GIS.Classes.EPSG2180Transformation.CreateEPSG2180Domain()'></a>

## EPSG2180Transformation\.CreateEPSG2180Domain\(\) Method

Derives the EPSG:2180 bounding box of the Polish domain by projecting the nine sample points of the geographic window \- its four corners, the midpoints of its four edges and its centre \- and padding the result by [EPSG2180DomainMargin](DiGi.GIS.Constants.md#DiGi.GIS.Constants.CoordinateSystem.EPSG2180DomainMargin 'DiGi\.GIS\.Constants\.CoordinateSystem\.EPSG2180DomainMargin')\.
The box is derived rather than hard\-coded, so the geographic window stays the only place the domain is stated\.

```csharp
internal static Envelope? CreateEPSG2180Domain();
```

#### Returns
[NetTopologySuite\.Geometries\.Envelope](https://learn.microsoft.com/en-us/dotnet/api/nettopologysuite.geometries.envelope 'NetTopologySuite\.Geometries\.Envelope')  
An [NetTopologySuite\.Geometries\.Envelope](https://learn.microsoft.com/en-us/dotnet/api/nettopologysuite.geometries.envelope 'NetTopologySuite\.Geometries\.Envelope') in EPSG:2180 metres, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') when a sample point cannot be projected\.

### Remarks
The window is stated in degrees, so it is always projected by the geographic to EPSG:2180 leg, whatever the source of the transformation the domain is attached to: handing it the composed leg of an EPSG:3035 source would project 52 as though it were 52 metres and produce a box no footprint can be inside\. The domain is a property of how Poland sits in EPSG:2180, so both sources share it\.

<a name='DiGi.GIS.Classes.EPSG2180Transformation.IsWithinDomain(double,double)'></a>

## EPSG2180Transformation\.IsWithinDomain\(double, double\) Method

Determines whether EPSG:2180 coordinates fall inside the Polish domain; a transformation without a domain accepts every finite coordinate pair\.

```csharp
internal bool IsWithinDomain(double easting, double northing);
```
#### Parameters

<a name='DiGi.GIS.Classes.EPSG2180Transformation.IsWithinDomain(double,double).easting'></a>

`easting` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The EPSG:2180 easting\.

<a name='DiGi.GIS.Classes.EPSG2180Transformation.IsWithinDomain(double,double).northing'></a>

`northing` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The EPSG:2180 northing\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
[true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') when the pair is inside the domain or no domain is known\.

<a name='DiGi.GIS.Classes.ExtractOptions'></a>

## ExtractOptions Class

Provides the base options used for data extraction processes\.

```csharp
public abstract class ExtractOptions : DiGi.Core.Classes.SerializableOptions, DiGi.GIS.Interfaces.IExtractOptions, DiGi.Core.Interfaces.IOptions, DiGi.Core.Interfaces.IObject, DiGi.GIS.Interfaces.IGISObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableOptions](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableoptions 'DiGi\.Core\.Classes\.SerializableOptions') → ExtractOptions

Derived  
↳ [DirectoryExtractOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.DirectoryExtractOptions 'DiGi\.GIS\.Classes\.DirectoryExtractOptions')

Implements [IExtractOptions](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IExtractOptions 'DiGi\.GIS\.Interfaces\.IExtractOptions'), [DiGi\.Core\.Interfaces\.IOptions](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.ioptions 'DiGi\.Core\.Interfaces\.IOptions'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject')
### Constructors

<a name='DiGi.GIS.Classes.ExtractOptions.ExtractOptions()'></a>

## ExtractOptions\(\) Constructor

Initializes a new instance of the [ExtractOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.ExtractOptions 'DiGi\.GIS\.Classes\.ExtractOptions') class\.

```csharp
public ExtractOptions();
```

<a name='DiGi.GIS.Classes.ExtractOptions.ExtractOptions(DiGi.GIS.Classes.ExtractOptions)'></a>

## ExtractOptions\(ExtractOptions\) Constructor

Initializes a new instance of the [ExtractOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.ExtractOptions 'DiGi\.GIS\.Classes\.ExtractOptions') class using an existing options object\.

```csharp
public ExtractOptions(DiGi.GIS.Classes.ExtractOptions? extractOptions);
```
#### Parameters

<a name='DiGi.GIS.Classes.ExtractOptions.ExtractOptions(DiGi.GIS.Classes.ExtractOptions).extractOptions'></a>

`extractOptions` [ExtractOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.ExtractOptions 'DiGi\.GIS\.Classes\.ExtractOptions')

The source extraction options to copy from\.

<a name='DiGi.GIS.Classes.ExtractOptions.ExtractOptions(System.Text.Json.Nodes.JsonObject)'></a>

## ExtractOptions\(JsonObject\) Constructor

Initializes a new instance of the [ExtractOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.ExtractOptions 'DiGi\.GIS\.Classes\.ExtractOptions') class from a JSON object\.

```csharp
public ExtractOptions(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.ExtractOptions.ExtractOptions(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the option values\.

<a name='DiGi.GIS.Classes.GISGuidObject2D'></a>

## GISGuidObject2D Class

Represents an abstract base class for 2D GIS objects that are identified by a GUID\.

```csharp
public abstract class GISGuidObject2D : DiGi.Core.Classes.GuidObject, DiGi.GIS.Interfaces.IGISGuidObject2D, DiGi.GIS.Interfaces.IGISGuidObject, DiGi.GIS.Interfaces.IGISUniqueObject, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IUniqueObject, DiGi.Core.Interfaces.IGuidObject, DiGi.GIS.Interfaces.IGISUniqueObject2D
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.UniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueobject 'DiGi\.Core\.Classes\.UniqueObject') → [DiGi\.Core\.Classes\.GuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject 'DiGi\.Core\.Classes\.GuidObject') → GISGuidObject2D

Derived  
↳ [Areal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Areal2D 'DiGi\.GIS\.Classes\.Areal2D')

Implements [IGISGuidObject2D](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISGuidObject2D 'DiGi\.GIS\.Interfaces\.IGISGuidObject2D'), [IGISGuidObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISGuidObject 'DiGi\.GIS\.Interfaces\.IGISGuidObject'), [IGISUniqueObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISUniqueObject 'DiGi\.GIS\.Interfaces\.IGISUniqueObject'), [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IUniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iuniqueobject 'DiGi\.Core\.Interfaces\.IUniqueObject'), [DiGi\.Core\.Interfaces\.IGuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iguidobject 'DiGi\.Core\.Interfaces\.IGuidObject'), [IGISUniqueObject2D](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISUniqueObject2D 'DiGi\.GIS\.Interfaces\.IGISUniqueObject2D')
### Constructors

<a name='DiGi.GIS.Classes.GISGuidObject2D.GISGuidObject2D(DiGi.GIS.Classes.GISGuidObject2D)'></a>

## GISGuidObject2D\(GISGuidObject2D\) Constructor

Initializes a new instance of the [GISGuidObject2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISGuidObject2D 'DiGi\.GIS\.Classes\.GISGuidObject2D') class as a copy of an existing object\.

```csharp
public GISGuidObject2D(DiGi.GIS.Classes.GISGuidObject2D? gISGuidObject2D);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISGuidObject2D.GISGuidObject2D(DiGi.GIS.Classes.GISGuidObject2D).gISGuidObject2D'></a>

`gISGuidObject2D` [GISGuidObject2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISGuidObject2D 'DiGi\.GIS\.Classes\.GISGuidObject2D')

The source object to copy from\.

<a name='DiGi.GIS.Classes.GISGuidObject2D.GISGuidObject2D(System.Guid,string)'></a>

## GISGuidObject2D\(Guid, string\) Constructor

Initializes a new instance of the [GISGuidObject2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISGuidObject2D 'DiGi\.GIS\.Classes\.GISGuidObject2D') class\.

```csharp
public GISGuidObject2D(System.Guid guid, string? reference);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISGuidObject2D.GISGuidObject2D(System.Guid,string).guid'></a>

`guid` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The unique identifier for the object\.

<a name='DiGi.GIS.Classes.GISGuidObject2D.GISGuidObject2D(System.Guid,string).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reference string associated with the object\.

<a name='DiGi.GIS.Classes.GISGuidObject2D.GISGuidObject2D(System.Text.Json.Nodes.JsonObject)'></a>

## GISGuidObject2D\(JsonObject\) Constructor

Initializes a new instance of the [GISGuidObject2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISGuidObject2D 'DiGi\.GIS\.Classes\.GISGuidObject2D') class from a JSON object\.

```csharp
public GISGuidObject2D(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISGuidObject2D.GISGuidObject2D(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the data to initialize the instance\.
### Properties

<a name='DiGi.GIS.Classes.GISGuidObject2D.Reference'></a>

## GISGuidObject2D\.Reference Property

Gets the reference identifier\.

```csharp
public string? Reference { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.GISModel'></a>

## GISModel Class

Represents a GIS model that manages unique objects such as Building2D, AdministrativeAreal2D and their relations

```csharp
public class GISModel : DiGi.Core.Relation.Classes.UniqueObjectRelationClusterModel<DiGi.GIS.Interfaces.IGISUniqueObject, DiGi.GIS.Interfaces.IGISRelation>, DiGi.GIS.Interfaces.IGISUniqueObject, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IUniqueObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.UniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueobject 'DiGi\.Core\.Classes\.UniqueObject') → [DiGi\.Core\.Classes\.GuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject 'DiGi\.Core\.Classes\.GuidObject') → [DiGi\.Core\.Classes\.GuidModel](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidmodel 'DiGi\.Core\.Classes\.GuidModel') → [DiGi\.Core\.Relation\.Classes\.UniqueObjectRelationClusterModel&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.uniqueobjectrelationclustermodel-2 'DiGi\.Core\.Relation\.Classes\.UniqueObjectRelationClusterModel\`2')[IGISUniqueObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISUniqueObject 'DiGi\.GIS\.Interfaces\.IGISUniqueObject')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.uniqueobjectrelationclustermodel-2 'DiGi\.Core\.Relation\.Classes\.UniqueObjectRelationClusterModel\`2')[IGISRelation](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISRelation 'DiGi\.GIS\.Interfaces\.IGISRelation')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.relation.classes.uniqueobjectrelationclustermodel-2 'DiGi\.Core\.Relation\.Classes\.UniqueObjectRelationClusterModel\`2') → GISModel

Implements [IGISUniqueObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISUniqueObject 'DiGi\.GIS\.Interfaces\.IGISUniqueObject'), [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IUniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iuniqueobject 'DiGi\.Core\.Interfaces\.IUniqueObject')
### Constructors

<a name='DiGi.GIS.Classes.GISModel.GISModel()'></a>

## GISModel\(\) Constructor

Initializes a new instance of the GISModel class

```csharp
public GISModel();
```

<a name='DiGi.GIS.Classes.GISModel.GISModel(DiGi.GIS.Classes.GISModel)'></a>

## GISModel\(GISModel\) Constructor

Initializes a new instance of the GISModel class by copying another instance

```csharp
public GISModel(DiGi.GIS.Classes.GISModel? gISModel);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModel.GISModel(DiGi.GIS.Classes.GISModel).gISModel'></a>

`gISModel` [GISModel](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModel 'DiGi\.GIS\.Classes\.GISModel')

The instance to copy

<a name='DiGi.GIS.Classes.GISModel.GISModel(string,DiGi.GIS.Classes.GISModel)'></a>

## GISModel\(string, GISModel\) Constructor

Initializes a new instance of the GISModel class with a reference and a source model

```csharp
public GISModel(string? reference, DiGi.GIS.Classes.GISModel? gISModel);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModel.GISModel(string,DiGi.GIS.Classes.GISModel).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

An optional reference string

<a name='DiGi.GIS.Classes.GISModel.GISModel(string,DiGi.GIS.Classes.GISModel).gISModel'></a>

`gISModel` [GISModel](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModel 'DiGi\.GIS\.Classes\.GISModel')

An optional GISModel to copy from

<a name='DiGi.GIS.Classes.GISModel.GISModel(string,DiGi.GIS.Interfaces.ISource)'></a>

## GISModel\(string, ISource\) Constructor

Initializes a new instance of the GISModel class with a reference and source

```csharp
public GISModel(string? reference, DiGi.GIS.Interfaces.ISource? source);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModel.GISModel(string,DiGi.GIS.Interfaces.ISource).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

An optional reference string

<a name='DiGi.GIS.Classes.GISModel.GISModel(string,DiGi.GIS.Interfaces.ISource).source'></a>

`source` [ISource](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.ISource 'DiGi\.GIS\.Interfaces\.ISource')

An optional source to update from

<a name='DiGi.GIS.Classes.GISModel.GISModel(System.Text.Json.Nodes.JsonObject)'></a>

## GISModel\(JsonObject\) Constructor

Initializes a new instance of the GISModel class from a JSON object

```csharp
public GISModel(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModel.GISModel(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to deserialize from
### Properties

<a name='DiGi.GIS.Classes.GISModel.Reference'></a>

## GISModel\.Reference Property

Gets the reference string for this GIS model

```csharp
public string? Reference { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Methods

<a name='DiGi.GIS.Classes.GISModel.Contains(DiGi.GIS.Classes.AdministrativeAreal2D)'></a>

## GISModel\.Contains\(AdministrativeAreal2D\) Method

Determines whether the GIS model contains the specified administrative area\.

```csharp
public bool Contains(DiGi.GIS.Classes.AdministrativeAreal2D? administrativeAreal2D);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModel.Contains(DiGi.GIS.Classes.AdministrativeAreal2D).administrativeAreal2D'></a>

`administrativeAreal2D` [AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')

The administrative area to check for existence within the model\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
[true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') if the administrative area is found in the model; otherwise, [false](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool')\.

<a name='DiGi.GIS.Classes.GISModel.Contains(DiGi.GIS.Classes.Building2D)'></a>

## GISModel\.Contains\(Building2D\) Method

Determines whether the GIS model contains the specified building\.

```csharp
public bool Contains(DiGi.GIS.Classes.Building2D? building2D);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModel.Contains(DiGi.GIS.Classes.Building2D).building2D'></a>

`building2D` [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

The building to check for existence within the model\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
[true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') if the building is found in the model; otherwise, [false](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool')\.

<a name='DiGi.GIS.Classes.GISModel.GetObject_TGISGuidObject2D_(string)'></a>

## GISModel\.GetObject\<TGISGuidObject2D\>\(string\) Method

Retrieves a GIS object of the specified type by its reference string\.

```csharp
public TGISGuidObject2D? GetObject<TGISGuidObject2D>(string? reference)
    where TGISGuidObject2D : DiGi.GIS.Classes.GISGuidObject2D;
```
#### Type parameters

<a name='DiGi.GIS.Classes.GISModel.GetObject_TGISGuidObject2D_(string).TGISGuidObject2D'></a>

`TGISGuidObject2D`

The type of GIS object to retrieve, which must derive from [GISGuidObject2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISGuidObject2D 'DiGi\.GIS\.Classes\.GISGuidObject2D')\.
#### Parameters

<a name='DiGi.GIS.Classes.GISModel.GetObject_TGISGuidObject2D_(string).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reference string of the object to be retrieved\.

#### Returns
[TGISGuidObject2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModel.GetObject_TGISGuidObject2D_(string).TGISGuidObject2D 'DiGi\.GIS\.Classes\.GISModel\.GetObject\<TGISGuidObject2D\>\(string\)\.TGISGuidObject2D')  
The matching GIS object if found; otherwise, null\.

<a name='DiGi.GIS.Classes.GISModel.GetObjects_TGISGuidObject2D_(System.Collections.Generic.IEnumerable_string_)'></a>

## GISModel\.GetObjects\<TGISGuidObject2D\>\(IEnumerable\<string\>\) Method

Retrieves a list of GIS objects of the specified type that match the provided references\.

```csharp
public System.Collections.Generic.List<TGISGuidObject2D>? GetObjects<TGISGuidObject2D>(System.Collections.Generic.IEnumerable<string?>? references)
    where TGISGuidObject2D : DiGi.GIS.Classes.GISGuidObject2D;
```
#### Type parameters

<a name='DiGi.GIS.Classes.GISModel.GetObjects_TGISGuidObject2D_(System.Collections.Generic.IEnumerable_string_).TGISGuidObject2D'></a>

`TGISGuidObject2D`

The type of GIS object to retrieve, which must derive from [GISGuidObject2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISGuidObject2D 'DiGi\.GIS\.Classes\.GISGuidObject2D')\.
#### Parameters

<a name='DiGi.GIS.Classes.GISModel.GetObjects_TGISGuidObject2D_(System.Collections.Generic.IEnumerable_string_).references'></a>

`references` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

An enumerable collection of reference strings for the objects to be retrieved\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[TGISGuidObject2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModel.GetObjects_TGISGuidObject2D_(System.Collections.Generic.IEnumerable_string_).TGISGuidObject2D 'DiGi\.GIS\.Classes\.GISModel\.GetObjects\<TGISGuidObject2D\>\(System\.Collections\.Generic\.IEnumerable\<string\>\)\.TGISGuidObject2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
A [System\.Collections\.Generic\.List&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1') containing the matching GIS objects if found; otherwise, null\.

<a name='DiGi.GIS.Classes.GISModel.GetReferences_TGISGuidObject2D_()'></a>

## GISModel\.GetReferences\<TGISGuidObject2D\>\(\) Method

Gets the references of all GIS objects of the specified type within the model\.

```csharp
public System.Collections.Generic.HashSet<string>? GetReferences<TGISGuidObject2D>()
    where TGISGuidObject2D : DiGi.GIS.Classes.GISGuidObject2D;
```
#### Type parameters

<a name='DiGi.GIS.Classes.GISModel.GetReferences_TGISGuidObject2D_().TGISGuidObject2D'></a>

`TGISGuidObject2D`

The type of GIS object to retrieve references for, which must derive from [GISGuidObject2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISGuidObject2D 'DiGi\.GIS\.Classes\.GISGuidObject2D')\.

#### Returns
[System\.Collections\.Generic\.HashSet&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')  
A [System\.Collections\.Generic\.HashSet&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1') containing the reference strings of the objects if they exist; otherwise, null\.

<a name='DiGi.GIS.Classes.GISModel.TryGetObject_TGISGuidObject2D_(string,TGISGuidObject2D)'></a>

## GISModel\.TryGetObject\<TGISGuidObject2D\>\(string, TGISGuidObject2D\) Method

Tries to retrieve a single GIS object of the specified type using its reference\.

```csharp
public bool TryGetObject<TGISGuidObject2D>(string? reference, out TGISGuidObject2D? gISGuidObject2D)
    where TGISGuidObject2D : DiGi.GIS.Classes.GISGuidObject2D;
```
#### Type parameters

<a name='DiGi.GIS.Classes.GISModel.TryGetObject_TGISGuidObject2D_(string,TGISGuidObject2D).TGISGuidObject2D'></a>

`TGISGuidObject2D`

The type of the GIS object to retrieve, which must derive from [GISGuidObject2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISGuidObject2D 'DiGi\.GIS\.Classes\.GISGuidObject2D')\.
#### Parameters

<a name='DiGi.GIS.Classes.GISModel.TryGetObject_TGISGuidObject2D_(string,TGISGuidObject2D).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reference string used to identify the object to be retrieved\.

<a name='DiGi.GIS.Classes.GISModel.TryGetObject_TGISGuidObject2D_(string,TGISGuidObject2D).gISGuidObject2D'></a>

`gISGuidObject2D` [TGISGuidObject2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModel.TryGetObject_TGISGuidObject2D_(string,TGISGuidObject2D).TGISGuidObject2D 'DiGi\.GIS\.Classes\.GISModel\.TryGetObject\<TGISGuidObject2D\>\(string, TGISGuidObject2D\)\.TGISGuidObject2D')

When this method returns, contains the retrieved object if successful; otherwise, null\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the object was successfully found and assigned to [gISGuidObject2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModel.TryGetObject_TGISGuidObject2D_(string,TGISGuidObject2D).gISGuidObject2D 'DiGi\.GIS\.Classes\.GISModel\.TryGetObject\<TGISGuidObject2D\>\(string, TGISGuidObject2D\)\.gISGuidObject2D'); otherwise, false\.

<a name='DiGi.GIS.Classes.GISModel.TryGetObjects_TGISGuidObject2D_(System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.List_TGISGuidObject2D_,int)'></a>

## GISModel\.TryGetObjects\<TGISGuidObject2D\>\(IEnumerable\<string\>, List\<TGISGuidObject2D\>, int\) Method

Tries to retrieve a list of GIS objects of the specified type that match the provided references\.

```csharp
public virtual bool TryGetObjects<TGISGuidObject2D>(System.Collections.Generic.IEnumerable<string?>? references, out System.Collections.Generic.List<TGISGuidObject2D>? gISGuidObject2Ds, int maxCount=int.MaxValue)
    where TGISGuidObject2D : DiGi.GIS.Classes.GISGuidObject2D;
```
#### Type parameters

<a name='DiGi.GIS.Classes.GISModel.TryGetObjects_TGISGuidObject2D_(System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.List_TGISGuidObject2D_,int).TGISGuidObject2D'></a>

`TGISGuidObject2D`

The type of GIS objects to retrieve, which must derive from [GISGuidObject2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISGuidObject2D 'DiGi\.GIS\.Classes\.GISGuidObject2D')\.
#### Parameters

<a name='DiGi.GIS.Classes.GISModel.TryGetObjects_TGISGuidObject2D_(System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.List_TGISGuidObject2D_,int).references'></a>

`references` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

A collection of reference strings used to identify the objects to be retrieved\.

<a name='DiGi.GIS.Classes.GISModel.TryGetObjects_TGISGuidObject2D_(System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.List_TGISGuidObject2D_,int).gISGuidObject2Ds'></a>

`gISGuidObject2Ds` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[TGISGuidObject2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModel.TryGetObjects_TGISGuidObject2D_(System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.List_TGISGuidObject2D_,int).TGISGuidObject2D 'DiGi\.GIS\.Classes\.GISModel\.TryGetObjects\<TGISGuidObject2D\>\(System\.Collections\.Generic\.IEnumerable\<string\>, System\.Collections\.Generic\.List\<TGISGuidObject2D\>, int\)\.TGISGuidObject2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

When this method returns, contains a list of the retrieved objects if successful; otherwise, null\.

<a name='DiGi.GIS.Classes.GISModel.TryGetObjects_TGISGuidObject2D_(System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.List_TGISGuidObject2D_,int).maxCount'></a>

`maxCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The maximum number of objects to retrieve from the model\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if one or more objects were successfully retrieved and assigned to [gISGuidObject2Ds](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModel.TryGetObjects_TGISGuidObject2D_(System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.List_TGISGuidObject2D_,int).gISGuidObject2Ds 'DiGi\.GIS\.Classes\.GISModel\.TryGetObjects\<TGISGuidObject2D\>\(System\.Collections\.Generic\.IEnumerable\<string\>, System\.Collections\.Generic\.List\<TGISGuidObject2D\>, int\)\.gISGuidObject2Ds'); otherwise, false\.

<a name='DiGi.GIS.Classes.GISModel.Update(DiGi.GIS.Classes.AdministrativeAreal2D)'></a>

## GISModel\.Update\(AdministrativeAreal2D\) Method

Updates the GIS model with the specified administrative area\.

```csharp
public bool Update(DiGi.GIS.Classes.AdministrativeAreal2D? administrativeAreal2D);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModel.Update(DiGi.GIS.Classes.AdministrativeAreal2D).administrativeAreal2D'></a>

`administrativeAreal2D` [AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')

The [AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D') object to be updated\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
`true` if the update was successful; otherwise, `false`\.

<a name='DiGi.GIS.Classes.GISModel.Update(DiGi.GIS.Classes.AdministrativeAreal2D,DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult)'></a>

## GISModel\.Update\(AdministrativeAreal2D, AdministrativeAreal2DGeometryCalculationResult\) Method

Updates the GIS model with the specified administrative area and its geometry calculation result, establishing a relationship between them in the relation cluster\.

```csharp
public bool Update(DiGi.GIS.Classes.AdministrativeAreal2D? administrativeAreal2D, DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult? administrativeAreal2DGeometryCalculationResult);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModel.Update(DiGi.GIS.Classes.AdministrativeAreal2D,DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult).administrativeAreal2D'></a>

`administrativeAreal2D` [AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')

The [AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D') object to be updated\.

<a name='DiGi.GIS.Classes.GISModel.Update(DiGi.GIS.Classes.AdministrativeAreal2D,DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult).administrativeAreal2DGeometryCalculationResult'></a>

`administrativeAreal2DGeometryCalculationResult` [AdministrativeAreal2DGeometryCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult 'DiGi\.GIS\.Classes\.AdministrativeAreal2DGeometryCalculationResult')

The [AdministrativeAreal2DGeometryCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DGeometryCalculationResult 'DiGi\.GIS\.Classes\.AdministrativeAreal2DGeometryCalculationResult') object to be associated with the administrative area\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
`true` if the update and relationship establishment were successful; otherwise, `false`\.

<a name='DiGi.GIS.Classes.GISModel.Update(DiGi.GIS.Classes.AdministrativeAreal2D,DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationResult)'></a>

## GISModel\.Update\(AdministrativeAreal2D, AdministrativeAreal2DStatisticalUnitsCalculcationResult\) Method

Updates the GIS model with the specified administrative area and its corresponding statistical units calculation result, establishing a relationship between them in the relation cluster\.

```csharp
public bool Update(DiGi.GIS.Classes.AdministrativeAreal2D? administrativeAreal2D, DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationResult? administrativeAreal2DStatisticalUnitCalculcationResult);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModel.Update(DiGi.GIS.Classes.AdministrativeAreal2D,DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationResult).administrativeAreal2D'></a>

`administrativeAreal2D` [AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')

The `AdministrativeAreal2D` object to be updated\.

<a name='DiGi.GIS.Classes.GISModel.Update(DiGi.GIS.Classes.AdministrativeAreal2D,DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationResult).administrativeAreal2DStatisticalUnitCalculcationResult'></a>

`administrativeAreal2DStatisticalUnitCalculcationResult` [AdministrativeAreal2DStatisticalUnitsCalculcationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2DStatisticalUnitsCalculcationResult 'DiGi\.GIS\.Classes\.AdministrativeAreal2DStatisticalUnitsCalculcationResult')

The `AdministrativeAreal2DStatisticalUnitsCalculcationResult` object to be associated with the administrative area\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
`true` if the update and relationship establishment were successful; otherwise, `false`\.

<a name='DiGi.GIS.Classes.GISModel.Update(DiGi.GIS.Classes.AdministrativeAreal2D,DiGi.GIS.Classes.OccupancyCalculationResult)'></a>

## GISModel\.Update\(AdministrativeAreal2D, OccupancyCalculationResult\) Method

Updates the GIS model with the specified administrative area and its occupancy calculation result, establishing a relationship between them in the relation cluster\.

```csharp
public bool Update(DiGi.GIS.Classes.AdministrativeAreal2D? administrativeAreal2D, DiGi.GIS.Classes.OccupancyCalculationResult? occupancyCalculationResult);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModel.Update(DiGi.GIS.Classes.AdministrativeAreal2D,DiGi.GIS.Classes.OccupancyCalculationResult).administrativeAreal2D'></a>

`administrativeAreal2D` [AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')

The `AdministrativeAreal2D` object to be updated\.

<a name='DiGi.GIS.Classes.GISModel.Update(DiGi.GIS.Classes.AdministrativeAreal2D,DiGi.GIS.Classes.OccupancyCalculationResult).occupancyCalculationResult'></a>

`occupancyCalculationResult` [OccupancyCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OccupancyCalculationResult 'DiGi\.GIS\.Classes\.OccupancyCalculationResult')

The `OccupancyCalculationResult` object to be associated with the administrative area\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
`true` if the update and relationship establishment were successful; otherwise, `false`\.

<a name='DiGi.GIS.Classes.GISModel.Update(DiGi.GIS.Classes.AdministrativeAreal2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AdministrativeAreal2D_)'></a>

## GISModel\.Update\(AdministrativeAreal2D, IEnumerable\<AdministrativeAreal2D\>\) Method

Updates the relationship between a specific administrative area and its associated collection of related administrative areas within the GIS model's relation cluster\.

```csharp
public bool Update(DiGi.GIS.Classes.AdministrativeAreal2D administrativeAreal2D, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.AdministrativeAreal2D> administrativeAreal2Ds);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModel.Update(DiGi.GIS.Classes.AdministrativeAreal2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AdministrativeAreal2D_).administrativeAreal2D'></a>

`administrativeAreal2D` [AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')

The primary administrative area object to be updated\.

<a name='DiGi.GIS.Classes.GISModel.Update(DiGi.GIS.Classes.AdministrativeAreal2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AdministrativeAreal2D_).administrativeAreal2Ds'></a>

`administrativeAreal2Ds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The collection of related administrative area objects to associate with the primary area\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
`true` if the relationship was successfully updated or removed; otherwise, `false`\.

<a name='DiGi.GIS.Classes.GISModel.Update(DiGi.GIS.Classes.AdministrativeAreal2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_)'></a>

## GISModel\.Update\(AdministrativeAreal2D, IEnumerable\<Building2D\>\) Method

Updates the relationship between a specific administrative area and its associated collection of 2D buildings within the GIS model's relation cluster\.

```csharp
public bool Update(DiGi.GIS.Classes.AdministrativeAreal2D? administrativeAreal2D, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.Building2D>? building2Ds);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModel.Update(DiGi.GIS.Classes.AdministrativeAreal2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_).administrativeAreal2D'></a>

`administrativeAreal2D` [AdministrativeAreal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.AdministrativeAreal2D 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')

The administrative area object to be updated or used as the primary entity in the relation\.

<a name='DiGi.GIS.Classes.GISModel.Update(DiGi.GIS.Classes.AdministrativeAreal2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.Building2D_).building2Ds'></a>

`building2Ds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

A collection of 2D building objects associated with the specified administrative area\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
`true` if the relationship was successfully updated or removed; otherwise, `false`\.

<a name='DiGi.GIS.Classes.GISModel.Update(DiGi.GIS.Classes.Building2D)'></a>

## GISModel\.Update\(Building2D\) Method

Updates the GIS model with the specified building\.

```csharp
public bool Update(DiGi.GIS.Classes.Building2D? building2D);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModel.Update(DiGi.GIS.Classes.Building2D).building2D'></a>

`building2D` [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

The [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D') object to be updated\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
`true` if the update was successful; otherwise, `false`\.

<a name='DiGi.GIS.Classes.GISModel.Update(DiGi.GIS.Classes.Building2D,DiGi.GIS.Classes.Building2DConstructionDateCalculationResult)'></a>

## GISModel\.Update\(Building2D, Building2DConstructionDateCalculationResult\) Method

Updates the GIS model with the specified building and its associated construction date calculation result, establishing or updating the relation between them\.

```csharp
public bool Update(DiGi.GIS.Classes.Building2D? building2D, DiGi.GIS.Classes.Building2DConstructionDateCalculationResult? building2DConstructionDateCalculationResult);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModel.Update(DiGi.GIS.Classes.Building2D,DiGi.GIS.Classes.Building2DConstructionDateCalculationResult).building2D'></a>

`building2D` [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

The 2D building object to be updated in the model\.

<a name='DiGi.GIS.Classes.GISModel.Update(DiGi.GIS.Classes.Building2D,DiGi.GIS.Classes.Building2DConstructionDateCalculationResult).building2DConstructionDateCalculationResult'></a>

`building2DConstructionDateCalculationResult` [Building2DConstructionDateCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DConstructionDateCalculationResult 'DiGi\.GIS\.Classes\.Building2DConstructionDateCalculationResult')

The construction date calculation result to be associated with the building\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
`true` if the update was successful; otherwise, `false` if either provided parameter is null\.

<a name='DiGi.GIS.Classes.GISModel.Update(DiGi.GIS.Classes.Building2D,DiGi.GIS.Classes.Building2DExternalReferenceGuidResult)'></a>

## GISModel\.Update\(Building2D, Building2DExternalReferenceGuidResult\) Method

Updates the GIS model with the specified building and its external reference GUID result, establishing or updating the relationship between them within the relation cluster\.

```csharp
public bool Update(DiGi.GIS.Classes.Building2D? building2D, DiGi.GIS.Classes.Building2DExternalReferenceGuidResult? building2DExternalReferenceUniqueResult);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModel.Update(DiGi.GIS.Classes.Building2D,DiGi.GIS.Classes.Building2DExternalReferenceGuidResult).building2D'></a>

`building2D` [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

The 2D building object to be updated\.

<a name='DiGi.GIS.Classes.GISModel.Update(DiGi.GIS.Classes.Building2D,DiGi.GIS.Classes.Building2DExternalReferenceGuidResult).building2DExternalReferenceUniqueResult'></a>

`building2DExternalReferenceUniqueResult` [Building2DExternalReferenceGuidResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DExternalReferenceGuidResult 'DiGi\.GIS\.Classes\.Building2DExternalReferenceGuidResult')

The unique external reference GUID result associated with the building\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
`true` if the update was successful; otherwise, `false`\.

<a name='DiGi.GIS.Classes.GISModel.Update(DiGi.GIS.Classes.Building2D,DiGi.GIS.Classes.Building2DGeometryCalculationResult)'></a>

## GISModel\.Update\(Building2D, Building2DGeometryCalculationResult\) Method

Updates the GIS model with the specified building and its geometry calculation result, establishing a relationship between them in the relation cluster\.

```csharp
public bool Update(DiGi.GIS.Classes.Building2D? building2D, DiGi.GIS.Classes.Building2DGeometryCalculationResult? building2DGeometryCalculationResult);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModel.Update(DiGi.GIS.Classes.Building2D,DiGi.GIS.Classes.Building2DGeometryCalculationResult).building2D'></a>

`building2D` [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

The [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D') object to be updated\.

<a name='DiGi.GIS.Classes.GISModel.Update(DiGi.GIS.Classes.Building2D,DiGi.GIS.Classes.Building2DGeometryCalculationResult).building2DGeometryCalculationResult'></a>

`building2DGeometryCalculationResult` [Building2DGeometryCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DGeometryCalculationResult 'DiGi\.GIS\.Classes\.Building2DGeometryCalculationResult')

The [Building2DGeometryCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2DGeometryCalculationResult 'DiGi\.GIS\.Classes\.Building2DGeometryCalculationResult') object to be associated with the building\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
`true` if the update and relationship establishment were successful; otherwise, `false`\.

<a name='DiGi.GIS.Classes.GISModel.Update(DiGi.GIS.Classes.Building2D,DiGi.GIS.Classes.OccupancyCalculationResult)'></a>

## GISModel\.Update\(Building2D, OccupancyCalculationResult\) Method

Updates the GIS model with the specified building and its corresponding occupancy calculation result, establishing a relationship between them in the relation cluster\.

```csharp
public bool Update(DiGi.GIS.Classes.Building2D? building2D, DiGi.GIS.Classes.OccupancyCalculationResult? occupancyCalculationResult);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModel.Update(DiGi.GIS.Classes.Building2D,DiGi.GIS.Classes.OccupancyCalculationResult).building2D'></a>

`building2D` [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

The `Building2D` object to be updated\.

<a name='DiGi.GIS.Classes.GISModel.Update(DiGi.GIS.Classes.Building2D,DiGi.GIS.Classes.OccupancyCalculationResult).occupancyCalculationResult'></a>

`occupancyCalculationResult` [OccupancyCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OccupancyCalculationResult 'DiGi\.GIS\.Classes\.OccupancyCalculationResult')

The `OccupancyCalculationResult` object to be associated with the building\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
`true` if the update and relationship establishment were successful; otherwise, `false`\.

<a name='DiGi.GIS.Classes.GISModel.Update(DiGi.GIS.Interfaces.ISource)'></a>

## GISModel\.Update\(ISource\) Method

Updates the GIS model using the specified source\.

```csharp
public bool Update(DiGi.GIS.Interfaces.ISource? source);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModel.Update(DiGi.GIS.Interfaces.ISource).source'></a>

`source` [ISource](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.ISource 'DiGi\.GIS\.Interfaces\.ISource')

The [ISource](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.ISource 'DiGi\.GIS\.Interfaces\.ISource') object to be updated in the model\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
`true` if the update was successful; otherwise, `false`\.

<a name='DiGi.GIS.Classes.GISModelAreal2DReference'></a>

## GISModelAreal2DReference Class

Represents a reference to an areal 2D object within a GIS model\.

```csharp
public class GISModelAreal2DReference : DiGi.Core.Classes.SerializableObject, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.ISerializableReference, DiGi.Core.Interfaces.IReference, System.IEquatable<DiGi.Core.Interfaces.IReference>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → GISModelAreal2DReference

Implements [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.ISerializableReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializablereference 'DiGi\.Core\.Interfaces\.ISerializableReference'), [DiGi\.Core\.Interfaces\.IReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.ireference 'DiGi\.Core\.Interfaces\.IReference'), [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[DiGi\.Core\.Interfaces\.IReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.ireference 'DiGi\.Core\.Interfaces\.IReference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

### Example
Renders and parses \(via [DiGi\.Core\.Query\.TryParse\(System\.String,DiGi\.Core\.Interfaces\.IReference@\)](https://learn.microsoft.com/en-us/dotnet/api/digi.core.query.tryparse#digi-core-query-tryparse(system-string-digi-core-interfaces-ireference@) 'DiGi\.Core\.Query\.TryParse\(System\.String,DiGi\.Core\.Interfaces\.IReference@\)')\) as the discriminator, the
GIS model reference, then the areal 2D reference:

```csharp
GISModelAreal2D::SomeModel::SomeAreal
```
### Constructors

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.GISModelAreal2DReference(DiGi.GIS.Classes.GISModelAreal2DReference)'></a>

## GISModelAreal2DReference\(GISModelAreal2DReference\) Constructor

Initializes a new instance of the GISModelAreal2DReference class as a copy of an existing instance\.

```csharp
public GISModelAreal2DReference(DiGi.GIS.Classes.GISModelAreal2DReference gISModelAreal2DReference);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.GISModelAreal2DReference(DiGi.GIS.Classes.GISModelAreal2DReference).gISModelAreal2DReference'></a>

`gISModelAreal2DReference` [GISModelAreal2DReference](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelAreal2DReference 'DiGi\.GIS\.Classes\.GISModelAreal2DReference')

The source instance to copy from\.

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.GISModelAreal2DReference(string,string)'></a>

## GISModelAreal2DReference\(string, string\) Constructor

Initializes a new instance of the GISModelAreal2DReference class\.

```csharp
public GISModelAreal2DReference(string? gISModelReference, string? areal2DReference);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.GISModelAreal2DReference(string,string).gISModelReference'></a>

`gISModelReference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reference to the GIS model\.

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.GISModelAreal2DReference(string,string).areal2DReference'></a>

`areal2DReference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reference to the areal 2D object\.

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.GISModelAreal2DReference(System.Text.Json.Nodes.JsonObject)'></a>

## GISModelAreal2DReference\(JsonObject\) Constructor

Initializes a new instance of the GISModelAreal2DReference class from a JSON object\.

```csharp
public GISModelAreal2DReference(System.Text.Json.Nodes.JsonObject jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.GISModelAreal2DReference(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the reference data\.
### Properties

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.Areal2DReference'></a>

## GISModelAreal2DReference\.Areal2DReference Property

Gets the reference to the areal 2D object\.

```csharp
public string? Areal2DReference { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.GISModelReference'></a>

## GISModelAreal2DReference\.GISModelReference Property

Gets the reference to the GIS model\.

```csharp
public string? GISModelReference { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Methods

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.Clone()'></a>

## GISModelAreal2DReference\.Clone\(\) Method

Creates a clone of this instance\.

```csharp
public override DiGi.Core.Interfaces.ISerializableObject? Clone();
```

Implements [Clone\(\)](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1.clone 'DiGi\.Core\.Interfaces\.ICloneableObject\`1\.Clone')

#### Returns
[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')  
A new GISModelAreal2DReference instance that is a copy of the current instance\.

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.Equals(DiGi.Core.Interfaces.IReference)'></a>

## GISModelAreal2DReference\.Equals\(IReference\) Method

Indicates whether this instance equals a given reference\.

```csharp
public bool Equals(DiGi.Core.Interfaces.IReference? reference);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.Equals(DiGi.Core.Interfaces.IReference).reference'></a>

`reference` [DiGi\.Core\.Interfaces\.IReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.ireference 'DiGi\.Core\.Interfaces\.IReference')

The reference to compare with this instance\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the instances are equal; otherwise, false\.

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.Equals(object)'></a>

## GISModelAreal2DReference\.Equals\(object\) Method

Indicates whether this instance equals a given object\.

```csharp
public override bool Equals(object? obj);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.Equals(object).obj'></a>

`obj` [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object')

The object to compare with this instance\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the objects are equal; otherwise, false\.

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.GetHashCode()'></a>

## GISModelAreal2DReference\.GetHashCode\(\) Method

Returns the hash code for this instance\.

```csharp
public override int GetHashCode();
```

#### Returns
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')  
A 32\-bit signed integer hash code\.

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.ToString()'></a>

## GISModelAreal2DReference\.ToString\(\) Method

Returns the reference string: this type's discriminator, the GIS model reference, then the areal 2D reference\.

```csharp
public override string ToString();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
A string representing the GIS model and areal 2D references\.

### Remarks
This type renders its own string by hand\. It derives from
[DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') and implements [DiGi\.Core\.Interfaces\.ISerializableReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializablereference 'DiGi\.Core\.Interfaces\.ISerializableReference')
directly, rather than deriving from [DiGi\.Core\.Classes\.SerializableReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializablereference 'DiGi\.Core\.Classes\.SerializableReference'), so it does not
inherit the sealed ToString that guarantees the grammar\. Keep this in step with
[DiGi\.Core\.Convert\.ToSystem\_String\(System\.Type,System\.Collections\.Generic\.IEnumerable\{System\.String\}\)](https://learn.microsoft.com/en-us/dotnet/api/digi.core.convert.tosystem_string#digi-core-convert-tosystem_string(system-type-system-collections-generic-ienumerable{system-string}) 'DiGi\.Core\.Convert\.ToSystem\_String\(System\.Type,System\.Collections\.Generic\.IEnumerable\{System\.String\}\)')
and with its factory in Create/GISModelAreal2DReference\.cs; the ReferenceKind facts assert it still
round\-trips\.
### Operators

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.op_Equality(DiGi.GIS.Classes.GISModelAreal2DReference,DiGi.Core.Interfaces.ISerializableReference)'></a>

## GISModelAreal2DReference\.operator ==\(GISModelAreal2DReference, ISerializableReference\) Operator

Determines whether the specified GISModelAreal2DReference and ISerializableReference are equal\.

```csharp
public static bool operator ==(DiGi.GIS.Classes.GISModelAreal2DReference gISModelAreal2DReference_1, DiGi.Core.Interfaces.ISerializableReference @object);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.op_Equality(DiGi.GIS.Classes.GISModelAreal2DReference,DiGi.Core.Interfaces.ISerializableReference).gISModelAreal2DReference_1'></a>

`gISModelAreal2DReference_1` [GISModelAreal2DReference](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelAreal2DReference 'DiGi\.GIS\.Classes\.GISModelAreal2DReference')

The first reference\.

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.op_Equality(DiGi.GIS.Classes.GISModelAreal2DReference,DiGi.Core.Interfaces.ISerializableReference).object'></a>

`object` [DiGi\.Core\.Interfaces\.ISerializableReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializablereference 'DiGi\.Core\.Interfaces\.ISerializableReference')

The second reference\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the references are equal; otherwise, false\.

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.op_Equality(DiGi.GIS.Classes.GISModelAreal2DReference,DiGi.GIS.Classes.GISModelAreal2DReference)'></a>

## GISModelAreal2DReference\.operator ==\(GISModelAreal2DReference, GISModelAreal2DReference\) Operator

Determines whether the specified two GISModelAreal2DReference instances are equal\.

```csharp
public static bool operator ==(DiGi.GIS.Classes.GISModelAreal2DReference gISModelAreal2DReference_1, DiGi.GIS.Classes.GISModelAreal2DReference gISModelAreal2DReference_2);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.op_Equality(DiGi.GIS.Classes.GISModelAreal2DReference,DiGi.GIS.Classes.GISModelAreal2DReference).gISModelAreal2DReference_1'></a>

`gISModelAreal2DReference_1` [GISModelAreal2DReference](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelAreal2DReference 'DiGi\.GIS\.Classes\.GISModelAreal2DReference')

The first reference\.

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.op_Equality(DiGi.GIS.Classes.GISModelAreal2DReference,DiGi.GIS.Classes.GISModelAreal2DReference).gISModelAreal2DReference_2'></a>

`gISModelAreal2DReference_2` [GISModelAreal2DReference](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelAreal2DReference 'DiGi\.GIS\.Classes\.GISModelAreal2DReference')

The second reference\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the references are equal; otherwise, false\.

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.op_Equality(DiGi.GIS.Classes.GISModelAreal2DReference,object)'></a>

## GISModelAreal2DReference\.operator ==\(GISModelAreal2DReference, object\) Operator

Determines whether the specified GISModelAreal2DReference and object are equal\.

```csharp
public static bool operator ==(DiGi.GIS.Classes.GISModelAreal2DReference gISModelAreal2DReference_1, object @object);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.op_Equality(DiGi.GIS.Classes.GISModelAreal2DReference,object).gISModelAreal2DReference_1'></a>

`gISModelAreal2DReference_1` [GISModelAreal2DReference](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelAreal2DReference 'DiGi\.GIS\.Classes\.GISModelAreal2DReference')

The first reference\.

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.op_Equality(DiGi.GIS.Classes.GISModelAreal2DReference,object).object'></a>

`object` [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object')

The second object\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the references are equal; otherwise, false\.

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.op_Equality(object,DiGi.GIS.Classes.GISModelAreal2DReference)'></a>

## GISModelAreal2DReference\.operator ==\(object, GISModelAreal2DReference\) Operator

Determines whether the specified object and GISModelAreal2DReference are equal\.

```csharp
public static bool operator ==(object serializableReference_1, DiGi.GIS.Classes.GISModelAreal2DReference gISModelAreal2DReference_1);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.op_Equality(object,DiGi.GIS.Classes.GISModelAreal2DReference).serializableReference_1'></a>

`serializableReference_1` [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object')

The first object\.

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.op_Equality(object,DiGi.GIS.Classes.GISModelAreal2DReference).gISModelAreal2DReference_1'></a>

`gISModelAreal2DReference_1` [GISModelAreal2DReference](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelAreal2DReference 'DiGi\.GIS\.Classes\.GISModelAreal2DReference')

The second reference\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the references are equal; otherwise, false\.

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.op_Inequality(DiGi.GIS.Classes.GISModelAreal2DReference,DiGi.Core.Interfaces.ISerializableReference)'></a>

## GISModelAreal2DReference\.operator \!=\(GISModelAreal2DReference, ISerializableReference\) Operator

Determines whether the specified GISModelAreal2DReference and ISerializableReference are not equal\.

```csharp
public static bool operator !=(DiGi.GIS.Classes.GISModelAreal2DReference gISModelAreal2DReference_1, DiGi.Core.Interfaces.ISerializableReference @object);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.op_Inequality(DiGi.GIS.Classes.GISModelAreal2DReference,DiGi.Core.Interfaces.ISerializableReference).gISModelAreal2DReference_1'></a>

`gISModelAreal2DReference_1` [GISModelAreal2DReference](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelAreal2DReference 'DiGi\.GIS\.Classes\.GISModelAreal2DReference')

The first reference\.

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.op_Inequality(DiGi.GIS.Classes.GISModelAreal2DReference,DiGi.Core.Interfaces.ISerializableReference).object'></a>

`object` [DiGi\.Core\.Interfaces\.ISerializableReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializablereference 'DiGi\.Core\.Interfaces\.ISerializableReference')

The second reference\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the references are not equal; otherwise, false\.

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.op_Inequality(DiGi.GIS.Classes.GISModelAreal2DReference,DiGi.GIS.Classes.GISModelAreal2DReference)'></a>

## GISModelAreal2DReference\.operator \!=\(GISModelAreal2DReference, GISModelAreal2DReference\) Operator

Determines whether the specified two GISModelAreal2DReference instances are not equal\.

```csharp
public static bool operator !=(DiGi.GIS.Classes.GISModelAreal2DReference gISModelAreal2DReference_1, DiGi.GIS.Classes.GISModelAreal2DReference gISModelAreal2DReference_2);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.op_Inequality(DiGi.GIS.Classes.GISModelAreal2DReference,DiGi.GIS.Classes.GISModelAreal2DReference).gISModelAreal2DReference_1'></a>

`gISModelAreal2DReference_1` [GISModelAreal2DReference](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelAreal2DReference 'DiGi\.GIS\.Classes\.GISModelAreal2DReference')

The first reference\.

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.op_Inequality(DiGi.GIS.Classes.GISModelAreal2DReference,DiGi.GIS.Classes.GISModelAreal2DReference).gISModelAreal2DReference_2'></a>

`gISModelAreal2DReference_2` [GISModelAreal2DReference](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelAreal2DReference 'DiGi\.GIS\.Classes\.GISModelAreal2DReference')

The second reference\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the references are not equal; otherwise, false\.

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.op_Inequality(DiGi.GIS.Classes.GISModelAreal2DReference,object)'></a>

## GISModelAreal2DReference\.operator \!=\(GISModelAreal2DReference, object\) Operator

Determines whether the specified GISModelAreal2DReference and object are not equal\.

```csharp
public static bool operator !=(DiGi.GIS.Classes.GISModelAreal2DReference gISModelAreal2DReference_1, object @object);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.op_Inequality(DiGi.GIS.Classes.GISModelAreal2DReference,object).gISModelAreal2DReference_1'></a>

`gISModelAreal2DReference_1` [GISModelAreal2DReference](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelAreal2DReference 'DiGi\.GIS\.Classes\.GISModelAreal2DReference')

The first reference\.

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.op_Inequality(DiGi.GIS.Classes.GISModelAreal2DReference,object).object'></a>

`object` [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object')

The second object\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the references are not equal; otherwise, false\.

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.op_Inequality(object,DiGi.GIS.Classes.GISModelAreal2DReference)'></a>

## GISModelAreal2DReference\.operator \!=\(object, GISModelAreal2DReference\) Operator

Determines whether the specified object and GISModelAreal2DReference are not equal\.

```csharp
public static bool operator !=(object serializableReference_1, DiGi.GIS.Classes.GISModelAreal2DReference gISModelAreal2DReference_2);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.op_Inequality(object,DiGi.GIS.Classes.GISModelAreal2DReference).serializableReference_1'></a>

`serializableReference_1` [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object')

The first object\.

<a name='DiGi.GIS.Classes.GISModelAreal2DReference.op_Inequality(object,DiGi.GIS.Classes.GISModelAreal2DReference).gISModelAreal2DReference_2'></a>

`gISModelAreal2DReference_2` [GISModelAreal2DReference](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelAreal2DReference 'DiGi\.GIS\.Classes\.GISModelAreal2DReference')

The second reference\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the references are not equal; otherwise, false\.

<a name='DiGi.GIS.Classes.GISModelFile'></a>

## GISModelFile Class

Represents a GIS model file that stores GIS model data with external reference support

```csharp
public class GISModelFile : DiGi.Core.IO.File.Classes.ValueFile<DiGi.GIS.Classes.GISModel>, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.IO\.File\.Classes\.File](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.file.classes.file 'DiGi\.Core\.IO\.File\.Classes\.File') → [DiGi\.Core\.IO\.File\.Classes\.ValueFile&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.file.classes.valuefile-1 'DiGi\.Core\.IO\.File\.Classes\.ValueFile\`1')[GISModel](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModel 'DiGi\.GIS\.Classes\.GISModel')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.file.classes.valuefile-1 'DiGi\.Core\.IO\.File\.Classes\.ValueFile\`1') → GISModelFile

Implements [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.GIS.Classes.GISModelFile.GISModelFile(DiGi.GIS.Classes.GISModelFile)'></a>

## GISModelFile\(GISModelFile\) Constructor

Initializes a new instance of the GISModelFile class by copying another instance

```csharp
public GISModelFile(DiGi.GIS.Classes.GISModelFile? gISModelFile);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModelFile.GISModelFile(DiGi.GIS.Classes.GISModelFile).gISModelFile'></a>

`gISModelFile` [GISModelFile](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelFile 'DiGi\.GIS\.Classes\.GISModelFile')

The source GIS model file to copy from\.

<a name='DiGi.GIS.Classes.GISModelFile.GISModelFile(string)'></a>

## GISModelFile\(string\) Constructor

Initializes a new instance of the GISModelFile class from the specified path

```csharp
public GISModelFile(string? path);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModelFile.GISModelFile(string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file system path to the GIS model file\.

<a name='DiGi.GIS.Classes.GISModelFile.GISModelFile(System.Text.Json.Nodes.JsonObject)'></a>

## GISModelFile\(JsonObject\) Constructor

Initializes a new instance of the GISModelFile class from a JSON object

```csharp
public GISModelFile(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModelFile.GISModelFile(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the data for the GIS model file\.
### Properties

<a name='DiGi.GIS.Classes.GISModelFile.GuidExternalReference'></a>

## GISModelFile\.GuidExternalReference Property

Gets the external reference for this GIS model file

```csharp
public DiGi.Core.Classes.GuidExternalReference? GuidExternalReference { get; }
```

#### Property Value
[DiGi\.Core\.Classes\.GuidExternalReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidexternalreference 'DiGi\.Core\.Classes\.GuidExternalReference')

<a name='DiGi.GIS.Classes.GISModelFileGuidObjectReference'></a>

## GISModelFileGuidObjectReference Class

Represents a reference to a GUID object within a GIS model file

```csharp
public class GISModelFileGuidObjectReference : DiGi.Core.Classes.SerializableReference, DiGi.Core.Interfaces.IComplexReference, DiGi.Core.Interfaces.IReference, DiGi.Core.Interfaces.IObject, System.IEquatable<DiGi.Core.Interfaces.IReference>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializablereference 'DiGi\.Core\.Classes\.SerializableReference') → GISModelFileGuidObjectReference

Implements [DiGi\.Core\.Interfaces\.IComplexReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icomplexreference 'DiGi\.Core\.Interfaces\.IComplexReference'), [DiGi\.Core\.Interfaces\.IReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.ireference 'DiGi\.Core\.Interfaces\.IReference'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[DiGi\.Core\.Interfaces\.IReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.ireference 'DiGi\.Core\.Interfaces\.IReference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

### Example
Renders and parses \(via [DiGi\.Core\.Query\.TryParse\(System\.String,DiGi\.Core\.Interfaces\.IReference@\)](https://learn.microsoft.com/en-us/dotnet/api/digi.core.query.tryparse#digi-core-query-tryparse(system-string-digi-core-interfaces-ireference@) 'DiGi\.Core\.Query\.TryParse\(System\.String,DiGi\.Core\.Interfaces\.IReference@\)')\) as the discriminator, the
nested GIS model file reference, then the nested object reference:

```csharp
GISModelFileGuidObject::(GuidExternal::Revit::(Guid::(Type::DiGi.GIS.Classes.Building2D,DiGi.GIS)::0f8fad5bd9cb469fa16570867728950e))::(Guid::(Type::DiGi.GIS.Classes.Building2D,DiGi.GIS)::a63dd7bf98e344deb0070e326ea0384c)
```
### Constructors

<a name='DiGi.GIS.Classes.GISModelFileGuidObjectReference.GISModelFileGuidObjectReference(DiGi.Core.Classes.GuidExternalReference,DiGi.Core.Classes.GuidReference)'></a>

## GISModelFileGuidObjectReference\(GuidExternalReference, GuidReference\) Constructor

Initializes a new instance of the [GISModelFileGuidObjectReference](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelFileGuidObjectReference 'DiGi\.GIS\.Classes\.GISModelFileGuidObjectReference') class\.

```csharp
public GISModelFileGuidObjectReference(DiGi.Core.Classes.GuidExternalReference? guidExternalReference, DiGi.Core.Classes.GuidReference? guidReference);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModelFileGuidObjectReference.GISModelFileGuidObjectReference(DiGi.Core.Classes.GuidExternalReference,DiGi.Core.Classes.GuidReference).guidExternalReference'></a>

`guidExternalReference` [DiGi\.Core\.Classes\.GuidExternalReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidexternalreference 'DiGi\.Core\.Classes\.GuidExternalReference')

The reference to the GIS model file\.

<a name='DiGi.GIS.Classes.GISModelFileGuidObjectReference.GISModelFileGuidObjectReference(DiGi.Core.Classes.GuidExternalReference,DiGi.Core.Classes.GuidReference).guidReference'></a>

`guidReference` [DiGi\.Core\.Classes\.GuidReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidreference 'DiGi\.Core\.Classes\.GuidReference')

The reference to the object within that file\.

<a name='DiGi.GIS.Classes.GISModelFileGuidObjectReference.GISModelFileGuidObjectReference(DiGi.GIS.Classes.GISModelFileGuidObjectReference)'></a>

## GISModelFileGuidObjectReference\(GISModelFileGuidObjectReference\) Constructor

Initializes a new instance of the [GISModelFileGuidObjectReference](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelFileGuidObjectReference 'DiGi\.GIS\.Classes\.GISModelFileGuidObjectReference') class by copying an existing reference\.

```csharp
public GISModelFileGuidObjectReference(DiGi.GIS.Classes.GISModelFileGuidObjectReference? gISModelFileGuidObjectReference);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModelFileGuidObjectReference.GISModelFileGuidObjectReference(DiGi.GIS.Classes.GISModelFileGuidObjectReference).gISModelFileGuidObjectReference'></a>

`gISModelFileGuidObjectReference` [GISModelFileGuidObjectReference](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelFileGuidObjectReference 'DiGi\.GIS\.Classes\.GISModelFileGuidObjectReference')

The existing reference to copy\.

<a name='DiGi.GIS.Classes.GISModelFileGuidObjectReference.GISModelFileGuidObjectReference(System.Text.Json.Nodes.JsonObject)'></a>

## GISModelFileGuidObjectReference\(JsonObject\) Constructor

Initializes a new instance of the [GISModelFileGuidObjectReference](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelFileGuidObjectReference 'DiGi\.GIS\.Classes\.GISModelFileGuidObjectReference') class from a JSON object\.

```csharp
public GISModelFileGuidObjectReference(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModelFileGuidObjectReference.GISModelFileGuidObjectReference(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to initialize from\.
### Properties

<a name='DiGi.GIS.Classes.GISModelFileGuidObjectReference.GuidExternalReference'></a>

## GISModelFileGuidObjectReference\.GuidExternalReference Property

External GUID reference

```csharp
public DiGi.Core.Classes.GuidExternalReference? GuidExternalReference { get; }
```

#### Property Value
[DiGi\.Core\.Classes\.GuidExternalReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidexternalreference 'DiGi\.Core\.Classes\.GuidExternalReference')

<a name='DiGi.GIS.Classes.GISModelFileGuidObjectReference.GuidReference'></a>

## GISModelFileGuidObjectReference\.GuidReference Property

Internal GUID reference within the GIS model

```csharp
public DiGi.Core.Classes.GuidReference? GuidReference { get; }
```

#### Property Value
[DiGi\.Core\.Classes\.GuidReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidreference 'DiGi\.Core\.Classes\.GuidReference')

<a name='DiGi.GIS.Classes.GISModelFileGuidObjectReference.Segments'></a>

## GISModelFileGuidObjectReference\.Segments Property

Gets the segments of this reference's string form: the file reference, then the object reference\.

```csharp
protected override System.Collections.Generic.IEnumerable<string?> Segments { protected get; }
```

#### Property Value
[System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')
### Methods

<a name='DiGi.GIS.Classes.GISModelFileGuidObjectReference.Clone()'></a>

## GISModelFileGuidObjectReference\.Clone\(\) Method

Creates a deep copy of the current object\.

```csharp
public override DiGi.Core.Interfaces.ISerializableObject? Clone();
```

Implements [Clone\(\)](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1.clone 'DiGi\.Core\.Interfaces\.ICloneableObject\`1\.Clone')

#### Returns
[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')  
A deep copy of the current object\.

<a name='DiGi.GIS.Classes.GISModelFileManager'></a>

## GISModelFileManager Class

Provides functionality for managing GIS model files and implements the [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject') interface\.

```csharp
public class GISModelFileManager : DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → GISModelFileManager

Implements [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.GIS.Classes.GISModelFileManager.GISModelFileManager()'></a>

## GISModelFileManager\(\) Constructor

Initializes a new instance of the GISModelFileManager class

```csharp
public GISModelFileManager();
```
### Methods

<a name='DiGi.GIS.Classes.GISModelFileManager.GetGISModel(DiGi.Core.Classes.GuidExternalReference)'></a>

## GISModelFileManager\.GetGISModel\(GuidExternalReference\) Method

Retrieves the GIS model associated with the specified external reference\.

```csharp
public DiGi.GIS.Classes.GISModel? GetGISModel(DiGi.Core.Classes.GuidExternalReference? guidExternalReference);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModelFileManager.GetGISModel(DiGi.Core.Classes.GuidExternalReference).guidExternalReference'></a>

`guidExternalReference` [DiGi\.Core\.Classes\.GuidExternalReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidexternalreference 'DiGi\.Core\.Classes\.GuidExternalReference')

The external reference used to identify the GIS model\.

#### Returns
[GISModel](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModel 'DiGi\.GIS\.Classes\.GISModel')  
The matching [GISModel](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModel 'DiGi\.GIS\.Classes\.GISModel') if found; otherwise, [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null')\.

<a name='DiGi.GIS.Classes.GISModelFileManager.GetGuidExternalReference(DiGi.GIS.Classes.GISModel)'></a>

## GISModelFileManager\.GetGuidExternalReference\(GISModel\) Method

Retrieves the external reference associated with the specified GIS model\.

```csharp
public DiGi.Core.Classes.GuidExternalReference? GetGuidExternalReference(DiGi.GIS.Classes.GISModel? gISModel);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModelFileManager.GetGuidExternalReference(DiGi.GIS.Classes.GISModel).gISModel'></a>

`gISModel` [GISModel](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModel 'DiGi\.GIS\.Classes\.GISModel')

The [GISModel](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModel 'DiGi\.GIS\.Classes\.GISModel') for which the external reference is being retrieved\.

#### Returns
[DiGi\.Core\.Classes\.GuidExternalReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidexternalreference 'DiGi\.Core\.Classes\.GuidExternalReference')  
The matching [DiGi\.Core\.Classes\.GuidExternalReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidexternalreference 'DiGi\.Core\.Classes\.GuidExternalReference') if found; otherwise, [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null')\.

<a name='DiGi.GIS.Classes.GISModelFileManager.GetGuidExternalReference(string)'></a>

## GISModelFileManager\.GetGuidExternalReference\(string\) Method

Retrieves the external reference associated with the specified file path\.

```csharp
public DiGi.Core.Classes.GuidExternalReference? GetGuidExternalReference(string? path);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModelFileManager.GetGuidExternalReference(string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file path to search for\.

#### Returns
[DiGi\.Core\.Classes\.GuidExternalReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidexternalreference 'DiGi\.Core\.Classes\.GuidExternalReference')  
The matching [DiGi\.Core\.Classes\.GuidExternalReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidexternalreference 'DiGi\.Core\.Classes\.GuidExternalReference') if found; otherwise, [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null')\.

<a name='DiGi.GIS.Classes.GISModelFileManager.GetGuidExternalReferences()'></a>

## GISModelFileManager\.GetGuidExternalReferences\(\) Method

Retrieves all external reference identifiers currently managed by the GIS model file manager\.

```csharp
public System.Collections.Generic.HashSet<DiGi.Core.Classes.GuidExternalReference>? GetGuidExternalReferences();
```

#### Returns
[System\.Collections\.Generic\.HashSet&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[DiGi\.Core\.Classes\.GuidExternalReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidexternalreference 'DiGi\.Core\.Classes\.GuidExternalReference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')  
A [System\.Collections\.Generic\.HashSet&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1') containing all [DiGi\.Core\.Classes\.GuidExternalReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidexternalreference 'DiGi\.Core\.Classes\.GuidExternalReference') keys, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') if no references are available\.

<a name='DiGi.GIS.Classes.GISModelFileManager.GetPath(DiGi.GIS.Classes.GISModel)'></a>

## GISModelFileManager\.GetPath\(GISModel\) Method

Retrieves the file path associated with the specified GIS model\.

```csharp
public string? GetPath(DiGi.GIS.Classes.GISModel? gISModel);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModelFileManager.GetPath(DiGi.GIS.Classes.GISModel).gISModel'></a>

`gISModel` [GISModel](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModel 'DiGi\.GIS\.Classes\.GISModel')

The [GISModel](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModel 'DiGi\.GIS\.Classes\.GISModel') for which to retrieve the file path\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The file path of the GIS model if it exists in the manager; otherwise, [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null')\.

<a name='DiGi.GIS.Classes.GISModelFileManager.Open(string)'></a>

## GISModelFileManager\.Open\(string\) Method

Opens a GIS model file from the specified path and adds it to the manager's collection\.

```csharp
public DiGi.Core.Classes.GuidExternalReference? Open(string? path);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModelFileManager.Open(string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file path of the GIS model file to open\.

#### Returns
[DiGi\.Core\.Classes\.GuidExternalReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidexternalreference 'DiGi\.Core\.Classes\.GuidExternalReference')  
The [DiGi\.Core\.Classes\.GuidExternalReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidexternalreference 'DiGi\.Core\.Classes\.GuidExternalReference') of the opened GIS model file if successful; otherwise, [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null')\.

<a name='DiGi.GIS.Classes.GISModelFileManager.Remove(DiGi.Core.Classes.GuidExternalReference)'></a>

## GISModelFileManager\.Remove\(GuidExternalReference\) Method

Removes the GIS model file associated with the specified external reference\.

```csharp
public bool Remove(DiGi.Core.Classes.GuidExternalReference? guidExternalReference);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModelFileManager.Remove(DiGi.Core.Classes.GuidExternalReference).guidExternalReference'></a>

`guidExternalReference` [DiGi\.Core\.Classes\.GuidExternalReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidexternalreference 'DiGi\.Core\.Classes\.GuidExternalReference')

The external reference of the GIS model file to remove\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
[true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') if the GIS model file was successfully removed; otherwise, [false](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool')\.

<a name='DiGi.GIS.Classes.GISModelFileManager.RemoveAll()'></a>

## GISModelFileManager\.RemoveAll\(\) Method

Removes all GIS model files from the manager\.

```csharp
public bool RemoveAll();
```

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
[true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') if one or more GIS model files were successfully removed; otherwise, [false](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool')\.

<a name='DiGi.GIS.Classes.GISModelFileManager.Save(DiGi.Core.Classes.GuidExternalReference)'></a>

## GISModelFileManager\.Save\(GuidExternalReference\) Method

Saves the GIS model file associated with the specified external reference\.

```csharp
public bool Save(DiGi.Core.Classes.GuidExternalReference? guidExternalReference);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModelFileManager.Save(DiGi.Core.Classes.GuidExternalReference).guidExternalReference'></a>

`guidExternalReference` [DiGi\.Core\.Classes\.GuidExternalReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidexternalreference 'DiGi\.Core\.Classes\.GuidExternalReference')

The external reference of the GIS model file to save\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
[true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') if the GIS model file was successfully saved; otherwise, [false](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool')\.

<a name='DiGi.GIS.Classes.GISModelFileManager.SaveAs(DiGi.Core.Classes.GuidExternalReference,string)'></a>

## GISModelFileManager\.SaveAs\(GuidExternalReference, string\) Method

Saves the GIS model file associated with the specified external reference to the given path and updates its reference in the manager\.

```csharp
public DiGi.Core.Classes.GuidExternalReference? SaveAs(DiGi.Core.Classes.GuidExternalReference? guidExternalReference, string path);
```
#### Parameters

<a name='DiGi.GIS.Classes.GISModelFileManager.SaveAs(DiGi.Core.Classes.GuidExternalReference,string).guidExternalReference'></a>

`guidExternalReference` [DiGi\.Core\.Classes\.GuidExternalReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidexternalreference 'DiGi\.Core\.Classes\.GuidExternalReference')

The external reference of the GIS model file to save\.

<a name='DiGi.GIS.Classes.GISModelFileManager.SaveAs(DiGi.Core.Classes.GuidExternalReference,string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The destination file path where the GIS model file will be saved\.

#### Returns
[DiGi\.Core\.Classes\.GuidExternalReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidexternalreference 'DiGi\.Core\.Classes\.GuidExternalReference')  
The new [DiGi\.Core\.Classes\.GuidExternalReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidexternalreference 'DiGi\.Core\.Classes\.GuidExternalReference') if the operation was successful; otherwise, [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null')\.

<a name='DiGi.GIS.Classes.GISModelFileManager.TryGetObject_TGISGuidObject2D_(DiGi.Core.Classes.GuidExternalReference,string,TGISGuidObject2D,DiGi.GIS.Classes.GISModel)'></a>

## GISModelFileManager\.TryGetObject\<TGISGuidObject2D\>\(GuidExternalReference, string, TGISGuidObject2D, GISModel\) Method

Tries to retrieve a GIS unique object of the specified type and its associated GIS model using the provided external reference and reference string\.

```csharp
public bool TryGetObject<TGISGuidObject2D>(DiGi.Core.Classes.GuidExternalReference? guidExternalReference, string reference, out TGISGuidObject2D? gISUniqueObject, out DiGi.GIS.Classes.GISModel? gISModel)
    where TGISGuidObject2D : DiGi.GIS.Classes.GISGuidObject2D;
```
#### Type parameters

<a name='DiGi.GIS.Classes.GISModelFileManager.TryGetObject_TGISGuidObject2D_(DiGi.Core.Classes.GuidExternalReference,string,TGISGuidObject2D,DiGi.GIS.Classes.GISModel).TGISGuidObject2D'></a>

`TGISGuidObject2D`

The type of the GIS unique object to retrieve, which must derive from [GISGuidObject2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISGuidObject2D 'DiGi\.GIS\.Classes\.GISGuidObject2D')\.
#### Parameters

<a name='DiGi.GIS.Classes.GISModelFileManager.TryGetObject_TGISGuidObject2D_(DiGi.Core.Classes.GuidExternalReference,string,TGISGuidObject2D,DiGi.GIS.Classes.GISModel).guidExternalReference'></a>

`guidExternalReference` [DiGi\.Core\.Classes\.GuidExternalReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidexternalreference 'DiGi\.Core\.Classes\.GuidExternalReference')

The external reference GUID used to locate the GIS model\.

<a name='DiGi.GIS.Classes.GISModelFileManager.TryGetObject_TGISGuidObject2D_(DiGi.Core.Classes.GuidExternalReference,string,TGISGuidObject2D,DiGi.GIS.Classes.GISModel).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reference string used to identify the specific object within the model\.

<a name='DiGi.GIS.Classes.GISModelFileManager.TryGetObject_TGISGuidObject2D_(DiGi.Core.Classes.GuidExternalReference,string,TGISGuidObject2D,DiGi.GIS.Classes.GISModel).gISUniqueObject'></a>

`gISUniqueObject` [TGISGuidObject2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelFileManager.TryGetObject_TGISGuidObject2D_(DiGi.Core.Classes.GuidExternalReference,string,TGISGuidObject2D,DiGi.GIS.Classes.GISModel).TGISGuidObject2D 'DiGi\.GIS\.Classes\.GISModelFileManager\.TryGetObject\<TGISGuidObject2D\>\(DiGi\.Core\.Classes\.GuidExternalReference, string, TGISGuidObject2D, DiGi\.GIS\.Classes\.GISModel\)\.TGISGuidObject2D')

When this method returns, contains the retrieved GIS unique object if successful; otherwise, the default value\.

<a name='DiGi.GIS.Classes.GISModelFileManager.TryGetObject_TGISGuidObject2D_(DiGi.Core.Classes.GuidExternalReference,string,TGISGuidObject2D,DiGi.GIS.Classes.GISModel).gISModel'></a>

`gISModel` [GISModel](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModel 'DiGi\.GIS\.Classes\.GISModel')

When this method returns, contains the retrieved GIS model if successful; otherwise, null\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
[true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') if the object and its associated model were successfully found; otherwise, [false](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool')\.

<a name='DiGi.GIS.Classes.GISModelFileManager.TryGetObject_YIGISUniqueObject_(DiGi.Core.Classes.GuidExternalReference,DiGi.Core.Classes.GuidReference,YIGISUniqueObject)'></a>

## GISModelFileManager\.TryGetObject\<YIGISUniqueObject\>\(GuidExternalReference, GuidReference, YIGISUniqueObject\) Method

Tries to retrieve a GIS unique object of the specified type using the provided external reference and internal reference GUIDs\.

```csharp
public bool TryGetObject<YIGISUniqueObject>(DiGi.Core.Classes.GuidExternalReference? guidExternalReference, DiGi.Core.Classes.GuidReference? guidReference, out YIGISUniqueObject? gISUniqueObject)
    where YIGISUniqueObject : DiGi.GIS.Interfaces.IGISUniqueObject;
```
#### Type parameters

<a name='DiGi.GIS.Classes.GISModelFileManager.TryGetObject_YIGISUniqueObject_(DiGi.Core.Classes.GuidExternalReference,DiGi.Core.Classes.GuidReference,YIGISUniqueObject).YIGISUniqueObject'></a>

`YIGISUniqueObject`

The type of the GIS unique object to retrieve, which must implement [IGISUniqueObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISUniqueObject 'DiGi\.GIS\.Interfaces\.IGISUniqueObject')\.
#### Parameters

<a name='DiGi.GIS.Classes.GISModelFileManager.TryGetObject_YIGISUniqueObject_(DiGi.Core.Classes.GuidExternalReference,DiGi.Core.Classes.GuidReference,YIGISUniqueObject).guidExternalReference'></a>

`guidExternalReference` [DiGi\.Core\.Classes\.GuidExternalReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidexternalreference 'DiGi\.Core\.Classes\.GuidExternalReference')

The external reference GUID used to locate the GIS model containing the object\.

<a name='DiGi.GIS.Classes.GISModelFileManager.TryGetObject_YIGISUniqueObject_(DiGi.Core.Classes.GuidExternalReference,DiGi.Core.Classes.GuidReference,YIGISUniqueObject).guidReference'></a>

`guidReference` [DiGi\.Core\.Classes\.GuidReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidreference 'DiGi\.Core\.Classes\.GuidReference')

The internal reference GUID used to identify the specific object within the model\.

<a name='DiGi.GIS.Classes.GISModelFileManager.TryGetObject_YIGISUniqueObject_(DiGi.Core.Classes.GuidExternalReference,DiGi.Core.Classes.GuidReference,YIGISUniqueObject).gISUniqueObject'></a>

`gISUniqueObject` [YIGISUniqueObject](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelFileManager.TryGetObject_YIGISUniqueObject_(DiGi.Core.Classes.GuidExternalReference,DiGi.Core.Classes.GuidReference,YIGISUniqueObject).YIGISUniqueObject 'DiGi\.GIS\.Classes\.GISModelFileManager\.TryGetObject\<YIGISUniqueObject\>\(DiGi\.Core\.Classes\.GuidExternalReference, DiGi\.Core\.Classes\.GuidReference, YIGISUniqueObject\)\.YIGISUniqueObject')

When this method returns, contains the retrieved GIS unique object if successful; otherwise, the default value\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
[true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') if the object was successfully found; otherwise, [false](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool')\.

<a name='DiGi.GIS.Classes.GISModelFileManager.TryGetObject_YIGISUniqueObject_(DiGi.Core.Classes.GuidExternalReference,DiGi.Core.Classes.GuidReference,YIGISUniqueObject,DiGi.GIS.Classes.GISModel)'></a>

## GISModelFileManager\.TryGetObject\<YIGISUniqueObject\>\(GuidExternalReference, GuidReference, YIGISUniqueObject, GISModel\) Method

Tries to retrieve a GIS unique object of the specified type and its associated GIS model using the provided external reference and internal reference GUIDs\.

```csharp
public bool TryGetObject<YIGISUniqueObject>(DiGi.Core.Classes.GuidExternalReference? guidExternalReference, DiGi.Core.Classes.GuidReference? guidReference, out YIGISUniqueObject? gISUniqueObject, out DiGi.GIS.Classes.GISModel? gISModel)
    where YIGISUniqueObject : DiGi.GIS.Interfaces.IGISUniqueObject;
```
#### Type parameters

<a name='DiGi.GIS.Classes.GISModelFileManager.TryGetObject_YIGISUniqueObject_(DiGi.Core.Classes.GuidExternalReference,DiGi.Core.Classes.GuidReference,YIGISUniqueObject,DiGi.GIS.Classes.GISModel).YIGISUniqueObject'></a>

`YIGISUniqueObject`

The type of the GIS unique object to retrieve, which must implement [IGISUniqueObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISUniqueObject 'DiGi\.GIS\.Interfaces\.IGISUniqueObject')\.
#### Parameters

<a name='DiGi.GIS.Classes.GISModelFileManager.TryGetObject_YIGISUniqueObject_(DiGi.Core.Classes.GuidExternalReference,DiGi.Core.Classes.GuidReference,YIGISUniqueObject,DiGi.GIS.Classes.GISModel).guidExternalReference'></a>

`guidExternalReference` [DiGi\.Core\.Classes\.GuidExternalReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidexternalreference 'DiGi\.Core\.Classes\.GuidExternalReference')

The external reference GUID used to locate the GIS model\.

<a name='DiGi.GIS.Classes.GISModelFileManager.TryGetObject_YIGISUniqueObject_(DiGi.Core.Classes.GuidExternalReference,DiGi.Core.Classes.GuidReference,YIGISUniqueObject,DiGi.GIS.Classes.GISModel).guidReference'></a>

`guidReference` [DiGi\.Core\.Classes\.GuidReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidreference 'DiGi\.Core\.Classes\.GuidReference')

The internal reference GUID used to identify the specific object within the model\.

<a name='DiGi.GIS.Classes.GISModelFileManager.TryGetObject_YIGISUniqueObject_(DiGi.Core.Classes.GuidExternalReference,DiGi.Core.Classes.GuidReference,YIGISUniqueObject,DiGi.GIS.Classes.GISModel).gISUniqueObject'></a>

`gISUniqueObject` [YIGISUniqueObject](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelFileManager.TryGetObject_YIGISUniqueObject_(DiGi.Core.Classes.GuidExternalReference,DiGi.Core.Classes.GuidReference,YIGISUniqueObject,DiGi.GIS.Classes.GISModel).YIGISUniqueObject 'DiGi\.GIS\.Classes\.GISModelFileManager\.TryGetObject\<YIGISUniqueObject\>\(DiGi\.Core\.Classes\.GuidExternalReference, DiGi\.Core\.Classes\.GuidReference, YIGISUniqueObject, DiGi\.GIS\.Classes\.GISModel\)\.YIGISUniqueObject')

When this method returns, contains the retrieved GIS unique object if successful; otherwise, the default value\.

<a name='DiGi.GIS.Classes.GISModelFileManager.TryGetObject_YIGISUniqueObject_(DiGi.Core.Classes.GuidExternalReference,DiGi.Core.Classes.GuidReference,YIGISUniqueObject,DiGi.GIS.Classes.GISModel).gISModel'></a>

`gISModel` [GISModel](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModel 'DiGi\.GIS\.Classes\.GISModel')

When this method returns, contains the retrieved GIS model if successful; otherwise, null\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
[true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') if the object and its associated model were successfully found; otherwise, [false](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool')\.

<a name='DiGi.GIS.Classes.GISModelFileManager.TryGetObject_YIGISUniqueObject_(DiGi.GIS.Classes.GISModelFileGuidObjectReference,YIGISUniqueObject)'></a>

## GISModelFileManager\.TryGetObject\<YIGISUniqueObject\>\(GISModelFileGuidObjectReference, YIGISUniqueObject\) Method

Tries to retrieve a GIS unique object of the specified type using the provided file and object reference\.

```csharp
public bool TryGetObject<YIGISUniqueObject>(DiGi.GIS.Classes.GISModelFileGuidObjectReference? gISModelFileUniqueObjectReference, out YIGISUniqueObject? gISUniqueObject)
    where YIGISUniqueObject : DiGi.GIS.Interfaces.IGISUniqueObject;
```
#### Type parameters

<a name='DiGi.GIS.Classes.GISModelFileManager.TryGetObject_YIGISUniqueObject_(DiGi.GIS.Classes.GISModelFileGuidObjectReference,YIGISUniqueObject).YIGISUniqueObject'></a>

`YIGISUniqueObject`

The type of the GIS unique object to retrieve, which must implement [IGISUniqueObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISUniqueObject 'DiGi\.GIS\.Interfaces\.IGISUniqueObject')\.
#### Parameters

<a name='DiGi.GIS.Classes.GISModelFileManager.TryGetObject_YIGISUniqueObject_(DiGi.GIS.Classes.GISModelFileGuidObjectReference,YIGISUniqueObject).gISModelFileUniqueObjectReference'></a>

`gISModelFileUniqueObjectReference` [GISModelFileGuidObjectReference](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelFileGuidObjectReference 'DiGi\.GIS\.Classes\.GISModelFileGuidObjectReference')

The reference containing the external and internal GUIDs used to locate the object\.

<a name='DiGi.GIS.Classes.GISModelFileManager.TryGetObject_YIGISUniqueObject_(DiGi.GIS.Classes.GISModelFileGuidObjectReference,YIGISUniqueObject).gISUniqueObject'></a>

`gISUniqueObject` [YIGISUniqueObject](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelFileManager.TryGetObject_YIGISUniqueObject_(DiGi.GIS.Classes.GISModelFileGuidObjectReference,YIGISUniqueObject).YIGISUniqueObject 'DiGi\.GIS\.Classes\.GISModelFileManager\.TryGetObject\<YIGISUniqueObject\>\(DiGi\.GIS\.Classes\.GISModelFileGuidObjectReference, YIGISUniqueObject\)\.YIGISUniqueObject')

When this method returns, contains the retrieved GIS unique object if successful; otherwise, the default value\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
[true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') if the object was successfully found; otherwise, [false](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool')\.

<a name='DiGi.GIS.Classes.GISModelFileManager.TryGetObject_YIGISUniqueObject_(DiGi.GIS.Classes.GISModelFileGuidObjectReference,YIGISUniqueObject,DiGi.GIS.Classes.GISModel)'></a>

## GISModelFileManager\.TryGetObject\<YIGISUniqueObject\>\(GISModelFileGuidObjectReference, YIGISUniqueObject, GISModel\) Method

Tries to retrieve a GIS unique object of the specified type and its associated GIS model using the provided file and object reference\.

```csharp
public bool TryGetObject<YIGISUniqueObject>(DiGi.GIS.Classes.GISModelFileGuidObjectReference? gISModelFileUniqueObjectReference, out YIGISUniqueObject? gISUniqueObject, out DiGi.GIS.Classes.GISModel? gISModel)
    where YIGISUniqueObject : DiGi.GIS.Interfaces.IGISUniqueObject;
```
#### Type parameters

<a name='DiGi.GIS.Classes.GISModelFileManager.TryGetObject_YIGISUniqueObject_(DiGi.GIS.Classes.GISModelFileGuidObjectReference,YIGISUniqueObject,DiGi.GIS.Classes.GISModel).YIGISUniqueObject'></a>

`YIGISUniqueObject`

The type of the GIS unique object to retrieve, which must implement [IGISUniqueObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISUniqueObject 'DiGi\.GIS\.Interfaces\.IGISUniqueObject')\.
#### Parameters

<a name='DiGi.GIS.Classes.GISModelFileManager.TryGetObject_YIGISUniqueObject_(DiGi.GIS.Classes.GISModelFileGuidObjectReference,YIGISUniqueObject,DiGi.GIS.Classes.GISModel).gISModelFileUniqueObjectReference'></a>

`gISModelFileUniqueObjectReference` [GISModelFileGuidObjectReference](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelFileGuidObjectReference 'DiGi\.GIS\.Classes\.GISModelFileGuidObjectReference')

The reference containing the external and internal GUIDs used to locate the object\.

<a name='DiGi.GIS.Classes.GISModelFileManager.TryGetObject_YIGISUniqueObject_(DiGi.GIS.Classes.GISModelFileGuidObjectReference,YIGISUniqueObject,DiGi.GIS.Classes.GISModel).gISUniqueObject'></a>

`gISUniqueObject` [YIGISUniqueObject](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModelFileManager.TryGetObject_YIGISUniqueObject_(DiGi.GIS.Classes.GISModelFileGuidObjectReference,YIGISUniqueObject,DiGi.GIS.Classes.GISModel).YIGISUniqueObject 'DiGi\.GIS\.Classes\.GISModelFileManager\.TryGetObject\<YIGISUniqueObject\>\(DiGi\.GIS\.Classes\.GISModelFileGuidObjectReference, YIGISUniqueObject, DiGi\.GIS\.Classes\.GISModel\)\.YIGISUniqueObject')

When this method returns, contains the retrieved GIS unique object if successful; otherwise, the default value\.

<a name='DiGi.GIS.Classes.GISModelFileManager.TryGetObject_YIGISUniqueObject_(DiGi.GIS.Classes.GISModelFileGuidObjectReference,YIGISUniqueObject,DiGi.GIS.Classes.GISModel).gISModel'></a>

`gISModel` [GISModel](DiGi.GIS.Classes.md#DiGi.GIS.Classes.GISModel 'DiGi\.GIS\.Classes\.GISModel')

When this method returns, contains the retrieved GIS model if successful; otherwise, null\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
[true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') if the object and its associated model were successfully found; otherwise, [false](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool')\.

<a name='DiGi.GIS.Classes.IndexData'></a>

## IndexData Class

Represents index data with an index value, reference, and name

```csharp
public class IndexData : DiGi.Core.Classes.UniqueObject, DiGi.GIS.Interfaces.IGISUniqueObject, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IUniqueObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.UniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueobject 'DiGi\.Core\.Classes\.UniqueObject') → IndexData

Implements [IGISUniqueObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISUniqueObject 'DiGi\.GIS\.Interfaces\.IGISUniqueObject'), [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IUniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iuniqueobject 'DiGi\.Core\.Interfaces\.IUniqueObject')
### Constructors

<a name='DiGi.GIS.Classes.IndexData.IndexData(DiGi.GIS.Classes.IndexData)'></a>

## IndexData\(IndexData\) Constructor

Initializes a new instance of the IndexData class by copying another instance

```csharp
public IndexData(DiGi.GIS.Classes.IndexData? indexData);
```
#### Parameters

<a name='DiGi.GIS.Classes.IndexData.IndexData(DiGi.GIS.Classes.IndexData).indexData'></a>

`indexData` [IndexData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.IndexData 'DiGi\.GIS\.Classes\.IndexData')

The source IndexData instance to copy from\.

<a name='DiGi.GIS.Classes.IndexData.IndexData(int,string,string)'></a>

## IndexData\(int, string, string\) Constructor

Initializes a new instance of the IndexData class with the specified index, reference, and name

```csharp
public IndexData(int index, string? reference, string? name);
```
#### Parameters

<a name='DiGi.GIS.Classes.IndexData.IndexData(int,string,string).index'></a>

`index` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The numeric index value\.

<a name='DiGi.GIS.Classes.IndexData.IndexData(int,string,string).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reference identifier string\.

<a name='DiGi.GIS.Classes.IndexData.IndexData(int,string,string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The descriptive name string\.

<a name='DiGi.GIS.Classes.IndexData.IndexData(System.Text.Json.Nodes.JsonObject)'></a>

## IndexData\(JsonObject\) Constructor

Initializes a new instance of the IndexData class from a JSON object

```csharp
public IndexData(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.IndexData.IndexData(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the data to initialize this instance\.
### Properties

<a name='DiGi.GIS.Classes.IndexData.Index'></a>

## IndexData\.Index Property

Gets the index value

```csharp
public int Index { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.Classes.IndexData.Name'></a>

## IndexData\.Name Property

Gets the name string

```csharp
public string? Name { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.IndexData.Reference'></a>

## IndexData\.Reference Property

Gets the reference string

```csharp
public string? Reference { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.IndexData.UniqueId'></a>

## IndexData\.UniqueId Property

Gets the unique identifier for this instance \(the index value as a string\)

```csharp
public override string? UniqueId { get; }
```

Implements [UniqueId](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iuniqueobject.uniqueid 'DiGi\.Core\.Interfaces\.IUniqueObject\.UniqueId')

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Methods

<a name='DiGi.GIS.Classes.IndexData.ToString()'></a>

## IndexData\.ToString\(\) Method

Returns the string representation of this instance

```csharp
public override string? ToString();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
A tab\-separated string containing the index, reference, and name\.

<a name='DiGi.GIS.Classes.IndexDataFile'></a>

## IndexDataFile Class

Represents an index data file that stores mappings of index values to references and names

```csharp
public class IndexDataFile : System.Collections.Generic.List<DiGi.GIS.Classes.IndexData>, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[IndexData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.IndexData 'DiGi\.GIS\.Classes\.IndexData')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1') → IndexDataFile

Implements [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.GIS.Classes.IndexDataFile.IndexDataFile()'></a>

## IndexDataFile\(\) Constructor

Initializes a new instance of the IndexDataFile class

```csharp
public IndexDataFile();
```
### Methods

<a name='DiGi.GIS.Classes.IndexDataFile.Read(string)'></a>

## IndexDataFile\.Read\(string\) Method

Reads index data from the specified file path

```csharp
public bool Read(string? path);
```
#### Parameters

<a name='DiGi.GIS.Classes.IndexDataFile.Read(string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path to the file containing index data\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the file was read successfully; otherwise, false\.

<a name='DiGi.GIS.Classes.IndexDataFile.ToString()'></a>

## IndexDataFile\.ToString\(\) Method

Returns a string representation of all index data entries

```csharp
public override string ToString();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
A newline\-separated string containing the string representations of each IndexData entry\.

<a name='DiGi.GIS.Classes.IndexDataFile.TryGetIndex(string,int)'></a>

## IndexDataFile\.TryGetIndex\(string, int\) Method

Tries to get the index value associated with the given reference

```csharp
public bool TryGetIndex(string? reference, out int index);
```
#### Parameters

<a name='DiGi.GIS.Classes.IndexDataFile.TryGetIndex(string,int).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reference string to search for\.

<a name='DiGi.GIS.Classes.IndexDataFile.TryGetIndex(string,int).index'></a>

`index` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

When this method returns, contains the index value if found; otherwise, \-1\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the index was successfully retrieved; otherwise, false\.

<a name='DiGi.GIS.Classes.IndexDataFile.Write(string)'></a>

## IndexDataFile\.Write\(string\) Method

Writes index data to the specified file path

```csharp
public bool Write(string? path);
```
#### Parameters

<a name='DiGi.GIS.Classes.IndexDataFile.Write(string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path where the index data should be written\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the file was written successfully; otherwise, false\.

<a name='DiGi.GIS.Classes.LambertAzimuthalEqualAreaMathTransform'></a>

## LambertAzimuthalEqualAreaMathTransform Class

The Lambert Azimuthal Equal Area leg of the EPSG:3035 to EPSG:2180 conversion: it converts ETRS89\-LAEA coordinates to geographic coordinates on the ellipsoid, then hands them to the ProjNet geographic to EPSG:2180 leg it wraps\.

```csharp
internal sealed class LambertAzimuthalEqualAreaMathTransform
```

Inheritance [ProjNet\.CoordinateSystems\.Transformations\.MathTransform](https://learn.microsoft.com/en-us/dotnet/api/projnet.coordinatesystems.transformations.mathtransform 'ProjNet\.CoordinateSystems\.Transformations\.MathTransform') → LambertAzimuthalEqualAreaMathTransform

### Remarks

This exists because ProjNET4GeoAPI 1.4.1 registers no lambert_azimuthal_equal_area projection, so [ProjNet\.CoordinateSystems\.Transformations\.CoordinateTransformationFactory\.CreateFromCoordinateSystems\(GeoAPI\.CoordinateSystems\.ICoordinateSystem,GeoAPI\.CoordinateSystems\.ICoordinateSystem\)](https://learn.microsoft.com/en-us/dotnet/api/projnet.coordinatesystems.transformations.coordinatetransformationfactory.createfromcoordinatesystems#projnet-coordinatesystems-transformations-coordinatetransformationfactory-createfromcoordinatesystems(geoapi-coordinatesystems-icoordinatesystem-geoapi-coordinatesystems-icoordinatesystem) 'ProjNet\.CoordinateSystems\.Transformations\.CoordinateTransformationFactory\.CreateFromCoordinateSystems\(GeoAPI\.CoordinateSystems\.ICoordinateSystem,GeoAPI\.CoordinateSystems\.ICoordinateSystem\)') throws [System\.NotSupportedException](https://learn.microsoft.com/en-us/dotnet/api/system.notsupportedexception 'System\.NotSupportedException') for EPSG:3035 even though the WKT of that coordinate system parses. The package is pinned at 1.4.1 across eight HintPath-consuming projects, so replacing it is a deployment change rather than a detail of this conversion, and registering a projection into the process-wide ProjectionsRegistry from a library is not acceptable either.

The formulation is EPSG Guidance Note 7-2 method 9820 (Lambert Azimuthal Equal Area, ellipsoidal) in the oblique aspect with an azimuth of the central meridian of zero, as PROJ implements it: the ellipsoid is mapped onto the authalic sphere of radius a * sqrt(q_p / 2), the azimuthal formulae run there, and dd = cos(phi_0) / (sqrt(1 - e^2 sin^2 phi_0) * r_q * cos(beta_0)) restores unit scale at the projection centre.
Where PROJ inverts the authalic latitude with a truncated series, this evaluates sin(beta) = q(phi) / q_p directly and inverts it by Newton iteration on dq/dphi = 2 (1 - e^2) cos(phi) / (1 - e^2 sin^2 phi)^2, which is exact to double precision.

The sign convention for a latitude of origin south of the equator is not implemented: EPSG:3035 uses 52 N. Axes follow the DiGi convention - easting in index 0, northing in index 1 - not the northing-first order of the EPSG:3035 definition.
A rejected coordinate pair yields an empty ordinate array rather than an exception, which is what lets the conversion overloads fail one footprint closed; the inherited TransformList therefore reports rejected points as empty arrays, and the inherited coordinate-based helpers see an array too short to read.
### Constructors

<a name='DiGi.GIS.Classes.LambertAzimuthalEqualAreaMathTransform.LambertAzimuthalEqualAreaMathTransform(System.Func_bool,IMathTransform_,bool)'></a>

## LambertAzimuthalEqualAreaMathTransform\(Func\<bool,IMathTransform\>, bool\) Constructor

Initializes a new instance of the [LambertAzimuthalEqualAreaMathTransform](DiGi.GIS.Classes.md#DiGi.GIS.Classes.LambertAzimuthalEqualAreaMathTransform 'DiGi\.GIS\.Classes\.LambertAzimuthalEqualAreaMathTransform') class over a geographic to EPSG:2180 leg, or over its inverse\.
The ellipsoid constants are computed here because an instance is built once per run by the Create factory, never per feature\.

```csharp
internal LambertAzimuthalEqualAreaMathTransform(System.Func<bool,IMathTransform> legFactory, bool toLambertAzimuthalEqualArea);
```
#### Parameters

<a name='DiGi.GIS.Classes.LambertAzimuthalEqualAreaMathTransform.LambertAzimuthalEqualAreaMathTransform(System.Func_bool,IMathTransform_,bool).legFactory'></a>

`legFactory` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[GeoAPI\.CoordinateSystems\.Transformations\.IMathTransform](https://learn.microsoft.com/en-us/dotnet/api/geoapi.coordinatesystems.transformations.imathtransform 'GeoAPI\.CoordinateSystems\.Transformations\.IMathTransform')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

Builds a fresh ProjNet leg on demand, asked by the direction of that leg: [true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') for the geographic to EPSG:2180 leg, [false](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') for the leg that returns geographic ordinates from EPSG:2180 ones\. A factory rather than a leg, because ProjNet's own [ProjNet\.CoordinateSystems\.Transformations\.MathTransform\.Inverse](https://learn.microsoft.com/en-us/dotnet/api/projnet.coordinatesystems.transformations.mathtransform.inverse 'ProjNet\.CoordinateSystems\.Transformations\.MathTransform\.Inverse') reverses the steps of the instance it is called on and would corrupt a leg shared by both directions\.

<a name='DiGi.GIS.Classes.LambertAzimuthalEqualAreaMathTransform.LambertAzimuthalEqualAreaMathTransform(System.Func_bool,IMathTransform_,bool).toLambertAzimuthalEqualArea'></a>

`toLambertAzimuthalEqualArea` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

When [false](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool'), the instance converts EPSG:3035 to EPSG:2180; when [true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool'), EPSG:2180 to EPSG:3035\.
### Properties

<a name='DiGi.GIS.Classes.LambertAzimuthalEqualAreaMathTransform.DimSource'></a>

## LambertAzimuthalEqualAreaMathTransform\.DimSource Property

Gets the number of source ordinates, always two\.

```csharp
public override int DimSource { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.Classes.LambertAzimuthalEqualAreaMathTransform.DimTarget'></a>

## LambertAzimuthalEqualAreaMathTransform\.DimTarget Property

Gets the number of target ordinates, always two\.

```csharp
public override int DimTarget { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.Classes.LambertAzimuthalEqualAreaMathTransform.WKT'></a>

## LambertAzimuthalEqualAreaMathTransform\.WKT Property

Gets an empty string: this leg is not expressible in WKT, because the projection it implements is exactly the one ProjNET4GeoAPI 1\.4\.1 cannot describe\.

```csharp
public override string WKT { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.LambertAzimuthalEqualAreaMathTransform.XML'></a>

## LambertAzimuthalEqualAreaMathTransform\.XML Property

Gets an empty string, for the reason given for [WKT](DiGi.GIS.Classes.md#DiGi.GIS.Classes.LambertAzimuthalEqualAreaMathTransform.WKT 'DiGi\.GIS\.Classes\.LambertAzimuthalEqualAreaMathTransform\.WKT')\.

```csharp
public override string XML { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Methods

<a name='DiGi.GIS.Classes.LambertAzimuthalEqualAreaMathTransform.Inverse()'></a>

## LambertAzimuthalEqualAreaMathTransform\.Inverse\(\) Method

Returns the opposite direction: EPSG:2180 to EPSG:3035 when this instance converts EPSG:3035 to EPSG:2180, and the reverse otherwise\.
The new instance takes a freshly built ProjNet leg, so this one keeps working\.

```csharp
public override IMathTransform Inverse();
```

#### Returns
[GeoAPI\.CoordinateSystems\.Transformations\.IMathTransform](https://learn.microsoft.com/en-us/dotnet/api/geoapi.coordinatesystems.transformations.imathtransform 'GeoAPI\.CoordinateSystems\.Transformations\.IMathTransform')  
A new instance over its own leg\.

<a name='DiGi.GIS.Classes.LambertAzimuthalEqualAreaMathTransform.Invert()'></a>

## LambertAzimuthalEqualAreaMathTransform\.Invert\(\) Method

Not supported: this instance is immutable, so take the opposite direction from [Inverse\(\)](DiGi.GIS.Classes.md#DiGi.GIS.Classes.LambertAzimuthalEqualAreaMathTransform.Inverse() 'DiGi\.GIS\.Classes\.LambertAzimuthalEqualAreaMathTransform\.Inverse\(\)') instead\.

```csharp
public override void Invert();
```

<a name='DiGi.GIS.Classes.LambertAzimuthalEqualAreaMathTransform.Transform(double[])'></a>

## LambertAzimuthalEqualAreaMathTransform\.Transform\(double\[\]\) Method

Converts one coordinate pair, yielding an empty array when a value is not finite or the point lies outside the projection domain\.

```csharp
public override double[] Transform(double[] point);
```
#### Parameters

<a name='DiGi.GIS.Classes.LambertAzimuthalEqualAreaMathTransform.Transform(double[]).point'></a>

`point` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The source ordinates, easting in index 0 and northing in index 1\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
The converted easting and northing, or an empty array\.

<a name='DiGi.GIS.Classes.OccupancyCalculationResult'></a>

## OccupancyCalculationResult Class

Represents the result of an occupancy calculation, containing area and count information\.

```csharp
public class OccupancyCalculationResult : DiGi.Core.Classes.GuidResult<DiGi.GIS.Classes.Areal2D>, DiGi.GIS.Interfaces.IGISGuidResult, DiGi.GIS.Interfaces.IGISUniqueResult, DiGi.Core.Interfaces.IUniqueResult, DiGi.Core.Interfaces.ISerializableResult, DiGi.Core.Interfaces.IResult, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IUniqueObject, DiGi.GIS.Interfaces.IGISUniqueObject, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.UniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueobject 'DiGi\.Core\.Classes\.UniqueObject') → [DiGi\.Core\.Classes\.GuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject 'DiGi\.Core\.Classes\.GuidObject') → [DiGi\.Core\.Classes\.GuidResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidresult 'DiGi\.Core\.Classes\.GuidResult') → [DiGi\.Core\.Classes\.GuidResult&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidresult-1 'DiGi\.Core\.Classes\.GuidResult\`1')[Areal2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Areal2D 'DiGi\.GIS\.Classes\.Areal2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidresult-1 'DiGi\.Core\.Classes\.GuidResult\`1') → OccupancyCalculationResult

Implements [IGISGuidResult](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISGuidResult 'DiGi\.GIS\.Interfaces\.IGISGuidResult'), [IGISUniqueResult](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISUniqueResult 'DiGi\.GIS\.Interfaces\.IGISUniqueResult'), [DiGi\.Core\.Interfaces\.IUniqueResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iuniqueresult 'DiGi\.Core\.Interfaces\.IUniqueResult'), [DiGi\.Core\.Interfaces\.ISerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableresult 'DiGi\.Core\.Interfaces\.ISerializableResult'), [DiGi\.Core\.Interfaces\.IResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iresult 'DiGi\.Core\.Interfaces\.IResult'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IUniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iuniqueobject 'DiGi\.Core\.Interfaces\.IUniqueObject'), [IGISUniqueObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISUniqueObject 'DiGi\.GIS\.Interfaces\.IGISUniqueObject'), [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject')
### Constructors

<a name='DiGi.GIS.Classes.OccupancyCalculationResult.OccupancyCalculationResult(DiGi.GIS.Classes.OccupancyCalculationResult)'></a>

## OccupancyCalculationResult\(OccupancyCalculationResult\) Constructor

Initializes a new instance of the OccupancyCalculationResult class as a copy\.

```csharp
public OccupancyCalculationResult(DiGi.GIS.Classes.OccupancyCalculationResult occupancyCalculationResult);
```
#### Parameters

<a name='DiGi.GIS.Classes.OccupancyCalculationResult.OccupancyCalculationResult(DiGi.GIS.Classes.OccupancyCalculationResult).occupancyCalculationResult'></a>

`occupancyCalculationResult` [OccupancyCalculationResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OccupancyCalculationResult 'DiGi\.GIS\.Classes\.OccupancyCalculationResult')

The source result object to copy from\.

<a name='DiGi.GIS.Classes.OccupancyCalculationResult.OccupancyCalculationResult(System.Nullable_double_,System.Nullable_uint_)'></a>

## OccupancyCalculationResult\(Nullable\<double\>, Nullable\<uint\>\) Constructor

Initializes a new instance of the OccupancyCalculationResult class\.

```csharp
public OccupancyCalculationResult(System.Nullable<double> occupancyArea, System.Nullable<uint> occupancy);
```
#### Parameters

<a name='DiGi.GIS.Classes.OccupancyCalculationResult.OccupancyCalculationResult(System.Nullable_double_,System.Nullable_uint_).occupancyArea'></a>

`occupancyArea` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The calculated occupancy area\.

<a name='DiGi.GIS.Classes.OccupancyCalculationResult.OccupancyCalculationResult(System.Nullable_double_,System.Nullable_uint_).occupancy'></a>

`occupancy` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.UInt32](https://learn.microsoft.com/en-us/dotnet/api/system.uint32 'System\.UInt32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The calculated occupancy count\.

<a name='DiGi.GIS.Classes.OccupancyCalculationResult.OccupancyCalculationResult(System.Text.Json.Nodes.JsonObject)'></a>

## OccupancyCalculationResult\(JsonObject\) Constructor

Initializes a new instance of the OccupancyCalculationResult class from a JSON object\.

```csharp
public OccupancyCalculationResult(System.Text.Json.Nodes.JsonObject jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.OccupancyCalculationResult.OccupancyCalculationResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the result data\.
### Properties

<a name='DiGi.GIS.Classes.OccupancyCalculationResult.Occupancy'></a>

## OccupancyCalculationResult\.Occupancy Property

Gets the occupancy count\.

```csharp
public System.Nullable<uint> Occupancy { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.UInt32](https://learn.microsoft.com/en-us/dotnet/api/system.uint32 'System\.UInt32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.GIS.Classes.OccupancyCalculationResult.OccupancyArea'></a>

## OccupancyCalculationResult\.OccupancyArea Property

Gets the occupancy area\.

```csharp
public System.Nullable<double> OccupancyArea { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.GIS.Classes.OccupancyData'></a>

## OccupancyData Class

Represents occupancy data with occupancy count, area, and reference information

```csharp
public class OccupancyData : DiGi.Core.Classes.GuidObject, DiGi.GIS.Interfaces.IOccupancyData, DiGi.GIS.Interfaces.IGISGuidObject, DiGi.GIS.Interfaces.IGISUniqueObject, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IUniqueObject, DiGi.Core.Interfaces.IGuidObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.UniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueobject 'DiGi\.Core\.Classes\.UniqueObject') → [DiGi\.Core\.Classes\.GuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject 'DiGi\.Core\.Classes\.GuidObject') → OccupancyData

Implements [IOccupancyData](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IOccupancyData 'DiGi\.GIS\.Interfaces\.IOccupancyData'), [IGISGuidObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISGuidObject 'DiGi\.GIS\.Interfaces\.IGISGuidObject'), [IGISUniqueObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISUniqueObject 'DiGi\.GIS\.Interfaces\.IGISUniqueObject'), [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IUniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iuniqueobject 'DiGi\.Core\.Interfaces\.IUniqueObject'), [DiGi\.Core\.Interfaces\.IGuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iguidobject 'DiGi\.Core\.Interfaces\.IGuidObject')
### Constructors

<a name='DiGi.GIS.Classes.OccupancyData.OccupancyData(DiGi.GIS.Classes.OccupancyData)'></a>

## OccupancyData\(OccupancyData\) Constructor

Initializes a new instance of the OccupancyData class by copying another instance

The reference is copied along with the values. A stored occupancy row is addressed by the reference of the building it describes together with the unique identifier this object carries, so a copy that dropped the reference could no longer be matched to the row it came from.

```csharp
public OccupancyData(DiGi.GIS.Classes.OccupancyData? occupancyData);
```
#### Parameters

<a name='DiGi.GIS.Classes.OccupancyData.OccupancyData(DiGi.GIS.Classes.OccupancyData).occupancyData'></a>

`occupancyData` [OccupancyData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OccupancyData 'DiGi\.GIS\.Classes\.OccupancyData')

The source instance to copy data from\.

<a name='DiGi.GIS.Classes.OccupancyData.OccupancyData(string,System.Nullable_double_,System.Nullable_uint_)'></a>

## OccupancyData\(string, Nullable\<double\>, Nullable\<uint\>\) Constructor

Initializes a new instance of the OccupancyData class with the specified reference, occupancy area, and occupancy

```csharp
public OccupancyData(string? reference, System.Nullable<double> occupancyArea, System.Nullable<uint> occupancy);
```
#### Parameters

<a name='DiGi.GIS.Classes.OccupancyData.OccupancyData(string,System.Nullable_double_,System.Nullable_uint_).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reference identifier for the occupancy data\.

<a name='DiGi.GIS.Classes.OccupancyData.OccupancyData(string,System.Nullable_double_,System.Nullable_uint_).occupancyArea'></a>

`occupancyArea` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The total area associated with the occupancy\.

<a name='DiGi.GIS.Classes.OccupancyData.OccupancyData(string,System.Nullable_double_,System.Nullable_uint_).occupancy'></a>

`occupancy` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.UInt32](https://learn.microsoft.com/en-us/dotnet/api/system.uint32 'System\.UInt32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The count of occupants\.

<a name='DiGi.GIS.Classes.OccupancyData.OccupancyData(System.Text.Json.Nodes.JsonObject)'></a>

## OccupancyData\(JsonObject\) Constructor

Initializes a new instance of the OccupancyData class from a JSON object

```csharp
public OccupancyData(System.Text.Json.Nodes.JsonObject jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.OccupancyData.OccupancyData(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the data to initialize the instance\.
### Properties

<a name='DiGi.GIS.Classes.OccupancyData.Occupancy'></a>

## OccupancyData\.Occupancy Property

Gets the occupancy count

```csharp
public System.Nullable<uint> Occupancy { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.UInt32](https://learn.microsoft.com/en-us/dotnet/api/system.uint32 'System\.UInt32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.GIS.Classes.OccupancyData.OccupancyArea'></a>

## OccupancyData\.OccupancyArea Property

Gets the occupancy area

```csharp
public System.Nullable<double> OccupancyArea { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.GIS.Classes.OccupancyData.Reference'></a>

## OccupancyData\.Reference Property

Gets the reference string

```csharp
public string? Reference { get; }
```

Implements [Reference](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IOccupancyData.Reference 'DiGi\.GIS\.Interfaces\.IOccupancyData\.Reference')

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.OrtoAvailability'></a>

## OrtoAvailability Class

Represents one cell of an orthophoto availability matrix: the distinct epochs observed at one location and the gaps between them\.

The first epoch is left censored (nothing earlier is known, which is not the same as nothing earlier existing) and the last is right censored at [ProbeDate](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoAvailability.ProbeDate 'DiGi\.GIS\.Classes\.OrtoAvailability\.ProbeDate').

Build with [OrtoAvailabilityMatrix\(this IEnumerable&lt;OrtoSheet&gt;, double, double, Nullable&lt;DateTimeOffset&gt;\)](DiGi.GIS.md#DiGi.GIS.Create.OrtoAvailabilityMatrix(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,double,double,System.Nullable_System.DateTimeOffset_) 'DiGi\.GIS\.Create\.OrtoAvailabilityMatrix\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.OrtoSheet\>, double, double, System\.Nullable\<System\.DateTimeOffset\>\)'), which deduplicates the sheets and computes the gaps; this constructor stores what it is given.

```csharp
public class OrtoAvailability : DiGi.Core.Classes.SerializableObject, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → OrtoAvailability

Implements [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.GIS.Classes.OrtoAvailability.OrtoAvailability(DiGi.GIS.Classes.OrtoAvailability)'></a>

## OrtoAvailability\(OrtoAvailability\) Constructor

Initializes a new instance of the [OrtoAvailability](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoAvailability 'DiGi\.GIS\.Classes\.OrtoAvailability') class by copying an existing instance\.

```csharp
public OrtoAvailability(DiGi.GIS.Classes.OrtoAvailability? ortoAvailability);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoAvailability.OrtoAvailability(DiGi.GIS.Classes.OrtoAvailability).ortoAvailability'></a>

`ortoAvailability` [OrtoAvailability](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoAvailability 'DiGi\.GIS\.Classes\.OrtoAvailability')

The source cell to copy from\.

<a name='DiGi.GIS.Classes.OrtoAvailability.OrtoAvailability(string,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoEpoch_,System.Collections.Generic.IEnumerable_int_,System.Nullable_System.DateTimeOffset_)'></a>

## OrtoAvailability\(string, BoundingBox2D, IEnumerable\<OrtoEpoch\>, IEnumerable\<int\>, Nullable\<DateTimeOffset\>\) Constructor

Initializes a new instance of the [OrtoAvailability](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoAvailability 'DiGi\.GIS\.Classes\.OrtoAvailability') class\.

```csharp
public OrtoAvailability(string? locationKey, DiGi.Geometry.Planar.Classes.BoundingBox2D? boundingBox2D, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.OrtoEpoch>? ortoEpochs, System.Collections.Generic.IEnumerable<int>? gapDays, System.Nullable<System.DateTimeOffset> probeDate);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoAvailability.OrtoAvailability(string,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoEpoch_,System.Collections.Generic.IEnumerable_int_,System.Nullable_System.DateTimeOffset_).locationKey'></a>

`locationKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The culture\-invariant key of the location \([OrtoLocationKey\(this BoundingBox2D\)](DiGi.GIS.md#DiGi.GIS.Query.OrtoLocationKey(thisDiGi.Geometry.Planar.Classes.BoundingBox2D) 'DiGi\.GIS\.Query\.OrtoLocationKey\(this DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D\)')\)\.

<a name='DiGi.GIS.Classes.OrtoAvailability.OrtoAvailability(string,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoEpoch_,System.Collections.Generic.IEnumerable_int_,System.Nullable_System.DateTimeOffset_).boundingBox2D'></a>

`boundingBox2D` [DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')

The location in EPSG:2180, easting in X\.

<a name='DiGi.GIS.Classes.OrtoAvailability.OrtoAvailability(string,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoEpoch_,System.Collections.Generic.IEnumerable_int_,System.Nullable_System.DateTimeOffset_).ortoEpochs'></a>

`ortoEpochs` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[OrtoEpoch](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoEpoch 'DiGi\.GIS\.Classes\.OrtoEpoch')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The distinct epochs in date order\.

<a name='DiGi.GIS.Classes.OrtoAvailability.OrtoAvailability(string,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoEpoch_,System.Collections.Generic.IEnumerable_int_,System.Nullable_System.DateTimeOffset_).gapDays'></a>

`gapDays` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The whole days between each pair of consecutive epochs; one element fewer than [ortoEpochs](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoAvailability.OrtoAvailability(string,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoEpoch_,System.Collections.Generic.IEnumerable_int_,System.Nullable_System.DateTimeOffset_).ortoEpochs 'DiGi\.GIS\.Classes\.OrtoAvailability\.OrtoAvailability\(string, DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.OrtoEpoch\>, System\.Collections\.Generic\.IEnumerable\<int\>, System\.Nullable\<System\.DateTimeOffset\>\)\.ortoEpochs')\.

<a name='DiGi.GIS.Classes.OrtoAvailability.OrtoAvailability(string,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoEpoch_,System.Collections.Generic.IEnumerable_int_,System.Nullable_System.DateTimeOffset_).probeDate'></a>

`probeDate` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The moment the index was read, at which the last epoch is right censored\.

<a name='DiGi.GIS.Classes.OrtoAvailability.OrtoAvailability(System.Text.Json.Nodes.JsonObject)'></a>

## OrtoAvailability\(JsonObject\) Constructor

Initializes a new instance of the [OrtoAvailability](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoAvailability 'DiGi\.GIS\.Classes\.OrtoAvailability') class from a JSON object\.

```csharp
public OrtoAvailability(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoAvailability.OrtoAvailability(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the cell data\.
### Properties

<a name='DiGi.GIS.Classes.OrtoAvailability.BoundingBox2D'></a>

## OrtoAvailability\.BoundingBox2D Property

Gets a clone of the location in EPSG:2180, easting in X\.

```csharp
public DiGi.Geometry.Planar.Classes.BoundingBox2D? BoundingBox2D { get; }
```

#### Property Value
[DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')

<a name='DiGi.GIS.Classes.OrtoAvailability.GapDays'></a>

## OrtoAvailability\.GapDays Property

Gets a copy of the whole days between each pair of consecutive epochs\.

```csharp
public System.Collections.Generic.List<int>? GapDays { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.GIS.Classes.OrtoAvailability.LocationKey'></a>

## OrtoAvailability\.LocationKey Property

Gets the culture\-invariant key of the location\.

```csharp
public string? LocationKey { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.OrtoAvailability.OrtoEpochs'></a>

## OrtoAvailability\.OrtoEpochs Property

Gets clones of the distinct epochs in date order\.

```csharp
public System.Collections.Generic.List<DiGi.GIS.Classes.OrtoEpoch>? OrtoEpochs { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[OrtoEpoch](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoEpoch 'DiGi\.GIS\.Classes\.OrtoEpoch')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.GIS.Classes.OrtoAvailability.ProbeDate'></a>

## OrtoAvailability\.ProbeDate Property

Gets the moment the index was read, at which the last epoch is right censored\.

```csharp
public System.Nullable<System.DateTimeOffset> ProbeDate { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.GIS.Classes.OrtoAvailabilityMatrix'></a>

## OrtoAvailabilityMatrix Class

Represents an orthophoto availability matrix over a regular EPSG:2180 grid, together with the options it was built with, so a stored table is self\-describing\.

Build with [OrtoAvailabilityMatrix\(this IEnumerable&lt;OrtoSheet&gt;, double, double, Nullable&lt;DateTimeOffset&gt;\)](DiGi.GIS.md#DiGi.GIS.Create.OrtoAvailabilityMatrix(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,double,double,System.Nullable_System.DateTimeOffset_) 'DiGi\.GIS\.Create\.OrtoAvailabilityMatrix\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.OrtoSheet\>, double, double, System\.Nullable\<System\.DateTimeOffset\>\)'); this constructor stores what it is given.

```csharp
public class OrtoAvailabilityMatrix : DiGi.Core.Classes.SerializableObject, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → OrtoAvailabilityMatrix

Implements [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.GIS.Classes.OrtoAvailabilityMatrix.OrtoAvailabilityMatrix(DiGi.GIS.Classes.OrtoAvailabilityMatrix)'></a>

## OrtoAvailabilityMatrix\(OrtoAvailabilityMatrix\) Constructor

Initializes a new instance of the [OrtoAvailabilityMatrix](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoAvailabilityMatrix 'DiGi\.GIS\.Classes\.OrtoAvailabilityMatrix') class by copying an existing instance\.

```csharp
public OrtoAvailabilityMatrix(DiGi.GIS.Classes.OrtoAvailabilityMatrix? ortoAvailabilityMatrix);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoAvailabilityMatrix.OrtoAvailabilityMatrix(DiGi.GIS.Classes.OrtoAvailabilityMatrix).ortoAvailabilityMatrix'></a>

`ortoAvailabilityMatrix` [OrtoAvailabilityMatrix](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoAvailabilityMatrix 'DiGi\.GIS\.Classes\.OrtoAvailabilityMatrix')

The source matrix to copy from\.

<a name='DiGi.GIS.Classes.OrtoAvailabilityMatrix.OrtoAvailabilityMatrix(double,double,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoAvailability_,System.Nullable_System.DateTimeOffset_)'></a>

## OrtoAvailabilityMatrix\(double, double, IEnumerable\<OrtoAvailability\>, Nullable\<DateTimeOffset\>\) Constructor

Initializes a new instance of the [OrtoAvailabilityMatrix](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoAvailabilityMatrix 'DiGi\.GIS\.Classes\.OrtoAvailabilityMatrix') class\.

```csharp
public OrtoAvailabilityMatrix(double cellSize, double coverageFraction, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.OrtoAvailability>? ortoAvailabilities, System.Nullable<System.DateTimeOffset> probeDate);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoAvailabilityMatrix.OrtoAvailabilityMatrix(double,double,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoAvailability_,System.Nullable_System.DateTimeOffset_).cellSize'></a>

`cellSize` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The grid cell size in metres\.

<a name='DiGi.GIS.Classes.OrtoAvailabilityMatrix.OrtoAvailabilityMatrix(double,double,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoAvailability_,System.Nullable_System.DateTimeOffset_).coverageFraction'></a>

`coverageFraction` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The fraction of a cell the union of the footprints of one date must cover for that date to count at that cell\.

<a name='DiGi.GIS.Classes.OrtoAvailabilityMatrix.OrtoAvailabilityMatrix(double,double,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoAvailability_,System.Nullable_System.DateTimeOffset_).ortoAvailabilities'></a>

`ortoAvailabilities` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[OrtoAvailability](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoAvailability 'DiGi\.GIS\.Classes\.OrtoAvailability')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The cells of the matrix\.

<a name='DiGi.GIS.Classes.OrtoAvailabilityMatrix.OrtoAvailabilityMatrix(double,double,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoAvailability_,System.Nullable_System.DateTimeOffset_).probeDate'></a>

`probeDate` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The moment the index was read\.

<a name='DiGi.GIS.Classes.OrtoAvailabilityMatrix.OrtoAvailabilityMatrix(System.Text.Json.Nodes.JsonObject)'></a>

## OrtoAvailabilityMatrix\(JsonObject\) Constructor

Initializes a new instance of the [OrtoAvailabilityMatrix](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoAvailabilityMatrix 'DiGi\.GIS\.Classes\.OrtoAvailabilityMatrix') class from a JSON object\.

```csharp
public OrtoAvailabilityMatrix(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoAvailabilityMatrix.OrtoAvailabilityMatrix(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the matrix data\.
### Properties

<a name='DiGi.GIS.Classes.OrtoAvailabilityMatrix.CellSize'></a>

## OrtoAvailabilityMatrix\.CellSize Property

Gets the grid cell size in metres\.

```csharp
public double CellSize { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.Classes.OrtoAvailabilityMatrix.CoverageFraction'></a>

## OrtoAvailabilityMatrix\.CoverageFraction Property

Gets the fraction of a cell the union of the footprints of one date must cover for that date to count at that cell\.

```csharp
public double CoverageFraction { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.Classes.OrtoAvailabilityMatrix.OrtoAvailabilities'></a>

## OrtoAvailabilityMatrix\.OrtoAvailabilities Property

Gets clones of the cells of the matrix\.

```csharp
public System.Collections.Generic.List<DiGi.GIS.Classes.OrtoAvailability>? OrtoAvailabilities { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[OrtoAvailability](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoAvailability 'DiGi\.GIS\.Classes\.OrtoAvailability')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.GIS.Classes.OrtoAvailabilityMatrix.ProbeDate'></a>

## OrtoAvailabilityMatrix\.ProbeDate Property

Gets the moment the index was read\.

```csharp
public System.Nullable<System.DateTimeOffset> ProbeDate { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.GIS.Classes.OrtoData'></a>

## OrtoData Class

Represents orthophoto data, containing the image bytes, timestamp, location, and scale factor\.

[DateTime](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoData.DateTime 'DiGi\.GIS\.Classes\.OrtoData\.DateTime') is the year requested from the time-enabled WMS, not the date of the photograph: for a year with no flight the service answers the nearest earlier imagery (DiGi.GIS#17). The photograph's date is [AcquisitionDate](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoData.AcquisitionDate 'DiGi\.GIS\.Classes\.OrtoData\.AcquisitionDate'), read from the orthophoto sheet index ([AcquisitionOrtoSheet\(this IEnumerable&lt;OrtoSheet&gt;, Point2D, int\)](DiGi.GIS.md#DiGi.GIS.Query.AcquisitionOrtoSheet(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,DiGi.Geometry.Planar.Classes.Point2D,int) 'DiGi\.GIS\.Query\.AcquisitionOrtoSheet\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.OrtoSheet\>, DiGi\.Geometry\.Planar\.Classes\.Point2D, int\)')), and identical images share [ContentHash](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoData.ContentHash 'DiGi\.GIS\.Classes\.OrtoData\.ContentHash').

```csharp
public class OrtoData : DiGi.Core.Classes.SerializableObject, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → OrtoData

Implements [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.GIS.Classes.OrtoData.OrtoData(DiGi.GIS.Classes.OrtoData)'></a>

## OrtoData\(OrtoData\) Constructor

Initializes a new instance of the [OrtoData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoData 'DiGi\.GIS\.Classes\.OrtoData') class by copying an existing instance\.

```csharp
public OrtoData(DiGi.GIS.Classes.OrtoData? ortoData);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoData.OrtoData(DiGi.GIS.Classes.OrtoData).ortoData'></a>

`ortoData` [OrtoData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoData 'DiGi\.GIS\.Classes\.OrtoData')

The source orthophoto data to copy from\.

<a name='DiGi.GIS.Classes.OrtoData.OrtoData(System.DateTime,byte[],double,DiGi.Geometry.Planar.Classes.Point2D,System.Nullable_System.DateTimeOffset_,DiGi.GIS.Enums.OrtoDatePrecision,string,string)'></a>

## OrtoData\(DateTime, byte\[\], double, Point2D, Nullable\<DateTimeOffset\>, OrtoDatePrecision, string, string\) Constructor

Initializes a new instance of the [OrtoData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoData 'DiGi\.GIS\.Classes\.OrtoData') class\.

```csharp
public OrtoData(System.DateTime dateTime, byte[]? bytes, double scale, DiGi.Geometry.Planar.Classes.Point2D? location, System.Nullable<System.DateTimeOffset> acquisitionDate=null, DiGi.GIS.Enums.OrtoDatePrecision acquisitionDatePrecision=DiGi.GIS.Enums.OrtoDatePrecision.Undefined, string? sheetId=null, string? contentHash=null);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoData.OrtoData(System.DateTime,byte[],double,DiGi.Geometry.Planar.Classes.Point2D,System.Nullable_System.DateTimeOffset_,DiGi.GIS.Enums.OrtoDatePrecision,string,string).dateTime'></a>

`dateTime` [System\.DateTime](https://learn.microsoft.com/en-us/dotnet/api/system.datetime 'System\.DateTime')

The year requested from the time\-enabled WMS, as 1 January of that year\.

<a name='DiGi.GIS.Classes.OrtoData.OrtoData(System.DateTime,byte[],double,DiGi.Geometry.Planar.Classes.Point2D,System.Nullable_System.DateTimeOffset_,DiGi.GIS.Enums.OrtoDatePrecision,string,string).bytes'></a>

`bytes` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The bitmap image stored as bytes\.

<a name='DiGi.GIS.Classes.OrtoData.OrtoData(System.DateTime,byte[],double,DiGi.Geometry.Planar.Classes.Point2D,System.Nullable_System.DateTimeOffset_,DiGi.GIS.Enums.OrtoDatePrecision,string,string).scale'></a>

`scale` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The scale factor of the image\.

<a name='DiGi.GIS.Classes.OrtoData.OrtoData(System.DateTime,byte[],double,DiGi.Geometry.Planar.Classes.Point2D,System.Nullable_System.DateTimeOffset_,DiGi.GIS.Enums.OrtoDatePrecision,string,string).location'></a>

`location` [DiGi\.Geometry\.Planar\.Classes\.Point2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.point2d 'DiGi\.Geometry\.Planar\.Classes\.Point2D')

The top\-left corner coordinates of the picture\.

<a name='DiGi.GIS.Classes.OrtoData.OrtoData(System.DateTime,byte[],double,DiGi.Geometry.Planar.Classes.Point2D,System.Nullable_System.DateTimeOffset_,DiGi.GIS.Enums.OrtoDatePrecision,string,string).acquisitionDate'></a>

`acquisitionDate` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The date the photograph was taken, from the orthophoto sheet index, or null when no sheet was resolved\.

<a name='DiGi.GIS.Classes.OrtoData.OrtoData(System.DateTime,byte[],double,DiGi.Geometry.Planar.Classes.Point2D,System.Nullable_System.DateTimeOffset_,DiGi.GIS.Enums.OrtoDatePrecision,string,string).acquisitionDatePrecision'></a>

`acquisitionDatePrecision` [OrtoDatePrecision](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoDatePrecision 'DiGi\.GIS\.Enums\.OrtoDatePrecision')

The precision of [acquisitionDate](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoData.OrtoData(System.DateTime,byte[],double,DiGi.Geometry.Planar.Classes.Point2D,System.Nullable_System.DateTimeOffset_,DiGi.GIS.Enums.OrtoDatePrecision,string,string).acquisitionDate 'DiGi\.GIS\.Classes\.OrtoData\.OrtoData\(System\.DateTime, byte\[\], double, DiGi\.Geometry\.Planar\.Classes\.Point2D, System\.Nullable\<System\.DateTimeOffset\>, DiGi\.GIS\.Enums\.OrtoDatePrecision, string, string\)\.acquisitionDate'); [Undefined](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoDatePrecision.Undefined 'DiGi\.GIS\.Enums\.OrtoDatePrecision\.Undefined') when no sheet was resolved\.

<a name='DiGi.GIS.Classes.OrtoData.OrtoData(System.DateTime,byte[],double,DiGi.Geometry.Planar.Classes.Point2D,System.Nullable_System.DateTimeOffset_,DiGi.GIS.Enums.OrtoDatePrecision,string,string).sheetId'></a>

`sheetId` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The identifier of the index sheet the date was read from\.

<a name='DiGi.GIS.Classes.OrtoData.OrtoData(System.DateTime,byte[],double,DiGi.Geometry.Planar.Classes.Point2D,System.Nullable_System.DateTimeOffset_,DiGi.GIS.Enums.OrtoDatePrecision,string,string).contentHash'></a>

`contentHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of [bytes](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoData.OrtoData(System.DateTime,byte[],double,DiGi.Geometry.Planar.Classes.Point2D,System.Nullable_System.DateTimeOffset_,DiGi.GIS.Enums.OrtoDatePrecision,string,string).bytes 'DiGi\.GIS\.Classes\.OrtoData\.OrtoData\(System\.DateTime, byte\[\], double, DiGi\.Geometry\.Planar\.Classes\.Point2D, System\.Nullable\<System\.DateTimeOffset\>, DiGi\.GIS\.Enums\.OrtoDatePrecision, string, string\)\.bytes') \([ContentHash\(this byte\[\]\)](DiGi.GIS.md#DiGi.GIS.Query.ContentHash(thisbyte[]) 'DiGi\.GIS\.Query\.ContentHash\(this byte\[\]\)')\)\.

<a name='DiGi.GIS.Classes.OrtoData.OrtoData(System.Text.Json.Nodes.JsonObject)'></a>

## OrtoData\(JsonObject\) Constructor

Initializes a new instance of the [OrtoData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoData 'DiGi\.GIS\.Classes\.OrtoData') class from a JSON object\.

```csharp
public OrtoData(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoData.OrtoData(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing orthophoto data\.
### Properties

<a name='DiGi.GIS.Classes.OrtoData.AcquisitionDate'></a>

## OrtoData\.AcquisitionDate Property

Gets the date the photograph was taken, read from the orthophoto sheet index, or null when no sheet was resolved\.

```csharp
public System.Nullable<System.DateTimeOffset> AcquisitionDate { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.GIS.Classes.OrtoData.AcquisitionDatePrecision'></a>

## OrtoData\.AcquisitionDatePrecision Property

Gets the precision of [AcquisitionDate](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoData.AcquisitionDate 'DiGi\.GIS\.Classes\.OrtoData\.AcquisitionDate'): [Year](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoDatePrecision.Year 'DiGi\.GIS\.Enums\.OrtoDatePrecision\.Year') for an analog placeholder date, [Undefined](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoDatePrecision.Undefined 'DiGi\.GIS\.Enums\.OrtoDatePrecision\.Undefined') when no sheet was resolved \(an undated image, never an observation boundary\)\.

```csharp
public DiGi.GIS.Enums.OrtoDatePrecision AcquisitionDatePrecision { get; }
```

#### Property Value
[OrtoDatePrecision](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoDatePrecision 'DiGi\.GIS\.Enums\.OrtoDatePrecision')

<a name='DiGi.GIS.Classes.OrtoData.Bytes'></a>

## OrtoData\.Bytes Property

Bitmap image stored in bytes

```csharp
public byte[]? Bytes { get; }
```

#### Property Value
[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

<a name='DiGi.GIS.Classes.OrtoData.ContentHash'></a>

## OrtoData\.ContentHash Property

Gets the SHA\-256 of [Bytes](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoData.Bytes 'DiGi\.GIS\.Classes\.OrtoData\.Bytes'); identical images share it and are one observation \([OrtoObservations\(this IEnumerable&lt;OrtoData&gt;\)](DiGi.GIS.md#DiGi.GIS.Query.OrtoObservations(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoData_) 'DiGi\.GIS\.Query\.OrtoObservations\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.OrtoData\>\)')\)\.

```csharp
public string? ContentHash { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.OrtoData.DateTime'></a>

## OrtoData\.DateTime Property

Gets the year requested from the time\-enabled WMS, as 1 January of that year\. It is not the date of the photograph; see [AcquisitionDate](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoData.AcquisitionDate 'DiGi\.GIS\.Classes\.OrtoData\.AcquisitionDate')\.

```csharp
public System.DateTime DateTime { get; }
```

#### Property Value
[System\.DateTime](https://learn.microsoft.com/en-us/dotnet/api/system.datetime 'System\.DateTime')

<a name='DiGi.GIS.Classes.OrtoData.Location'></a>

## OrtoData\.Location Property

Top left corner of picture stored in bytes

```csharp
public DiGi.Geometry.Planar.Classes.Point2D? Location { get; }
```

#### Property Value
[DiGi\.Geometry\.Planar\.Classes\.Point2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.point2d 'DiGi\.Geometry\.Planar\.Classes\.Point2D')

<a name='DiGi.GIS.Classes.OrtoData.Scale'></a>

## OrtoData\.Scale Property

Gets the scale factor of the orthophoto\.

```csharp
public double Scale { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.Classes.OrtoData.SheetId'></a>

## OrtoData\.SheetId Property

Gets the identifier of the orthophoto index sheet [AcquisitionDate](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoData.AcquisitionDate 'DiGi\.GIS\.Classes\.OrtoData\.AcquisitionDate') was read from\.

```csharp
public string? SheetId { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Methods

<a name='DiGi.GIS.Classes.OrtoData.FromOrto(DiGi.Geometry.Planar.Classes.Point2D)'></a>

## OrtoData\.FromOrto\(Point2D\) Method

Transforms a point from orthophoto coordinates to world/GIS coordinates\.

```csharp
public DiGi.Geometry.Planar.Classes.Point2D? FromOrto(DiGi.Geometry.Planar.Classes.Point2D? point2D);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoData.FromOrto(DiGi.Geometry.Planar.Classes.Point2D).point2D'></a>

`point2D` [DiGi\.Geometry\.Planar\.Classes\.Point2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.point2d 'DiGi\.Geometry\.Planar\.Classes\.Point2D')

The point in orthophoto coordinates\.

#### Returns
[DiGi\.Geometry\.Planar\.Classes\.Point2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.point2d 'DiGi\.Geometry\.Planar\.Classes\.Point2D')  
The transformed point in world/GIS coordinates, or null if the input is null\.

<a name='DiGi.GIS.Classes.OrtoData.FromOrto(DiGi.Geometry.Planar.Classes.PolygonalFace2D)'></a>

## OrtoData\.FromOrto\(PolygonalFace2D\) Method

Transforms a polygonal face from orthophoto coordinates to world/GIS coordinates\.

```csharp
public DiGi.Geometry.Planar.Classes.PolygonalFace2D? FromOrto(DiGi.Geometry.Planar.Classes.PolygonalFace2D? polygonalFace2D);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoData.FromOrto(DiGi.Geometry.Planar.Classes.PolygonalFace2D).polygonalFace2D'></a>

`polygonalFace2D` [DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygonalface2d 'DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D')

The polygonal face in orthophoto coordinates\.

#### Returns
[DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygonalface2d 'DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D')  
The transformed polygonal face in world/GIS coordinates, or null if the input is null\.

<a name='DiGi.GIS.Classes.OrtoData.FromOrto(DiGi.Geometry.Planar.Interfaces.IPolygonal2D)'></a>

## OrtoData\.FromOrto\(IPolygonal2D\) Method

Transforms a polygonal object from orthophoto coordinates to world/GIS coordinates\.

```csharp
public DiGi.Geometry.Planar.Interfaces.IPolygonal2D? FromOrto(DiGi.Geometry.Planar.Interfaces.IPolygonal2D? polygonal2D);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoData.FromOrto(DiGi.Geometry.Planar.Interfaces.IPolygonal2D).polygonal2D'></a>

`polygonal2D` [DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.interfaces.ipolygonal2d 'DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D')

The polygonal object in orthophoto coordinates\.

#### Returns
[DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.interfaces.ipolygonal2d 'DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D')  
The transformed polygonal object in world/GIS coordinates, or null if the input is null\.

<a name='DiGi.GIS.Classes.OrtoData.GetBoundingBox(DiGi.GIS.Enums.GeometryContext)'></a>

## OrtoData\.GetBoundingBox\(GeometryContext\) Method

Calculates the bounding box of the orthophoto data based on the specified geometry context\.

```csharp
public DiGi.Geometry.Planar.Classes.BoundingBox2D? GetBoundingBox(DiGi.GIS.Enums.GeometryContext geometryContext);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoData.GetBoundingBox(DiGi.GIS.Enums.GeometryContext).geometryContext'></a>

`geometryContext` [GeometryContext](DiGi.GIS.Enums.md#DiGi.GIS.Enums.GeometryContext 'DiGi\.GIS\.Enums\.GeometryContext')

The coordinate system context \(Local or Global\) for the bounding box\.

#### Returns
[DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')  
A [DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D') representing the area, or null if location is missing or context is undefined\.

<a name='DiGi.GIS.Classes.OrtoData.GetSize(DiGi.GIS.Enums.GeometryContext)'></a>

## OrtoData\.GetSize\(GeometryContext\) Method

Retrieves the dimensions of the orthophoto image, adjusted for the specified geometry context\.

```csharp
public DiGi.Core.Classes.Size? GetSize(DiGi.GIS.Enums.GeometryContext geometryContext);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoData.GetSize(DiGi.GIS.Enums.GeometryContext).geometryContext'></a>

`geometryContext` [GeometryContext](DiGi.GIS.Enums.md#DiGi.GIS.Enums.GeometryContext 'DiGi\.GIS\.Enums\.GeometryContext')

The coordinate system context \(Local or Global\) to determine scaling\.

#### Returns
[DiGi\.Core\.Classes\.Size](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.size 'DiGi\.Core\.Classes\.Size')  
A [DiGi\.Core\.Classes\.Size](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.size 'DiGi\.Core\.Classes\.Size') object containing width and height, or null if undefined or bytes are missing\.

<a name='DiGi.GIS.Classes.OrtoData.ToOrto(DiGi.Geometry.Planar.Classes.Point2D)'></a>

## OrtoData\.ToOrto\(Point2D\) Method

Transforms a point from world/GIS coordinates to orthophoto coordinates\.

```csharp
public DiGi.Geometry.Planar.Classes.Point2D? ToOrto(DiGi.Geometry.Planar.Classes.Point2D? point2D);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoData.ToOrto(DiGi.Geometry.Planar.Classes.Point2D).point2D'></a>

`point2D` [DiGi\.Geometry\.Planar\.Classes\.Point2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.point2d 'DiGi\.Geometry\.Planar\.Classes\.Point2D')

The point in world/GIS coordinates\.

#### Returns
[DiGi\.Geometry\.Planar\.Classes\.Point2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.point2d 'DiGi\.Geometry\.Planar\.Classes\.Point2D')  
The transformed point in orthophoto coordinates, or null if the input is null\.

<a name='DiGi.GIS.Classes.OrtoData.ToOrto(DiGi.Geometry.Planar.Classes.PolygonalFace2D)'></a>

## OrtoData\.ToOrto\(PolygonalFace2D\) Method

Transforms a polygonal face from world/GIS coordinates to orthophoto coordinates\.

```csharp
public DiGi.Geometry.Planar.Classes.PolygonalFace2D? ToOrto(DiGi.Geometry.Planar.Classes.PolygonalFace2D? polygonalFace2D);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoData.ToOrto(DiGi.Geometry.Planar.Classes.PolygonalFace2D).polygonalFace2D'></a>

`polygonalFace2D` [DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygonalface2d 'DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D')

The polygonal face in world/GIS coordinates\.

#### Returns
[DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygonalface2d 'DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D')  
The transformed polygonal face in orthophoto coordinates, or null if the input is null\.

<a name='DiGi.GIS.Classes.OrtoData.ToOrto(DiGi.Geometry.Planar.Interfaces.IPolygonal2D)'></a>

## OrtoData\.ToOrto\(IPolygonal2D\) Method

Transforms a polygonal object from world/GIS coordinates to orthophoto coordinates\.

```csharp
public DiGi.Geometry.Planar.Interfaces.IPolygonal2D? ToOrto(DiGi.Geometry.Planar.Interfaces.IPolygonal2D? polygonal2D);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoData.ToOrto(DiGi.Geometry.Planar.Interfaces.IPolygonal2D).polygonal2D'></a>

`polygonal2D` [DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.interfaces.ipolygonal2d 'DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D')

The polygonal object in world/GIS coordinates\.

#### Returns
[DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.interfaces.ipolygonal2d 'DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D')  
The transformed polygonal object in orthophoto coordinates, or null if the input is null\.

<a name='DiGi.GIS.Classes.OrtoDatas'></a>

## OrtoDatas Class

Represents a collection of orthophoto data, providing functionality to manage and retrieve spatial and temporal information\.

```csharp
public class OrtoDatas : DiGi.Core.Classes.GuidObject, DiGi.GIS.Interfaces.IGISGuidObject, DiGi.GIS.Interfaces.IGISUniqueObject, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IUniqueObject, DiGi.Core.Interfaces.IGuidObject, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.OrtoData>, System.Collections.IEnumerable
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.UniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueobject 'DiGi\.Core\.Classes\.UniqueObject') → [DiGi\.Core\.Classes\.GuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject 'DiGi\.Core\.Classes\.GuidObject') → OrtoDatas

Implements [IGISGuidObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISGuidObject 'DiGi\.GIS\.Interfaces\.IGISGuidObject'), [IGISUniqueObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISUniqueObject 'DiGi\.GIS\.Interfaces\.IGISUniqueObject'), [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IUniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iuniqueobject 'DiGi\.Core\.Interfaces\.IUniqueObject'), [DiGi\.Core\.Interfaces\.IGuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iguidobject 'DiGi\.Core\.Interfaces\.IGuidObject'), [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[OrtoData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoData 'DiGi\.GIS\.Classes\.OrtoData')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1'), [System\.Collections\.IEnumerable](https://learn.microsoft.com/en-us/dotnet/api/system.collections.ienumerable 'System\.Collections\.IEnumerable')
### Constructors

<a name='DiGi.GIS.Classes.OrtoDatas.OrtoDatas(DiGi.GIS.Classes.OrtoDatas)'></a>

## OrtoDatas\(OrtoDatas\) Constructor

Initializes a new instance of the OrtoDatas class by copying an existing instance\.

```csharp
public OrtoDatas(DiGi.GIS.Classes.OrtoDatas? ortoDatas);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoDatas.OrtoDatas(DiGi.GIS.Classes.OrtoDatas).ortoDatas'></a>

`ortoDatas` [OrtoDatas](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatas 'DiGi\.GIS\.Classes\.OrtoDatas')

The source orthophoto data collection to copy from\.

<a name='DiGi.GIS.Classes.OrtoDatas.OrtoDatas(string,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoData_)'></a>

## OrtoDatas\(string, IEnumerable\<OrtoData\>\) Constructor

Initializes a new instance of the OrtoDatas class with a specified reference and values\.

```csharp
public OrtoDatas(string? reference, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.OrtoData>? values);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoDatas.OrtoDatas(string,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoData_).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reference identifier for the orthophoto data\.

<a name='DiGi.GIS.Classes.OrtoDatas.OrtoDatas(string,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoData_).values'></a>

`values` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[OrtoData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoData 'DiGi\.GIS\.Classes\.OrtoData')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The collection of orthophoto data entries\.

<a name='DiGi.GIS.Classes.OrtoDatas.OrtoDatas(System.Text.Json.Nodes.JsonObject)'></a>

## OrtoDatas\(JsonObject\) Constructor

Initializes a new instance of the OrtoDatas class from a JSON object\.

```csharp
public OrtoDatas(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoDatas.OrtoDatas(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the orthophoto data\.
### Properties

<a name='DiGi.GIS.Classes.OrtoDatas.Reference'></a>

## OrtoDatas\.Reference Property

Gets the reference identifier associated with the orthophoto data collection\.

```csharp
public string? Reference { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Methods

<a name='DiGi.GIS.Classes.OrtoDatas.GetBoundingBox(DiGi.GIS.Enums.GeometryContext)'></a>

## OrtoDatas\.GetBoundingBox\(GeometryContext\) Method

Calculates the bounding box that encompasses all orthophoto data in the collection based on the provided geometry context\.

```csharp
public DiGi.Geometry.Planar.Classes.BoundingBox2D? GetBoundingBox(DiGi.GIS.Enums.GeometryContext geometryContext);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoDatas.GetBoundingBox(DiGi.GIS.Enums.GeometryContext).geometryContext'></a>

`geometryContext` [GeometryContext](DiGi.GIS.Enums.md#DiGi.GIS.Enums.GeometryContext 'DiGi\.GIS\.Enums\.GeometryContext')

The context used to determine the coordinate system or projection for the bounding box\.

#### Returns
[DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')  
A [DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D') containing all entries, or null if no valid data exists or the context is undefined\.

<a name='DiGi.GIS.Classes.OrtoDatas.GetBytes(System.DateTime)'></a>

## OrtoDatas\.GetBytes\(DateTime\) Method

Retrieves the raw bytes of the orthophoto data for a specific date\.

```csharp
public byte[]? GetBytes(System.DateTime dateTime);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoDatas.GetBytes(System.DateTime).dateTime'></a>

`dateTime` [System\.DateTime](https://learn.microsoft.com/en-us/dotnet/api/system.datetime 'System\.DateTime')

The date for which to retrieve the bytes\.

#### Returns
[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
A byte array containing the orthophoto data, or null if no data is found for the specified date\.

<a name='DiGi.GIS.Classes.OrtoDatas.GetEnumerator()'></a>

## OrtoDatas\.GetEnumerator\(\) Method

Returns an enumerator that iterates through the collection of [OrtoData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoData 'DiGi\.GIS\.Classes\.OrtoData')\.

```csharp
public System.Collections.Generic.IEnumerator<DiGi.GIS.Classes.OrtoData> GetEnumerator();
```

Implements [GetEnumerator\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1.getenumerator 'System\.Collections\.Generic\.IEnumerable\`1\.GetEnumerator'), [GetEnumerator\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.collections.ienumerable.getenumerator 'System\.Collections\.IEnumerable\.GetEnumerator')

#### Returns
[System\.Collections\.Generic\.IEnumerator&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerator-1 'System\.Collections\.Generic\.IEnumerator\`1')[OrtoData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoData 'DiGi\.GIS\.Classes\.OrtoData')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerator-1 'System\.Collections\.Generic\.IEnumerator\`1')  
An enumerator for the orthophoto data collection\.

### Remarks
Enumerates the live collection in sorted\-key order\. Mutating the collection while enumeration is active throws [System\.InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception 'System\.InvalidOperationException')\.

<a name='DiGi.GIS.Classes.OrtoDatas.GetOrtoData(System.DateTime)'></a>

## OrtoDatas\.GetOrtoData\(DateTime\) Method

Retrieves the orthophoto data object for a specific date, or the closest available entry preceding that date\.

```csharp
public DiGi.GIS.Classes.OrtoData? GetOrtoData(System.DateTime dateTime);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoDatas.GetOrtoData(System.DateTime).dateTime'></a>

`dateTime` [System\.DateTime](https://learn.microsoft.com/en-us/dotnet/api/system.datetime 'System\.DateTime')

The target date to search for\.

#### Returns
[OrtoData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoData 'DiGi\.GIS\.Classes\.OrtoData')  
The [OrtoData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoData 'DiGi\.GIS\.Classes\.OrtoData') object associated with the specified date or the nearest lower value; otherwise, null\.

<a name='DiGi.GIS.Classes.OrtoDatas.Reduce()'></a>

## OrtoDatas\.Reduce\(\) Method

Reduces the collection by removing redundant entries where the binary data is identical to the preceding entry\.

```csharp
public void Reduce();
```

<a name='DiGi.GIS.Classes.OrtoDatas.TryGetDateTime(System.DateTime,System.DateTime)'></a>

## OrtoDatas\.TryGetDateTime\(DateTime, DateTime\) Method

Attempts to retrieve the minimum and maximum dates present in the orthophoto data collection\.

```csharp
public bool TryGetDateTime(out System.DateTime dateTime_Min, out System.DateTime dateTime_Max);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoDatas.TryGetDateTime(System.DateTime,System.DateTime).dateTime_Min'></a>

`dateTime_Min` [System\.DateTime](https://learn.microsoft.com/en-us/dotnet/api/system.datetime 'System\.DateTime')

When this method returns, contains the earliest date in the collection if successful\.

<a name='DiGi.GIS.Classes.OrtoDatas.TryGetDateTime(System.DateTime,System.DateTime).dateTime_Max'></a>

`dateTime_Max` [System\.DateTime](https://learn.microsoft.com/en-us/dotnet/api/system.datetime 'System\.DateTime')

When this method returns, contains the latest date in the collection if successful\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the dates were successfully retrieved; otherwise, false\.

<a name='DiGi.GIS.Classes.OrtoDatas.TryGetYears(System.Collections.Generic.HashSet_int_)'></a>

## OrtoDatas\.TryGetYears\(HashSet\<int\>\) Method

Attempts to retrieve the set of years covered by the orthophoto data collection\.

```csharp
public bool TryGetYears(out System.Collections.Generic.HashSet<int>? years);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoDatas.TryGetYears(System.Collections.Generic.HashSet_int_).years'></a>

`years` [System\.Collections\.Generic\.HashSet&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')

When this method returns, contains a hash set of all years between the minimum and maximum dates in the collection, or null if retrieval fails\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the range of years was successfully determined; otherwise, false\.
### Explicit Interface Implementations

<a name='DiGi.GIS.Classes.OrtoDatas.System.Collections.IEnumerable.GetEnumerator()'></a>

## System\.Collections\.IEnumerable\.GetEnumerator\(\) Method

Returns an enumerator that iterates through the collection\.

```csharp
System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
```

Implements [GetEnumerator\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.collections.ienumerable.getenumerator 'System\.Collections\.IEnumerable\.GetEnumerator')

<a name='DiGi.GIS.Classes.OrtoDatasBatch'></a>

## OrtoDatasBatch Class

The buildings one job fetches the yearly orthophotos of, together with everything the images depend on\.

The years stand here, not in the code that downloads, so that the result follows from the batch alone and not from the clock of the machine.

```csharp
public class OrtoDatasBatch : DiGi.Core.Classes.SerializableObject, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → OrtoDatasBatch

Implements [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.GIS.Classes.OrtoDatasBatch.OrtoDatasBatch(DiGi.GIS.Classes.OrtoDatasBatch)'></a>

## OrtoDatasBatch\(OrtoDatasBatch\) Constructor

Initializes a new instance of the [OrtoDatasBatch](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasBatch 'DiGi\.GIS\.Classes\.OrtoDatasBatch') class by copying an existing instance\.

```csharp
public OrtoDatasBatch(DiGi.GIS.Classes.OrtoDatasBatch? ortoDatasBatch);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoDatasBatch.OrtoDatasBatch(DiGi.GIS.Classes.OrtoDatasBatch).ortoDatasBatch'></a>

`ortoDatasBatch` [OrtoDatasBatch](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasBatch 'DiGi\.GIS\.Classes\.OrtoDatasBatch')

The source batch to copy from\.

<a name='DiGi.GIS.Classes.OrtoDatasBatch.OrtoDatasBatch(System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoDatasBatchItem_,DiGi.Core.Classes.Range_int_,double,double,bool,bool)'></a>

## OrtoDatasBatch\(IEnumerable\<OrtoDatasBatchItem\>, Range\<int\>, double, double, bool, bool\) Constructor

Initializes a new instance of the [OrtoDatasBatch](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasBatch 'DiGi\.GIS\.Classes\.OrtoDatasBatch') class\.

```csharp
public OrtoDatasBatch(System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.OrtoDatasBatchItem?>? ortoDatasBatchItems, DiGi.Core.Classes.Range<int>? years, double offset=5.0, double width=320.0, bool reduce=true, bool squared=true);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoDatasBatch.OrtoDatasBatch(System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoDatasBatchItem_,DiGi.Core.Classes.Range_int_,double,double,bool,bool).ortoDatasBatchItems'></a>

`ortoDatasBatchItems` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[OrtoDatasBatchItem](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasBatchItem 'DiGi\.GIS\.Classes\.OrtoDatasBatchItem')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The buildings of the batch\.

<a name='DiGi.GIS.Classes.OrtoDatasBatch.OrtoDatasBatch(System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoDatasBatchItem_,DiGi.Core.Classes.Range_int_,double,double,bool,bool).years'></a>

`years` [DiGi\.Core\.Classes\.Range&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')

The years to fetch\.

<a name='DiGi.GIS.Classes.OrtoDatasBatch.OrtoDatasBatch(System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoDatasBatchItem_,DiGi.Core.Classes.Range_int_,double,double,bool,bool).offset'></a>

`offset` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance in metres the area reaches beyond the building\.

<a name='DiGi.GIS.Classes.OrtoDatasBatch.OrtoDatasBatch(System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoDatasBatchItem_,DiGi.Core.Classes.Range_int_,double,double,bool,bool).width'></a>

`width` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The width of an image in pixels\.

<a name='DiGi.GIS.Classes.OrtoDatasBatch.OrtoDatasBatch(System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoDatasBatchItem_,DiGi.Core.Classes.Range_int_,double,double,bool,bool).reduce'></a>

`reduce` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether an image equal to the one before it is left out\.

<a name='DiGi.GIS.Classes.OrtoDatasBatch.OrtoDatasBatch(System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoDatasBatchItem_,DiGi.Core.Classes.Range_int_,double,double,bool,bool).squared'></a>

`squared` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the area is made square\.

<a name='DiGi.GIS.Classes.OrtoDatasBatch.OrtoDatasBatch(System.Text.Json.Nodes.JsonObject)'></a>

## OrtoDatasBatch\(JsonObject\) Constructor

Initializes a new instance of the [OrtoDatasBatch](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasBatch 'DiGi\.GIS\.Classes\.OrtoDatasBatch') class from a JSON object\.

```csharp
public OrtoDatasBatch(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoDatasBatch.OrtoDatasBatch(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the batch data\.
### Properties

<a name='DiGi.GIS.Classes.OrtoDatasBatch.Offset'></a>

## OrtoDatasBatch\.Offset Property

Gets the distance in metres the area reaches beyond the building\.

```csharp
public double Offset { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.Classes.OrtoDatasBatch.OrtoDatasBatchItems'></a>

## OrtoDatasBatch\.OrtoDatasBatchItems Property

Gets clones of the buildings of the batch\.

```csharp
public System.Collections.Generic.List<DiGi.GIS.Classes.OrtoDatasBatchItem>? OrtoDatasBatchItems { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[OrtoDatasBatchItem](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasBatchItem 'DiGi\.GIS\.Classes\.OrtoDatasBatchItem')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.GIS.Classes.OrtoDatasBatch.Reduce'></a>

## OrtoDatasBatch\.Reduce Property

Gets a value indicating whether an image equal to the one before it is left out\.

```csharp
public bool Reduce { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.GIS.Classes.OrtoDatasBatch.Squared'></a>

## OrtoDatasBatch\.Squared Property

Gets a value indicating whether the area is made square\.

```csharp
public bool Squared { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.GIS.Classes.OrtoDatasBatch.Width'></a>

## OrtoDatasBatch\.Width Property

Gets the width of an image in pixels\.

```csharp
public double Width { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.Classes.OrtoDatasBatch.Years'></a>

## OrtoDatasBatch\.Years Property

Gets a clone of the years to fetch\.

```csharp
public DiGi.Core.Classes.Range<int>? Years { get; }
```

#### Property Value
[DiGi\.Core\.Classes\.Range&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')

<a name='DiGi.GIS.Classes.OrtoDatasBatchItem'></a>

## OrtoDatasBatchItem Class

One building of an [OrtoDatasBatch](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasBatch 'DiGi\.GIS\.Classes\.OrtoDatasBatch'), with the queue entry it was taken from\.

```csharp
public class OrtoDatasBatchItem : DiGi.Core.Classes.SerializableObject, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → OrtoDatasBatchItem

Implements [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.GIS.Classes.OrtoDatasBatchItem.OrtoDatasBatchItem(DiGi.GIS.Classes.OrtoDatasBatchItem)'></a>

## OrtoDatasBatchItem\(OrtoDatasBatchItem\) Constructor

Initializes a new instance of the [OrtoDatasBatchItem](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasBatchItem 'DiGi\.GIS\.Classes\.OrtoDatasBatchItem') class by copying an existing instance\.

```csharp
public OrtoDatasBatchItem(DiGi.GIS.Classes.OrtoDatasBatchItem? ortoDatasBatchItem);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoDatasBatchItem.OrtoDatasBatchItem(DiGi.GIS.Classes.OrtoDatasBatchItem).ortoDatasBatchItem'></a>

`ortoDatasBatchItem` [OrtoDatasBatchItem](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasBatchItem 'DiGi\.GIS\.Classes\.OrtoDatasBatchItem')

The source item to copy from\.

<a name='DiGi.GIS.Classes.OrtoDatasBatchItem.OrtoDatasBatchItem(long,System.Nullable_int_,DiGi.GIS.Classes.Building2D)'></a>

## OrtoDatasBatchItem\(long, Nullable\<int\>, Building2D\) Constructor

Initializes a new instance of the [OrtoDatasBatchItem](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasBatchItem 'DiGi\.GIS\.Classes\.OrtoDatasBatchItem') class\.

```csharp
public OrtoDatasBatchItem(long id, System.Nullable<int> countyId, DiGi.GIS.Classes.Building2D? building2D);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoDatasBatchItem.OrtoDatasBatchItem(long,System.Nullable_int_,DiGi.GIS.Classes.Building2D).id'></a>

`id` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The id of the entry in the update queue\.

<a name='DiGi.GIS.Classes.OrtoDatasBatchItem.OrtoDatasBatchItem(long,System.Nullable_int_,DiGi.GIS.Classes.Building2D).countyId'></a>

`countyId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The id of the county part the entry was queued under, never the county code\.

<a name='DiGi.GIS.Classes.OrtoDatasBatchItem.OrtoDatasBatchItem(long,System.Nullable_int_,DiGi.GIS.Classes.Building2D).building2D'></a>

`building2D` [Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

The building to fetch the images of\.

<a name='DiGi.GIS.Classes.OrtoDatasBatchItem.OrtoDatasBatchItem(System.Text.Json.Nodes.JsonObject)'></a>

## OrtoDatasBatchItem\(JsonObject\) Constructor

Initializes a new instance of the [OrtoDatasBatchItem](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasBatchItem 'DiGi\.GIS\.Classes\.OrtoDatasBatchItem') class from a JSON object\.

```csharp
public OrtoDatasBatchItem(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoDatasBatchItem.OrtoDatasBatchItem(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the item data\.
### Properties

<a name='DiGi.GIS.Classes.OrtoDatasBatchItem.Building2D'></a>

## OrtoDatasBatchItem\.Building2D Property

Gets a clone of the building to fetch the images of\.

```csharp
public DiGi.GIS.Classes.Building2D? Building2D { get; }
```

#### Property Value
[Building2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Building2D 'DiGi\.GIS\.Classes\.Building2D')

<a name='DiGi.GIS.Classes.OrtoDatasBatchItem.CountyId'></a>

## OrtoDatasBatchItem\.CountyId Property

Gets the id of the county part the entry was queued under, never the county code\.

```csharp
public System.Nullable<int> CountyId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.GIS.Classes.OrtoDatasBatchItem.Id'></a>

## OrtoDatasBatchItem\.Id Property

Gets the id of the entry in the update queue\.

```csharp
public long Id { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.GIS.Classes.OrtoDatasBatchResult'></a>

## OrtoDatasBatchResult Class

What became of the buildings of an [OrtoDatasBatch](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasBatch 'DiGi\.GIS\.Classes\.OrtoDatasBatch')\.

A building of the batch that is named in none of the three lists was not tried: the download stopped before it.

```csharp
public class OrtoDatasBatchResult : DiGi.Core.Classes.SerializableObject, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → OrtoDatasBatchResult

Implements [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iresult 'DiGi\.Core\.Interfaces\.IResult')
### Constructors

<a name='DiGi.GIS.Classes.OrtoDatasBatchResult.OrtoDatasBatchResult(DiGi.GIS.Classes.OrtoDatasBatchResult)'></a>

## OrtoDatasBatchResult\(OrtoDatasBatchResult\) Constructor

Initializes a new instance of the [OrtoDatasBatchResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasBatchResult 'DiGi\.GIS\.Classes\.OrtoDatasBatchResult') class by copying an existing instance\.

```csharp
public OrtoDatasBatchResult(DiGi.GIS.Classes.OrtoDatasBatchResult? ortoDatasBatchResult);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoDatasBatchResult.OrtoDatasBatchResult(DiGi.GIS.Classes.OrtoDatasBatchResult).ortoDatasBatchResult'></a>

`ortoDatasBatchResult` [OrtoDatasBatchResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasBatchResult 'DiGi\.GIS\.Classes\.OrtoDatasBatchResult')

The source result to copy from\.

<a name='DiGi.GIS.Classes.OrtoDatasBatchResult.OrtoDatasBatchResult(System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoDatas_,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_string_)'></a>

## OrtoDatasBatchResult\(IEnumerable\<OrtoDatas\>, IEnumerable\<string\>, IEnumerable\<string\>\) Constructor

Initializes a new instance of the [OrtoDatasBatchResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasBatchResult 'DiGi\.GIS\.Classes\.OrtoDatasBatchResult') class\.

```csharp
public OrtoDatasBatchResult(System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.OrtoDatas?>? ortoDatasList, System.Collections.Generic.IEnumerable<string>? references_Empty, System.Collections.Generic.IEnumerable<string>? references_Failed);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoDatasBatchResult.OrtoDatasBatchResult(System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoDatas_,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_string_).ortoDatasList'></a>

`ortoDatasList` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[OrtoDatas](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatas 'DiGi\.GIS\.Classes\.OrtoDatas')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The complete series, one per building\.

<a name='DiGi.GIS.Classes.OrtoDatasBatchResult.OrtoDatasBatchResult(System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoDatas_,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_string_).references_Empty'></a>

`references_Empty` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The buildings the service holds no imagery of\.

<a name='DiGi.GIS.Classes.OrtoDatasBatchResult.OrtoDatasBatchResult(System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoDatas_,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_string_).references_Failed'></a>

`references_Failed` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The buildings with a year that could not be fetched\.

<a name='DiGi.GIS.Classes.OrtoDatasBatchResult.OrtoDatasBatchResult(System.Text.Json.Nodes.JsonObject)'></a>

## OrtoDatasBatchResult\(JsonObject\) Constructor

Initializes a new instance of the [OrtoDatasBatchResult](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasBatchResult 'DiGi\.GIS\.Classes\.OrtoDatasBatchResult') class from a JSON object\.

```csharp
public OrtoDatasBatchResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoDatasBatchResult.OrtoDatasBatchResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the result data\.
### Properties

<a name='DiGi.GIS.Classes.OrtoDatasBatchResult.OrtoDatasList'></a>

## OrtoDatasBatchResult\.OrtoDatasList Property

Gets the complete series, one per building\. The list is new, the series in it are the held ones: a clone of one is a JSON round trip of all its images\.

```csharp
public System.Collections.Generic.List<DiGi.GIS.Classes.OrtoDatas>? OrtoDatasList { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[OrtoDatas](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatas 'DiGi\.GIS\.Classes\.OrtoDatas')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.GIS.Classes.OrtoDatasBatchResult.References_Empty'></a>

## OrtoDatasBatchResult\.References\_Empty Property

Gets the references of the buildings the service holds no imagery of\.

```csharp
public System.Collections.Generic.List<string>? References_Empty { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.GIS.Classes.OrtoDatasBatchResult.References_Failed'></a>

## OrtoDatasBatchResult\.References\_Failed Property

Gets the references of the buildings with a year that could not be fetched\.

```csharp
public System.Collections.Generic.List<string>? References_Failed { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.GIS.Classes.OrtoDatasBuilding2DOptions'></a>

## OrtoDatasBuilding2DOptions Class

Provides configuration options for 2D building ortho data\.

```csharp
public class OrtoDatasBuilding2DOptions : DiGi.GIS.Classes.OrtoDatasOptions
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableOptions](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableoptions 'DiGi\.Core\.Classes\.SerializableOptions') → [DirectoryNamesOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.DirectoryNamesOptions 'DiGi\.GIS\.Classes\.DirectoryNamesOptions') → [OrtoDatasOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasOptions 'DiGi\.GIS\.Classes\.OrtoDatasOptions') → OrtoDatasBuilding2DOptions
### Constructors

<a name='DiGi.GIS.Classes.OrtoDatasBuilding2DOptions.OrtoDatasBuilding2DOptions()'></a>

## OrtoDatasBuilding2DOptions\(\) Constructor

Initializes a new instance of the [OrtoDatasBuilding2DOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasBuilding2DOptions 'DiGi\.GIS\.Classes\.OrtoDatasBuilding2DOptions') class using default settings and building\-specific directory names\.

```csharp
public OrtoDatasBuilding2DOptions();
```

<a name='DiGi.GIS.Classes.OrtoDatasBuilding2DOptions.OrtoDatasBuilding2DOptions(DiGi.Core.Classes.Range_int_,double,double,bool,ulong)'></a>

## OrtoDatasBuilding2DOptions\(Range\<int\>, double, double, bool, ulong\) Constructor

Initializes a new instance of the [OrtoDatasBuilding2DOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasBuilding2DOptions 'DiGi\.GIS\.Classes\.OrtoDatasBuilding2DOptions') class with specified parameters\.

```csharp
public OrtoDatasBuilding2DOptions(DiGi.Core.Classes.Range<int> years, double offset, double width, bool reduce, ulong maxFileSize);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoDatasBuilding2DOptions.OrtoDatasBuilding2DOptions(DiGi.Core.Classes.Range_int_,double,double,bool,ulong).years'></a>

`years` [DiGi\.Core\.Classes\.Range&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')

The range of years to consider\.

<a name='DiGi.GIS.Classes.OrtoDatasBuilding2DOptions.OrtoDatasBuilding2DOptions(DiGi.Core.Classes.Range_int_,double,double,bool,ulong).offset'></a>

`offset` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The offset value\.

<a name='DiGi.GIS.Classes.OrtoDatasBuilding2DOptions.OrtoDatasBuilding2DOptions(DiGi.Core.Classes.Range_int_,double,double,bool,ulong).width'></a>

`width` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The width value\.

<a name='DiGi.GIS.Classes.OrtoDatasBuilding2DOptions.OrtoDatasBuilding2DOptions(DiGi.Core.Classes.Range_int_,double,double,bool,ulong).reduce'></a>

`reduce` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A value indicating whether to reduce the data\.

<a name='DiGi.GIS.Classes.OrtoDatasBuilding2DOptions.OrtoDatasBuilding2DOptions(DiGi.Core.Classes.Range_int_,double,double,bool,ulong).maxFileSize'></a>

`maxFileSize` [System\.UInt64](https://learn.microsoft.com/en-us/dotnet/api/system.uint64 'System\.UInt64')

The maximum allowed file size\.

<a name='DiGi.GIS.Classes.OrtoDatasBuilding2DOptions.OrtoDatasBuilding2DOptions(DiGi.GIS.Classes.OrtoDatasBuilding2DOptions)'></a>

## OrtoDatasBuilding2DOptions\(OrtoDatasBuilding2DOptions\) Constructor

Initializes a new instance of the [OrtoDatasBuilding2DOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasBuilding2DOptions 'DiGi\.GIS\.Classes\.OrtoDatasBuilding2DOptions') class by copying values from another instance\.

```csharp
public OrtoDatasBuilding2DOptions(DiGi.GIS.Classes.OrtoDatasBuilding2DOptions ortoDatasBuilding2DOptions);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoDatasBuilding2DOptions.OrtoDatasBuilding2DOptions(DiGi.GIS.Classes.OrtoDatasBuilding2DOptions).ortoDatasBuilding2DOptions'></a>

`ortoDatasBuilding2DOptions` [OrtoDatasBuilding2DOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasBuilding2DOptions 'DiGi\.GIS\.Classes\.OrtoDatasBuilding2DOptions')

The source options instance to copy from\.

<a name='DiGi.GIS.Classes.OrtoDatasBuilding2DOptions.OrtoDatasBuilding2DOptions(System.Text.Json.Nodes.JsonObject)'></a>

## OrtoDatasBuilding2DOptions\(JsonObject\) Constructor

Initializes a new instance of the [OrtoDatasBuilding2DOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasBuilding2DOptions 'DiGi\.GIS\.Classes\.OrtoDatasBuilding2DOptions') class from a JSON object\.

```csharp
public OrtoDatasBuilding2DOptions(System.Text.Json.Nodes.JsonObject jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoDatasBuilding2DOptions.OrtoDatasBuilding2DOptions(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the configuration data\.
### Properties

<a name='DiGi.GIS.Classes.OrtoDatasBuilding2DOptions.Offset'></a>

## OrtoDatasBuilding2DOptions\.Offset Property

Gets or sets the offset value for the 2D building ortho data\.

```csharp
public double Offset { get; set; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.Classes.OrtoDatasBuilding2DOptions.Width'></a>

## OrtoDatasBuilding2DOptions\.Width Property

Gets or sets the width value for the 2D building ortho data\.

```csharp
public double Width { get; set; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.Classes.OrtoDatasFile'></a>

## OrtoDatasFile Class

Represents a storage file for orthodata information, providing functionality to manage and reference orthodata files\.

```csharp
public class OrtoDatasFile : DiGi.Core.IO.File.Classes.StorageFile<DiGi.GIS.Classes.OrtoDatas>, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.IO\.File\.Classes\.File](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.file.classes.file 'DiGi\.Core\.IO\.File\.Classes\.File') → [DiGi\.Core\.IO\.File\.Classes\.StorageFile&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.file.classes.storagefile-1 'DiGi\.Core\.IO\.File\.Classes\.StorageFile\`1')[OrtoDatas](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatas 'DiGi\.GIS\.Classes\.OrtoDatas')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.file.classes.storagefile-1 'DiGi\.Core\.IO\.File\.Classes\.StorageFile\`1') → OrtoDatasFile

Implements [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.GIS.Classes.OrtoDatasFile.OrtoDatasFile(DiGi.GIS.Classes.OrtoDatasFile)'></a>

## OrtoDatasFile\(OrtoDatasFile\) Constructor

Initializes a new instance of the [OrtoDatasFile](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasFile 'DiGi\.GIS\.Classes\.OrtoDatasFile') class by copying an existing instance\.

```csharp
public OrtoDatasFile(DiGi.GIS.Classes.OrtoDatasFile? ortoDatasFile);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoDatasFile.OrtoDatasFile(DiGi.GIS.Classes.OrtoDatasFile).ortoDatasFile'></a>

`ortoDatasFile` [OrtoDatasFile](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasFile 'DiGi\.GIS\.Classes\.OrtoDatasFile')

The source [OrtoDatasFile](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasFile 'DiGi\.GIS\.Classes\.OrtoDatasFile') instance to copy from\.

<a name='DiGi.GIS.Classes.OrtoDatasFile.OrtoDatasFile(string)'></a>

## OrtoDatasFile\(string\) Constructor

Initializes a new instance of the [OrtoDatasFile](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasFile 'DiGi\.GIS\.Classes\.OrtoDatasFile') class using the specified file path\.

```csharp
public OrtoDatasFile(string? path);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoDatasFile.OrtoDatasFile(string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The system path to the orthodata storage file\.

<a name='DiGi.GIS.Classes.OrtoDatasFile.OrtoDatasFile(System.Text.Json.Nodes.JsonObject)'></a>

## OrtoDatasFile\(JsonObject\) Constructor

Initializes a new instance of the [OrtoDatasFile](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasFile 'DiGi\.GIS\.Classes\.OrtoDatasFile') class using data from a JSON object\.

```csharp
public OrtoDatasFile(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoDatasFile.OrtoDatasFile(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject') containing the file data\.
### Methods

<a name='DiGi.GIS.Classes.OrtoDatasFile.GetUniqueReference(DiGi.GIS.Classes.OrtoDatas)'></a>

## OrtoDatasFile\.GetUniqueReference\(OrtoDatas\) Method

Gets the unique reference associated with the specified orthodata object\.

```csharp
public override DiGi.Core.Classes.UniqueReference? GetUniqueReference(DiGi.GIS.Classes.OrtoDatas? ortoDatas);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoDatasFile.GetUniqueReference(DiGi.GIS.Classes.OrtoDatas).ortoDatas'></a>

`ortoDatas` [OrtoDatas](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatas 'DiGi\.GIS\.Classes\.OrtoDatas')

The orthodata object for which to retrieve the unique reference\.

#### Returns
[DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference')  
A [DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference') if the orthodata is provided; otherwise, null\.

<a name='DiGi.GIS.Classes.OrtoDatasFile.GetUniqueReference(string)'></a>

## OrtoDatasFile\.GetUniqueReference\(string\) Method

Creates a unique reference based on the provided string identifier\.

```csharp
public static DiGi.Core.Classes.UniqueReference? GetUniqueReference(string? reference);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoDatasFile.GetUniqueReference(string).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The string identifier used to create the unique reference\.

#### Returns
[DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference')  
A [DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference') if the reference is not null; otherwise, null\.

<a name='DiGi.GIS.Classes.OrtoDatasOptions'></a>

## OrtoDatasOptions Class

Provides options for configuring orthophoto data retrieval and processing settings\.

```csharp
public abstract class OrtoDatasOptions : DiGi.GIS.Classes.DirectoryNamesOptions
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableOptions](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableoptions 'DiGi\.Core\.Classes\.SerializableOptions') → [DirectoryNamesOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.DirectoryNamesOptions 'DiGi\.GIS\.Classes\.DirectoryNamesOptions') → OrtoDatasOptions

Derived  
↳ [OrtoDatasBuilding2DOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasBuilding2DOptions 'DiGi\.GIS\.Classes\.OrtoDatasBuilding2DOptions')  
↳ [OrtoDatasOrtoRangeOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasOrtoRangeOptions 'DiGi\.GIS\.Classes\.OrtoDatasOrtoRangeOptions')
### Constructors

<a name='DiGi.GIS.Classes.OrtoDatasOptions.OrtoDatasOptions()'></a>

## OrtoDatasOptions\(\) Constructor

Initializes a new instance of the [OrtoDatasOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasOptions 'DiGi\.GIS\.Classes\.OrtoDatasOptions') class\.

```csharp
public OrtoDatasOptions();
```

<a name='DiGi.GIS.Classes.OrtoDatasOptions.OrtoDatasOptions(DiGi.Core.Classes.Range_int_,bool,ulong)'></a>

## OrtoDatasOptions\(Range\<int\>, bool, ulong\) Constructor

Initializes a new instance of the [OrtoDatasOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasOptions 'DiGi\.GIS\.Classes\.OrtoDatasOptions') class with specified years, reduction flag, and maximum file size\.

```csharp
public OrtoDatasOptions(DiGi.Core.Classes.Range<int> years, bool reduce, ulong maxFileSize);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoDatasOptions.OrtoDatasOptions(DiGi.Core.Classes.Range_int_,bool,ulong).years'></a>

`years` [DiGi\.Core\.Classes\.Range&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')

The range of years to be considered\.

<a name='DiGi.GIS.Classes.OrtoDatasOptions.OrtoDatasOptions(DiGi.Core.Classes.Range_int_,bool,ulong).reduce'></a>

`reduce` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A value indicating whether to reduce data\.

<a name='DiGi.GIS.Classes.OrtoDatasOptions.OrtoDatasOptions(DiGi.Core.Classes.Range_int_,bool,ulong).maxFileSize'></a>

`maxFileSize` [System\.UInt64](https://learn.microsoft.com/en-us/dotnet/api/system.uint64 'System\.UInt64')

The maximum allowed file size in bytes\.

<a name='DiGi.GIS.Classes.OrtoDatasOptions.OrtoDatasOptions(DiGi.GIS.Classes.OrtoDatasOptions)'></a>

## OrtoDatasOptions\(OrtoDatasOptions\) Constructor

Initializes a new instance of the [OrtoDatasOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasOptions 'DiGi\.GIS\.Classes\.OrtoDatasOptions') class by copying values from an existing [OrtoDatasOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasOptions 'DiGi\.GIS\.Classes\.OrtoDatasOptions') instance\.

```csharp
public OrtoDatasOptions(DiGi.GIS.Classes.OrtoDatasOptions ortoDatasOptions);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoDatasOptions.OrtoDatasOptions(DiGi.GIS.Classes.OrtoDatasOptions).ortoDatasOptions'></a>

`ortoDatasOptions` [OrtoDatasOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasOptions 'DiGi\.GIS\.Classes\.OrtoDatasOptions')

The source options instance to copy from\.

<a name='DiGi.GIS.Classes.OrtoDatasOptions.OrtoDatasOptions(System.Text.Json.Nodes.JsonObject)'></a>

## OrtoDatasOptions\(JsonObject\) Constructor

Initializes a new instance of the [OrtoDatasOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasOptions 'DiGi\.GIS\.Classes\.OrtoDatasOptions') class using a JSON object\.

```csharp
public OrtoDatasOptions(System.Text.Json.Nodes.JsonObject jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoDatasOptions.OrtoDatasOptions(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing configuration data\.
### Properties

<a name='DiGi.GIS.Classes.OrtoDatasOptions.MaxFileSize'></a>

## OrtoDatasOptions\.MaxFileSize Property

Max file size in bytes\. ulong\.MaxValue value will keep one file

```csharp
public ulong MaxFileSize { get; set; }
```

#### Property Value
[System\.UInt64](https://learn.microsoft.com/en-us/dotnet/api/system.uint64 'System\.UInt64')

<a name='DiGi.GIS.Classes.OrtoDatasOptions.Reduce'></a>

## OrtoDatasOptions\.Reduce Property

Gets or sets a value indicating whether to reduce the data size or resolution\.

```csharp
public bool Reduce { get; set; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.GIS.Classes.OrtoDatasOptions.Years'></a>

## OrtoDatasOptions\.Years Property

Gets or sets the range of years to be considered for orthophoto data\.

```csharp
public DiGi.Core.Classes.Range<int> Years { get; set; }
```

#### Property Value
[DiGi\.Core\.Classes\.Range&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')

<a name='DiGi.GIS.Classes.OrtoDatasOrtoRangeOptions'></a>

## OrtoDatasOrtoRangeOptions Class

Represents the options used for filtering and retrieving orthodata within a specific range, including scale settings\.

```csharp
public class OrtoDatasOrtoRangeOptions : DiGi.GIS.Classes.OrtoDatasOptions
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableOptions](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableoptions 'DiGi\.Core\.Classes\.SerializableOptions') → [DirectoryNamesOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.DirectoryNamesOptions 'DiGi\.GIS\.Classes\.DirectoryNamesOptions') → [OrtoDatasOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasOptions 'DiGi\.GIS\.Classes\.OrtoDatasOptions') → OrtoDatasOrtoRangeOptions
### Constructors

<a name='DiGi.GIS.Classes.OrtoDatasOrtoRangeOptions.OrtoDatasOrtoRangeOptions()'></a>

## OrtoDatasOrtoRangeOptions\(\) Constructor

Initializes a new instance of the [OrtoDatasOrtoRangeOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasOrtoRangeOptions 'DiGi\.GIS\.Classes\.OrtoDatasOrtoRangeOptions') class with default values and initializes directory names\.

```csharp
public OrtoDatasOrtoRangeOptions();
```

<a name='DiGi.GIS.Classes.OrtoDatasOrtoRangeOptions.OrtoDatasOrtoRangeOptions(DiGi.Core.Classes.Range_int_,double,bool,ulong)'></a>

## OrtoDatasOrtoRangeOptions\(Range\<int\>, double, bool, ulong\) Constructor

Initializes a new instance of the [OrtoDatasOrtoRangeOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasOrtoRangeOptions 'DiGi\.GIS\.Classes\.OrtoDatasOrtoRangeOptions') class with specified year range, scale, reduction preference, and maximum file size\.

```csharp
public OrtoDatasOrtoRangeOptions(DiGi.Core.Classes.Range<int> years, double scale, bool reduce, ulong maxFileSize);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoDatasOrtoRangeOptions.OrtoDatasOrtoRangeOptions(DiGi.Core.Classes.Range_int_,double,bool,ulong).years'></a>

`years` [DiGi\.Core\.Classes\.Range&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')

The range of years to filter the orthodata\.

<a name='DiGi.GIS.Classes.OrtoDatasOrtoRangeOptions.OrtoDatasOrtoRangeOptions(DiGi.Core.Classes.Range_int_,double,bool,ulong).scale'></a>

`scale` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The scale factor for the orthodata\.

<a name='DiGi.GIS.Classes.OrtoDatasOrtoRangeOptions.OrtoDatasOrtoRangeOptions(DiGi.Core.Classes.Range_int_,double,bool,ulong).reduce'></a>

`reduce` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A value indicating whether to reduce the data\.

<a name='DiGi.GIS.Classes.OrtoDatasOrtoRangeOptions.OrtoDatasOrtoRangeOptions(DiGi.Core.Classes.Range_int_,double,bool,ulong).maxFileSize'></a>

`maxFileSize` [System\.UInt64](https://learn.microsoft.com/en-us/dotnet/api/system.uint64 'System\.UInt64')

The maximum allowed file size\.

<a name='DiGi.GIS.Classes.OrtoDatasOrtoRangeOptions.OrtoDatasOrtoRangeOptions(DiGi.GIS.Classes.OrtoDatasOrtoRangeOptions)'></a>

## OrtoDatasOrtoRangeOptions\(OrtoDatasOrtoRangeOptions\) Constructor

Initializes a new instance of the [OrtoDatasOrtoRangeOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasOrtoRangeOptions 'DiGi\.GIS\.Classes\.OrtoDatasOrtoRangeOptions') class by copying values from an existing options instance\.

```csharp
public OrtoDatasOrtoRangeOptions(DiGi.GIS.Classes.OrtoDatasOrtoRangeOptions ortoDatasOrtoRangeOptions);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoDatasOrtoRangeOptions.OrtoDatasOrtoRangeOptions(DiGi.GIS.Classes.OrtoDatasOrtoRangeOptions).ortoDatasOrtoRangeOptions'></a>

`ortoDatasOrtoRangeOptions` [OrtoDatasOrtoRangeOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasOrtoRangeOptions 'DiGi\.GIS\.Classes\.OrtoDatasOrtoRangeOptions')

The source options instance to copy from\.

<a name='DiGi.GIS.Classes.OrtoDatasOrtoRangeOptions.OrtoDatasOrtoRangeOptions(System.Text.Json.Nodes.JsonObject)'></a>

## OrtoDatasOrtoRangeOptions\(JsonObject\) Constructor

Initializes a new instance of the [OrtoDatasOrtoRangeOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoDatasOrtoRangeOptions 'DiGi\.GIS\.Classes\.OrtoDatasOrtoRangeOptions') class from a JSON object\.

```csharp
public OrtoDatasOrtoRangeOptions(System.Text.Json.Nodes.JsonObject jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoDatasOrtoRangeOptions.OrtoDatasOrtoRangeOptions(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the options data\.
### Properties

<a name='DiGi.GIS.Classes.OrtoDatasOrtoRangeOptions.Scale'></a>

## OrtoDatasOrtoRangeOptions\.Scale Property

Gets or sets the scale factor applied to the orthodata range\.

```csharp
public double Scale { get; set; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.Classes.OrtoEpoch'></a>

## OrtoEpoch Class

Represents one distinct observation moment at a location: every duplicate registration of the same image collapsed into one\.

```csharp
public class OrtoEpoch : DiGi.Core.Classes.SerializableObject, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → OrtoEpoch

Implements [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.GIS.Classes.OrtoEpoch.OrtoEpoch(DiGi.GIS.Classes.OrtoEpoch)'></a>

## OrtoEpoch\(OrtoEpoch\) Constructor

Initializes a new instance of the [OrtoEpoch](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoEpoch 'DiGi\.GIS\.Classes\.OrtoEpoch') class by copying an existing instance\.

```csharp
public OrtoEpoch(DiGi.GIS.Classes.OrtoEpoch? ortoEpoch);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoEpoch.OrtoEpoch(DiGi.GIS.Classes.OrtoEpoch).ortoEpoch'></a>

`ortoEpoch` [OrtoEpoch](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoEpoch 'DiGi\.GIS\.Classes\.OrtoEpoch')

The source epoch to copy from\.

<a name='DiGi.GIS.Classes.OrtoEpoch.OrtoEpoch(System.DateTimeOffset,DiGi.GIS.Enums.OrtoDatePrecision,System.Nullable_double_,System.Collections.Generic.IEnumerable_string_)'></a>

## OrtoEpoch\(DateTimeOffset, OrtoDatePrecision, Nullable\<double\>, IEnumerable\<string\>\) Constructor

Initializes a new instance of the [OrtoEpoch](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoEpoch 'DiGi\.GIS\.Classes\.OrtoEpoch') class\.

```csharp
public OrtoEpoch(System.DateTimeOffset date, DiGi.GIS.Enums.OrtoDatePrecision datePrecision, System.Nullable<double> pixelSize, System.Collections.Generic.IEnumerable<string>? downloadUrls);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoEpoch.OrtoEpoch(System.DateTimeOffset,DiGi.GIS.Enums.OrtoDatePrecision,System.Nullable_double_,System.Collections.Generic.IEnumerable_string_).date'></a>

`date` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The acquisition date of the epoch\.

<a name='DiGi.GIS.Classes.OrtoEpoch.OrtoEpoch(System.DateTimeOffset,DiGi.GIS.Enums.OrtoDatePrecision,System.Nullable_double_,System.Collections.Generic.IEnumerable_string_).datePrecision'></a>

`datePrecision` [OrtoDatePrecision](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoDatePrecision 'DiGi\.GIS\.Enums\.OrtoDatePrecision')

The precision of [date](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoEpoch.OrtoEpoch(System.DateTimeOffset,DiGi.GIS.Enums.OrtoDatePrecision,System.Nullable_double_,System.Collections.Generic.IEnumerable_string_).date 'DiGi\.GIS\.Classes\.OrtoEpoch\.OrtoEpoch\(System\.DateTimeOffset, DiGi\.GIS\.Enums\.OrtoDatePrecision, System\.Nullable\<double\>, System\.Collections\.Generic\.IEnumerable\<string\>\)\.date')\.

<a name='DiGi.GIS.Classes.OrtoEpoch.OrtoEpoch(System.DateTimeOffset,DiGi.GIS.Enums.OrtoDatePrecision,System.Nullable_double_,System.Collections.Generic.IEnumerable_string_).pixelSize'></a>

`pixelSize` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The finest ground pixel size in metres among the sheets of the epoch\.

<a name='DiGi.GIS.Classes.OrtoEpoch.OrtoEpoch(System.DateTimeOffset,DiGi.GIS.Enums.OrtoDatePrecision,System.Nullable_double_,System.Collections.Generic.IEnumerable_string_).downloadUrls'></a>

`downloadUrls` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The download URLs of the canonical sheets the epoch was built from, one per duplicate group\.

<a name='DiGi.GIS.Classes.OrtoEpoch.OrtoEpoch(System.Text.Json.Nodes.JsonObject)'></a>

## OrtoEpoch\(JsonObject\) Constructor

Initializes a new instance of the [OrtoEpoch](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoEpoch 'DiGi\.GIS\.Classes\.OrtoEpoch') class from a JSON object\.

```csharp
public OrtoEpoch(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoEpoch.OrtoEpoch(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the epoch data\.
### Properties

<a name='DiGi.GIS.Classes.OrtoEpoch.Date'></a>

## OrtoEpoch\.Date Property

Gets the acquisition date of the epoch\.

```csharp
public System.DateTimeOffset Date { get; }
```

#### Property Value
[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

<a name='DiGi.GIS.Classes.OrtoEpoch.DatePrecision'></a>

## OrtoEpoch\.DatePrecision Property

Gets the precision of [Date](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoEpoch.Date 'DiGi\.GIS\.Classes\.OrtoEpoch\.Date')\.

```csharp
public DiGi.GIS.Enums.OrtoDatePrecision DatePrecision { get; }
```

#### Property Value
[OrtoDatePrecision](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoDatePrecision 'DiGi\.GIS\.Enums\.OrtoDatePrecision')

<a name='DiGi.GIS.Classes.OrtoEpoch.DownloadUrls'></a>

## OrtoEpoch\.DownloadUrls Property

Gets a copy of the download URLs of the canonical sheets the epoch was built from\.

```csharp
public System.Collections.Generic.List<string>? DownloadUrls { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.GIS.Classes.OrtoEpoch.PixelSize'></a>

## OrtoEpoch\.PixelSize Property

Gets the finest ground pixel size in metres among the sheets of the epoch\.

```csharp
public System.Nullable<double> PixelSize { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.GIS.Classes.OrtoImageProbe'></a>

## OrtoImageProbe Class

Represents one observation of a time\-enabled orthophoto WMS: what the service served for one tile at one requested time\.

The index ([OrtoSheet](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet 'DiGi\.GIS\.Classes\.OrtoSheet')) is the primary record; probes verify it. Two probes of one tile at different times with the same [ContentHash](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoImageProbe.ContentHash 'DiGi\.GIS\.Classes\.OrtoImageProbe\.ContentHash') are one served image, not two epochs.

```csharp
public class OrtoImageProbe : DiGi.Core.Classes.SerializableObject, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → OrtoImageProbe

Implements [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.GIS.Classes.OrtoImageProbe.OrtoImageProbe(DiGi.Geometry.Planar.Classes.BoundingBox2D,string,string,string,DiGi.GIS.Enums.OrtoImageProbeStatus,string,System.Nullable_System.DateTimeOffset_)'></a>

## OrtoImageProbe\(BoundingBox2D, string, string, string, OrtoImageProbeStatus, string, Nullable\<DateTimeOffset\>\) Constructor

Initializes a new instance of the [OrtoImageProbe](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoImageProbe 'DiGi\.GIS\.Classes\.OrtoImageProbe') class\.

```csharp
public OrtoImageProbe(DiGi.Geometry.Planar.Classes.BoundingBox2D? boundingBox2D, string? serviceUrl, string? layer, string? time, DiGi.GIS.Enums.OrtoImageProbeStatus ortoImageProbeStatus, string? contentHash, System.Nullable<System.DateTimeOffset> probeDate);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoImageProbe.OrtoImageProbe(DiGi.Geometry.Planar.Classes.BoundingBox2D,string,string,string,DiGi.GIS.Enums.OrtoImageProbeStatus,string,System.Nullable_System.DateTimeOffset_).boundingBox2D'></a>

`boundingBox2D` [DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')

The probed tile in EPSG:2180, easting in X\.

<a name='DiGi.GIS.Classes.OrtoImageProbe.OrtoImageProbe(DiGi.Geometry.Planar.Classes.BoundingBox2D,string,string,string,DiGi.GIS.Enums.OrtoImageProbeStatus,string,System.Nullable_System.DateTimeOffset_).serviceUrl'></a>

`serviceUrl` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The WMS endpoint that was asked\.

<a name='DiGi.GIS.Classes.OrtoImageProbe.OrtoImageProbe(DiGi.Geometry.Planar.Classes.BoundingBox2D,string,string,string,DiGi.GIS.Enums.OrtoImageProbeStatus,string,System.Nullable_System.DateTimeOffset_).layer'></a>

`layer` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The WMS layer that was asked for\.

<a name='DiGi.GIS.Classes.OrtoImageProbe.OrtoImageProbe(DiGi.Geometry.Planar.Classes.BoundingBox2D,string,string,string,DiGi.GIS.Enums.OrtoImageProbeStatus,string,System.Nullable_System.DateTimeOffset_).time'></a>

`time` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The requested `TIME` value, as sent\.

<a name='DiGi.GIS.Classes.OrtoImageProbe.OrtoImageProbe(DiGi.Geometry.Planar.Classes.BoundingBox2D,string,string,string,DiGi.GIS.Enums.OrtoImageProbeStatus,string,System.Nullable_System.DateTimeOffset_).ortoImageProbeStatus'></a>

`ortoImageProbeStatus` [OrtoImageProbeStatus](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoImageProbeStatus 'DiGi\.GIS\.Enums\.OrtoImageProbeStatus')

The classification of the response\.

<a name='DiGi.GIS.Classes.OrtoImageProbe.OrtoImageProbe(DiGi.Geometry.Planar.Classes.BoundingBox2D,string,string,string,DiGi.GIS.Enums.OrtoImageProbeStatus,string,System.Nullable_System.DateTimeOffset_).contentHash'></a>

`contentHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the response bytes; set only for [Image](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoImageProbeStatus.Image 'DiGi\.GIS\.Enums\.OrtoImageProbeStatus\.Image')\.

<a name='DiGi.GIS.Classes.OrtoImageProbe.OrtoImageProbe(DiGi.Geometry.Planar.Classes.BoundingBox2D,string,string,string,DiGi.GIS.Enums.OrtoImageProbeStatus,string,System.Nullable_System.DateTimeOffset_).probeDate'></a>

`probeDate` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The moment the request was answered\.

<a name='DiGi.GIS.Classes.OrtoImageProbe.OrtoImageProbe(DiGi.GIS.Classes.OrtoImageProbe)'></a>

## OrtoImageProbe\(OrtoImageProbe\) Constructor

Initializes a new instance of the [OrtoImageProbe](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoImageProbe 'DiGi\.GIS\.Classes\.OrtoImageProbe') class by copying an existing instance\.

```csharp
public OrtoImageProbe(DiGi.GIS.Classes.OrtoImageProbe? ortoImageProbe);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoImageProbe.OrtoImageProbe(DiGi.GIS.Classes.OrtoImageProbe).ortoImageProbe'></a>

`ortoImageProbe` [OrtoImageProbe](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoImageProbe 'DiGi\.GIS\.Classes\.OrtoImageProbe')

The source probe to copy from\.

<a name='DiGi.GIS.Classes.OrtoImageProbe.OrtoImageProbe(System.Text.Json.Nodes.JsonObject)'></a>

## OrtoImageProbe\(JsonObject\) Constructor

Initializes a new instance of the [OrtoImageProbe](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoImageProbe 'DiGi\.GIS\.Classes\.OrtoImageProbe') class from a JSON object\.

```csharp
public OrtoImageProbe(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoImageProbe.OrtoImageProbe(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the probe data\.
### Properties

<a name='DiGi.GIS.Classes.OrtoImageProbe.BoundingBox2D'></a>

## OrtoImageProbe\.BoundingBox2D Property

Gets a clone of the probed tile in EPSG:2180, easting in X\.

```csharp
public DiGi.Geometry.Planar.Classes.BoundingBox2D? BoundingBox2D { get; }
```

#### Property Value
[DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')

<a name='DiGi.GIS.Classes.OrtoImageProbe.ContentHash'></a>

## OrtoImageProbe\.ContentHash Property

Gets the SHA\-256 of the response bytes as lowercase hexadecimal; null unless [OrtoImageProbeStatus](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoImageProbe.OrtoImageProbeStatus 'DiGi\.GIS\.Classes\.OrtoImageProbe\.OrtoImageProbeStatus') is [Image](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoImageProbeStatus.Image 'DiGi\.GIS\.Enums\.OrtoImageProbeStatus\.Image')\.

```csharp
public string? ContentHash { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.OrtoImageProbe.Layer'></a>

## OrtoImageProbe\.Layer Property

Gets the WMS layer that was asked for\.

```csharp
public string? Layer { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.OrtoImageProbe.OrtoImageProbeStatus'></a>

## OrtoImageProbe\.OrtoImageProbeStatus Property

Gets the classification of the response\.

```csharp
public DiGi.GIS.Enums.OrtoImageProbeStatus OrtoImageProbeStatus { get; }
```

#### Property Value
[OrtoImageProbeStatus](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoImageProbeStatus 'DiGi\.GIS\.Enums\.OrtoImageProbeStatus')

<a name='DiGi.GIS.Classes.OrtoImageProbe.ProbeDate'></a>

## OrtoImageProbe\.ProbeDate Property

Gets the moment the request was answered\.

```csharp
public System.Nullable<System.DateTimeOffset> ProbeDate { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.GIS.Classes.OrtoImageProbe.ServiceUrl'></a>

## OrtoImageProbe\.ServiceUrl Property

Gets the WMS endpoint that was asked\.

```csharp
public string? ServiceUrl { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.OrtoImageProbe.Time'></a>

## OrtoImageProbe\.Time Property

Gets the requested `TIME` value, as sent\.

```csharp
public string? Time { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.OrtoRange'></a>

## OrtoRange Class

Represents an [OrtoRange](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoRange 'DiGi\.GIS\.Classes\.OrtoRange') object that inherits from [DiGi\.Core\.Classes\.GuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject 'DiGi\.Core\.Classes\.GuidObject') and implements the [IGISUniqueObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISUniqueObject 'DiGi\.GIS\.Interfaces\.IGISUniqueObject') interface\.

```csharp
public class OrtoRange : DiGi.Core.Classes.GuidObject, DiGi.GIS.Interfaces.IGISUniqueObject, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IUniqueObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.UniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueobject 'DiGi\.Core\.Classes\.UniqueObject') → [DiGi\.Core\.Classes\.GuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject 'DiGi\.Core\.Classes\.GuidObject') → OrtoRange

Implements [IGISUniqueObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISUniqueObject 'DiGi\.GIS\.Interfaces\.IGISUniqueObject'), [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IUniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iuniqueobject 'DiGi\.Core\.Interfaces\.IUniqueObject')
### Constructors

<a name='DiGi.GIS.Classes.OrtoRange.OrtoRange(DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_string_)'></a>

## OrtoRange\(BoundingBox2D, IEnumerable\<string\>, IEnumerable\<string\>\) Constructor

Initializes a new instance of the [OrtoRange](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoRange 'DiGi\.GIS\.Classes\.OrtoRange') class\.

```csharp
public OrtoRange(DiGi.Geometry.Planar.Classes.BoundingBox2D? boundingBox2D, System.Collections.Generic.IEnumerable<string>? references_Inside, System.Collections.Generic.IEnumerable<string>? references_Intersect);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoRange.OrtoRange(DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_string_).boundingBox2D'></a>

`boundingBox2D` [DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')

The optional [BoundingBox2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoRange.BoundingBox2D 'DiGi\.GIS\.Classes\.OrtoRange\.BoundingBox2D') that defines the spatial boundaries of the range\.

<a name='DiGi.GIS.Classes.OrtoRange.OrtoRange(DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_string_).references_Inside'></a>

`references_Inside` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

An optional [System\.Collections\.Generic\.IEnumerable&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1') of [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String') containing references located inside the range\.

<a name='DiGi.GIS.Classes.OrtoRange.OrtoRange(DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_string_).references_Intersect'></a>

`references_Intersect` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

An optional [System\.Collections\.Generic\.IEnumerable&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1') of [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String') containing references that intersect with the range\.

<a name='DiGi.GIS.Classes.OrtoRange.OrtoRange(DiGi.GIS.Classes.OrtoRange)'></a>

## OrtoRange\(OrtoRange\) Constructor

Initializes a new instance of the [OrtoRange](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoRange 'DiGi\.GIS\.Classes\.OrtoRange') class using the specified [OrtoRange](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoRange 'DiGi\.GIS\.Classes\.OrtoRange') instance\.

```csharp
public OrtoRange(DiGi.GIS.Classes.OrtoRange? ortoRange);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoRange.OrtoRange(DiGi.GIS.Classes.OrtoRange).ortoRange'></a>

`ortoRange` [OrtoRange](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoRange 'DiGi\.GIS\.Classes\.OrtoRange')

The [OrtoRange](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoRange 'DiGi\.GIS\.Classes\.OrtoRange') instance to copy from\.

<a name='DiGi.GIS.Classes.OrtoRange.OrtoRange(System.Guid,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_string_)'></a>

## OrtoRange\(Guid, BoundingBox2D, IEnumerable\<string\>, IEnumerable\<string\>\) Constructor

Initializes a new instance of the [OrtoRange](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoRange 'DiGi\.GIS\.Classes\.OrtoRange') class\.

```csharp
public OrtoRange(System.Guid guid, DiGi.Geometry.Planar.Classes.BoundingBox2D? boundingBox2D, System.Collections.Generic.IEnumerable<string>? references_Inside, System.Collections.Generic.IEnumerable<string>? references_Intersect);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoRange.OrtoRange(System.Guid,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_string_).guid'></a>

`guid` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The unique identifier for the [OrtoRange](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoRange 'DiGi\.GIS\.Classes\.OrtoRange')\.

<a name='DiGi.GIS.Classes.OrtoRange.OrtoRange(System.Guid,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_string_).boundingBox2D'></a>

`boundingBox2D` [DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')

The optional [BoundingBox2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoRange.BoundingBox2D 'DiGi\.GIS\.Classes\.OrtoRange\.BoundingBox2D') that defines the spatial boundaries of the range\.

<a name='DiGi.GIS.Classes.OrtoRange.OrtoRange(System.Guid,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_string_).references_Inside'></a>

`references_Inside` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

An optional collection of [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String') references located inside the range\.

<a name='DiGi.GIS.Classes.OrtoRange.OrtoRange(System.Guid,DiGi.Geometry.Planar.Classes.BoundingBox2D,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_string_).references_Intersect'></a>

`references_Intersect` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

An optional collection of [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String') references that intersect with the range\.

<a name='DiGi.GIS.Classes.OrtoRange.OrtoRange(System.Text.Json.Nodes.JsonObject)'></a>

## OrtoRange\(JsonObject\) Constructor

Initializes a new instance of the [OrtoRange](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoRange 'DiGi\.GIS\.Classes\.OrtoRange') class using the specified [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')\.

```csharp
public OrtoRange(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoRange.OrtoRange(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject') used to initialize the current instance\.
### Properties

<a name='DiGi.GIS.Classes.OrtoRange.BoundingBox2D'></a>

## OrtoRange\.BoundingBox2D Property

Gets or sets the [BoundingBox2D](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoRange.BoundingBox2D 'DiGi\.GIS\.Classes\.OrtoRange\.BoundingBox2D') that defines the axis\-aligned bounding box of the object in two\-dimensional space\.
This value is null if no bounding box is defined\.

```csharp
public DiGi.Geometry.Planar.Classes.BoundingBox2D? BoundingBox2D { get; }
```

#### Property Value
[DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')

<a name='DiGi.GIS.Classes.OrtoRange.References_InRange'></a>

## OrtoRange\.References\_InRange Property

Gets or sets the [System\.Collections\.Generic\.HashSet&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1') of [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String') references that are within the specified range\.

```csharp
public System.Collections.Generic.HashSet<string>? References_InRange { get; }
```

#### Property Value
[System\.Collections\.Generic\.HashSet&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')  
A [System\.Collections\.Generic\.HashSet&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1') containing string references, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') if no references are in range\.

<a name='DiGi.GIS.Classes.OrtoRange.References_Inside'></a>

## OrtoRange\.References\_Inside Property

Gets or sets a [System\.Collections\.Generic\.HashSet&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1') of [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String') values representing the references contained inside the current object\.

```csharp
public System.Collections.Generic.HashSet<string>? References_Inside { get; }
```

#### Property Value
[System\.Collections\.Generic\.HashSet&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')

<a name='DiGi.GIS.Classes.OrtoRange.References_Intersect'></a>

## OrtoRange\.References\_Intersect Property

Gets or sets a [System\.Collections\.Generic\.HashSet&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1') of [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String') objects representing the intersection of references\.

```csharp
public System.Collections.Generic.HashSet<string>? References_Intersect { get; }
```

#### Property Value
[System\.Collections\.Generic\.HashSet&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')
### Methods

<a name='DiGi.GIS.Classes.OrtoRange.Contains(string)'></a>

## OrtoRange\.Contains\(string\) Method

Determines whether the collection contains a specific string reference\.

```csharp
public bool Contains(string? reference);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoRange.Contains(string).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String') reference to locate in the collection\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
A [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean') value indicating whether the specified [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String') was found\.

<a name='DiGi.GIS.Classes.OrtoRange.InRange(string)'></a>

## OrtoRange\.InRange\(string\) Method

Determines whether the specified reference is within the valid range\.

```csharp
public bool InRange(string? reference);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoRange.InRange(string).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String') reference to evaluate\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
A [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean') value indicating whether the [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String') reference is in range\.

<a name='DiGi.GIS.Classes.OrtoRange.Inside(string)'></a>

## OrtoRange\.Inside\(string\) Method

Determines whether the specified reference is contained within the current context\.

```csharp
public bool Inside(string? reference);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoRange.Inside(string).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The string reference to evaluate\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
A boolean value indicating true if the reference is inside; otherwise, false\.

<a name='DiGi.GIS.Classes.OrtoRange.Intersect(string)'></a>

## OrtoRange\.Intersect\(string\) Method

Determines whether there is an intersection with the specified reference string\.

```csharp
public bool Intersect(string? reference);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoRange.Intersect(string).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The nullable [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String') reference to intersect with\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
A [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean') value indicating whether the intersection occurred\.

<a name='DiGi.GIS.Classes.OrtoRangeFile'></a>

## OrtoRangeFile Class

Represents a file storage object specifically for OrtoRange data, providing functionality to manage and reference OrtoRange files\.

```csharp
public class OrtoRangeFile : DiGi.Core.IO.File.Classes.StorageFile<DiGi.GIS.Classes.OrtoRange>, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.IO\.File\.Classes\.File](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.file.classes.file 'DiGi\.Core\.IO\.File\.Classes\.File') → [DiGi\.Core\.IO\.File\.Classes\.StorageFile&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.file.classes.storagefile-1 'DiGi\.Core\.IO\.File\.Classes\.StorageFile\`1')[OrtoRange](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoRange 'DiGi\.GIS\.Classes\.OrtoRange')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.file.classes.storagefile-1 'DiGi\.Core\.IO\.File\.Classes\.StorageFile\`1') → OrtoRangeFile

Implements [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.GIS.Classes.OrtoRangeFile.OrtoRangeFile(DiGi.GIS.Classes.OrtoRangeFile)'></a>

## OrtoRangeFile\(OrtoRangeFile\) Constructor

Initializes a new instance of the [OrtoRangeFile](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoRangeFile 'DiGi\.GIS\.Classes\.OrtoRangeFile') class by copying an existing OrtoRangeFile instance\.

```csharp
public OrtoRangeFile(DiGi.GIS.Classes.OrtoRangeFile? ortoRangeFile);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoRangeFile.OrtoRangeFile(DiGi.GIS.Classes.OrtoRangeFile).ortoRangeFile'></a>

`ortoRangeFile` [OrtoRangeFile](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoRangeFile 'DiGi\.GIS\.Classes\.OrtoRangeFile')

The source [OrtoRangeFile](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoRangeFile 'DiGi\.GIS\.Classes\.OrtoRangeFile') instance to copy from\.

<a name='DiGi.GIS.Classes.OrtoRangeFile.OrtoRangeFile(string)'></a>

## OrtoRangeFile\(string\) Constructor

Initializes a new instance of the [OrtoRangeFile](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoRangeFile 'DiGi\.GIS\.Classes\.OrtoRangeFile') class using a specified file path\.

```csharp
public OrtoRangeFile(string path);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoRangeFile.OrtoRangeFile(string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The system path to the OrtoRange file\.

<a name='DiGi.GIS.Classes.OrtoRangeFile.OrtoRangeFile(System.Text.Json.Nodes.JsonObject)'></a>

## OrtoRangeFile\(JsonObject\) Constructor

Initializes a new instance of the [OrtoRangeFile](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoRangeFile 'DiGi\.GIS\.Classes\.OrtoRangeFile') class using data from a JSON object\.

```csharp
public OrtoRangeFile(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoRangeFile.OrtoRangeFile(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject') containing the file information\.
### Methods

<a name='DiGi.GIS.Classes.OrtoRangeFile.GetUniqueReference(DiGi.GIS.Classes.OrtoRange)'></a>

## OrtoRangeFile\.GetUniqueReference\(OrtoRange\) Method

Gets the unique reference for the specified OrtoRange object\.

```csharp
public override DiGi.Core.Classes.UniqueReference? GetUniqueReference(DiGi.GIS.Classes.OrtoRange? ortoRange);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoRangeFile.GetUniqueReference(DiGi.GIS.Classes.OrtoRange).ortoRange'></a>

`ortoRange` [OrtoRange](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoRange 'DiGi\.GIS\.Classes\.OrtoRange')

The OrtoRange object to retrieve the unique reference from\.

#### Returns
[DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference')  
A [DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference') associated with the OrtoRange object, or null if the provided object is null\.

<a name='DiGi.GIS.Classes.OrtoRangeFile.GetUniqueReference(string)'></a>

## OrtoRangeFile\.GetUniqueReference\(string\) Method

Gets the unique reference based on a string identifier\.

```csharp
public static DiGi.Core.Classes.UniqueReference? GetUniqueReference(string? reference);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoRangeFile.GetUniqueReference(string).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The string identifier used to create the unique reference\.

#### Returns
[DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference')  
A [DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference') created from the provided string, or null if the reference is null\.

<a name='DiGi.GIS.Classes.OrtoRangeOptions'></a>

## OrtoRangeOptions Class

Provides options for specifying the range of an orthophoto, including width and height dimensions\.

```csharp
public class OrtoRangeOptions : DiGi.Core.Classes.SerializableOptions
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableOptions](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableoptions 'DiGi\.Core\.Classes\.SerializableOptions') → OrtoRangeOptions
### Constructors

<a name='DiGi.GIS.Classes.OrtoRangeOptions.OrtoRangeOptions()'></a>

## OrtoRangeOptions\(\) Constructor

Initializes a new instance of the [OrtoRangeOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoRangeOptions 'DiGi\.GIS\.Classes\.OrtoRangeOptions') class\.

```csharp
public OrtoRangeOptions();
```

<a name='DiGi.GIS.Classes.OrtoRangeOptions.OrtoRangeOptions(DiGi.GIS.Classes.OrtoRangeOptions)'></a>

## OrtoRangeOptions\(OrtoRangeOptions\) Constructor

Initializes a new instance of the [OrtoRangeOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoRangeOptions 'DiGi\.GIS\.Classes\.OrtoRangeOptions') class by copying values from an existing [OrtoRangeOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoRangeOptions 'DiGi\.GIS\.Classes\.OrtoRangeOptions') instance\.

```csharp
public OrtoRangeOptions(DiGi.GIS.Classes.OrtoRangeOptions ortoRangeOptions);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoRangeOptions.OrtoRangeOptions(DiGi.GIS.Classes.OrtoRangeOptions).ortoRangeOptions'></a>

`ortoRangeOptions` [OrtoRangeOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoRangeOptions 'DiGi\.GIS\.Classes\.OrtoRangeOptions')

The source options instance to copy from\.

<a name='DiGi.GIS.Classes.OrtoRangeOptions.OrtoRangeOptions(double,double)'></a>

## OrtoRangeOptions\(double, double\) Constructor

Initializes a new instance of the [OrtoRangeOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoRangeOptions 'DiGi\.GIS\.Classes\.OrtoRangeOptions') class with specified width and height\.

```csharp
public OrtoRangeOptions(double width, double height);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoRangeOptions.OrtoRangeOptions(double,double).width'></a>

`width` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The width of the orthophoto range\.

<a name='DiGi.GIS.Classes.OrtoRangeOptions.OrtoRangeOptions(double,double).height'></a>

`height` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The height of the orthophoto range\.

<a name='DiGi.GIS.Classes.OrtoRangeOptions.OrtoRangeOptions(System.Text.Json.Nodes.JsonObject)'></a>

## OrtoRangeOptions\(JsonObject\) Constructor

Initializes a new instance of the [OrtoRangeOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoRangeOptions 'DiGi\.GIS\.Classes\.OrtoRangeOptions') class using a JSON object\.

```csharp
public OrtoRangeOptions(System.Text.Json.Nodes.JsonObject jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoRangeOptions.OrtoRangeOptions(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the range options data\.
### Properties

<a name='DiGi.GIS.Classes.OrtoRangeOptions.Height'></a>

## OrtoRangeOptions\.Height Property

Gets or sets the height of the orthophoto range\.

```csharp
public double Height { get; set; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.Classes.OrtoRangeOptions.Width'></a>

## OrtoRangeOptions\.Width Property

Gets or sets the width of the orthophoto range\.

```csharp
public double Width { get; set; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.Classes.OrtoSheet'></a>

## OrtoSheet Class

Represents one row of the GUGiK per\-sheet orthophoto index: one sheet as registered under one yearly typename of [OrtoSheetIndex](DiGi.GIS.Constants.md#DiGi.GIS.Constants.WebService.OrtoSheetIndex 'DiGi\.GIS\.Constants\.WebService\.OrtoSheetIndex')\.

A row is a registration, not an image: the same image can be registered more than once (each registration gets a fresh download file), and the same sheet identifier recurs for genuine re-acquisitions. [OrtoSheetDuplicateGroups\(this IEnumerable&lt;OrtoSheet&gt;\)](DiGi.GIS.md#DiGi.GIS.Query.OrtoSheetDuplicateGroups(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_) 'DiGi\.GIS\.Query\.OrtoSheetDuplicateGroups\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.OrtoSheet\>\)') tells the two apart.

Build from GML with `Convert.ToDiGi_OrtoSheet`, which classifies [DatePrecision](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet.DatePrecision 'DiGi\.GIS\.Classes\.OrtoSheet\.DatePrecision'); this constructor stores what it is given.

```csharp
public class OrtoSheet : DiGi.Core.Classes.SerializableObject, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → OrtoSheet

Implements [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.GIS.Classes.OrtoSheet.OrtoSheet(DiGi.GIS.Classes.OrtoSheet)'></a>

## OrtoSheet\(OrtoSheet\) Constructor

Initializes a new instance of the [OrtoSheet](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet 'DiGi\.GIS\.Classes\.OrtoSheet') class by copying an existing instance\.

```csharp
public OrtoSheet(DiGi.GIS.Classes.OrtoSheet? ortoSheet);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoSheet.OrtoSheet(DiGi.GIS.Classes.OrtoSheet).ortoSheet'></a>

`ortoSheet` [OrtoSheet](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet 'DiGi\.GIS\.Classes\.OrtoSheet')

The source sheet to copy from\.

<a name='DiGi.GIS.Classes.OrtoSheet.OrtoSheet(string,string,int,System.Nullable_System.DateTimeOffset_,DiGi.GIS.Enums.OrtoDatePrecision,System.Nullable_double_,DiGi.GIS.Enums.OrtoColorMode,string,string,string,string,System.Nullable_bool_,string,System.Nullable_System.DateTimeOffset_,System.Nullable_double_,DiGi.Geometry.Planar.Classes.Polygon2D,DiGi.GIS.Enums.OrtoType,System.Nullable_System.DateTimeOffset_)'></a>

## OrtoSheet\(string, string, int, Nullable\<DateTimeOffset\>, OrtoDatePrecision, Nullable\<double\>, OrtoColorMode, string, string, string, string, Nullable\<bool\>, string, Nullable\<DateTimeOffset\>, Nullable\<double\>, Polygon2D, OrtoType, Nullable\<DateTimeOffset\>\) Constructor

Initializes a new instance of the [OrtoSheet](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet 'DiGi\.GIS\.Classes\.OrtoSheet') class\.

```csharp
public OrtoSheet(string? sheetId, string? typeName, int year, System.Nullable<System.DateTimeOffset> date, DiGi.GIS.Enums.OrtoDatePrecision datePrecision, System.Nullable<double> pixelSize, DiGi.GIS.Enums.OrtoColorMode colorMode, string? source, string? coordinateSystem, string? archiveModule, string? applicationNumber, System.Nullable<bool> sheetFilled, string? downloadUrl, System.Nullable<System.DateTimeOffset> registerDate, System.Nullable<double> fileSize, DiGi.Geometry.Planar.Classes.Polygon2D? footprint, DiGi.GIS.Enums.OrtoType ortoType, System.Nullable<System.DateTimeOffset> probeDate);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoSheet.OrtoSheet(string,string,int,System.Nullable_System.DateTimeOffset_,DiGi.GIS.Enums.OrtoDatePrecision,System.Nullable_double_,DiGi.GIS.Enums.OrtoColorMode,string,string,string,string,System.Nullable_bool_,string,System.Nullable_System.DateTimeOffset_,System.Nullable_double_,DiGi.Geometry.Planar.Classes.Polygon2D,DiGi.GIS.Enums.OrtoType,System.Nullable_System.DateTimeOffset_).sheetId'></a>

`sheetId` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The sheet identifier \(`godlo`\)\. An opaque grouping key: map sheet codes and TERYT\-like ids both occur, and it is not unique within a typename\.

<a name='DiGi.GIS.Classes.OrtoSheet.OrtoSheet(string,string,int,System.Nullable_System.DateTimeOffset_,DiGi.GIS.Enums.OrtoDatePrecision,System.Nullable_double_,DiGi.GIS.Enums.OrtoColorMode,string,string,string,string,System.Nullable_bool_,string,System.Nullable_System.DateTimeOffset_,System.Nullable_double_,DiGi.Geometry.Planar.Classes.Polygon2D,DiGi.GIS.Enums.OrtoType,System.Nullable_System.DateTimeOffset_).typeName'></a>

`typeName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The yearly typename the row was read from\.

<a name='DiGi.GIS.Classes.OrtoSheet.OrtoSheet(string,string,int,System.Nullable_System.DateTimeOffset_,DiGi.GIS.Enums.OrtoDatePrecision,System.Nullable_double_,DiGi.GIS.Enums.OrtoColorMode,string,string,string,string,System.Nullable_bool_,string,System.Nullable_System.DateTimeOffset_,System.Nullable_double_,DiGi.Geometry.Planar.Classes.Polygon2D,DiGi.GIS.Enums.OrtoType,System.Nullable_System.DateTimeOffset_).year'></a>

`year` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The year the row is filed under \(`akt_rok`\)\.

<a name='DiGi.GIS.Classes.OrtoSheet.OrtoSheet(string,string,int,System.Nullable_System.DateTimeOffset_,DiGi.GIS.Enums.OrtoDatePrecision,System.Nullable_double_,DiGi.GIS.Enums.OrtoColorMode,string,string,string,string,System.Nullable_bool_,string,System.Nullable_System.DateTimeOffset_,System.Nullable_double_,DiGi.Geometry.Planar.Classes.Polygon2D,DiGi.GIS.Enums.OrtoType,System.Nullable_System.DateTimeOffset_).date'></a>

`date` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The acquisition date \(`akt_data`\), at precision [datePrecision](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet.OrtoSheet(string,string,int,System.Nullable_System.DateTimeOffset_,DiGi.GIS.Enums.OrtoDatePrecision,System.Nullable_double_,DiGi.GIS.Enums.OrtoColorMode,string,string,string,string,System.Nullable_bool_,string,System.Nullable_System.DateTimeOffset_,System.Nullable_double_,DiGi.Geometry.Planar.Classes.Polygon2D,DiGi.GIS.Enums.OrtoType,System.Nullable_System.DateTimeOffset_).datePrecision 'DiGi\.GIS\.Classes\.OrtoSheet\.OrtoSheet\(string, string, int, System\.Nullable\<System\.DateTimeOffset\>, DiGi\.GIS\.Enums\.OrtoDatePrecision, System\.Nullable\<double\>, DiGi\.GIS\.Enums\.OrtoColorMode, string, string, string, string, System\.Nullable\<bool\>, string, System\.Nullable\<System\.DateTimeOffset\>, System\.Nullable\<double\>, DiGi\.Geometry\.Planar\.Classes\.Polygon2D, DiGi\.GIS\.Enums\.OrtoType, System\.Nullable\<System\.DateTimeOffset\>\)\.datePrecision')\.

<a name='DiGi.GIS.Classes.OrtoSheet.OrtoSheet(string,string,int,System.Nullable_System.DateTimeOffset_,DiGi.GIS.Enums.OrtoDatePrecision,System.Nullable_double_,DiGi.GIS.Enums.OrtoColorMode,string,string,string,string,System.Nullable_bool_,string,System.Nullable_System.DateTimeOffset_,System.Nullable_double_,DiGi.Geometry.Planar.Classes.Polygon2D,DiGi.GIS.Enums.OrtoType,System.Nullable_System.DateTimeOffset_).datePrecision'></a>

`datePrecision` [OrtoDatePrecision](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoDatePrecision 'DiGi\.GIS\.Enums\.OrtoDatePrecision')

The precision of [date](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet.OrtoSheet(string,string,int,System.Nullable_System.DateTimeOffset_,DiGi.GIS.Enums.OrtoDatePrecision,System.Nullable_double_,DiGi.GIS.Enums.OrtoColorMode,string,string,string,string,System.Nullable_bool_,string,System.Nullable_System.DateTimeOffset_,System.Nullable_double_,DiGi.Geometry.Planar.Classes.Polygon2D,DiGi.GIS.Enums.OrtoType,System.Nullable_System.DateTimeOffset_).date 'DiGi\.GIS\.Classes\.OrtoSheet\.OrtoSheet\(string, string, int, System\.Nullable\<System\.DateTimeOffset\>, DiGi\.GIS\.Enums\.OrtoDatePrecision, System\.Nullable\<double\>, DiGi\.GIS\.Enums\.OrtoColorMode, string, string, string, string, System\.Nullable\<bool\>, string, System\.Nullable\<System\.DateTimeOffset\>, System\.Nullable\<double\>, DiGi\.Geometry\.Planar\.Classes\.Polygon2D, DiGi\.GIS\.Enums\.OrtoType, System\.Nullable\<System\.DateTimeOffset\>\)\.date')\.

<a name='DiGi.GIS.Classes.OrtoSheet.OrtoSheet(string,string,int,System.Nullable_System.DateTimeOffset_,DiGi.GIS.Enums.OrtoDatePrecision,System.Nullable_double_,DiGi.GIS.Enums.OrtoColorMode,string,string,string,string,System.Nullable_bool_,string,System.Nullable_System.DateTimeOffset_,System.Nullable_double_,DiGi.Geometry.Planar.Classes.Polygon2D,DiGi.GIS.Enums.OrtoType,System.Nullable_System.DateTimeOffset_).pixelSize'></a>

`pixelSize` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The ground pixel size in metres \(`piksel`\)\.

<a name='DiGi.GIS.Classes.OrtoSheet.OrtoSheet(string,string,int,System.Nullable_System.DateTimeOffset_,DiGi.GIS.Enums.OrtoDatePrecision,System.Nullable_double_,DiGi.GIS.Enums.OrtoColorMode,string,string,string,string,System.Nullable_bool_,string,System.Nullable_System.DateTimeOffset_,System.Nullable_double_,DiGi.Geometry.Planar.Classes.Polygon2D,DiGi.GIS.Enums.OrtoType,System.Nullable_System.DateTimeOffset_).colorMode'></a>

`colorMode` [OrtoColorMode](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoColorMode 'DiGi\.GIS\.Enums\.OrtoColorMode')

The colour mode \(`kolor`\)\.

<a name='DiGi.GIS.Classes.OrtoSheet.OrtoSheet(string,string,int,System.Nullable_System.DateTimeOffset_,DiGi.GIS.Enums.OrtoDatePrecision,System.Nullable_double_,DiGi.GIS.Enums.OrtoColorMode,string,string,string,string,System.Nullable_bool_,string,System.Nullable_System.DateTimeOffset_,System.Nullable_double_,DiGi.Geometry.Planar.Classes.Polygon2D,DiGi.GIS.Enums.OrtoType,System.Nullable_System.DateTimeOffset_).source'></a>

`source` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The source of the imagery as published \(`zrodlo_danych`\)\.

<a name='DiGi.GIS.Classes.OrtoSheet.OrtoSheet(string,string,int,System.Nullable_System.DateTimeOffset_,DiGi.GIS.Enums.OrtoDatePrecision,System.Nullable_double_,DiGi.GIS.Enums.OrtoColorMode,string,string,string,string,System.Nullable_bool_,string,System.Nullable_System.DateTimeOffset_,System.Nullable_double_,DiGi.Geometry.Planar.Classes.Polygon2D,DiGi.GIS.Enums.OrtoType,System.Nullable_System.DateTimeOffset_).coordinateSystem'></a>

`coordinateSystem` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The coordinate system of the sheet \(`uklad_xy`\)\.

<a name='DiGi.GIS.Classes.OrtoSheet.OrtoSheet(string,string,int,System.Nullable_System.DateTimeOffset_,DiGi.GIS.Enums.OrtoDatePrecision,System.Nullable_double_,DiGi.GIS.Enums.OrtoColorMode,string,string,string,string,System.Nullable_bool_,string,System.Nullable_System.DateTimeOffset_,System.Nullable_double_,DiGi.Geometry.Planar.Classes.Polygon2D,DiGi.GIS.Enums.OrtoType,System.Nullable_System.DateTimeOffset_).archiveModule'></a>

`archiveModule` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The archive module \(`modul_archiwizacji`\)\.

<a name='DiGi.GIS.Classes.OrtoSheet.OrtoSheet(string,string,int,System.Nullable_System.DateTimeOffset_,DiGi.GIS.Enums.OrtoDatePrecision,System.Nullable_double_,DiGi.GIS.Enums.OrtoColorMode,string,string,string,string,System.Nullable_bool_,string,System.Nullable_System.DateTimeOffset_,System.Nullable_double_,DiGi.Geometry.Planar.Classes.Polygon2D,DiGi.GIS.Enums.OrtoType,System.Nullable_System.DateTimeOffset_).applicationNumber'></a>

`applicationNumber` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The PZGiK application number \(`nr_zglosz`\)\.

<a name='DiGi.GIS.Classes.OrtoSheet.OrtoSheet(string,string,int,System.Nullable_System.DateTimeOffset_,DiGi.GIS.Enums.OrtoDatePrecision,System.Nullable_double_,DiGi.GIS.Enums.OrtoColorMode,string,string,string,string,System.Nullable_bool_,string,System.Nullable_System.DateTimeOffset_,System.Nullable_double_,DiGi.Geometry.Planar.Classes.Polygon2D,DiGi.GIS.Enums.OrtoType,System.Nullable_System.DateTimeOffset_).sheetFilled'></a>

`sheetFilled` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

Whether the sheet is completely filled with imagery \(`czy_ark_wypelniony`\)\.

<a name='DiGi.GIS.Classes.OrtoSheet.OrtoSheet(string,string,int,System.Nullable_System.DateTimeOffset_,DiGi.GIS.Enums.OrtoDatePrecision,System.Nullable_double_,DiGi.GIS.Enums.OrtoColorMode,string,string,string,string,System.Nullable_bool_,string,System.Nullable_System.DateTimeOffset_,System.Nullable_double_,DiGi.Geometry.Planar.Classes.Polygon2D,DiGi.GIS.Enums.OrtoType,System.Nullable_System.DateTimeOffset_).downloadUrl'></a>

`downloadUrl` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The download URL of the sheet file \(`url_do_pobrania`\)\.

<a name='DiGi.GIS.Classes.OrtoSheet.OrtoSheet(string,string,int,System.Nullable_System.DateTimeOffset_,DiGi.GIS.Enums.OrtoDatePrecision,System.Nullable_double_,DiGi.GIS.Enums.OrtoColorMode,string,string,string,string,System.Nullable_bool_,string,System.Nullable_System.DateTimeOffset_,System.Nullable_double_,DiGi.Geometry.Planar.Classes.Polygon2D,DiGi.GIS.Enums.OrtoType,System.Nullable_System.DateTimeOffset_).registerDate'></a>

`registerDate` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The PZGiK registration date \(`dt_pzgik`\); not an acquisition date\.

<a name='DiGi.GIS.Classes.OrtoSheet.OrtoSheet(string,string,int,System.Nullable_System.DateTimeOffset_,DiGi.GIS.Enums.OrtoDatePrecision,System.Nullable_double_,DiGi.GIS.Enums.OrtoColorMode,string,string,string,string,System.Nullable_bool_,string,System.Nullable_System.DateTimeOffset_,System.Nullable_double_,DiGi.Geometry.Planar.Classes.Polygon2D,DiGi.GIS.Enums.OrtoType,System.Nullable_System.DateTimeOffset_).fileSize'></a>

`fileSize` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The file size in megabytes \(`wlk_pliku_mb`\)\.

<a name='DiGi.GIS.Classes.OrtoSheet.OrtoSheet(string,string,int,System.Nullable_System.DateTimeOffset_,DiGi.GIS.Enums.OrtoDatePrecision,System.Nullable_double_,DiGi.GIS.Enums.OrtoColorMode,string,string,string,string,System.Nullable_bool_,string,System.Nullable_System.DateTimeOffset_,System.Nullable_double_,DiGi.Geometry.Planar.Classes.Polygon2D,DiGi.GIS.Enums.OrtoType,System.Nullable_System.DateTimeOffset_).footprint'></a>

`footprint` [DiGi\.Geometry\.Planar\.Classes\.Polygon2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygon2d 'DiGi\.Geometry\.Planar\.Classes\.Polygon2D')

The sheet footprint in EPSG:2180, easting in X\.

<a name='DiGi.GIS.Classes.OrtoSheet.OrtoSheet(string,string,int,System.Nullable_System.DateTimeOffset_,DiGi.GIS.Enums.OrtoDatePrecision,System.Nullable_double_,DiGi.GIS.Enums.OrtoColorMode,string,string,string,string,System.Nullable_bool_,string,System.Nullable_System.DateTimeOffset_,System.Nullable_double_,DiGi.Geometry.Planar.Classes.Polygon2D,DiGi.GIS.Enums.OrtoType,System.Nullable_System.DateTimeOffset_).ortoType'></a>

`ortoType` [OrtoType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoType 'DiGi\.GIS\.Enums\.OrtoType')

The orthophoto type\.

<a name='DiGi.GIS.Classes.OrtoSheet.OrtoSheet(string,string,int,System.Nullable_System.DateTimeOffset_,DiGi.GIS.Enums.OrtoDatePrecision,System.Nullable_double_,DiGi.GIS.Enums.OrtoColorMode,string,string,string,string,System.Nullable_bool_,string,System.Nullable_System.DateTimeOffset_,System.Nullable_double_,DiGi.Geometry.Planar.Classes.Polygon2D,DiGi.GIS.Enums.OrtoType,System.Nullable_System.DateTimeOffset_).probeDate'></a>

`probeDate` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The moment the index was read\.

<a name='DiGi.GIS.Classes.OrtoSheet.OrtoSheet(System.Text.Json.Nodes.JsonObject)'></a>

## OrtoSheet\(JsonObject\) Constructor

Initializes a new instance of the [OrtoSheet](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet 'DiGi\.GIS\.Classes\.OrtoSheet') class from a JSON object\.

```csharp
public OrtoSheet(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.OrtoSheet.OrtoSheet(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the sheet data\.
### Properties

<a name='DiGi.GIS.Classes.OrtoSheet.ApplicationNumber'></a>

## OrtoSheet\.ApplicationNumber Property

Gets the PZGiK application number \(`nr_zglosz`\)\.

```csharp
public string? ApplicationNumber { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.OrtoSheet.ArchiveModule'></a>

## OrtoSheet\.ArchiveModule Property

Gets the archive module \(`modul_archiwizacji`\)\.

```csharp
public string? ArchiveModule { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.OrtoSheet.ColorMode'></a>

## OrtoSheet\.ColorMode Property

Gets the colour mode \(`kolor`\)\.

```csharp
public DiGi.GIS.Enums.OrtoColorMode ColorMode { get; }
```

#### Property Value
[OrtoColorMode](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoColorMode 'DiGi\.GIS\.Enums\.OrtoColorMode')

<a name='DiGi.GIS.Classes.OrtoSheet.CoordinateSystem'></a>

## OrtoSheet\.CoordinateSystem Property

Gets the coordinate system of the sheet \(`uklad_xy`\)\.

```csharp
public string? CoordinateSystem { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.OrtoSheet.Date'></a>

## OrtoSheet\.Date Property

Gets the acquisition date \(`akt_data`\), at precision [DatePrecision](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet.DatePrecision 'DiGi\.GIS\.Classes\.OrtoSheet\.DatePrecision')\.

```csharp
public System.Nullable<System.DateTimeOffset> Date { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.GIS.Classes.OrtoSheet.DatePrecision'></a>

## OrtoSheet\.DatePrecision Property

Gets the precision of [Date](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OrtoSheet.Date 'DiGi\.GIS\.Classes\.OrtoSheet\.Date')\.

```csharp
public DiGi.GIS.Enums.OrtoDatePrecision DatePrecision { get; }
```

#### Property Value
[OrtoDatePrecision](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoDatePrecision 'DiGi\.GIS\.Enums\.OrtoDatePrecision')

<a name='DiGi.GIS.Classes.OrtoSheet.DownloadUrl'></a>

## OrtoSheet\.DownloadUrl Property

Gets the download URL of the sheet file \(`url_do_pobrania`\)\.

```csharp
public string? DownloadUrl { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.OrtoSheet.FileSize'></a>

## OrtoSheet\.FileSize Property

Gets the file size in megabytes \(`wlk_pliku_mb`\)\.

```csharp
public System.Nullable<double> FileSize { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.GIS.Classes.OrtoSheet.Footprint'></a>

## OrtoSheet\.Footprint Property

Gets a clone of the sheet footprint in EPSG:2180, easting in X\.

```csharp
public DiGi.Geometry.Planar.Classes.Polygon2D? Footprint { get; }
```

#### Property Value
[DiGi\.Geometry\.Planar\.Classes\.Polygon2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygon2d 'DiGi\.Geometry\.Planar\.Classes\.Polygon2D')

<a name='DiGi.GIS.Classes.OrtoSheet.OrtoType'></a>

## OrtoSheet\.OrtoType Property

Gets the orthophoto type\.

```csharp
public DiGi.GIS.Enums.OrtoType OrtoType { get; }
```

#### Property Value
[OrtoType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.OrtoType 'DiGi\.GIS\.Enums\.OrtoType')

<a name='DiGi.GIS.Classes.OrtoSheet.PixelSize'></a>

## OrtoSheet\.PixelSize Property

Gets the ground pixel size in metres \(`piksel`\)\.

```csharp
public System.Nullable<double> PixelSize { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.GIS.Classes.OrtoSheet.ProbeDate'></a>

## OrtoSheet\.ProbeDate Property

Gets the moment the index was read\.

```csharp
public System.Nullable<System.DateTimeOffset> ProbeDate { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.GIS.Classes.OrtoSheet.RegisterDate'></a>

## OrtoSheet\.RegisterDate Property

Gets the PZGiK registration date \(`dt_pzgik`\)\. Not an acquisition date\.

```csharp
public System.Nullable<System.DateTimeOffset> RegisterDate { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.GIS.Classes.OrtoSheet.SheetFilled'></a>

## OrtoSheet\.SheetFilled Property

Gets whether the sheet is completely filled with imagery \(`czy_ark_wypelniony`\)\.

```csharp
public System.Nullable<bool> SheetFilled { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.GIS.Classes.OrtoSheet.SheetId'></a>

## OrtoSheet\.SheetId Property

Gets the sheet identifier \(`godlo`\)\. An opaque grouping key: never parse it, and never assume it is unique within a typename\.

```csharp
public string? SheetId { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.OrtoSheet.Source'></a>

## OrtoSheet\.Source Property

Gets the source of the imagery as published \(`zrodlo_danych`, for example `Zdj. analogowe` or `Zdj. cyfrowe`\)\.

```csharp
public string? Source { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.OrtoSheet.TypeName'></a>

## OrtoSheet\.TypeName Property

Gets the yearly typename the row was read from\.

```csharp
public string? TypeName { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.OrtoSheet.Year'></a>

## OrtoSheet\.Year Property

Gets the year the row is filed under \(`akt_rok`\)\.

```csharp
public int Year { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.Classes.OtherYearBuilt'></a>

## OtherYearBuilt Class

Represents a year built value where the source is categorized as other\.

```csharp
public abstract class OtherYearBuilt : DiGi.GIS.Classes.YearBuilt
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [YearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuilt 'DiGi\.GIS\.Classes\.YearBuilt') → OtherYearBuilt
### Constructors

<a name='DiGi.GIS.Classes.OtherYearBuilt.OtherYearBuilt(short)'></a>

## OtherYearBuilt\(short\) Constructor

Initializes a new instance of the [OtherYearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OtherYearBuilt 'DiGi\.GIS\.Classes\.OtherYearBuilt') class with the specified year\.

```csharp
public OtherYearBuilt(short year);
```
#### Parameters

<a name='DiGi.GIS.Classes.OtherYearBuilt.OtherYearBuilt(short).year'></a>

`year` [System\.Int16](https://learn.microsoft.com/en-us/dotnet/api/system.int16 'System\.Int16')

The year to be assigned\.

<a name='DiGi.GIS.Classes.OtherYearBuilt.OtherYearBuilt(System.Text.Json.Nodes.JsonObject)'></a>

## OtherYearBuilt\(JsonObject\) Constructor

Initializes a new instance of the [OtherYearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OtherYearBuilt 'DiGi\.GIS\.Classes\.OtherYearBuilt') class using the provided JSON object\.

```csharp
public OtherYearBuilt(System.Text.Json.Nodes.JsonObject jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.OtherYearBuilt.OtherYearBuilt(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing year built data\.
### Properties

<a name='DiGi.GIS.Classes.OtherYearBuilt.YearBuiltSource'></a>

## OtherYearBuilt\.YearBuiltSource Property

Gets the source of the year built, which is always set to [Other](DiGi.GIS.Enums.md#DiGi.GIS.Enums.YearBuiltSource.Other 'DiGi\.GIS\.Enums\.YearBuiltSource\.Other')\.

```csharp
public override DiGi.GIS.Enums.YearBuiltSource YearBuiltSource { get; }
```

Implements [YearBuiltSource](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IYearBuilt.YearBuiltSource 'DiGi\.GIS\.Interfaces\.IYearBuilt\.YearBuiltSource')

#### Property Value
[YearBuiltSource](DiGi.GIS.Enums.md#DiGi.GIS.Enums.YearBuiltSource 'DiGi\.GIS\.Enums\.YearBuiltSource')

<a name='DiGi.GIS.Classes.PredictedYearBuilt'></a>

## PredictedYearBuilt Class

Represents a year built value that has been predicted, including the date and time of the prediction\.

```csharp
public sealed class PredictedYearBuilt : DiGi.GIS.Classes.YearBuilt
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [YearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuilt 'DiGi\.GIS\.Classes\.YearBuilt') → PredictedYearBuilt
### Constructors

<a name='DiGi.GIS.Classes.PredictedYearBuilt.PredictedYearBuilt(DiGi.GIS.Classes.PredictedYearBuilt)'></a>

## PredictedYearBuilt\(PredictedYearBuilt\) Constructor

Initializes a new instance of the [PredictedYearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.PredictedYearBuilt 'DiGi\.GIS\.Classes\.PredictedYearBuilt') class by copying another instance\.

```csharp
public PredictedYearBuilt(DiGi.GIS.Classes.PredictedYearBuilt predictedYearBuilt);
```
#### Parameters

<a name='DiGi.GIS.Classes.PredictedYearBuilt.PredictedYearBuilt(DiGi.GIS.Classes.PredictedYearBuilt).predictedYearBuilt'></a>

`predictedYearBuilt` [PredictedYearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.PredictedYearBuilt 'DiGi\.GIS\.Classes\.PredictedYearBuilt')

The existing predicted year built instance to copy from\.

<a name='DiGi.GIS.Classes.PredictedYearBuilt.PredictedYearBuilt(System.DateTime,short,string)'></a>

## PredictedYearBuilt\(DateTime, short, string\) Constructor

Initializes a new instance of the [PredictedYearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.PredictedYearBuilt 'DiGi\.GIS\.Classes\.PredictedYearBuilt') class with a specific date time and year\.

```csharp
public PredictedYearBuilt(System.DateTime dateTime, short year, string? modelId=null);
```
#### Parameters

<a name='DiGi.GIS.Classes.PredictedYearBuilt.PredictedYearBuilt(System.DateTime,short,string).dateTime'></a>

`dateTime` [System\.DateTime](https://learn.microsoft.com/en-us/dotnet/api/system.datetime 'System\.DateTime')

The date and time when the prediction was made\.

<a name='DiGi.GIS.Classes.PredictedYearBuilt.PredictedYearBuilt(System.DateTime,short,string).year'></a>

`year` [System\.Int16](https://learn.microsoft.com/en-us/dotnet/api/system.int16 'System\.Int16')

The predicted year built\.

<a name='DiGi.GIS.Classes.PredictedYearBuilt.PredictedYearBuilt(System.DateTime,short,string).modelId'></a>

`modelId` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The identifier of the model that produced the prediction, normally the lowercase hexadecimal SHA\-256 of the regressor; `null` when it is not known \(every entry written before the identifier was recorded\)\.

<a name='DiGi.GIS.Classes.PredictedYearBuilt.PredictedYearBuilt(System.Text.Json.Nodes.JsonObject)'></a>

## PredictedYearBuilt\(JsonObject\) Constructor

Initializes a new instance of the [PredictedYearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.PredictedYearBuilt 'DiGi\.GIS\.Classes\.PredictedYearBuilt') class from a JSON object\.

```csharp
public PredictedYearBuilt(System.Text.Json.Nodes.JsonObject jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.PredictedYearBuilt.PredictedYearBuilt(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the data for initialization\.
### Properties

<a name='DiGi.GIS.Classes.PredictedYearBuilt.DateTime'></a>

## PredictedYearBuilt\.DateTime Property

Gets the date and time when the prediction was made\.

```csharp
public System.DateTime DateTime { get; }
```

#### Property Value
[System\.DateTime](https://learn.microsoft.com/en-us/dotnet/api/system.datetime 'System\.DateTime')

<a name='DiGi.GIS.Classes.PredictedYearBuilt.ModelId'></a>

## PredictedYearBuilt\.ModelId Property

Gets the identifier of the model that produced the prediction, or `null` when it was not recorded\.

It is provenance only and takes no part in [Source](DiGi.GIS.Classes.md#DiGi.GIS.Classes.PredictedYearBuilt.Source 'DiGi\.GIS\.Classes\.PredictedYearBuilt\.Source'): the entry stays keyed by its prediction time, so entries stored before the identifier existed keep their key.

```csharp
public string? ModelId { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.PredictedYearBuilt.Source'></a>

## PredictedYearBuilt\.Source Property

Gets the source identifier for the predicted year built, combining the source type and ticks of the prediction date\.

```csharp
public override string Source { get; }
```

Implements [Source](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IYearBuilt.Source 'DiGi\.GIS\.Interfaces\.IYearBuilt\.Source')

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.PredictedYearBuilt.YearBuiltSource'></a>

## PredictedYearBuilt\.YearBuiltSource Property

Gets the source of the year built value, which is always set to prediction\.

```csharp
public override DiGi.GIS.Enums.YearBuiltSource YearBuiltSource { get; }
```

Implements [YearBuiltSource](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IYearBuilt.YearBuiltSource 'DiGi\.GIS\.Interfaces\.IYearBuilt\.YearBuiltSource')

#### Property Value
[YearBuiltSource](DiGi.GIS.Enums.md#DiGi.GIS.Enums.YearBuiltSource 'DiGi\.GIS\.Enums\.YearBuiltSource')

<a name='DiGi.GIS.Classes.PredictionTableConversionOptions'></a>

## PredictionTableConversionOptions Class

Provides options for the conversion of prediction tables\.

```csharp
public class PredictionTableConversionOptions : DiGi.GIS.Classes.TableConversionOptions
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableOptions](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableoptions 'DiGi\.Core\.Classes\.SerializableOptions') → [TableConversionOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.TableConversionOptions 'DiGi\.GIS\.Classes\.TableConversionOptions') → PredictionTableConversionOptions
### Constructors

<a name='DiGi.GIS.Classes.PredictionTableConversionOptions.PredictionTableConversionOptions()'></a>

## PredictionTableConversionOptions\(\) Constructor

Initializes a new instance of the [PredictionTableConversionOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.PredictionTableConversionOptions 'DiGi\.GIS\.Classes\.PredictionTableConversionOptions') class\.

```csharp
public PredictionTableConversionOptions();
```

<a name='DiGi.GIS.Classes.PredictionTableConversionOptions.PredictionTableConversionOptions(DiGi.GIS.Classes.PredictionTableConversionOptions)'></a>

## PredictionTableConversionOptions\(PredictionTableConversionOptions\) Constructor

Initializes a new instance of the [PredictionTableConversionOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.PredictionTableConversionOptions 'DiGi\.GIS\.Classes\.PredictionTableConversionOptions') class using an existing options object\.

```csharp
public PredictionTableConversionOptions(DiGi.GIS.Classes.PredictionTableConversionOptions predictionTableConversionOptions);
```
#### Parameters

<a name='DiGi.GIS.Classes.PredictionTableConversionOptions.PredictionTableConversionOptions(DiGi.GIS.Classes.PredictionTableConversionOptions).predictionTableConversionOptions'></a>

`predictionTableConversionOptions` [PredictionTableConversionOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.PredictionTableConversionOptions 'DiGi\.GIS\.Classes\.PredictionTableConversionOptions')

The source options instance to copy values from\.

<a name='DiGi.GIS.Classes.PredictionTableConversionOptions.PredictionTableConversionOptions(System.Text.Json.Nodes.JsonObject)'></a>

## PredictionTableConversionOptions\(JsonObject\) Constructor

Initializes a new instance of the [PredictionTableConversionOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.PredictionTableConversionOptions 'DiGi\.GIS\.Classes\.PredictionTableConversionOptions') class from a JSON object\.

```csharp
public PredictionTableConversionOptions(System.Text.Json.Nodes.JsonObject jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.PredictionTableConversionOptions.PredictionTableConversionOptions(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the configuration data\.
### Properties

<a name='DiGi.GIS.Classes.PredictionTableConversionOptions.AdministrativeAreal2DsIndexDataFilePath'></a>

## PredictionTableConversionOptions\.AdministrativeAreal2DsIndexDataFilePath Property

Gets or sets the file path to the administrative areal 2D index data\.

```csharp
public string? AdministrativeAreal2DsIndexDataFilePath { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.PredictionTableConversionOptions.IncludeYearBuiltPredictions'></a>

## PredictionTableConversionOptions\.IncludeYearBuiltPredictions Property

Gets or sets a value indicating whether year built predictions should be included in the conversion process\.

```csharp
public bool IncludeYearBuiltPredictions { get; set; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.GIS.Classes.ReferenceColumnTypologyFilterSolver'></a>

## ReferenceColumnTypologyFilterSolver Class

Column typology filter solver that identifies each solved row by the value of a designated reference column\.

The inherited identification returns the object's IUniqueObject.UniqueId, falling back to ToString(). A table row is neither, so the inherited form returns the same type name for every row and, because a node stores its references in a set, every node collapses to one meaningless reference. Setting [ReferenceColumn](DiGi.GIS.Classes.md#DiGi.GIS.Classes.ReferenceColumnTypologyFilterSolver.ReferenceColumn 'DiGi\.GIS\.Classes\.ReferenceColumnTypologyFilterSolver\.ReferenceColumn') is what makes a solved tree address real objects.

```csharp
public class ReferenceColumnTypologyFilterSolver : DiGi.Typology.Classes.ColumnTypologyFilterSolver<DiGi.Core.IO.Table.Classes.Column, DiGi.Core.IO.Table.Classes.Row>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Typology\.Classes\.TypologyFilterSolver&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.typology.classes.typologyfiltersolver-2 'DiGi\.Typology\.Classes\.TypologyFilterSolver\`2')[DiGi\.Typology\.Classes\.ColumnTypologyFilter&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.typology.classes.columntypologyfilter-1 'DiGi\.Typology\.Classes\.ColumnTypologyFilter\`1')[DiGi\.Core\.IO\.Table\.Classes\.Column](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.table.classes.column 'DiGi\.Core\.IO\.Table\.Classes\.Column')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.typology.classes.columntypologyfilter-1 'DiGi\.Typology\.Classes\.ColumnTypologyFilter\`1')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.typology.classes.typologyfiltersolver-2 'DiGi\.Typology\.Classes\.TypologyFilterSolver\`2')[DiGi\.Core\.IO\.Table\.Classes\.Row](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.table.classes.row 'DiGi\.Core\.IO\.Table\.Classes\.Row')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.typology.classes.typologyfiltersolver-2 'DiGi\.Typology\.Classes\.TypologyFilterSolver\`2') → [DiGi\.Typology\.Classes\.ColumnTypologyFilterSolver&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.typology.classes.columntypologyfiltersolver-2 'DiGi\.Typology\.Classes\.ColumnTypologyFilterSolver\`2')[DiGi\.Core\.IO\.Table\.Classes\.Column](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.table.classes.column 'DiGi\.Core\.IO\.Table\.Classes\.Column')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.typology.classes.columntypologyfiltersolver-2 'DiGi\.Typology\.Classes\.ColumnTypologyFilterSolver\`2')[DiGi\.Core\.IO\.Table\.Classes\.Row](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.table.classes.row 'DiGi\.Core\.IO\.Table\.Classes\.Row')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.typology.classes.columntypologyfiltersolver-2 'DiGi\.Typology\.Classes\.ColumnTypologyFilterSolver\`2') → ReferenceColumnTypologyFilterSolver
### Properties

<a name='DiGi.GIS.Classes.ReferenceColumnTypologyFilterSolver.ReferenceColumn'></a>

## ReferenceColumnTypologyFilterSolver\.ReferenceColumn Property

Gets or sets the column whose cell value identifies a row on the typology nodes that row is filed under\.

This must be the column instance held by the table being solved, because the value is read by its Index and an index belongs to the table a column was added to rather than to the column itself.

Left null, the inherited identification applies - see the remarks on this class for why that is rarely what a caller wants.

```csharp
public DiGi.Core.IO.Table.Classes.Column? ReferenceColumn { get; set; }
```

#### Property Value
[DiGi\.Core\.IO\.Table\.Classes\.Column](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.table.classes.column 'DiGi\.Core\.IO\.Table\.Classes\.Column')
### Methods

<a name='DiGi.GIS.Classes.ReferenceColumnTypologyFilterSolver.GetReference(DiGi.Core.IO.Table.Classes.Row)'></a>

## ReferenceColumnTypologyFilterSolver\.GetReference\(Row\) Method

Returns the reference identifying the given row\.

```csharp
protected override string? GetReference(DiGi.Core.IO.Table.Classes.Row? row);
```
#### Parameters

<a name='DiGi.GIS.Classes.ReferenceColumnTypologyFilterSolver.GetReference(DiGi.Core.IO.Table.Classes.Row).row'></a>

`row` [DiGi\.Core\.IO\.Table\.Classes\.Row](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.table.classes.row 'DiGi\.Core\.IO\.Table\.Classes\.Row')

The row to identify\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The reference column's value as a string, null when the row holds no value in that column or holds a blank one, or the inherited identification when no reference column is set\.

<a name='DiGi.GIS.Classes.Source'></a>

## Source Class

Represents an abstract base class for source objects within the GIS system\.

```csharp
public abstract class Source : DiGi.Core.Classes.GuidObject, DiGi.GIS.Interfaces.ISource, DiGi.GIS.Interfaces.IGISUniqueObject, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IUniqueObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.UniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueobject 'DiGi\.Core\.Classes\.UniqueObject') → [DiGi\.Core\.Classes\.GuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject 'DiGi\.Core\.Classes\.GuidObject') → Source

Derived  
↳ [DirectorySource](DiGi.GIS.Classes.md#DiGi.GIS.Classes.DirectorySource 'DiGi\.GIS\.Classes\.DirectorySource')

Implements [ISource](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.ISource 'DiGi\.GIS\.Interfaces\.ISource'), [IGISUniqueObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISUniqueObject 'DiGi\.GIS\.Interfaces\.IGISUniqueObject'), [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IUniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iuniqueobject 'DiGi\.Core\.Interfaces\.IUniqueObject')
### Constructors

<a name='DiGi.GIS.Classes.Source.Source()'></a>

## Source\(\) Constructor

Initializes a new instance of the [Source](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Source 'DiGi\.GIS\.Classes\.Source') class\.

```csharp
public Source();
```

<a name='DiGi.GIS.Classes.Source.Source(DiGi.GIS.Classes.Source)'></a>

## Source\(Source\) Constructor

Initializes a new instance of the [Source](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Source 'DiGi\.GIS\.Classes\.Source') class as a copy of an existing source\.

```csharp
public Source(DiGi.GIS.Classes.Source? source);
```
#### Parameters

<a name='DiGi.GIS.Classes.Source.Source(DiGi.GIS.Classes.Source).source'></a>

`source` [Source](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Source 'DiGi\.GIS\.Classes\.Source')

The source object to copy from\.

<a name='DiGi.GIS.Classes.Source.Source(System.Text.Json.Nodes.JsonObject)'></a>

## Source\(JsonObject\) Constructor

Initializes a new instance of the [Source](DiGi.GIS.Classes.md#DiGi.GIS.Classes.Source 'DiGi\.GIS\.Classes\.Source') class from a JSON object\.

```csharp
public Source(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.Source.Source(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the source data\.

<a name='DiGi.GIS.Classes.StatisticalData'></a>

## StatisticalData Class

Represents the base class for statistical data, providing common properties such as name and reference\.

```csharp
public abstract class StatisticalData : DiGi.Core.Classes.SerializableObject, DiGi.GIS.Interfaces.IStatisticalData, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → StatisticalData

Derived  
↳ [StatisticalYearlyData&lt;T&gt;](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalYearlyData_T_ 'DiGi\.GIS\.Classes\.StatisticalYearlyData\<T\>')

Implements [IStatisticalData](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IStatisticalData 'DiGi\.GIS\.Interfaces\.IStatisticalData'), [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.GIS.Classes.StatisticalData.StatisticalData(DiGi.GIS.Classes.StatisticalData)'></a>

## StatisticalData\(StatisticalData\) Constructor

Initializes a new instance of the [StatisticalData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalData 'DiGi\.GIS\.Classes\.StatisticalData') class by copying an existing statistical data object\.

```csharp
public StatisticalData(DiGi.GIS.Classes.StatisticalData? statisticalData);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalData.StatisticalData(DiGi.GIS.Classes.StatisticalData).statisticalData'></a>

`statisticalData` [StatisticalData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalData 'DiGi\.GIS\.Classes\.StatisticalData')

The source statistical data object to copy from\.

<a name='DiGi.GIS.Classes.StatisticalData.StatisticalData(string,string)'></a>

## StatisticalData\(string, string\) Constructor

Initializes a new instance of the [StatisticalData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalData 'DiGi\.GIS\.Classes\.StatisticalData') class\.

```csharp
public StatisticalData(string? name, string? reference);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalData.StatisticalData(string,string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the statistical data\.

<a name='DiGi.GIS.Classes.StatisticalData.StatisticalData(string,string).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reference identifier for the statistical data\.

<a name='DiGi.GIS.Classes.StatisticalData.StatisticalData(System.Text.Json.Nodes.JsonObject)'></a>

## StatisticalData\(JsonObject\) Constructor

Initializes a new instance of the [StatisticalData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalData 'DiGi\.GIS\.Classes\.StatisticalData') class using a JSON object\.

```csharp
public StatisticalData(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalData.StatisticalData(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the data to initialize the instance\.
### Properties

<a name='DiGi.GIS.Classes.StatisticalData.Name'></a>

## StatisticalData\.Name Property

Gets the name of the statistical data\.

```csharp
public string? Name { get; }
```

Implements [Name](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IStatisticalData.Name 'DiGi\.GIS\.Interfaces\.IStatisticalData\.Name')

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.StatisticalData.Reference'></a>

## StatisticalData\.Reference Property

Gets the reference identifier of the statistical data\.

```csharp
public string? Reference { get; }
```

Implements [Reference](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IStatisticalData.Reference 'DiGi\.GIS\.Interfaces\.IStatisticalData\.Reference')

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.StatisticalDataCollection'></a>

## StatisticalDataCollection Class

Represents a collection of statistical data associated with a specific unit code and identifier\.

```csharp
public class StatisticalDataCollection : DiGi.Core.Classes.GuidObject, DiGi.GIS.Interfaces.IGISGuidObject2D, DiGi.GIS.Interfaces.IGISGuidObject, DiGi.GIS.Interfaces.IGISUniqueObject, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IUniqueObject, DiGi.Core.Interfaces.IGuidObject, DiGi.GIS.Interfaces.IGISUniqueObject2D
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.UniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueobject 'DiGi\.Core\.Classes\.UniqueObject') → [DiGi\.Core\.Classes\.GuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject 'DiGi\.Core\.Classes\.GuidObject') → StatisticalDataCollection

Implements [IGISGuidObject2D](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISGuidObject2D 'DiGi\.GIS\.Interfaces\.IGISGuidObject2D'), [IGISGuidObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISGuidObject 'DiGi\.GIS\.Interfaces\.IGISGuidObject'), [IGISUniqueObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISUniqueObject 'DiGi\.GIS\.Interfaces\.IGISUniqueObject'), [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IUniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iuniqueobject 'DiGi\.Core\.Interfaces\.IUniqueObject'), [DiGi\.Core\.Interfaces\.IGuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iguidobject 'DiGi\.Core\.Interfaces\.IGuidObject'), [IGISUniqueObject2D](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISUniqueObject2D 'DiGi\.GIS\.Interfaces\.IGISUniqueObject2D')
### Constructors

<a name='DiGi.GIS.Classes.StatisticalDataCollection.StatisticalDataCollection(DiGi.GIS.Classes.StatisticalDataCollection)'></a>

## StatisticalDataCollection\(StatisticalDataCollection\) Constructor

Initializes a new instance of the [StatisticalDataCollection](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalDataCollection 'DiGi\.GIS\.Classes\.StatisticalDataCollection') class by copying another collection\.

```csharp
public StatisticalDataCollection(DiGi.GIS.Classes.StatisticalDataCollection? statisticalDataCollection);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalDataCollection.StatisticalDataCollection(DiGi.GIS.Classes.StatisticalDataCollection).statisticalDataCollection'></a>

`statisticalDataCollection` [StatisticalDataCollection](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalDataCollection 'DiGi\.GIS\.Classes\.StatisticalDataCollection')

The source collection to copy from\.

<a name='DiGi.GIS.Classes.StatisticalDataCollection.StatisticalDataCollection(System.Guid,DiGi.GIS.Classes.UnitCode)'></a>

## StatisticalDataCollection\(Guid, UnitCode\) Constructor

Initializes a new instance of the [StatisticalDataCollection](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalDataCollection 'DiGi\.GIS\.Classes\.StatisticalDataCollection') class with a specified identifier and unit code\.

```csharp
public StatisticalDataCollection(System.Guid guid, DiGi.GIS.Classes.UnitCode? unitCode);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalDataCollection.StatisticalDataCollection(System.Guid,DiGi.GIS.Classes.UnitCode).guid'></a>

`guid` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The unique identifier for the collection\.

<a name='DiGi.GIS.Classes.StatisticalDataCollection.StatisticalDataCollection(System.Guid,DiGi.GIS.Classes.UnitCode).unitCode'></a>

`unitCode` [UnitCode](DiGi.GIS.Classes.md#DiGi.GIS.Classes.UnitCode 'DiGi\.GIS\.Classes\.UnitCode')

The unit code associated with this collection\.

<a name='DiGi.GIS.Classes.StatisticalDataCollection.StatisticalDataCollection(System.Guid,DiGi.GIS.Classes.UnitCode,System.Collections.Generic.IEnumerable_DiGi.GIS.Interfaces.IStatisticalData_)'></a>

## StatisticalDataCollection\(Guid, UnitCode, IEnumerable\<IStatisticalData\>\) Constructor

Initializes a new instance of the [StatisticalDataCollection](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalDataCollection 'DiGi\.GIS\.Classes\.StatisticalDataCollection') class with a specified identifier, unit code, and initial statistical data\.

```csharp
public StatisticalDataCollection(System.Guid guid, DiGi.GIS.Classes.UnitCode? unitCode, System.Collections.Generic.IEnumerable<DiGi.GIS.Interfaces.IStatisticalData>? statisticalDatas);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalDataCollection.StatisticalDataCollection(System.Guid,DiGi.GIS.Classes.UnitCode,System.Collections.Generic.IEnumerable_DiGi.GIS.Interfaces.IStatisticalData_).guid'></a>

`guid` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The unique identifier for the collection\.

<a name='DiGi.GIS.Classes.StatisticalDataCollection.StatisticalDataCollection(System.Guid,DiGi.GIS.Classes.UnitCode,System.Collections.Generic.IEnumerable_DiGi.GIS.Interfaces.IStatisticalData_).unitCode'></a>

`unitCode` [UnitCode](DiGi.GIS.Classes.md#DiGi.GIS.Classes.UnitCode 'DiGi\.GIS\.Classes\.UnitCode')

The unit code associated with this collection\.

<a name='DiGi.GIS.Classes.StatisticalDataCollection.StatisticalDataCollection(System.Guid,DiGi.GIS.Classes.UnitCode,System.Collections.Generic.IEnumerable_DiGi.GIS.Interfaces.IStatisticalData_).statisticalDatas'></a>

`statisticalDatas` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[IStatisticalData](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IStatisticalData 'DiGi\.GIS\.Interfaces\.IStatisticalData')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

An optional sequence of statistical data items to populate the collection\.

<a name='DiGi.GIS.Classes.StatisticalDataCollection.StatisticalDataCollection(System.Text.Json.Nodes.JsonObject)'></a>

## StatisticalDataCollection\(JsonObject\) Constructor

Initializes a new instance of the [StatisticalDataCollection](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalDataCollection 'DiGi\.GIS\.Classes\.StatisticalDataCollection') class from a JSON object\.

```csharp
public StatisticalDataCollection(System.Text.Json.Nodes.JsonObject jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalDataCollection.StatisticalDataCollection(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the collection data\.
### Properties

<a name='DiGi.GIS.Classes.StatisticalDataCollection.Code'></a>

## StatisticalDataCollection\.Code Property

Gets or sets the code associated with the unit code of this collection\.

```csharp
public string? Code { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.StatisticalDataCollection.Names'></a>

## StatisticalDataCollection\.Names Property

Gets the names of all statistical data items currently stored in the collection\.

```csharp
public System.Collections.Generic.IEnumerable<string> Names { get; }
```

#### Property Value
[System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

<a name='DiGi.GIS.Classes.StatisticalDataCollection.StatisticalDatas'></a>

## StatisticalDataCollection\.StatisticalDatas Property

Gets or sets the sequence of statistical data items contained in this collection\.

```csharp
public System.Collections.Generic.IEnumerable<DiGi.GIS.Interfaces.IStatisticalData>? StatisticalDatas { get; private set; }
```

#### Property Value
[System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[IStatisticalData](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IStatisticalData 'DiGi\.GIS\.Interfaces\.IStatisticalData')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

<a name='DiGi.GIS.Classes.StatisticalDataCollection.this[string]'></a>

## StatisticalDataCollection\.this\[string\] Property

Gets the statistical data item associated with the specified name\.

```csharp
public DiGi.GIS.Interfaces.IStatisticalData? this[string name] { get; }
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalDataCollection.this[string].name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the statistical data item to retrieve\.

#### Property Value
[IStatisticalData](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IStatisticalData 'DiGi\.GIS\.Interfaces\.IStatisticalData')

<a name='DiGi.GIS.Classes.StatisticalDataCollection.UnitCode'></a>

## StatisticalDataCollection\.UnitCode Property

Gets the unit code associated with this collection\.

```csharp
public DiGi.GIS.Classes.UnitCode? UnitCode { get; }
```

#### Property Value
[UnitCode](DiGi.GIS.Classes.md#DiGi.GIS.Classes.UnitCode 'DiGi\.GIS\.Classes\.UnitCode')
### Methods

<a name='DiGi.GIS.Classes.StatisticalDataCollection.Add(DiGi.GIS.Interfaces.IStatisticalData)'></a>

## StatisticalDataCollection\.Add\(IStatisticalData\) Method

Adds a statistical data item to the collection\.

```csharp
public bool Add(DiGi.GIS.Interfaces.IStatisticalData? statisticalData);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalDataCollection.Add(DiGi.GIS.Interfaces.IStatisticalData).statisticalData'></a>

`statisticalData` [IStatisticalData](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IStatisticalData 'DiGi\.GIS\.Interfaces\.IStatisticalData')

The statistical data item to add\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the item was successfully added; false if the item is null or has no name\.

<a name='DiGi.GIS.Classes.StatisticalDataCollection.Contains(string)'></a>

## StatisticalDataCollection\.Contains\(string\) Method

Determines whether the collection contains a statistical data item with the specified name\.

```csharp
public bool Contains(string name);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalDataCollection.Contains(string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the item to locate\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if an item with the specified name exists; otherwise, false\.

<a name='DiGi.GIS.Classes.StatisticalDataCollection.Find_TStatisticalData_(System.Func_TStatisticalData,bool_)'></a>

## StatisticalDataCollection\.Find\<TStatisticalData\>\(Func\<TStatisticalData,bool\>\) Method

Searches for a statistical data item of a specific type that satisfies the provided predicate\.

```csharp
public TStatisticalData? Find<TStatisticalData>(System.Func<TStatisticalData?,bool>? func)
    where TStatisticalData : DiGi.GIS.Interfaces.IStatisticalData;
```
#### Type parameters

<a name='DiGi.GIS.Classes.StatisticalDataCollection.Find_TStatisticalData_(System.Func_TStatisticalData,bool_).TStatisticalData'></a>

`TStatisticalData`

The type of statistical data to search for\.
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalDataCollection.Find_TStatisticalData_(System.Func_TStatisticalData,bool_).func'></a>

`func` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[TStatisticalData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalDataCollection.Find_TStatisticalData_(System.Func_TStatisticalData,bool_).TStatisticalData 'DiGi\.GIS\.Classes\.StatisticalDataCollection\.Find\<TStatisticalData\>\(System\.Func\<TStatisticalData,bool\>\)\.TStatisticalData')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

A predicate function used to test each element for a match\.

#### Returns
[TStatisticalData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalDataCollection.Find_TStatisticalData_(System.Func_TStatisticalData,bool_).TStatisticalData 'DiGi\.GIS\.Classes\.StatisticalDataCollection\.Find\<TStatisticalData\>\(System\.Func\<TStatisticalData,bool\>\)\.TStatisticalData')  
The first item that matches the criteria, or the default value if no match is found or the predicate is null\.

<a name='DiGi.GIS.Classes.StatisticalDataCollection.GetStatisticalData(string)'></a>

## StatisticalDataCollection\.GetStatisticalData\(string\) Method

Retrieves the statistical data item associated with the specified name\.

```csharp
public DiGi.GIS.Interfaces.IStatisticalData? GetStatisticalData(string? name);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalDataCollection.GetStatisticalData(string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the statistical data item to retrieve\.

#### Returns
[IStatisticalData](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IStatisticalData 'DiGi\.GIS\.Interfaces\.IStatisticalData')  
The matching [IStatisticalData](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IStatisticalData 'DiGi\.GIS\.Interfaces\.IStatisticalData') if found; otherwise, null\.

<a name='DiGi.GIS.Classes.StatisticalDataCollection.GetStatisticalDatas_UStatisticalData_()'></a>

## StatisticalDataCollection\.GetStatisticalDatas\<UStatisticalData\>\(\) Method

Retrieves all statistical data items in the collection that are of a specific type\.

```csharp
public System.Collections.Generic.IEnumerable<UStatisticalData> GetStatisticalDatas<UStatisticalData>()
    where UStatisticalData : DiGi.GIS.Interfaces.IStatisticalData;
```
#### Type parameters

<a name='DiGi.GIS.Classes.StatisticalDataCollection.GetStatisticalDatas_UStatisticalData_().UStatisticalData'></a>

`UStatisticalData`

The type of statistical data to filter by\.

#### Returns
[System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[UStatisticalData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalDataCollection.GetStatisticalDatas_UStatisticalData_().UStatisticalData 'DiGi\.GIS\.Classes\.StatisticalDataCollection\.GetStatisticalDatas\<UStatisticalData\>\(\)\.UStatisticalData')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')  
A sequence containing all items of the specified type\.

<a name='DiGi.GIS.Classes.StatisticalDataCollection.Remove(string)'></a>

## StatisticalDataCollection\.Remove\(string\) Method

Removes the statistical data item with the specified name from the collection\.

```csharp
public bool Remove(string? name);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalDataCollection.Remove(string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the item to remove\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the item was successfully removed; false if the name is null or the item does not exist\.

<a name='DiGi.GIS.Classes.StatisticalDataCollection.TryGetStatisticalData(string,DiGi.GIS.Interfaces.IStatisticalData)'></a>

## StatisticalDataCollection\.TryGetStatisticalData\(string, IStatisticalData\) Method

Attempts to retrieve a statistical data item by its name\.

```csharp
public bool TryGetStatisticalData(string? name, out DiGi.GIS.Interfaces.IStatisticalData? statisticalData);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalDataCollection.TryGetStatisticalData(string,DiGi.GIS.Interfaces.IStatisticalData).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the item to search for\.

<a name='DiGi.GIS.Classes.StatisticalDataCollection.TryGetStatisticalData(string,DiGi.GIS.Interfaces.IStatisticalData).statisticalData'></a>

`statisticalData` [IStatisticalData](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IStatisticalData 'DiGi\.GIS\.Interfaces\.IStatisticalData')

When this method returns, contains the found item if successful; otherwise, null\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the item was found; otherwise, false\.

<a name='DiGi.GIS.Classes.StatisticalDataCollectionFile'></a>

## StatisticalDataCollectionFile Class

Represents a file for storing and loading statistical data collections

```csharp
public class StatisticalDataCollectionFile : DiGi.Core.IO.File.Classes.StorageFile<DiGi.GIS.Classes.StatisticalDataCollection>, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.IO\.File\.Classes\.File](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.file.classes.file 'DiGi\.Core\.IO\.File\.Classes\.File') → [DiGi\.Core\.IO\.File\.Classes\.StorageFile&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.file.classes.storagefile-1 'DiGi\.Core\.IO\.File\.Classes\.StorageFile\`1')[StatisticalDataCollection](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalDataCollection 'DiGi\.GIS\.Classes\.StatisticalDataCollection')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.file.classes.storagefile-1 'DiGi\.Core\.IO\.File\.Classes\.StorageFile\`1') → StatisticalDataCollectionFile

Implements [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.GIS.Classes.StatisticalDataCollectionFile.StatisticalDataCollectionFile(DiGi.GIS.Classes.StatisticalDataCollectionFile)'></a>

## StatisticalDataCollectionFile\(StatisticalDataCollectionFile\) Constructor

Initializes a new instance of the StatisticalDataCollectionFile class by copying another instance

```csharp
public StatisticalDataCollectionFile(DiGi.GIS.Classes.StatisticalDataCollectionFile? statisticalDataCollectionFile);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalDataCollectionFile.StatisticalDataCollectionFile(DiGi.GIS.Classes.StatisticalDataCollectionFile).statisticalDataCollectionFile'></a>

`statisticalDataCollectionFile` [StatisticalDataCollectionFile](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalDataCollectionFile 'DiGi\.GIS\.Classes\.StatisticalDataCollectionFile')

The source file instance to copy from\.

<a name='DiGi.GIS.Classes.StatisticalDataCollectionFile.StatisticalDataCollectionFile(string)'></a>

## StatisticalDataCollectionFile\(string\) Constructor

Initializes a new instance of the StatisticalDataCollectionFile class from the specified path

```csharp
public StatisticalDataCollectionFile(string? path);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalDataCollectionFile.StatisticalDataCollectionFile(string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file system path to the statistical data collection file\.

<a name='DiGi.GIS.Classes.StatisticalDataCollectionFile.StatisticalDataCollectionFile(System.Text.Json.Nodes.JsonObject)'></a>

## StatisticalDataCollectionFile\(JsonObject\) Constructor

Initializes a new instance of the StatisticalDataCollectionFile class from a JSON object

```csharp
public StatisticalDataCollectionFile(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalDataCollectionFile.StatisticalDataCollectionFile(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the data for the file\.
### Methods

<a name='DiGi.GIS.Classes.StatisticalDataCollectionFile.GetUniqueReference(DiGi.GIS.Classes.StatisticalDataCollection)'></a>

## StatisticalDataCollectionFile\.GetUniqueReference\(StatisticalDataCollection\) Method

Gets the unique reference for the given statistical data collection

```csharp
public override DiGi.Core.Classes.UniqueReference? GetUniqueReference(DiGi.GIS.Classes.StatisticalDataCollection? statisticalDataCollection);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalDataCollectionFile.GetUniqueReference(DiGi.GIS.Classes.StatisticalDataCollection).statisticalDataCollection'></a>

`statisticalDataCollection` [StatisticalDataCollection](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalDataCollection 'DiGi\.GIS\.Classes\.StatisticalDataCollection')

The statistical data collection to retrieve the unique reference for\.

#### Returns
[DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference')  
The unique reference associated with the statistical data collection, or null if the provided collection is null\.

<a name='DiGi.GIS.Classes.StatisticalDataCollectionFile.GetUniqueReference(string)'></a>

## StatisticalDataCollectionFile\.GetUniqueReference\(string\) Method

Gets the unique reference for the given reference string

```csharp
public static DiGi.Core.Classes.UniqueReference? GetUniqueReference(string? reference);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalDataCollectionFile.GetUniqueReference(string).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reference string used to create the unique reference\.

#### Returns
[DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference')  
A new UniqueReference instance based on the provided string, or null if the reference is null\.

<a name='DiGi.GIS.Classes.StatisticalUnit'></a>

## StatisticalUnit Class

Represents a statistical unit within the GIS system, providing hierarchical organization and identification via unit codes\.

```csharp
public class StatisticalUnit : DiGi.Core.Classes.GuidObject, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.UniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueobject 'DiGi\.Core\.Classes\.UniqueObject') → [DiGi\.Core\.Classes\.GuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject 'DiGi\.Core\.Classes\.GuidObject') → StatisticalUnit

Implements [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.GIS.Classes.StatisticalUnit.StatisticalUnit(DiGi.GIS.Classes.StatisticalUnit)'></a>

## StatisticalUnit\(StatisticalUnit\) Constructor

Initializes a new instance of the [StatisticalUnit](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalUnit 'DiGi\.GIS\.Classes\.StatisticalUnit') class by copying another statistical unit\.

```csharp
public StatisticalUnit(DiGi.GIS.Classes.StatisticalUnit? statisticalUnit);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalUnit.StatisticalUnit(DiGi.GIS.Classes.StatisticalUnit).statisticalUnit'></a>

`statisticalUnit` [StatisticalUnit](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalUnit 'DiGi\.GIS\.Classes\.StatisticalUnit')

The source statistical unit to copy from\.

<a name='DiGi.GIS.Classes.StatisticalUnit.StatisticalUnit(System.Guid,DiGi.GIS.Classes.UnitCode,string,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.StatisticalUnit_)'></a>

## StatisticalUnit\(Guid, UnitCode, string, IEnumerable\<StatisticalUnit\>\) Constructor

Initializes a new instance of the [StatisticalUnit](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalUnit 'DiGi\.GIS\.Classes\.StatisticalUnit') class\.

```csharp
public StatisticalUnit(System.Guid guid, DiGi.GIS.Classes.UnitCode? unitCode, string? name, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.StatisticalUnit>? statisticalUnits);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalUnit.StatisticalUnit(System.Guid,DiGi.GIS.Classes.UnitCode,string,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.StatisticalUnit_).guid'></a>

`guid` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The unique identifier for the statistical unit\.

<a name='DiGi.GIS.Classes.StatisticalUnit.StatisticalUnit(System.Guid,DiGi.GIS.Classes.UnitCode,string,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.StatisticalUnit_).unitCode'></a>

`unitCode` [UnitCode](DiGi.GIS.Classes.md#DiGi.GIS.Classes.UnitCode 'DiGi\.GIS\.Classes\.UnitCode')

The code associated with the statistical unit\.

<a name='DiGi.GIS.Classes.StatisticalUnit.StatisticalUnit(System.Guid,DiGi.GIS.Classes.UnitCode,string,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.StatisticalUnit_).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The descriptive name of the statistical unit\.

<a name='DiGi.GIS.Classes.StatisticalUnit.StatisticalUnit(System.Guid,DiGi.GIS.Classes.UnitCode,string,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.StatisticalUnit_).statisticalUnits'></a>

`statisticalUnits` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[StatisticalUnit](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalUnit 'DiGi\.GIS\.Classes\.StatisticalUnit')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

A collection of child statistical units\.

<a name='DiGi.GIS.Classes.StatisticalUnit.StatisticalUnit(System.Text.Json.Nodes.JsonObject)'></a>

## StatisticalUnit\(JsonObject\) Constructor

Initializes a new instance of the [StatisticalUnit](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalUnit 'DiGi\.GIS\.Classes\.StatisticalUnit') class from a JSON object\.

```csharp
public StatisticalUnit(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalUnit.StatisticalUnit(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the statistical unit data\.
### Properties

<a name='DiGi.GIS.Classes.StatisticalUnit.Code'></a>

## StatisticalUnit\.Code Property

Gets or sets the code of the statistical unit\.

```csharp
public string? Code { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.StatisticalUnit.Name'></a>

## StatisticalUnit\.Name Property

Gets the name of the statistical unit\.

```csharp
public string? Name { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.StatisticalUnit.StatisticalUnits'></a>

## StatisticalUnit\.StatisticalUnits Property

Gets the collection of child statistical units associated with this unit\.

```csharp
public System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.StatisticalUnit>? StatisticalUnits { get; private set; }
```

#### Property Value
[System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[StatisticalUnit](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalUnit 'DiGi\.GIS\.Classes\.StatisticalUnit')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

<a name='DiGi.GIS.Classes.StatisticalUnit.UnitCode'></a>

## StatisticalUnit\.UnitCode Property

Gets the unit code associated with this statistical unit\.

```csharp
public DiGi.GIS.Classes.UnitCode? UnitCode { get; }
```

#### Property Value
[UnitCode](DiGi.GIS.Classes.md#DiGi.GIS.Classes.UnitCode 'DiGi\.GIS\.Classes\.UnitCode')
### Methods

<a name='DiGi.GIS.Classes.StatisticalUnit.Find(DiGi.GIS.Classes.UnitCode,bool)'></a>

## StatisticalUnit\.Find\(UnitCode, bool\) Method

Searches for a statistical unit that matches the specified unit code\.

```csharp
public DiGi.GIS.Classes.StatisticalUnit? Find(DiGi.GIS.Classes.UnitCode? unitCode, bool includeNested);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalUnit.Find(DiGi.GIS.Classes.UnitCode,bool).unitCode'></a>

`unitCode` [UnitCode](DiGi.GIS.Classes.md#DiGi.GIS.Classes.UnitCode 'DiGi\.GIS\.Classes\.UnitCode')

The unit code to search for\.

<a name='DiGi.GIS.Classes.StatisticalUnit.Find(DiGi.GIS.Classes.UnitCode,bool).includeNested'></a>

`includeNested` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

If set to `true`, searches recursively through child units\.

#### Returns
[StatisticalUnit](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalUnit 'DiGi\.GIS\.Classes\.StatisticalUnit')  
The matching [StatisticalUnit](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalUnit 'DiGi\.GIS\.Classes\.StatisticalUnit') if found; otherwise, null\.

<a name='DiGi.GIS.Classes.StatisticalUnit.GetStatisticalUnits(bool,System.Func_DiGi.GIS.Classes.StatisticalUnit,bool_)'></a>

## StatisticalUnit\.GetStatisticalUnits\(bool, Func\<StatisticalUnit,bool\>\) Method

Retrieves a collection of statistical units, optionally including nested children and filtered by a predicate\.

```csharp
public System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.StatisticalUnit>? GetStatisticalUnits(bool includeNested, System.Func<DiGi.GIS.Classes.StatisticalUnit?,bool>? func=null);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalUnit.GetStatisticalUnits(bool,System.Func_DiGi.GIS.Classes.StatisticalUnit,bool_).includeNested'></a>

`includeNested` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

If set to `true`, recursively includes all child statistical units\.

<a name='DiGi.GIS.Classes.StatisticalUnit.GetStatisticalUnits(bool,System.Func_DiGi.GIS.Classes.StatisticalUnit,bool_).func'></a>

`func` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[StatisticalUnit](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalUnit 'DiGi\.GIS\.Classes\.StatisticalUnit')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

An optional filter function to determine which units should be included in the result\.

#### Returns
[System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[StatisticalUnit](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalUnit 'DiGi\.GIS\.Classes\.StatisticalUnit')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')  
A collection of matching [StatisticalUnit](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalUnit 'DiGi\.GIS\.Classes\.StatisticalUnit') objects, or null if no dictionary exists\.

<a name='DiGi.GIS.Classes.StatisticalUnit.GetStatisticalUnitType()'></a>

## StatisticalUnit\.GetStatisticalUnitType\(\) Method

Gets the statistical unit type based on the current unit code\.

```csharp
public System.Nullable<DiGi.GIS.Enums.StatisticalUnitType> GetStatisticalUnitType();
```

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[StatisticalUnitType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.StatisticalUnitType 'DiGi\.GIS\.Enums\.StatisticalUnitType')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The [StatisticalUnitType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.StatisticalUnitType 'DiGi\.GIS\.Enums\.StatisticalUnitType') of this unit, or null if the unit code is not defined\.

<a name='DiGi.GIS.Classes.StatisticalUnit.ToString()'></a>

## StatisticalUnit\.ToString\(\) Method

Returns a string representation of the statistical unit, combining its code and name\.

```csharp
public override string? ToString();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
A formatted string containing the unit's code and name\.

<a name='DiGi.GIS.Classes.StatisticalUnitFile'></a>

## StatisticalUnitFile Class

Represents a file containing statistical unit data\.

```csharp
public class StatisticalUnitFile : DiGi.Core.IO.File.Classes.ValueFile<DiGi.GIS.Classes.StatisticalUnit>, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.IO\.File\.Classes\.File](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.file.classes.file 'DiGi\.Core\.IO\.File\.Classes\.File') → [DiGi\.Core\.IO\.File\.Classes\.ValueFile&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.file.classes.valuefile-1 'DiGi\.Core\.IO\.File\.Classes\.ValueFile\`1')[StatisticalUnit](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalUnit 'DiGi\.GIS\.Classes\.StatisticalUnit')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.file.classes.valuefile-1 'DiGi\.Core\.IO\.File\.Classes\.ValueFile\`1') → StatisticalUnitFile

Implements [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.GIS.Classes.StatisticalUnitFile.StatisticalUnitFile(DiGi.GIS.Classes.StatisticalUnitFile)'></a>

## StatisticalUnitFile\(StatisticalUnitFile\) Constructor

Initializes a new instance of the [StatisticalUnitFile](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalUnitFile 'DiGi\.GIS\.Classes\.StatisticalUnitFile') class based on an existing instance\.

```csharp
public StatisticalUnitFile(DiGi.GIS.Classes.StatisticalUnitFile? statisticalUnitFile);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalUnitFile.StatisticalUnitFile(DiGi.GIS.Classes.StatisticalUnitFile).statisticalUnitFile'></a>

`statisticalUnitFile` [StatisticalUnitFile](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalUnitFile 'DiGi\.GIS\.Classes\.StatisticalUnitFile')

The source StatisticalUnitFile instance to copy from\.

<a name='DiGi.GIS.Classes.StatisticalUnitFile.StatisticalUnitFile(string)'></a>

## StatisticalUnitFile\(string\) Constructor

Initializes a new instance of the [StatisticalUnitFile](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalUnitFile 'DiGi\.GIS\.Classes\.StatisticalUnitFile') class from the specified path\.

```csharp
public StatisticalUnitFile(string? path);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalUnitFile.StatisticalUnitFile(string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file system path to the statistical unit file\.

<a name='DiGi.GIS.Classes.StatisticalUnitFile.StatisticalUnitFile(System.Text.Json.Nodes.JsonObject)'></a>

## StatisticalUnitFile\(JsonObject\) Constructor

Initializes a new instance of the [StatisticalUnitFile](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalUnitFile 'DiGi\.GIS\.Classes\.StatisticalUnitFile') class using a JSON object\.

```csharp
public StatisticalUnitFile(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalUnitFile.StatisticalUnitFile(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the file data\.

<a name='DiGi.GIS.Classes.StatisticalYearlyData_T_'></a>

## StatisticalYearlyData\<T\> Class

Provides a base class for statistical data organized by year

```csharp
public abstract class StatisticalYearlyData<T> : DiGi.GIS.Classes.StatisticalData, DiGi.GIS.Interfaces.IStatisticalYearlyData<T>, DiGi.GIS.Interfaces.IStatisticalYearlyData, DiGi.GIS.Interfaces.IStatisticalData, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```
#### Type parameters

<a name='DiGi.GIS.Classes.StatisticalYearlyData_T_.T'></a>

`T`

The type of the value associated with each year\.

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [StatisticalData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalData 'DiGi\.GIS\.Classes\.StatisticalData') → StatisticalYearlyData\<T\>

Derived  
↳ [StatisticalYearlyDoubleData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalYearlyDoubleData 'DiGi\.GIS\.Classes\.StatisticalYearlyDoubleData')

Implements [DiGi\.GIS\.Interfaces\.IStatisticalYearlyData&lt;](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IStatisticalYearlyData_T_ 'DiGi\.GIS\.Interfaces\.IStatisticalYearlyData\<T\>')[T](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalYearlyData_T_.T 'DiGi\.GIS\.Classes\.StatisticalYearlyData\<T\>\.T')[&gt;](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IStatisticalYearlyData_T_ 'DiGi\.GIS\.Interfaces\.IStatisticalYearlyData\<T\>'), [IStatisticalYearlyData](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IStatisticalYearlyData 'DiGi\.GIS\.Interfaces\.IStatisticalYearlyData'), [IStatisticalData](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IStatisticalData 'DiGi\.GIS\.Interfaces\.IStatisticalData'), [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.GIS.Classes.StatisticalYearlyData_T_.StatisticalYearlyData(DiGi.GIS.Classes.StatisticalYearlyData_T_)'></a>

## StatisticalYearlyData\(StatisticalYearlyData\<T\>\) Constructor

Initializes a new instance of the StatisticalYearlyData class by copying another instance

```csharp
public StatisticalYearlyData(DiGi.GIS.Classes.StatisticalYearlyData<T>? statisticalYearlyData);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalYearlyData_T_.StatisticalYearlyData(DiGi.GIS.Classes.StatisticalYearlyData_T_).statisticalYearlyData'></a>

`statisticalYearlyData` [DiGi\.GIS\.Classes\.StatisticalYearlyData&lt;](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalYearlyData_T_ 'DiGi\.GIS\.Classes\.StatisticalYearlyData\<T\>')[T](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalYearlyData_T_.T 'DiGi\.GIS\.Classes\.StatisticalYearlyData\<T\>\.T')[&gt;](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalYearlyData_T_ 'DiGi\.GIS\.Classes\.StatisticalYearlyData\<T\>')

The source instance to copy from\.

<a name='DiGi.GIS.Classes.StatisticalYearlyData_T_.StatisticalYearlyData(string,string)'></a>

## StatisticalYearlyData\(string, string\) Constructor

Initializes a new instance of the StatisticalYearlyData class with the specified name and reference

```csharp
public StatisticalYearlyData(string? name, string? reference);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalYearlyData_T_.StatisticalYearlyData(string,string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the statistical data\.

<a name='DiGi.GIS.Classes.StatisticalYearlyData_T_.StatisticalYearlyData(string,string).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reference identifier for the statistical data\.

<a name='DiGi.GIS.Classes.StatisticalYearlyData_T_.StatisticalYearlyData(string,string,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_short,T__)'></a>

## StatisticalYearlyData\(string, string, IEnumerable\<KeyValuePair\<short,T\>\>\) Constructor

Initializes a new instance of the StatisticalYearlyData class with the specified name, reference, and values

```csharp
public StatisticalYearlyData(string? name, string? reference, System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<short,T>>? values);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalYearlyData_T_.StatisticalYearlyData(string,string,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_short,T__).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the statistical data\.

<a name='DiGi.GIS.Classes.StatisticalYearlyData_T_.StatisticalYearlyData(string,string,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_short,T__).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reference identifier for the statistical data\.

<a name='DiGi.GIS.Classes.StatisticalYearlyData_T_.StatisticalYearlyData(string,string,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_short,T__).values'></a>

`values` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Collections\.Generic\.KeyValuePair&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2 'System\.Collections\.Generic\.KeyValuePair\`2')[System\.Int16](https://learn.microsoft.com/en-us/dotnet/api/system.int16 'System\.Int16')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2 'System\.Collections\.Generic\.KeyValuePair\`2')[T](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalYearlyData_T_.T 'DiGi\.GIS\.Classes\.StatisticalYearlyData\<T\>\.T')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2 'System\.Collections\.Generic\.KeyValuePair\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

A collection of key\-value pairs where the key is the year and the value is the data for that year\.

<a name='DiGi.GIS.Classes.StatisticalYearlyData_T_.StatisticalYearlyData(System.Text.Json.Nodes.JsonObject)'></a>

## StatisticalYearlyData\(JsonObject\) Constructor

Initializes a new instance of the StatisticalYearlyData class from a JSON object

```csharp
public StatisticalYearlyData(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalYearlyData_T_.StatisticalYearlyData(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the statistical yearly data\.
### Properties

<a name='DiGi.GIS.Classes.StatisticalYearlyData_T_.this[short]'></a>

## StatisticalYearlyData\<T\>\.this\[short\] Property

Gets or sets the value for the specified year

```csharp
public T? this[short year] { get; set; }
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalYearlyData_T_.this[short].year'></a>

`year` [System\.Int16](https://learn.microsoft.com/en-us/dotnet/api/system.int16 'System\.Int16')

The year for which to get or set the value\.

Implements [this\[short\]](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IStatisticalYearlyData_T_.this[short] 'DiGi\.GIS\.Interfaces\.IStatisticalYearlyData\<T\>\.this\[short\]')

#### Property Value
[T](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalYearlyData_T_.T 'DiGi\.GIS\.Classes\.StatisticalYearlyData\<T\>\.T')

<a name='DiGi.GIS.Classes.StatisticalYearlyData_T_.Years'></a>

## StatisticalYearlyData\<T\>\.Years Property

Gets all years available in the data

```csharp
public System.Collections.Generic.IEnumerable<short> Years { get; }
```

Implements [Years](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IStatisticalYearlyData.Years 'DiGi\.GIS\.Interfaces\.IStatisticalYearlyData\.Years')

#### Property Value
[System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int16](https://learn.microsoft.com/en-us/dotnet/api/system.int16 'System\.Int16')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')
### Methods

<a name='DiGi.GIS.Classes.StatisticalYearlyData_T_.Clear()'></a>

## StatisticalYearlyData\<T\>\.Clear\(\) Method

Clears all year values

```csharp
public void Clear();
```

<a name='DiGi.GIS.Classes.StatisticalYearlyData_T_.Remove(short)'></a>

## StatisticalYearlyData\<T\>\.Remove\(short\) Method

Removes the value for the specified year

```csharp
public bool Remove(short year);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalYearlyData_T_.Remove(short).year'></a>

`year` [System\.Int16](https://learn.microsoft.com/en-us/dotnet/api/system.int16 'System\.Int16')

The year whose value should be removed\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the value for the specified year was successfully removed; otherwise, false\.

<a name='DiGi.GIS.Classes.StatisticalYearlyData_T_.TryGetValue(short,T)'></a>

## StatisticalYearlyData\<T\>\.TryGetValue\(short, T\) Method

Tries to get the value for the specified year

```csharp
public bool TryGetValue(short year, out T value);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalYearlyData_T_.TryGetValue(short,T).year'></a>

`year` [System\.Int16](https://learn.microsoft.com/en-us/dotnet/api/system.int16 'System\.Int16')

The year to look for\.

<a name='DiGi.GIS.Classes.StatisticalYearlyData_T_.TryGetValue(short,T).value'></a>

`value` [T](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalYearlyData_T_.T 'DiGi\.GIS\.Classes\.StatisticalYearlyData\<T\>\.T')

When this method returns, contains the value associated with the specified year if found; otherwise, the default value of [T](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalYearlyData_T_.T 'DiGi\.GIS\.Classes\.StatisticalYearlyData\<T\>\.T')\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the specified year was found in the data; otherwise, false\.

<a name='DiGi.GIS.Classes.StatisticalYearlyDoubleData'></a>

## StatisticalYearlyDoubleData Class

Represents statistical yearly data with double values\.

```csharp
public class StatisticalYearlyDoubleData : DiGi.GIS.Classes.StatisticalYearlyData<double>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [StatisticalData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalData 'DiGi\.GIS\.Classes\.StatisticalData') → [DiGi\.GIS\.Classes\.StatisticalYearlyData&lt;](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalYearlyData_T_ 'DiGi\.GIS\.Classes\.StatisticalYearlyData\<T\>')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalYearlyData_T_ 'DiGi\.GIS\.Classes\.StatisticalYearlyData\<T\>') → StatisticalYearlyDoubleData
### Constructors

<a name='DiGi.GIS.Classes.StatisticalYearlyDoubleData.StatisticalYearlyDoubleData(DiGi.GIS.Classes.StatisticalYearlyDoubleData)'></a>

## StatisticalYearlyDoubleData\(StatisticalYearlyDoubleData\) Constructor

Initializes a new instance of the [StatisticalYearlyDoubleData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalYearlyDoubleData 'DiGi\.GIS\.Classes\.StatisticalYearlyDoubleData') class by copying another instance\.

```csharp
public StatisticalYearlyDoubleData(DiGi.GIS.Classes.StatisticalYearlyDoubleData? statisticalYearlyDoubleData);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalYearlyDoubleData.StatisticalYearlyDoubleData(DiGi.GIS.Classes.StatisticalYearlyDoubleData).statisticalYearlyDoubleData'></a>

`statisticalYearlyDoubleData` [StatisticalYearlyDoubleData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalYearlyDoubleData 'DiGi\.GIS\.Classes\.StatisticalYearlyDoubleData')

The source instance to copy from\.

<a name='DiGi.GIS.Classes.StatisticalYearlyDoubleData.StatisticalYearlyDoubleData(string,string)'></a>

## StatisticalYearlyDoubleData\(string, string\) Constructor

Initializes a new instance of the [StatisticalYearlyDoubleData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalYearlyDoubleData 'DiGi\.GIS\.Classes\.StatisticalYearlyDoubleData') class with the specified name and reference\.

```csharp
public StatisticalYearlyDoubleData(string? name, string? reference);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalYearlyDoubleData.StatisticalYearlyDoubleData(string,string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the statistical data\.

<a name='DiGi.GIS.Classes.StatisticalYearlyDoubleData.StatisticalYearlyDoubleData(string,string).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reference identifier for the statistical data\.

<a name='DiGi.GIS.Classes.StatisticalYearlyDoubleData.StatisticalYearlyDoubleData(string,string,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_short,double__)'></a>

## StatisticalYearlyDoubleData\(string, string, IEnumerable\<KeyValuePair\<short,double\>\>\) Constructor

Initializes a new instance of the [StatisticalYearlyDoubleData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalYearlyDoubleData 'DiGi\.GIS\.Classes\.StatisticalYearlyDoubleData') class with the specified name, reference, and values\.

```csharp
public StatisticalYearlyDoubleData(string? name, string? reference, System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<short,double>>? values);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalYearlyDoubleData.StatisticalYearlyDoubleData(string,string,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_short,double__).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the statistical data\.

<a name='DiGi.GIS.Classes.StatisticalYearlyDoubleData.StatisticalYearlyDoubleData(string,string,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_short,double__).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reference identifier for the statistical data\.

<a name='DiGi.GIS.Classes.StatisticalYearlyDoubleData.StatisticalYearlyDoubleData(string,string,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_short,double__).values'></a>

`values` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Collections\.Generic\.KeyValuePair&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2 'System\.Collections\.Generic\.KeyValuePair\`2')[System\.Int16](https://learn.microsoft.com/en-us/dotnet/api/system.int16 'System\.Int16')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2 'System\.Collections\.Generic\.KeyValuePair\`2')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2 'System\.Collections\.Generic\.KeyValuePair\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

A collection of key\-value pairs where the key is the year and the value is the double precision data point\.

<a name='DiGi.GIS.Classes.StatisticalYearlyDoubleData.StatisticalYearlyDoubleData(System.Text.Json.Nodes.JsonObject)'></a>

## StatisticalYearlyDoubleData\(JsonObject\) Constructor

Initializes a new instance of the [StatisticalYearlyDoubleData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.StatisticalYearlyDoubleData 'DiGi\.GIS\.Classes\.StatisticalYearlyDoubleData') class from a JSON object\.

```csharp
public StatisticalYearlyDoubleData(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.StatisticalYearlyDoubleData.StatisticalYearlyDoubleData(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the data for initialization\.

<a name='DiGi.GIS.Classes.SurfaceSolarRadiation'></a>

## SurfaceSolarRadiation Class

Represents the stored solar radiation of one receiving surface \(an external wall or roof\) of a building: its summary values over the weather period and its weather\-independent hourly shading factors\.

```csharp
public class SurfaceSolarRadiation : DiGi.Core.Classes.SerializableObject, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → SurfaceSolarRadiation

Implements [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.GIS.Classes.SurfaceSolarRadiation.SurfaceSolarRadiation(DiGi.GIS.Classes.SurfaceSolarRadiation)'></a>

## SurfaceSolarRadiation\(SurfaceSolarRadiation\) Constructor

Initializes a new instance of the [SurfaceSolarRadiation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.SurfaceSolarRadiation 'DiGi\.GIS\.Classes\.SurfaceSolarRadiation') class by copying an existing instance\.

```csharp
public SurfaceSolarRadiation(DiGi.GIS.Classes.SurfaceSolarRadiation? surfaceSolarRadiation);
```
#### Parameters

<a name='DiGi.GIS.Classes.SurfaceSolarRadiation.SurfaceSolarRadiation(DiGi.GIS.Classes.SurfaceSolarRadiation).surfaceSolarRadiation'></a>

`surfaceSolarRadiation` [SurfaceSolarRadiation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.SurfaceSolarRadiation 'DiGi\.GIS\.Classes\.SurfaceSolarRadiation')

The [SurfaceSolarRadiation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.SurfaceSolarRadiation 'DiGi\.GIS\.Classes\.SurfaceSolarRadiation') to copy\.

<a name='DiGi.GIS.Classes.SurfaceSolarRadiation.SurfaceSolarRadiation(string,double,DiGi.Geometry.Spatial.Classes.Vector3D,double,double,double,double,double,double,double,double,byte[])'></a>

## SurfaceSolarRadiation\(string, double, Vector3D, double, double, double, double, double, double, double, double, byte\[\]\) Constructor

Initializes a new instance of the [SurfaceSolarRadiation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.SurfaceSolarRadiation 'DiGi\.GIS\.Classes\.SurfaceSolarRadiation') class\.

The constructor assigns the values as given; quantizing solved shading factors into bytes is done by [ToSystem\_Bytes\(this IEnumerable&lt;double&gt;\)](DiGi.GIS.md#DiGi.GIS.Convert.ToSystem_Bytes(thisSystem.Collections.Generic.IEnumerable_double_) 'DiGi\.GIS\.Convert\.ToSystem\_Bytes\(this System\.Collections\.Generic\.IEnumerable\<double\>\)') before the call.

```csharp
public SurfaceSolarRadiation(string? reference, double area, DiGi.Geometry.Spatial.Classes.Vector3D? normal, double skyVisibility, double groundVisibility, double irradiation, double beam, double diffuse, double ground, double irradiationUnshaded, double energy, byte[]? shadingFactors);
```
#### Parameters

<a name='DiGi.GIS.Classes.SurfaceSolarRadiation.SurfaceSolarRadiation(string,double,DiGi.Geometry.Spatial.Classes.Vector3D,double,double,double,double,double,double,double,double,byte[]).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The `GuidReference` string of the building component the surface belongs to\.

<a name='DiGi.GIS.Classes.SurfaceSolarRadiation.SurfaceSolarRadiation(string,double,DiGi.Geometry.Spatial.Classes.Vector3D,double,double,double,double,double,double,double,double,byte[]).area'></a>

`area` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The area of the surface, in m²\.

<a name='DiGi.GIS.Classes.SurfaceSolarRadiation.SurfaceSolarRadiation(string,double,DiGi.Geometry.Spatial.Classes.Vector3D,double,double,double,double,double,double,double,double,byte[]).normal'></a>

`normal` [DiGi\.Geometry\.Spatial\.Classes\.Vector3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.vector3d 'DiGi\.Geometry\.Spatial\.Classes\.Vector3D')

The outward unit normal of the surface\. It is cloned\.

<a name='DiGi.GIS.Classes.SurfaceSolarRadiation.SurfaceSolarRadiation(string,double,DiGi.Geometry.Spatial.Classes.Vector3D,double,double,double,double,double,double,double,double,byte[]).skyVisibility'></a>

`skyVisibility` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The unblocked share of the isotropic sky view factor, 0\.\.1\.

<a name='DiGi.GIS.Classes.SurfaceSolarRadiation.SurfaceSolarRadiation(string,double,DiGi.Geometry.Spatial.Classes.Vector3D,double,double,double,double,double,double,double,double,byte[]).groundVisibility'></a>

`groundVisibility` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The unblocked share of the isotropic ground view factor, 0\.\.1\.

<a name='DiGi.GIS.Classes.SurfaceSolarRadiation.SurfaceSolarRadiation(string,double,DiGi.Geometry.Spatial.Classes.Vector3D,double,double,double,double,double,double,double,double,byte[]).irradiation'></a>

`irradiation` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The shaded irradiation over the weather period, in kWh/m² \(the sum of [beam](DiGi.GIS.Classes.md#DiGi.GIS.Classes.SurfaceSolarRadiation.SurfaceSolarRadiation(string,double,DiGi.Geometry.Spatial.Classes.Vector3D,double,double,double,double,double,double,double,double,byte[]).beam 'DiGi\.GIS\.Classes\.SurfaceSolarRadiation\.SurfaceSolarRadiation\(string, double, DiGi\.Geometry\.Spatial\.Classes\.Vector3D, double, double, double, double, double, double, double, double, byte\[\]\)\.beam'), [diffuse](DiGi.GIS.Classes.md#DiGi.GIS.Classes.SurfaceSolarRadiation.SurfaceSolarRadiation(string,double,DiGi.Geometry.Spatial.Classes.Vector3D,double,double,double,double,double,double,double,double,byte[]).diffuse 'DiGi\.GIS\.Classes\.SurfaceSolarRadiation\.SurfaceSolarRadiation\(string, double, DiGi\.Geometry\.Spatial\.Classes\.Vector3D, double, double, double, double, double, double, double, double, byte\[\]\)\.diffuse') and [ground](DiGi.GIS.Classes.md#DiGi.GIS.Classes.SurfaceSolarRadiation.SurfaceSolarRadiation(string,double,DiGi.Geometry.Spatial.Classes.Vector3D,double,double,double,double,double,double,double,double,byte[]).ground 'DiGi\.GIS\.Classes\.SurfaceSolarRadiation\.SurfaceSolarRadiation\(string, double, DiGi\.Geometry\.Spatial\.Classes\.Vector3D, double, double, double, double, double, double, double, double, byte\[\]\)\.ground')\)\.

<a name='DiGi.GIS.Classes.SurfaceSolarRadiation.SurfaceSolarRadiation(string,double,DiGi.Geometry.Spatial.Classes.Vector3D,double,double,double,double,double,double,double,double,byte[]).beam'></a>

`beam` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The beam irradiation over the weather period, in kWh/m² of the whole surface\.

<a name='DiGi.GIS.Classes.SurfaceSolarRadiation.SurfaceSolarRadiation(string,double,DiGi.Geometry.Spatial.Classes.Vector3D,double,double,double,double,double,double,double,double,byte[]).diffuse'></a>

`diffuse` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The sky diffuse irradiation over the weather period, in kWh/m²\.

<a name='DiGi.GIS.Classes.SurfaceSolarRadiation.SurfaceSolarRadiation(string,double,DiGi.Geometry.Spatial.Classes.Vector3D,double,double,double,double,double,double,double,double,byte[]).ground'></a>

`ground` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The ground\-reflected irradiation over the weather period, in kWh/m²\.

<a name='DiGi.GIS.Classes.SurfaceSolarRadiation.SurfaceSolarRadiation(string,double,DiGi.Geometry.Spatial.Classes.Vector3D,double,double,double,double,double,double,double,double,byte[]).irradiationUnshaded'></a>

`irradiationUnshaded` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The irradiation over the weather period under an open sky, in kWh/m²\.

<a name='DiGi.GIS.Classes.SurfaceSolarRadiation.SurfaceSolarRadiation(string,double,DiGi.Geometry.Spatial.Classes.Vector3D,double,double,double,double,double,double,double,double,byte[]).energy'></a>

`energy` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The energy received by the whole surface over the weather period, in kWh\.

<a name='DiGi.GIS.Classes.SurfaceSolarRadiation.SurfaceSolarRadiation(string,double,DiGi.Geometry.Spatial.Classes.Vector3D,double,double,double,double,double,double,double,double,byte[]).shadingFactors'></a>

`shadingFactors` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The quantized hourly shading factors, one byte per hour of the solar reference year, or null\. They are stored as base64\.

<a name='DiGi.GIS.Classes.SurfaceSolarRadiation.SurfaceSolarRadiation(System.Text.Json.Nodes.JsonObject)'></a>

## SurfaceSolarRadiation\(JsonObject\) Constructor

Initializes a new instance of the [SurfaceSolarRadiation](DiGi.GIS.Classes.md#DiGi.GIS.Classes.SurfaceSolarRadiation 'DiGi\.GIS\.Classes\.SurfaceSolarRadiation') class from a JSON object\.

```csharp
public SurfaceSolarRadiation(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.SurfaceSolarRadiation.SurfaceSolarRadiation(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the surface solar radiation data\.
### Properties

<a name='DiGi.GIS.Classes.SurfaceSolarRadiation.Area'></a>

## SurfaceSolarRadiation\.Area Property

Gets the area of the surface, in m²\.

```csharp
public double Area { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.Classes.SurfaceSolarRadiation.Beam'></a>

## SurfaceSolarRadiation\.Beam Property

Gets the beam irradiation over the weather period, in kWh/m² of the whole surface\.

```csharp
public double Beam { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.Classes.SurfaceSolarRadiation.Diffuse'></a>

## SurfaceSolarRadiation\.Diffuse Property

Gets the sky diffuse irradiation over the weather period, in kWh/m²\.

```csharp
public double Diffuse { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.Classes.SurfaceSolarRadiation.Energy'></a>

## SurfaceSolarRadiation\.Energy Property

Gets the energy received by the whole surface over the weather period, in kWh\.

```csharp
public double Energy { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.Classes.SurfaceSolarRadiation.Ground'></a>

## SurfaceSolarRadiation\.Ground Property

Gets the ground\-reflected irradiation over the weather period, in kWh/m²\.

```csharp
public double Ground { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.Classes.SurfaceSolarRadiation.GroundVisibility'></a>

## SurfaceSolarRadiation\.GroundVisibility Property

Gets the unblocked share of the isotropic ground view factor, 0\.\.1\.

```csharp
public double GroundVisibility { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.Classes.SurfaceSolarRadiation.Irradiation'></a>

## SurfaceSolarRadiation\.Irradiation Property

Gets the shaded irradiation over the weather period, in kWh/m² \(the sum of [Beam](DiGi.GIS.Classes.md#DiGi.GIS.Classes.SurfaceSolarRadiation.Beam 'DiGi\.GIS\.Classes\.SurfaceSolarRadiation\.Beam'), [Diffuse](DiGi.GIS.Classes.md#DiGi.GIS.Classes.SurfaceSolarRadiation.Diffuse 'DiGi\.GIS\.Classes\.SurfaceSolarRadiation\.Diffuse') and [Ground](DiGi.GIS.Classes.md#DiGi.GIS.Classes.SurfaceSolarRadiation.Ground 'DiGi\.GIS\.Classes\.SurfaceSolarRadiation\.Ground')\)\.

```csharp
public double Irradiation { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.Classes.SurfaceSolarRadiation.IrradiationUnshaded'></a>

## SurfaceSolarRadiation\.IrradiationUnshaded Property

Gets the irradiation over the weather period under an open sky, in kWh/m²\.

```csharp
public double IrradiationUnshaded { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.Classes.SurfaceSolarRadiation.Normal'></a>

## SurfaceSolarRadiation\.Normal Property

Gets a copy of the outward unit normal of the surface, or null\.

```csharp
public DiGi.Geometry.Spatial.Classes.Vector3D? Normal { get; }
```

#### Property Value
[DiGi\.Geometry\.Spatial\.Classes\.Vector3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.vector3d 'DiGi\.Geometry\.Spatial\.Classes\.Vector3D')

<a name='DiGi.GIS.Classes.SurfaceSolarRadiation.Reference'></a>

## SurfaceSolarRadiation\.Reference Property

Gets the `GuidReference` string of the building component the surface belongs to\.

```csharp
public string? Reference { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.SurfaceSolarRadiation.ShadingFactors'></a>

## SurfaceSolarRadiation\.ShadingFactors Property

Gets a new array of the quantized hourly shading factors, or null when none are stored\.

One byte per hour of the solar reference year (8 760 values, index = hour of the year, sampled at mid-hour), each `round(clamp(f, 0, 1) · 255)`; 0 where the sun is down. The factors depend on the sun position only, so they are valid for any weather source. Decode with [ToSystem\_Doubles\(this byte\[\]\)](DiGi.GIS.md#DiGi.GIS.Convert.ToSystem_Doubles(thisbyte[]) 'DiGi\.GIS\.Convert\.ToSystem\_Doubles\(this byte\[\]\)').

```csharp
public byte[]? ShadingFactors { get; }
```

#### Property Value
[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

<a name='DiGi.GIS.Classes.SurfaceSolarRadiation.SkyVisibility'></a>

## SurfaceSolarRadiation\.SkyVisibility Property

Gets the unblocked share of the isotropic sky view factor, 0\.\.1\.

```csharp
public double SkyVisibility { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.Classes.TableConversionOptions'></a>

## TableConversionOptions Class

Provides options for table conversion processes\.

```csharp
public abstract class TableConversionOptions : DiGi.Core.Classes.SerializableOptions
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableOptions](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableoptions 'DiGi\.Core\.Classes\.SerializableOptions') → TableConversionOptions

Derived  
↳ [ComparisonTableConversionOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.ComparisonTableConversionOptions 'DiGi\.GIS\.Classes\.ComparisonTableConversionOptions')  
↳ [PredictionTableConversionOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.PredictionTableConversionOptions 'DiGi\.GIS\.Classes\.PredictionTableConversionOptions')
### Constructors

<a name='DiGi.GIS.Classes.TableConversionOptions.TableConversionOptions()'></a>

## TableConversionOptions\(\) Constructor

Initializes a new instance of the [TableConversionOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.TableConversionOptions 'DiGi\.GIS\.Classes\.TableConversionOptions') class\.

```csharp
public TableConversionOptions();
```

<a name='DiGi.GIS.Classes.TableConversionOptions.TableConversionOptions(DiGi.GIS.Classes.TableConversionOptions)'></a>

## TableConversionOptions\(TableConversionOptions\) Constructor

Initializes a new instance of the [TableConversionOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.TableConversionOptions 'DiGi\.GIS\.Classes\.TableConversionOptions') class by copying values from an existing options object\.

```csharp
public TableConversionOptions(DiGi.GIS.Classes.TableConversionOptions? tableConversionOptions);
```
#### Parameters

<a name='DiGi.GIS.Classes.TableConversionOptions.TableConversionOptions(DiGi.GIS.Classes.TableConversionOptions).tableConversionOptions'></a>

`tableConversionOptions` [TableConversionOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.TableConversionOptions 'DiGi\.GIS\.Classes\.TableConversionOptions')

The source options object to copy from\.

<a name='DiGi.GIS.Classes.TableConversionOptions.TableConversionOptions(System.Text.Json.Nodes.JsonObject)'></a>

## TableConversionOptions\(JsonObject\) Constructor

Initializes a new instance of the [TableConversionOptions](DiGi.GIS.Classes.md#DiGi.GIS.Classes.TableConversionOptions 'DiGi\.GIS\.Classes\.TableConversionOptions') class using data from a JSON object\.

```csharp
public TableConversionOptions(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.TableConversionOptions.TableConversionOptions(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the configuration settings\.
### Properties

<a name='DiGi.GIS.Classes.TableConversionOptions.IncludeModel'></a>

## TableConversionOptions\.IncludeModel Property

Gets or sets a value indicating whether the model should be included in the conversion\.

```csharp
public bool IncludeModel { get; set; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.GIS.Classes.TableConversionOptions.IncludeStatistical'></a>

## TableConversionOptions\.IncludeStatistical Property

Gets or sets a value indicating whether statistical data should be included in the conversion\.

```csharp
public bool IncludeStatistical { get; set; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.GIS.Classes.TableConversionOptions.IncludeYearBuilt'></a>

## TableConversionOptions\.IncludeYearBuilt Property

Gets or sets a value indicating whether year built data should be included in the conversion\.

```csharp
public bool IncludeYearBuilt { get; set; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.GIS.Classes.TableConversionOptions.StatisticalDirectory'></a>

## TableConversionOptions\.StatisticalDirectory Property

Gets or sets the directory path used for statistical data retrieval\.

```csharp
public string? StatisticalDirectory { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.TableConversionOptions.YearBuiltOnly'></a>

## TableConversionOptions\.YearBuiltOnly Property

Gets or sets a value indicating whether only year built data should be processed\.

```csharp
public bool YearBuiltOnly { get; set; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.GIS.Classes.TableConversionOptions.Years'></a>

## TableConversionOptions\.Years Property

Gets or sets the range of years to be considered during the conversion process\.

```csharp
public DiGi.Core.Classes.Range<int> Years { get; set; }
```

#### Property Value
[DiGi\.Core\.Classes\.Range&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.range-1 'DiGi\.Core\.Classes\.Range\`1')

<a name='DiGi.GIS.Classes.UnitCode'></a>

## UnitCode Class

Represents a statistical unit code with hierarchical location identification

```csharp
public class UnitCode : DiGi.Core.Classes.SerializableObject, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → UnitCode

Implements [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.GIS.Classes.UnitCode.UnitCode(DiGi.GIS.Classes.UnitCode)'></a>

## UnitCode\(UnitCode\) Constructor

Initializes a new instance of the UnitCode class by copying another instance

```csharp
public UnitCode(DiGi.GIS.Classes.UnitCode? unitCode);
```
#### Parameters

<a name='DiGi.GIS.Classes.UnitCode.UnitCode(DiGi.GIS.Classes.UnitCode).unitCode'></a>

`unitCode` [UnitCode](DiGi.GIS.Classes.md#DiGi.GIS.Classes.UnitCode 'DiGi\.GIS\.Classes\.UnitCode')

The source unit code instance to copy from\.

<a name='DiGi.GIS.Classes.UnitCode.UnitCode(string)'></a>

## UnitCode\(string\) Constructor

Initializes a new instance of the UnitCode class with the specified code

```csharp
public UnitCode(string? code);
```
#### Parameters

<a name='DiGi.GIS.Classes.UnitCode.UnitCode(string).code'></a>

`code` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The unit code string to assign\.

<a name='DiGi.GIS.Classes.UnitCode.UnitCode(System.Text.Json.Nodes.JsonObject)'></a>

## UnitCode\(JsonObject\) Constructor

Initializes a new instance of the UnitCode class from a JSON object

```csharp
public UnitCode(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.UnitCode.UnitCode(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the unit code data\.
### Properties

<a name='DiGi.GIS.Classes.UnitCode.Code'></a>

## UnitCode\.Code Property

Gets the code value

```csharp
public string? Code { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Methods

<a name='DiGi.GIS.Classes.UnitCode.Clone()'></a>

## UnitCode\.Clone\(\) Method

Creates a shallow copy of this unit code

```csharp
public override DiGi.Core.Interfaces.ISerializableObject Clone();
```

Implements [Clone\(\)](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1.clone 'DiGi\.Core\.Interfaces\.ICloneableObject\`1\.Clone')

#### Returns
[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')  
A new ISerializableObject instance that is a clone of the current object\.

<a name='DiGi.GIS.Classes.UnitCode.Equals(object)'></a>

## UnitCode\.Equals\(object\) Method

Determines whether the specified object equals this unit code

```csharp
public override bool Equals(object? obj);
```
#### Parameters

<a name='DiGi.GIS.Classes.UnitCode.Equals(object).obj'></a>

`obj` [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object')

The object to compare with the current unit code\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the specified object is equal to the current unit code; otherwise, false\.

<a name='DiGi.GIS.Classes.UnitCode.GetHashCode()'></a>

## UnitCode\.GetHashCode\(\) Method

Returns the hash code for this unit code

```csharp
public override int GetHashCode();
```

#### Returns
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')  
A 32\-bit signed integer hash code for the current object\.

<a name='DiGi.GIS.Classes.UnitCode.GetParent()'></a>

## UnitCode\.GetParent\(\) Method

Gets the parent unit code based on the hierarchical structure

```csharp
public DiGi.GIS.Classes.UnitCode? GetParent();
```

#### Returns
[UnitCode](DiGi.GIS.Classes.md#DiGi.GIS.Classes.UnitCode 'DiGi\.GIS\.Classes\.UnitCode')  
The UnitCode of the parent entity if it exists; otherwise, null\.

<a name='DiGi.GIS.Classes.UnitCode.GetPrefix()'></a>

## UnitCode\.GetPrefix\(\) Method

Gets the prefix of the code by removing trailing zeros

```csharp
public string? GetPrefix();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The processed prefix string, or null if the original code is null or whitespace\.

<a name='DiGi.GIS.Classes.UnitCode.GetStatisticalUnitType()'></a>

## UnitCode\.GetStatisticalUnitType\(\) Method

Gets the statistical unit type represented by this code

```csharp
public System.Nullable<DiGi.GIS.Enums.StatisticalUnitType> GetStatisticalUnitType();
```

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[StatisticalUnitType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.StatisticalUnitType 'DiGi\.GIS\.Enums\.StatisticalUnitType')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The StatisticalUnitType associated with the current code, or null if no matching type is found\.

<a name='DiGi.GIS.Classes.UnitCode.GetUnitCode(DiGi.GIS.Enums.StatisticalUnitType)'></a>

## UnitCode\.GetUnitCode\(StatisticalUnitType\) Method

Gets the unit code for the specified statistical unit type

```csharp
public DiGi.GIS.Classes.UnitCode? GetUnitCode(DiGi.GIS.Enums.StatisticalUnitType statisticalUnitType);
```
#### Parameters

<a name='DiGi.GIS.Classes.UnitCode.GetUnitCode(DiGi.GIS.Enums.StatisticalUnitType).statisticalUnitType'></a>

`statisticalUnitType` [StatisticalUnitType](DiGi.GIS.Enums.md#DiGi.GIS.Enums.StatisticalUnitType 'DiGi\.GIS\.Enums\.StatisticalUnitType')

The target statistical unit type\.

#### Returns
[UnitCode](DiGi.GIS.Classes.md#DiGi.GIS.Classes.UnitCode 'DiGi\.GIS\.Classes\.UnitCode')  
A UnitCode instance corresponding to the requested type, or null if it cannot be determined\.

<a name='DiGi.GIS.Classes.UnitCode.IsValid()'></a>

## UnitCode\.IsValid\(\) Method

Determines whether this code is valid \(12 digits\)

```csharp
public bool IsValid();
```

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the code consists of exactly 12 numeric digits; otherwise, false\.

<a name='DiGi.GIS.Classes.UnitCode.ToString()'></a>

## UnitCode\.ToString\(\) Method

Returns the code as a string

```csharp
public override string? ToString();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The string representation of the unit code\.

<a name='DiGi.GIS.Classes.UserYearBuilt'></a>

## UserYearBuilt Class

Represents a year built value that is provided by the user\.

```csharp
public sealed class UserYearBuilt : DiGi.GIS.Classes.YearBuilt
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [YearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuilt 'DiGi\.GIS\.Classes\.YearBuilt') → UserYearBuilt
### Constructors

<a name='DiGi.GIS.Classes.UserYearBuilt.UserYearBuilt(DiGi.GIS.Classes.UserYearBuilt)'></a>

## UserYearBuilt\(UserYearBuilt\) Constructor

Initializes a new instance of the [UserYearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.UserYearBuilt 'DiGi\.GIS\.Classes\.UserYearBuilt') class by copying an existing [UserYearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.UserYearBuilt 'DiGi\.GIS\.Classes\.UserYearBuilt') instance\.

```csharp
public UserYearBuilt(DiGi.GIS.Classes.UserYearBuilt? userYearBuilt);
```
#### Parameters

<a name='DiGi.GIS.Classes.UserYearBuilt.UserYearBuilt(DiGi.GIS.Classes.UserYearBuilt).userYearBuilt'></a>

`userYearBuilt` [UserYearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.UserYearBuilt 'DiGi\.GIS\.Classes\.UserYearBuilt')

The source [UserYearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.UserYearBuilt 'DiGi\.GIS\.Classes\.UserYearBuilt') instance to copy from\.

<a name='DiGi.GIS.Classes.UserYearBuilt.UserYearBuilt(short,DiGi.GIS.Enums.YearBuiltRelation,System.Nullable_System.DateTimeOffset_,string)'></a>

## UserYearBuilt\(short, YearBuiltRelation, Nullable\<DateTimeOffset\>, string\) Constructor

Initializes a new instance of the [UserYearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.UserYearBuilt 'DiGi\.GIS\.Classes\.UserYearBuilt') class with a year, an optional relation, and optional provenance\.

```csharp
public UserYearBuilt(short year, DiGi.GIS.Enums.YearBuiltRelation yearBuiltRelation=DiGi.GIS.Enums.YearBuiltRelation.Exact, System.Nullable<System.DateTimeOffset> dateTime=null, string? userName=null);
```
#### Parameters

<a name='DiGi.GIS.Classes.UserYearBuilt.UserYearBuilt(short,DiGi.GIS.Enums.YearBuiltRelation,System.Nullable_System.DateTimeOffset_,string).year'></a>

`year` [System\.Int16](https://learn.microsoft.com/en-us/dotnet/api/system.int16 'System\.Int16')

The construction year, or the bound year, recorded by the user\.

<a name='DiGi.GIS.Classes.UserYearBuilt.UserYearBuilt(short,DiGi.GIS.Enums.YearBuiltRelation,System.Nullable_System.DateTimeOffset_,string).yearBuiltRelation'></a>

`yearBuiltRelation` [YearBuiltRelation](DiGi.GIS.Enums.md#DiGi.GIS.Enums.YearBuiltRelation 'DiGi\.GIS\.Enums\.YearBuiltRelation')

How [year](DiGi.GIS.Classes.md#DiGi.GIS.Classes.UserYearBuilt.UserYearBuilt(short,DiGi.GIS.Enums.YearBuiltRelation,System.Nullable_System.DateTimeOffset_,string).year 'DiGi\.GIS\.Classes\.UserYearBuilt\.UserYearBuilt\(short, DiGi\.GIS\.Enums\.YearBuiltRelation, System\.Nullable\<System\.DateTimeOffset\>, string\)\.year') relates to the true construction year\. Defaults to [Exact](DiGi.GIS.Enums.md#DiGi.GIS.Enums.YearBuiltRelation.Exact 'DiGi\.GIS\.Enums\.YearBuiltRelation\.Exact')\.

<a name='DiGi.GIS.Classes.UserYearBuilt.UserYearBuilt(short,DiGi.GIS.Enums.YearBuiltRelation,System.Nullable_System.DateTimeOffset_,string).dateTime'></a>

`dateTime` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

When the entry was recorded \(UTC\)\. Defaults to null for legacy entries\.

<a name='DiGi.GIS.Classes.UserYearBuilt.UserYearBuilt(short,DiGi.GIS.Enums.YearBuiltRelation,System.Nullable_System.DateTimeOffset_,string).userName'></a>

`userName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Who recorded the entry\. Defaults to null for legacy entries\.

<a name='DiGi.GIS.Classes.UserYearBuilt.UserYearBuilt(System.Text.Json.Nodes.JsonObject)'></a>

## UserYearBuilt\(JsonObject\) Constructor

Initializes a new instance of the [UserYearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.UserYearBuilt 'DiGi\.GIS\.Classes\.UserYearBuilt') class using data from a JSON object\.

```csharp
public UserYearBuilt(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.UserYearBuilt.UserYearBuilt(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the year built data\.
### Properties

<a name='DiGi.GIS.Classes.UserYearBuilt.DateTime'></a>

## UserYearBuilt\.DateTime Property

Gets when the entry was recorded \(UTC\), or null for legacy entries written before this member existed\.

```csharp
public System.Nullable<System.DateTimeOffset> DateTime { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.GIS.Classes.UserYearBuilt.Source'></a>

## UserYearBuilt\.Source Property

Gets the description of the source for this year built value\.

```csharp
public override string? Source { get; }
```

Implements [Source](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IYearBuilt.Source 'DiGi\.GIS\.Interfaces\.IYearBuilt\.Source')

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.UserYearBuilt.UserName'></a>

## UserYearBuilt\.UserName Property

Gets who recorded the entry, or null for legacy entries written before this member existed\.

```csharp
public string? UserName { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.UserYearBuilt.YearBuiltRelation'></a>

## UserYearBuilt\.YearBuiltRelation Property

Gets how the stored [Year](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuilt.Year 'DiGi\.GIS\.Classes\.YearBuilt\.Year') relates to the true construction year\. Defaults to [Exact](DiGi.GIS.Enums.md#DiGi.GIS.Enums.YearBuiltRelation.Exact 'DiGi\.GIS\.Enums\.YearBuiltRelation\.Exact') for legacy entries\.

```csharp
public DiGi.GIS.Enums.YearBuiltRelation YearBuiltRelation { get; }
```

#### Property Value
[YearBuiltRelation](DiGi.GIS.Enums.md#DiGi.GIS.Enums.YearBuiltRelation 'DiGi\.GIS\.Enums\.YearBuiltRelation')

<a name='DiGi.GIS.Classes.UserYearBuilt.YearBuiltSource'></a>

## UserYearBuilt\.YearBuiltSource Property

Gets the source type for this year built value, which is always [User](DiGi.GIS.Enums.md#DiGi.GIS.Enums.YearBuiltSource.User 'DiGi\.GIS\.Enums\.YearBuiltSource\.User')\.

```csharp
public override DiGi.GIS.Enums.YearBuiltSource YearBuiltSource { get; }
```

Implements [YearBuiltSource](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IYearBuilt.YearBuiltSource 'DiGi\.GIS\.Interfaces\.IYearBuilt\.YearBuiltSource')

#### Property Value
[YearBuiltSource](DiGi.GIS.Enums.md#DiGi.GIS.Enums.YearBuiltSource 'DiGi\.GIS\.Enums\.YearBuiltSource')

<a name='DiGi.GIS.Classes.YearBuilt'></a>

## YearBuilt Class

Represents the year a structure was built\.

```csharp
public abstract class YearBuilt : DiGi.Core.Classes.SerializableObject, DiGi.GIS.Interfaces.IYearBuilt, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → YearBuilt

Derived  
↳ [OtherYearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.OtherYearBuilt 'DiGi\.GIS\.Classes\.OtherYearBuilt')  
↳ [PredictedYearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.PredictedYearBuilt 'DiGi\.GIS\.Classes\.PredictedYearBuilt')  
↳ [UserYearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.UserYearBuilt 'DiGi\.GIS\.Classes\.UserYearBuilt')

Implements [IYearBuilt](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IYearBuilt 'DiGi\.GIS\.Interfaces\.IYearBuilt'), [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.GIS.Classes.YearBuilt.YearBuilt(DiGi.GIS.Classes.YearBuilt)'></a>

## YearBuilt\(YearBuilt\) Constructor

Initializes a new instance of the [YearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuilt 'DiGi\.GIS\.Classes\.YearBuilt') class using another [YearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuilt 'DiGi\.GIS\.Classes\.YearBuilt') instance\.

```csharp
public YearBuilt(DiGi.GIS.Classes.YearBuilt? yearBuilt);
```
#### Parameters

<a name='DiGi.GIS.Classes.YearBuilt.YearBuilt(DiGi.GIS.Classes.YearBuilt).yearBuilt'></a>

`yearBuilt` [YearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuilt 'DiGi\.GIS\.Classes\.YearBuilt')

The existing [YearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuilt 'DiGi\.GIS\.Classes\.YearBuilt') instance to copy from\.

<a name='DiGi.GIS.Classes.YearBuilt.YearBuilt(short)'></a>

## YearBuilt\(short\) Constructor

Initializes a new instance of the [YearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuilt 'DiGi\.GIS\.Classes\.YearBuilt') class with the specified year\.

```csharp
public YearBuilt(short year);
```
#### Parameters

<a name='DiGi.GIS.Classes.YearBuilt.YearBuilt(short).year'></a>

`year` [System\.Int16](https://learn.microsoft.com/en-us/dotnet/api/system.int16 'System\.Int16')

The year the structure was built\.

<a name='DiGi.GIS.Classes.YearBuilt.YearBuilt(System.Text.Json.Nodes.JsonObject)'></a>

## YearBuilt\(JsonObject\) Constructor

Initializes a new instance of the [YearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuilt 'DiGi\.GIS\.Classes\.YearBuilt') class using a JSON object\.

```csharp
public YearBuilt(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.YearBuilt.YearBuilt(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing the data\.
### Properties

<a name='DiGi.GIS.Classes.YearBuilt.Source'></a>

## YearBuilt\.Source Property

Gets the source of the year built information\.

```csharp
public abstract string? Source { get; }
```

Implements [Source](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IYearBuilt.Source 'DiGi\.GIS\.Interfaces\.IYearBuilt\.Source')

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.YearBuilt.Year'></a>

## YearBuilt\.Year Property

Gets the year the structure was built\.

```csharp
public short Year { get; }
```

Implements [Year](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IYearBuilt.Year 'DiGi\.GIS\.Interfaces\.IYearBuilt\.Year')

#### Property Value
[System\.Int16](https://learn.microsoft.com/en-us/dotnet/api/system.int16 'System\.Int16')

<a name='DiGi.GIS.Classes.YearBuilt.YearBuiltSource'></a>

## YearBuilt\.YearBuiltSource Property

Gets the source type for the year built value\.

```csharp
public abstract DiGi.GIS.Enums.YearBuiltSource YearBuiltSource { get; }
```

Implements [YearBuiltSource](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IYearBuilt.YearBuiltSource 'DiGi\.GIS\.Interfaces\.IYearBuilt\.YearBuiltSource')

#### Property Value
[YearBuiltSource](DiGi.GIS.Enums.md#DiGi.GIS.Enums.YearBuiltSource 'DiGi\.GIS\.Enums\.YearBuiltSource')

<a name='DiGi.GIS.Classes.YearBuiltData'></a>

## YearBuiltData Class

Represents data related to the year a building was constructed, supporting multiple sources of information\.

```csharp
public class YearBuiltData : DiGi.Core.Classes.GuidObject, DiGi.GIS.Interfaces.IYearBuiltData, DiGi.GIS.Interfaces.IGISGuidObject, DiGi.GIS.Interfaces.IGISUniqueObject, DiGi.GIS.Interfaces.IGISSerializableObject, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IUniqueObject, DiGi.Core.Interfaces.IGuidObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.UniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueobject 'DiGi\.Core\.Classes\.UniqueObject') → [DiGi\.Core\.Classes\.GuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject 'DiGi\.Core\.Classes\.GuidObject') → YearBuiltData

Implements [IYearBuiltData](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IYearBuiltData 'DiGi\.GIS\.Interfaces\.IYearBuiltData'), [IGISGuidObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISGuidObject 'DiGi\.GIS\.Interfaces\.IGISGuidObject'), [IGISUniqueObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISUniqueObject 'DiGi\.GIS\.Interfaces\.IGISUniqueObject'), [IGISSerializableObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISSerializableObject 'DiGi\.GIS\.Interfaces\.IGISSerializableObject'), [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IUniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iuniqueobject 'DiGi\.Core\.Interfaces\.IUniqueObject'), [DiGi\.Core\.Interfaces\.IGuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iguidobject 'DiGi\.Core\.Interfaces\.IGuidObject')
### Constructors

<a name='DiGi.GIS.Classes.YearBuiltData.YearBuiltData(DiGi.GIS.Classes.YearBuiltData)'></a>

## YearBuiltData\(YearBuiltData\) Constructor

Initializes a new instance of the [YearBuiltData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuiltData 'DiGi\.GIS\.Classes\.YearBuiltData') class by copying values from an existing instance\.

The copy chains to the base constructor so it keeps the guid of the source. Without that it would fall through to the parameterless [DiGi\.Core\.Classes\.GuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject 'DiGi\.Core\.Classes\.GuidObject') constructor and mint a new one, and since a stored row is addressed by the reference of the building together with the unique identifier this object carries, the copy could no longer be matched to the row it came from.

```csharp
public YearBuiltData(DiGi.GIS.Classes.YearBuiltData? yearBuiltData);
```
#### Parameters

<a name='DiGi.GIS.Classes.YearBuiltData.YearBuiltData(DiGi.GIS.Classes.YearBuiltData).yearBuiltData'></a>

`yearBuiltData` [YearBuiltData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuiltData 'DiGi\.GIS\.Classes\.YearBuiltData')

The source [YearBuiltData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuiltData 'DiGi\.GIS\.Classes\.YearBuiltData') object to copy data from\.

<a name='DiGi.GIS.Classes.YearBuiltData.YearBuiltData(string)'></a>

## YearBuiltData\(string\) Constructor

Initializes a new instance of the [YearBuiltData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuiltData 'DiGi\.GIS\.Classes\.YearBuiltData') class with a specified reference\.

```csharp
public YearBuiltData(string? reference);
```
#### Parameters

<a name='DiGi.GIS.Classes.YearBuiltData.YearBuiltData(string).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reference identifier for this data object\.

<a name='DiGi.GIS.Classes.YearBuiltData.YearBuiltData(System.Text.Json.Nodes.JsonObject)'></a>

## YearBuiltData\(JsonObject\) Constructor

Initializes a new instance of the [YearBuiltData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuiltData 'DiGi\.GIS\.Classes\.YearBuiltData') class from a JSON object\.

```csharp
public YearBuiltData(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.YearBuiltData.YearBuiltData(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject') containing the data\.
### Properties

<a name='DiGi.GIS.Classes.YearBuiltData.Reference'></a>

## YearBuiltData\.Reference Property

Gets the reference identifier associated with the year built data\.

```csharp
public string? Reference { get; }
```

Implements [Reference](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IYearBuiltData.Reference 'DiGi\.GIS\.Interfaces\.IYearBuiltData\.Reference')

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.Classes.YearBuiltData.YearBuilts'></a>

## YearBuiltData\.YearBuilts Property

Gets or sets the collection of year built entries from various sources\.

```csharp
public System.Collections.Generic.IEnumerable<DiGi.GIS.Interfaces.IYearBuilt>? YearBuilts { get; set; }
```

#### Property Value
[System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[IYearBuilt](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IYearBuilt 'DiGi\.GIS\.Interfaces\.IYearBuilt')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')
### Methods

<a name='DiGi.GIS.Classes.YearBuiltData.Add(DiGi.GIS.Interfaces.IYearBuilt)'></a>

## YearBuiltData\.Add\(IYearBuilt\) Method

Adds a specific year built entry to the collection\.

```csharp
public bool Add(DiGi.GIS.Interfaces.IYearBuilt yearBuilt);
```
#### Parameters

<a name='DiGi.GIS.Classes.YearBuiltData.Add(DiGi.GIS.Interfaces.IYearBuilt).yearBuilt'></a>

`yearBuilt` [IYearBuilt](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IYearBuilt 'DiGi\.GIS\.Interfaces\.IYearBuilt')

The [IYearBuilt](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IYearBuilt 'DiGi\.GIS\.Interfaces\.IYearBuilt') entry to add\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the entry was successfully added; otherwise, false\.

<a name='DiGi.GIS.Classes.YearBuiltData.GetLatestPredictedYearBuilt()'></a>

## YearBuiltData\.GetLatestPredictedYearBuilt\(\) Method

Retrieves the most recent predicted year built entry based on its date\.

```csharp
public DiGi.GIS.Classes.PredictedYearBuilt? GetLatestPredictedYearBuilt();
```

#### Returns
[PredictedYearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.PredictedYearBuilt 'DiGi\.GIS\.Classes\.PredictedYearBuilt')  
The latest [PredictedYearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.PredictedYearBuilt 'DiGi\.GIS\.Classes\.PredictedYearBuilt') instance, or null if no predictions exist\.

<a name='DiGi.GIS.Classes.YearBuiltData.GetPredictedYearBuilt(System.DateTime)'></a>

## YearBuiltData\.GetPredictedYearBuilt\(DateTime\) Method

Retrieves a predicted year built entry that matches the specified date\.

```csharp
public DiGi.GIS.Classes.PredictedYearBuilt? GetPredictedYearBuilt(System.DateTime dateTime);
```
#### Parameters

<a name='DiGi.GIS.Classes.YearBuiltData.GetPredictedYearBuilt(System.DateTime).dateTime'></a>

`dateTime` [System\.DateTime](https://learn.microsoft.com/en-us/dotnet/api/system.datetime 'System\.DateTime')

The date to search for\.

#### Returns
[PredictedYearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.PredictedYearBuilt 'DiGi\.GIS\.Classes\.PredictedYearBuilt')  
The matching [PredictedYearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.PredictedYearBuilt 'DiGi\.GIS\.Classes\.PredictedYearBuilt') instance, or null if not found\.

<a name='DiGi.GIS.Classes.YearBuiltData.GetPredictedYearBuilts()'></a>

## YearBuiltData\.GetPredictedYearBuilts\(\) Method

Retrieves all predicted year built entries available in the collection\.

```csharp
public System.Collections.Generic.List<DiGi.GIS.Classes.PredictedYearBuilt>? GetPredictedYearBuilts();
```

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[PredictedYearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.PredictedYearBuilt 'DiGi\.GIS\.Classes\.PredictedYearBuilt')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
A list of [PredictedYearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.PredictedYearBuilt 'DiGi\.GIS\.Classes\.PredictedYearBuilt') objects, or null if the collection is uninitialized\.

<a name='DiGi.GIS.Classes.YearBuiltData.GetUserYearBuilt()'></a>

## YearBuiltData\.GetUserYearBuilt\(\) Method

Retrieves the year built entry provided by the user\.

```csharp
public DiGi.GIS.Classes.UserYearBuilt? GetUserYearBuilt();
```

#### Returns
[UserYearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.UserYearBuilt 'DiGi\.GIS\.Classes\.UserYearBuilt')  
The [UserYearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.UserYearBuilt 'DiGi\.GIS\.Classes\.UserYearBuilt') instance, or null if no user\-provided data exists\.

<a name='DiGi.GIS.Classes.YearBuiltData.GetYearBuilts_TYearBuilt_()'></a>

## YearBuiltData\.GetYearBuilts\<TYearBuilt\>\(\) Method

Retrieves all year built entries of a specific type\.

```csharp
public System.Collections.Generic.List<TYearBuilt>? GetYearBuilts<TYearBuilt>()
    where TYearBuilt : DiGi.GIS.Interfaces.IYearBuilt;
```
#### Type parameters

<a name='DiGi.GIS.Classes.YearBuiltData.GetYearBuilts_TYearBuilt_().TYearBuilt'></a>

`TYearBuilt`

The type of [IYearBuilt](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IYearBuilt 'DiGi\.GIS\.Interfaces\.IYearBuilt') to filter for\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[TYearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuiltData.GetYearBuilts_TYearBuilt_().TYearBuilt 'DiGi\.GIS\.Classes\.YearBuiltData\.GetYearBuilts\<TYearBuilt\>\(\)\.TYearBuilt')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
A list of entries of type [TYearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuiltData.GetYearBuilts_TYearBuilt_().TYearBuilt 'DiGi\.GIS\.Classes\.YearBuiltData\.GetYearBuilts\<TYearBuilt\>\(\)\.TYearBuilt'), or null if the collection is uninitialized\.

<a name='DiGi.GIS.Classes.YearBuiltData.Remove(string)'></a>

## YearBuiltData\.Remove\(string\) Method

Removes a year built entry from the collection based on its source identifier\.

```csharp
public bool Remove(string? source);
```
#### Parameters

<a name='DiGi.GIS.Classes.YearBuiltData.Remove(string).source'></a>

`source` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The unique identifier of the source to remove\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the entry was successfully removed; otherwise, false\.

<a name='DiGi.GIS.Classes.YearBuiltData.RemovePredictedYearBuilts()'></a>

## YearBuiltData\.RemovePredictedYearBuilts\(\) Method

Removes all predicted year built entries from the collection\.

```csharp
public bool RemovePredictedYearBuilts();
```

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if one or more predicted entries were removed; otherwise, false\.

<a name='DiGi.GIS.Classes.YearBuiltData.RemoveUserYearBuilt()'></a>

## YearBuiltData\.RemoveUserYearBuilt\(\) Method

Removes the year built entry provided by the user\.

```csharp
public bool RemoveUserYearBuilt();
```

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the user entry was successfully removed; otherwise, false\.

<a name='DiGi.GIS.Classes.YearBuiltData.SetPredictedYearBuilt(System.DateTime,short,string)'></a>

## YearBuiltData\.SetPredictedYearBuilt\(DateTime, short, string\) Method

Sets a new predicted year built entry in the collection\.

```csharp
public bool SetPredictedYearBuilt(System.DateTime dateTime, short year, string? modelId=null);
```
#### Parameters

<a name='DiGi.GIS.Classes.YearBuiltData.SetPredictedYearBuilt(System.DateTime,short,string).dateTime'></a>

`dateTime` [System\.DateTime](https://learn.microsoft.com/en-us/dotnet/api/system.datetime 'System\.DateTime')

The date of the prediction\.

<a name='DiGi.GIS.Classes.YearBuiltData.SetPredictedYearBuilt(System.DateTime,short,string).year'></a>

`year` [System\.Int16](https://learn.microsoft.com/en-us/dotnet/api/system.int16 'System\.Int16')

The predicted construction year\.

<a name='DiGi.GIS.Classes.YearBuiltData.SetPredictedYearBuilt(System.DateTime,short,string).modelId'></a>

`modelId` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The identifier of the model that produced the prediction, or `null` when it is not known\. See [ModelId](DiGi.GIS.Classes.md#DiGi.GIS.Classes.PredictedYearBuilt.ModelId 'DiGi\.GIS\.Classes\.PredictedYearBuilt\.ModelId')\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the prediction was successfully added; otherwise, false\.

<a name='DiGi.GIS.Classes.YearBuiltData.SetUserYearBuilt(DiGi.GIS.Classes.UserYearBuilt)'></a>

## YearBuiltData\.SetUserYearBuilt\(UserYearBuilt\) Method

Sets a new user\-provided year built entry, preserving its relation and provenance, in the collection\.

```csharp
public bool SetUserYearBuilt(DiGi.GIS.Classes.UserYearBuilt userYearBuilt);
```
#### Parameters

<a name='DiGi.GIS.Classes.YearBuiltData.SetUserYearBuilt(DiGi.GIS.Classes.UserYearBuilt).userYearBuilt'></a>

`userYearBuilt` [UserYearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.UserYearBuilt 'DiGi\.GIS\.Classes\.UserYearBuilt')

The [UserYearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.UserYearBuilt 'DiGi\.GIS\.Classes\.UserYearBuilt') entry to store\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the entry was successfully added; otherwise, false\.

<a name='DiGi.GIS.Classes.YearBuiltData.SetUserYearBuilt(short)'></a>

## YearBuiltData\.SetUserYearBuilt\(short\) Method

Sets a new user\-provided year built entry in the collection\.

```csharp
public bool SetUserYearBuilt(short year);
```
#### Parameters

<a name='DiGi.GIS.Classes.YearBuiltData.SetUserYearBuilt(short).year'></a>

`year` [System\.Int16](https://learn.microsoft.com/en-us/dotnet/api/system.int16 'System\.Int16')

The construction year provided by the user\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the user entry was successfully added; otherwise, false\.

<a name='DiGi.GIS.Classes.YearBuiltData.TryGetYearBuilt_TYearBuilt_(string,TYearBuilt)'></a>

## YearBuiltData\.TryGetYearBuilt\<TYearBuilt\>\(string, TYearBuilt\) Method

Attempts to retrieve a year built entry of a specific type from a given source\.

```csharp
public bool TryGetYearBuilt<TYearBuilt>(string? source, out TYearBuilt? yearBuilt)
    where TYearBuilt : DiGi.GIS.Interfaces.IYearBuilt;
```
#### Type parameters

<a name='DiGi.GIS.Classes.YearBuiltData.TryGetYearBuilt_TYearBuilt_(string,TYearBuilt).TYearBuilt'></a>

`TYearBuilt`

The expected type of the year built entry\.
#### Parameters

<a name='DiGi.GIS.Classes.YearBuiltData.TryGetYearBuilt_TYearBuilt_(string,TYearBuilt).source'></a>

`source` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The unique identifier of the source\.

<a name='DiGi.GIS.Classes.YearBuiltData.TryGetYearBuilt_TYearBuilt_(string,TYearBuilt).yearBuilt'></a>

`yearBuilt` [TYearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuiltData.TryGetYearBuilt_TYearBuilt_(string,TYearBuilt).TYearBuilt 'DiGi\.GIS\.Classes\.YearBuiltData\.TryGetYearBuilt\<TYearBuilt\>\(string, TYearBuilt\)\.TYearBuilt')

When this method returns, contains the retrieved entry if successful; otherwise, default\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the entry was found and is of type [TYearBuilt](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuiltData.TryGetYearBuilt_TYearBuilt_(string,TYearBuilt).TYearBuilt 'DiGi\.GIS\.Classes\.YearBuiltData\.TryGetYearBuilt\<TYearBuilt\>\(string, TYearBuilt\)\.TYearBuilt'); otherwise, false\.

<a name='DiGi.GIS.Classes.YearBuiltDataFile'></a>

## YearBuiltDataFile Class

Represents a storage file for year built data\.

```csharp
public class YearBuiltDataFile : DiGi.Core.IO.File.Classes.StorageFile<DiGi.GIS.Interfaces.IYearBuiltData>, DiGi.GIS.Interfaces.IGISObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.IO\.File\.Classes\.File](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.file.classes.file 'DiGi\.Core\.IO\.File\.Classes\.File') → [DiGi\.Core\.IO\.File\.Classes\.StorageFile&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.file.classes.storagefile-1 'DiGi\.Core\.IO\.File\.Classes\.StorageFile\`1')[IYearBuiltData](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IYearBuiltData 'DiGi\.GIS\.Interfaces\.IYearBuiltData')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.file.classes.storagefile-1 'DiGi\.Core\.IO\.File\.Classes\.StorageFile\`1') → YearBuiltDataFile

Implements [IGISObject](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IGISObject 'DiGi\.GIS\.Interfaces\.IGISObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.GIS.Classes.YearBuiltDataFile.YearBuiltDataFile(DiGi.GIS.Classes.YearBuiltDataFile)'></a>

## YearBuiltDataFile\(YearBuiltDataFile\) Constructor

Initializes a new instance of the [YearBuiltDataFile](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuiltDataFile 'DiGi\.GIS\.Classes\.YearBuiltDataFile') class using another instance\.

```csharp
public YearBuiltDataFile(DiGi.GIS.Classes.YearBuiltDataFile? yearBuiltDataFile);
```
#### Parameters

<a name='DiGi.GIS.Classes.YearBuiltDataFile.YearBuiltDataFile(DiGi.GIS.Classes.YearBuiltDataFile).yearBuiltDataFile'></a>

`yearBuiltDataFile` [YearBuiltDataFile](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuiltDataFile 'DiGi\.GIS\.Classes\.YearBuiltDataFile')

The source instance to copy from\.

<a name='DiGi.GIS.Classes.YearBuiltDataFile.YearBuiltDataFile(string)'></a>

## YearBuiltDataFile\(string\) Constructor

Initializes a new instance of the [YearBuiltDataFile](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuiltDataFile 'DiGi\.GIS\.Classes\.YearBuiltDataFile') class using a path\.

```csharp
public YearBuiltDataFile(string? path);
```
#### Parameters

<a name='DiGi.GIS.Classes.YearBuiltDataFile.YearBuiltDataFile(string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file system path to the storage file\.

<a name='DiGi.GIS.Classes.YearBuiltDataFile.YearBuiltDataFile(System.Text.Json.Nodes.JsonObject)'></a>

## YearBuiltDataFile\(JsonObject\) Constructor

Initializes a new instance of the [YearBuiltDataFile](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuiltDataFile 'DiGi\.GIS\.Classes\.YearBuiltDataFile') class using a JSON object\.

```csharp
public YearBuiltDataFile(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.YearBuiltDataFile.YearBuiltDataFile(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing file data\.
### Methods

<a name='DiGi.GIS.Classes.YearBuiltDataFile.GetUniqueReference(DiGi.GIS.Interfaces.IYearBuiltData)'></a>

## YearBuiltDataFile\.GetUniqueReference\(IYearBuiltData\) Method

Gets the unique reference for a specific year built data instance\.

```csharp
public override DiGi.Core.Classes.UniqueReference? GetUniqueReference(DiGi.GIS.Interfaces.IYearBuiltData? yearBuiltData);
```
#### Parameters

<a name='DiGi.GIS.Classes.YearBuiltDataFile.GetUniqueReference(DiGi.GIS.Interfaces.IYearBuiltData).yearBuiltData'></a>

`yearBuiltData` [IYearBuiltData](DiGi.GIS.Interfaces.md#DiGi.GIS.Interfaces.IYearBuiltData 'DiGi\.GIS\.Interfaces\.IYearBuiltData')

The year built data object\.

#### Returns
[DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference')  
A [DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference') if successful; otherwise, null\.

<a name='DiGi.GIS.Classes.YearBuiltDataFile.GetUniqueReference_UYearBuiltData_(string)'></a>

## YearBuiltDataFile\.GetUniqueReference\<UYearBuiltData\>\(string\) Method

Gets the unique reference for a specific type and reference string\.

```csharp
public static DiGi.Core.Classes.UniqueReference? GetUniqueReference<UYearBuiltData>(string? reference)
    where UYearBuiltData : DiGi.GIS.Interfaces.IYearBuiltData;
```
#### Type parameters

<a name='DiGi.GIS.Classes.YearBuiltDataFile.GetUniqueReference_UYearBuiltData_(string).UYearBuiltData'></a>

`UYearBuiltData`

The type of year built data\.
#### Parameters

<a name='DiGi.GIS.Classes.YearBuiltDataFile.GetUniqueReference_UYearBuiltData_(string).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reference identifier string\.

#### Returns
[DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference')  
A [DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference') if successful; otherwise, null\.

<a name='DiGi.GIS.Classes.YearBuiltDataFile.GetValue_UYearBuiltData_(string)'></a>

## YearBuiltDataFile\.GetValue\<UYearBuiltData\>\(string\) Method

Gets the value associated with the specified reference\.

```csharp
public UYearBuiltData? GetValue<UYearBuiltData>(string? reference)
    where UYearBuiltData : DiGi.GIS.Interfaces.IYearBuiltData;
```
#### Type parameters

<a name='DiGi.GIS.Classes.YearBuiltDataFile.GetValue_UYearBuiltData_(string).UYearBuiltData'></a>

`UYearBuiltData`

The type of year built data to retrieve\.
#### Parameters

<a name='DiGi.GIS.Classes.YearBuiltDataFile.GetValue_UYearBuiltData_(string).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reference identifier string\.

#### Returns
[UYearBuiltData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuiltDataFile.GetValue_UYearBuiltData_(string).UYearBuiltData 'DiGi\.GIS\.Classes\.YearBuiltDataFile\.GetValue\<UYearBuiltData\>\(string\)\.UYearBuiltData')  
The retrieved value of type [UYearBuiltData](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuiltDataFile.GetValue_UYearBuiltData_(string).UYearBuiltData 'DiGi\.GIS\.Classes\.YearBuiltDataFile\.GetValue\<UYearBuiltData\>\(string\)\.UYearBuiltData'), or the default value if not found\.

<a name='DiGi.GIS.Classes.YearBuiltPrediction'></a>

## YearBuiltPrediction Class

Represents a prediction for the year a building was constructed, including spatial boundaries and confidence metrics\.

```csharp
public class YearBuiltPrediction : DiGi.Core.Classes.SerializableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → YearBuiltPrediction
### Constructors

<a name='DiGi.GIS.Classes.YearBuiltPrediction.YearBuiltPrediction(DiGi.GIS.Classes.YearBuiltPrediction)'></a>

## YearBuiltPrediction\(YearBuiltPrediction\) Constructor

Initializes a new instance of the [YearBuiltPrediction](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuiltPrediction 'DiGi\.GIS\.Classes\.YearBuiltPrediction') class by copying values from an existing prediction\.

```csharp
public YearBuiltPrediction(DiGi.GIS.Classes.YearBuiltPrediction? yearBuiltPrediction);
```
#### Parameters

<a name='DiGi.GIS.Classes.YearBuiltPrediction.YearBuiltPrediction(DiGi.GIS.Classes.YearBuiltPrediction).yearBuiltPrediction'></a>

`yearBuiltPrediction` [YearBuiltPrediction](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuiltPrediction 'DiGi\.GIS\.Classes\.YearBuiltPrediction')

The source prediction object to copy data from\.

<a name='DiGi.GIS.Classes.YearBuiltPrediction.YearBuiltPrediction(System.Text.Json.Nodes.JsonObject)'></a>

## YearBuiltPrediction\(JsonObject\) Constructor

Initializes a new instance of the [YearBuiltPrediction](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuiltPrediction 'DiGi\.GIS\.Classes\.YearBuiltPrediction') class from a JSON object\.

```csharp
public YearBuiltPrediction(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.Classes.YearBuiltPrediction.YearBuiltPrediction(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing prediction data\.

<a name='DiGi.GIS.Classes.YearBuiltPrediction.YearBuiltPrediction(ushort,DiGi.Geometry.Planar.Classes.BoundingBox2D,double)'></a>

## YearBuiltPrediction\(ushort, BoundingBox2D, double\) Constructor

Initializes a new instance of the [YearBuiltPrediction](DiGi.GIS.Classes.md#DiGi.GIS.Classes.YearBuiltPrediction 'DiGi\.GIS\.Classes\.YearBuiltPrediction') class with specified construction year, bounding box, and confidence\.

```csharp
public YearBuiltPrediction(ushort year, DiGi.Geometry.Planar.Classes.BoundingBox2D? boundingBox, double confidence);
```
#### Parameters

<a name='DiGi.GIS.Classes.YearBuiltPrediction.YearBuiltPrediction(ushort,DiGi.Geometry.Planar.Classes.BoundingBox2D,double).year'></a>

`year` [System\.UInt16](https://learn.microsoft.com/en-us/dotnet/api/system.uint16 'System\.UInt16')

The predicted year the building was built\.

<a name='DiGi.GIS.Classes.YearBuiltPrediction.YearBuiltPrediction(ushort,DiGi.Geometry.Planar.Classes.BoundingBox2D,double).boundingBox'></a>

`boundingBox` [DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')

The spatial bounding box associated with this prediction\.

<a name='DiGi.GIS.Classes.YearBuiltPrediction.YearBuiltPrediction(ushort,DiGi.Geometry.Planar.Classes.BoundingBox2D,double).confidence'></a>

`confidence` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The confidence level of the prediction\.
### Properties

<a name='DiGi.GIS.Classes.YearBuiltPrediction.BoundingBox'></a>

## YearBuiltPrediction\.BoundingBox Property

Gets the spatial bounding box associated with the year built prediction\.

```csharp
public DiGi.Geometry.Planar.Classes.BoundingBox2D? BoundingBox { get; }
```

#### Property Value
[DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')

<a name='DiGi.GIS.Classes.YearBuiltPrediction.Confidence'></a>

## YearBuiltPrediction\.Confidence Property

Gets the confidence score of the prediction\.

```csharp
public double Confidence { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.Classes.YearBuiltPrediction.Year'></a>

## YearBuiltPrediction\.Year Property

Gets the predicted year the building was constructed\.

```csharp
public ushort Year { get; }
```

#### Property Value
[System\.UInt16](https://learn.microsoft.com/en-us/dotnet/api/system.uint16 'System\.UInt16')