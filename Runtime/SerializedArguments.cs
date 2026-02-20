using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Fofanius.Tool.Timeline.EventTrack
{
    [Serializable]
    public class SerializedArguments
    {
        public static readonly HashSet<Type> SerializedTypes;

        static SerializedArguments()
        {
            SerializedTypes = new HashSet<Type>()
            {
                typeof(float),
                typeof(int),
                typeof(string),
                typeof(bool),
                typeof(Color),
                typeof(Vector2),
                typeof(Vector3),
            };
        }

        public float FloatValue;
        public int IntValue;
        public string StringValue;
        public bool BoolValue;
        public Color ColorValue;
        public Vector2 Vector2Value;
        public Vector3 Vector3Value;
        public ExposedReference<Object> ObjectValue;

        public static SerializedArguments Empty => new SerializedArguments();

        public object ResolveValueFromType(Type type)
        {
            if (type == typeof(float)) return FloatValue;
            if (type == typeof(int)) return IntValue;
            if (type == typeof(string)) return StringValue;
            if (type == typeof(bool)) return BoolValue;
            if (type == typeof(Color)) return ColorValue;
            if (type == typeof(Vector2)) return Vector2Value;
            if (type == typeof(Vector3)) return Vector3Value;
            if (type.IsSubclassOf(typeof(Object))) return ObjectValue;

            return type.IsValueType ? Activator.CreateInstance(type) : null;
        }

        public void Clear()
        {
            FloatValue = default;
            IntValue = default;
            StringValue = default;
            BoolValue = default;
            ColorValue = Color.white;
            Vector2Value = Vector2.zero;
            Vector3Value = Vector3.zero;
        }
    }
}