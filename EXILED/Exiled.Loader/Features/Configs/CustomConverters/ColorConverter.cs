// -----------------------------------------------------------------------
// <copyright file="ColorConverter.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Loader.Features.Configs.CustomConverters
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;

    using Exiled.API.Features;
    using Exiled.API.Features.Pools;

    using UnityEngine;

    using YamlDotNet.Core;
    using YamlDotNet.Core.Events;
    using YamlDotNet.Serialization;

    /// <summary>
    /// Converts <see cref="Color"/> (including nullable) to Yaml configs and vice versa.
    /// </summary>
    public sealed class ColorConverter : IYamlTypeConverter
    {
        /// <inheritdoc cref="IYamlTypeConverter" />
        public bool Accepts(Type type)
        {
            Type baseType = Nullable.GetUnderlyingType(type) ?? type;
            return baseType == typeof(Color) || baseType == typeof(Color32);
        }

        /// <inheritdoc cref="IYamlTypeConverter" />
        public object? ReadYaml(IParser parser, Type type)
        {
            Type? baseType = Nullable.GetUnderlyingType(type);

            bool isNullable = true;
            if (baseType == null)
            {
                baseType = type;
                isNullable = false;
            }

#pragma warning disable CS8600
            if (parser.TryConsume(out Scalar scalar))
#pragma warning restore CS8600
            {
                if (string.IsNullOrEmpty(scalar.Value) || scalar.Value.Equals("null", StringComparison.OrdinalIgnoreCase))
                {
                    if (isNullable)
                        return null;

                    Log.Error($"Cannot assign null to non-nullable type {baseType.FullName}.");
                }

                Log.Error($"Expected mapping, but got scalar: {scalar.Value}");
            }

            if (!parser.TryConsume<MappingStart>(out _))
                Log.Error($"Cannot deserialize object of type {type.FullName}.");

            List<object> coordinates = ListPool<object>.Pool.Get(4);
            int i = 0;

            bool isColor32 = baseType == typeof(Color32);

            while (!parser.TryConsume<MappingEnd>(out _))
            {
                if (i++ % 2 == 0)
                {
                    parser.MoveNext();
                    continue;
                }

#pragma warning disable CS8600
                if (!parser.TryConsume(out Scalar coordScalar) || !float.TryParse(coordScalar.Value, NumberStyles.Float, CultureInfo.GetCultureInfo("en-US"), out float coordinate))
#pragma warning restore CS8600
                {
                    ListPool<object>.Pool.Return(coordinates);
                    throw new InvalidDataException("Invalid float value.");
                }

                if (isColor32)
                    coordinates.Add((byte)Mathf.Round(Mathf.Clamp01(coordinate) * 255f));
                else
                    coordinates.Add(coordinate);
            }

            object color;
            if (isNullable)
                color = Activator.CreateInstance(type, Activator.CreateInstance(baseType, coordinates.ToArray()));
            else
                color = Activator.CreateInstance(type, coordinates.ToArray());

            ListPool<object>.Pool.Return(coordinates);

            return color;
        }

        /// <inheritdoc cref="IYamlTypeConverter" />
        public void WriteYaml(IEmitter emitter, object? value, Type type)
        {
            if (value is null)
            {
                emitter.Emit(new Scalar("null"));
                return;
            }

            Dictionary<string, float> coordinates = DictionaryPool<string, float>.Pool.Get();

            switch (value)
            {
                case Color color:
                    {
                        coordinates["r"] = color.r;
                        coordinates["g"] = color.g;
                        coordinates["b"] = color.b;
                        coordinates["a"] = color.a;
                        break;
                    }

                case Color32 color32:
                    {
                        coordinates["r"] = color32.r;
                        coordinates["g"] = color32.g;
                        coordinates["b"] = color32.b;
                        coordinates["a"] = color32.a;
                        break;
                    }
            }

            emitter.Emit(new MappingStart());

            foreach (KeyValuePair<string, float> coordinate in coordinates)
            {
                emitter.Emit(new Scalar(coordinate.Key));
                emitter.Emit(new Scalar(coordinate.Value.ToString(CultureInfo.GetCultureInfo("en-US"))));
            }

            DictionaryPool<string, float>.Pool.Return(coordinates);
            emitter.Emit(new MappingEnd());
        }
    }
}