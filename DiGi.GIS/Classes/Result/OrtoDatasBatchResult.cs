using DiGi.Core.Classes;
using DiGi.Core.Interfaces;
using DiGi.GIS.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.GIS.Classes
{
    /// <summary>
    /// What became of the buildings of an <see cref="OrtoDatasBatch"/>.
    /// <para>A building of the batch that is named in none of the three lists was not tried: the download stopped before it.</para>
    /// </summary>
    public class OrtoDatasBatchResult : SerializableObject, IGISSerializableObject, IResult
    {
        [JsonInclude, JsonPropertyName(nameof(OrtoDatasList))]
        private readonly List<OrtoDatas>? ortoDatasList;

        [JsonInclude, JsonPropertyName(nameof(References_Empty))]
        private readonly List<string>? references_Empty;

        [JsonInclude, JsonPropertyName(nameof(References_Failed))]
        private readonly List<string>? references_Failed;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrtoDatasBatchResult"/> class.
        /// </summary>
        /// <param name="ortoDatasList">The complete series, one per building.</param>
        /// <param name="references_Empty">The buildings the service holds no imagery of.</param>
        /// <param name="references_Failed">The buildings with a year that could not be fetched.</param>
        public OrtoDatasBatchResult(IEnumerable<OrtoDatas?>? ortoDatasList, IEnumerable<string>? references_Empty, IEnumerable<string>? references_Failed)
        {
            this.ortoDatasList = ortoDatasList?.OfType<OrtoDatas>().ToList();
            this.references_Empty = references_Empty == null ? null : [.. references_Empty];
            this.references_Failed = references_Failed == null ? null : [.. references_Failed];
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrtoDatasBatchResult"/> class by copying an existing instance.
        /// </summary>
        /// <param name="ortoDatasBatchResult">The source result to copy from.</param>
        public OrtoDatasBatchResult(OrtoDatasBatchResult? ortoDatasBatchResult)
            : base(ortoDatasBatchResult)
        {
            if (ortoDatasBatchResult != null)
            {
                if (ortoDatasBatchResult.ortoDatasList != null)
                {
                    ortoDatasList = [];
                    foreach (OrtoDatas ortoDatas in ortoDatasBatchResult.ortoDatasList)
                    {
                        if (Core.Query.Clone(ortoDatas) is OrtoDatas ortoDatas_Temp)
                        {
                            ortoDatasList.Add(ortoDatas_Temp);
                        }
                    }
                }

                references_Empty = ortoDatasBatchResult.references_Empty == null ? null : [.. ortoDatasBatchResult.references_Empty];
                references_Failed = ortoDatasBatchResult.references_Failed == null ? null : [.. ortoDatasBatchResult.references_Failed];
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrtoDatasBatchResult"/> class from a JSON object.
        /// </summary>
        /// <param name="jsonObject">The JSON object containing the result data.</param>
        public OrtoDatasBatchResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the complete series, one per building. The list is new, the series in it are the held ones: a clone of one is a JSON round trip of all its images.
        /// </summary>
        [JsonIgnore]
        public List<OrtoDatas>? OrtoDatasList
        {
            get
            {
                return ortoDatasList == null ? null : [.. ortoDatasList];
            }
        }

        /// <summary>
        /// Gets the references of the buildings the service holds no imagery of.
        /// </summary>
        [JsonIgnore]
        public List<string>? References_Empty
        {
            get
            {
                return references_Empty == null ? null : [.. references_Empty];
            }
        }

        /// <summary>
        /// Gets the references of the buildings with a year that could not be fetched.
        /// </summary>
        [JsonIgnore]
        public List<string>? References_Failed
        {
            get
            {
                return references_Failed == null ? null : [.. references_Failed];
            }
        }
    }
}
