using DiGi.Core.Classes;
using DiGi.GIS.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.GIS.Classes
{
    /// <summary>
    /// One building of an <see cref="OrtoDatasBatch"/>, with the queue entry it was taken from.
    /// </summary>
    public class OrtoDatasBatchItem : SerializableObject, IGISSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Building2D))]
        private readonly Building2D? building2D;

        [JsonInclude, JsonPropertyName(nameof(CountyId))]
        private readonly int? countyId;

        [JsonInclude, JsonPropertyName(nameof(Id))]
        private readonly long id;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrtoDatasBatchItem"/> class.
        /// </summary>
        /// <param name="id">The id of the entry in the update queue.</param>
        /// <param name="countyId">The id of the county part the entry was queued under, never the county code.</param>
        /// <param name="building2D">The building to fetch the images of.</param>
        public OrtoDatasBatchItem(long id, int? countyId, Building2D? building2D)
        {
            this.id = id;
            this.countyId = countyId;
            this.building2D = Core.Query.Clone(building2D);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrtoDatasBatchItem"/> class by copying an existing instance.
        /// </summary>
        /// <param name="ortoDatasBatchItem">The source item to copy from.</param>
        public OrtoDatasBatchItem(OrtoDatasBatchItem? ortoDatasBatchItem)
            : base(ortoDatasBatchItem)
        {
            if (ortoDatasBatchItem != null)
            {
                id = ortoDatasBatchItem.id;
                countyId = ortoDatasBatchItem.countyId;
                building2D = Core.Query.Clone(ortoDatasBatchItem.building2D);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrtoDatasBatchItem"/> class from a JSON object.
        /// </summary>
        /// <param name="jsonObject">The JSON object containing the item data.</param>
        public OrtoDatasBatchItem(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets a clone of the building to fetch the images of.
        /// </summary>
        [JsonIgnore]
        public Building2D? Building2D
        {
            get
            {
                return Core.Query.Clone(building2D);
            }
        }

        /// <summary>
        /// Gets the id of the county part the entry was queued under, never the county code.
        /// </summary>
        [JsonIgnore]
        public int? CountyId
        {
            get
            {
                return countyId;
            }
        }

        /// <summary>
        /// Gets the id of the entry in the update queue.
        /// </summary>
        [JsonIgnore]
        public long Id
        {
            get
            {
                return id;
            }
        }
    }
}
