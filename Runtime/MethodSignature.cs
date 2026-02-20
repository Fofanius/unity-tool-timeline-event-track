using System;
using System.Linq;
using System.Reflection;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Fofanius.Tool.Timeline.EventTrack
{
    // TODO: extend method info to member info + member type to be able to call field set
    [Serializable]
    public class MethodSignature : ISerializationCallbackReceiver
    {
        private const BindingFlags BINDING_FLAGS = BindingFlags.Instance | BindingFlags.Public;

        public ExposedReference<Object> Target;
        [Header("Reflection Info")]
        [SerializeField] private string _ownerType;
        [SerializeField] private string _methodName;
        [SerializeField] private string _parameterType;

        public Type OwnerType { get; private set; }
        public MethodInfo MethodInfo { get; private set; }
        public Type ParameterType { get; private set; }

        public bool HasValue => OwnerType != null && MethodInfo != null;

        public MethodSignature(Type owner, MethodInfo info)
        {
            OwnerType = owner;
            MethodInfo = info;

            var parameters = info?.GetParameters();
            if (parameters?.Length > 1) throw new ArgumentException($"There is more then 1 argument in {MethodInfo?.Name}!");

            ParameterType = parameters?.Length == 1 ? parameters[0].ParameterType : null;
        }

        public void OnBeforeSerialize()
        {
            _ownerType = OwnerType?.AssemblyQualifiedName ?? string.Empty;
            _methodName = MethodInfo?.Name ?? string.Empty;
            _parameterType = ParameterType?.AssemblyQualifiedName ?? string.Empty;
        }

        public void OnAfterDeserialize()
        {
            OwnerType = Type.GetType(_ownerType);

            ParameterType = string.IsNullOrWhiteSpace(_parameterType) ? null : Type.GetType(_parameterType);

            MethodInfo = OwnerType?.GetMethod(_methodName,
                BINDING_FLAGS,
                binder: null,
                types: ParameterType is null ? Array.Empty<Type>() : new Type[] { ParameterType },
                modifiers: null);
        }

        public void Invoke(SerializedArguments serializedArguments, IExposedPropertyTable resolver)
        {
            if (Validator.WarnIfReferenceIsNull(serializedArguments)) return;
            if (Validator.WarnIfReferenceIsNull(resolver)) return;
            if (Validator.WarnIfReferenceIsNull(MethodInfo)) return;

            var target = Target.Resolve(resolver);
            if (Validator.WarnIfReferenceIsNull(target)) return;

            if (Validator.WarnIfNotEquals(target.GetType(), OwnerType, $"Incorrect target type: {target.GetType().Name} (Expected {OwnerType.Name})")) return;

            if (ParameterType is null)
            {
                MethodInfo.Invoke(target, Array.Empty<object>());
            }
            else if (SerializedArguments.SerializedTypes.Contains(ParameterType))
            {
                MethodInfo.Invoke(target, new[] { serializedArguments.ResolveValueFromType(ParameterType) });
            }
            else if (ParameterType.IsSubclassOf(typeof(Object)))
            {
                MethodInfo.Invoke(target, new[] { serializedArguments.ObjectValue.Resolve(resolver) });
            }
        }


        public static MethodSignature[] GetCallableMethods(Object target)
        {
            if (!target) return Array.Empty<MethodSignature>();

            var type = target.GetType();
            var methods = type.GetMethods(BINDING_FLAGS)
                .Where(HasExpectedSignature)
                .Select(mi => new MethodSignature(type, mi))
                .ToArray();

            return methods;
        }

        private static bool HasExpectedSignature(MethodInfo methodInfo)
        {
            if (methodInfo.ReturnType != typeof(void)) return false;

            var parameters = methodInfo.GetParameters();

            if (parameters.Length == 0) return true;
            if (parameters.Length > 1) return false;

            var parameter = parameters[0];
            return !parameter.IsOut && !parameter.IsRetval && (parameter.ParameterType.IsSubclassOf(typeof(Object)) || SerializedArguments.SerializedTypes.Contains(parameter.ParameterType));
        }


        public string ToLabel() => $"{OwnerType?.Name ?? "null"}.{MethodInfo?.Name ?? "null"}({ParameterType?.Name})";

        public void Clear()
        {
            _ownerType = _methodName = _parameterType = string.Empty;
            OwnerType = ParameterType = default;
            MethodInfo = default;
        }

        public void ApplyFrom(MethodSignature signature)
        {
            Clear();

            if (signature is null) return;

            _ownerType = signature._ownerType;
            _methodName = signature._methodName;
            _parameterType = signature._parameterType;

            OwnerType = signature.OwnerType;
            MethodInfo = signature.MethodInfo;
            ParameterType = signature.ParameterType;
        }
    }
}