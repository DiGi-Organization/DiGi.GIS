using DiGi.Core.Classes;
using DiGi.GIS.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.GIS.Classes
{
    /// <summary>
    /// The buildings one job fetches the yearly orthophotos of, together with everything the images depend on.
    /// <para>The years stand here, not in the code that downloads, so that the result follows from the batch alone and not from the clock of the machine.</para>
    /// </summary>
    public class OrtoDatasBatch : SerializableObject, IGISSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Offset))]
        private readonly double offset;

        [JsonInclude, JsonPropertyName(nameof(OrtoDatasBatchItems))]
        private readonly List<OrtoDatasBatchItem>? ortoDatasBatchItems;

        [JsonInclude, JsonPropertyName(nameof(Reduce))]
        private readonly bool reduce;

        [JsonInclude, JsonPropertyName(nameof(Squared))]
        private readonly bool squared;

        [JsonInclude, JsonPropertyName(nameof(Width))]
        private readonly double width;

        [JsonInclude, JsonPropertyName(nameof(Years))]
        private readonly Range<int>? years;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrtoDatasBatch"/> class.
        /// </summary>
        /// <param name="ortoDatasBatchItems">The buildings of the batch.</param>
        /// <param name="years">The years to fetch.</param>
        /// <param name="offset">The distance in metres the area reaches beyond the building.</param>
        /// <param name="width">The width of an image in pixels.</param>
        /// <param name="reduce">Whether an image equal to the one before it is left out.</param>
        /// <param name="squared">Whether the area is made square.</param>
        public OrtoDatasBatch(IEnumerable<OrtoDatasBatchItem?>? ortoDatasBatchItems, Range<int>? years, double offset = 5, double width = 320, bool reduce = true, bool squared = true)
        {
            this.ortoDatasBatchItems = Clone(ortoDatasBatchItems);
            this.years = Core.Query.Clone(years);
            this.offset = offset;
            this.width = width;
            this.reduce = reduce;
            this.squared = squared;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrtoDatasBatch"/> class by copying an existing instance.
        /// </summary>
        /// <param name="ortoDatasBatch">The source batch to copy from.</param>
        public OrtoDatasBatch(OrtoDatasBatch? ortoDatasBatch)
            : base(ortoDatasBatch)
        {
            if (ortoDatasBatch != null)
            {
                ortoDatasBatchItems = Clone(ortoDatasBatch.ortoDatasBatchItems);
                years = Core.Query.Clone(ortoDatasBatch.years);
                offset = ortoDatasBatch.offset;
                width = ortoDatasBatch.width;
                reduce = ortoDatasBatch.reduce;
                squared = ortoDatasBatch.squared;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrtoDatasBatch"/> class from a JSON object.
        /// </summary>
        /// <param name="jsonObject">The JSON object containing the batch data.</param>
        public OrtoDatasBatch(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the distance in metres the area reaches beyond the building.
        /// </summary>
        [JsonIgnore]
        public double Offset
        {
            get
            {
                return offset;
            }
        }

        /// <summary>
        /// Gets clones of the buildings of the batch.
        /// </summary>
        [JsonIgnore]
        public List<OrtoDatasBatchItem>? OrtoDatasBatchItems
        {
            get
            {
                return Clone(ortoDatasBatchItems);
            }
        }

        /// <summary>
        /// Gets a value indicating whether an image equal to the one before it is left out.
        /// </summary>
        [JsonIgnore]
        public bool Reduce
        {
            get
            {
                return reduce;
            }
        }

        /// <summary>
        /// Gets a value indicating whether the area is made square.
        /// </summary>
        [JsonIgnore]
        public bool Squared
        {
            get
            {
                return squared;
            }
        }

        /// <summary>
        /// Gets the width of an image in pixels.
        /// </summary>
        [JsonIgnore]
        public double Width
        {
            get
            {
                return width;
            }
        }

        /// <summary>
        /// Gets a clone of the years to fetch.
        /// </summary>
        [JsonIgnore]
        public Range<int>? Years
        {
            get
            {
                return Core.Query.Clone(years);
            }
        }

        private static List<OrtoDatasBatchItem>? Clone(IEnumerable<OrtoDatasBatchItem?>? ortoDatasBatchItems)
        {
            if (ortoDatasBatchItems == null)
            {
                return null;
            }

            List<OrtoDatasBatchItem> result = [];
            foreach (OrtoDatasBatchItem? ortoDatasBatchItem in ortoDatasBatchItems)
            {
                if (ortoDatasBatchItem != null)
                {
                    result.Add(new OrtoDatasBatchItem(ortoDatasBatchItem));
                }
            }

            return result;
        }
    }
}
