using System;
using UnityEditor;
using UnityEditor.Timeline;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Fofanius.Tool.Timeline.EventTrack.Editor
{
    [CustomEditor(typeof(EventClip))]
    public class EventClipInspector : UnityEditor.Editor
    {
        private IExposedPropertyTable Resolver => TimelineEditor.inspectedDirector;
        private EventClip EventClip => target as EventClip;

        public override void OnInspectorGUI()
        {
            GUI.enabled = !Application.isPlaying;
            EditorGUI.indentLevel = 0;

            if (!EventClip) return;

            if (Resolver is null)
            {
                GUI.color = Color.yellowNice;
                EditorGUILayout.LabelField("Resolver is unavailable", EditorStyles.boldLabel);
                return;
            }

            EditorGUI.BeginChangeCheck();
            {
                EventClip.TriggerInEditMode = EditorGUILayout.Toggle("Trigger in Edit Mode", EventClip.TriggerInEditMode);
                EventClip.NotifyInEditMode = EditorGUILayout.Toggle("Notify in Edit Mode", EventClip.NotifyInEditMode);

                EventClip.Strategy = (EventInvocationStrategy)EditorGUILayout.EnumPopup("Trigger Strategy", EventClip.Strategy);

                if (EventClip.Strategy == EventInvocationStrategy.NormalizedPosition)
                {
                    EventClip.TriggerNormalizedPosition = EditorGUILayout.Slider("Trigger Position", EventClip.TriggerNormalizedPosition, 0f, 1f);
                }
            }
            if (EditorGUI.EndChangeCheck())
            {
                MarkDirty();
            }

            EditorGUILayout.Separator();

            EditorGUILayout.BeginHorizontal();
            {
                var selectedTarget = DrawExposedObjectProperty(nameof(EventClip.MethodSignature) + "." + nameof(EventClip.MethodSignature.Target));

                if (selectedTarget is GameObject gameObject)
                {
                    DrawComponentSelector(gameObject);
                }

                if (selectedTarget is Component targetAsComponent)
                {
                    DrawComponentSelector(targetAsComponent.gameObject);

                    if (GUILayout.Button(new GUIContent("GO", "Select root GameObject"), GUILayout.Width(30f)))
                    {
                        ResetCachedMethodInfo();
                        SetObject(ref EventClip.MethodSignature.Target, targetAsComponent.gameObject);
                        MarkDirty();
                    }
                }
            }

            void DrawComponentSelector(GameObject gameObject)
            {
                if (GUILayout.Button(new GUIContent("C", "Select Component from GameObject"), GUILayout.Width(30f)))
                {
                    var genericMenu = new GenericMenu();
                    var components = gameObject.GetComponents<Component>();
                    for (int i = 0; i < components.Length; i++)
                    {
                        var component = components[i];
                        genericMenu.AddItem(new GUIContent(component.GetType().Name), false, OnSetComponentClicked, component);
                    }

                    genericMenu.ShowAsContext();

                    void OnSetComponentClicked(object data)
                    {
                        ResetCachedMethodInfo();
                        SetObject(ref EventClip.MethodSignature.Target, data as Component);
                        MarkDirty();
                    }
                }
            }

            EditorGUILayout.EndHorizontal();

            var targetObject = GetObject(ref EventClip.MethodSignature.Target);
            if (!targetObject) return;

            EditorGUILayout.BeginHorizontal();
            {
                EditorGUILayout.LabelField(EventClip.MethodSignature?.MethodInfo?.Name ?? "NONE", EditorStyles.boldLabel);

                if (GUILayout.Button("○", GUILayout.Width(22)))
                {
                    var methods = MethodSignature.GetCallableMethods(targetObject);
                    var selectorMenu = new GenericMenu();
                    for (int i = 0; i < methods.Length; i++)
                    {
                        var method = methods[i];
                        selectorMenu.AddItem(new GUIContent(method.MethodInfo.Name + (method.ParameterType is null ? string.Empty : $"({method.ParameterType.Name})")), false, OnMethodSelected, method);
                    }

                    selectorMenu.ShowAsContext();

                    void OnMethodSelected(object data)
                    {
                        MethodSignature signature = data as MethodSignature;

                        EventClip.MethodSignature.ApplyFrom(signature);
                        EventClip.SerializedArguments.Clear();

                        MarkDirty();
                    }
                }
            }
            EditorGUILayout.EndHorizontal();

            var signature = EventClip.MethodSignature;
            if (signature is null || signature.ParameterType is null) return;

            EditorGUI.BeginChangeCheck();
            {
                if (signature.ParameterType == typeof(bool))
                {
                    EventClip.SerializedArguments.BoolValue = EditorGUILayout.Toggle("Parameter", EventClip.SerializedArguments.BoolValue);
                }

                if (signature.ParameterType == typeof(int))
                {
                    EventClip.SerializedArguments.IntValue = EditorGUILayout.IntField("Parameter", EventClip.SerializedArguments.IntValue);
                }

                if (signature.ParameterType == typeof(float))
                {
                    EventClip.SerializedArguments.FloatValue = EditorGUILayout.FloatField("Parameter", EventClip.SerializedArguments.FloatValue);
                }

                if (signature.ParameterType == typeof(string))
                {
                    EventClip.SerializedArguments.StringValue = EditorGUILayout.TextField("Parameter", EventClip.SerializedArguments.StringValue);
                }

                if (signature.ParameterType == typeof(Color))
                {
                    EventClip.SerializedArguments.ColorValue = EditorGUILayout.ColorField("Parameter", EventClip.SerializedArguments.ColorValue);
                }

                if (signature.ParameterType == typeof(Vector2))
                {
                    EventClip.SerializedArguments.Vector2Value = EditorGUILayout.Vector2Field("Parameter", EventClip.SerializedArguments.Vector2Value);
                }

                if (signature.ParameterType == typeof(Vector3))
                {
                    EventClip.SerializedArguments.Vector3Value = EditorGUILayout.Vector3Field("Parameter", EventClip.SerializedArguments.Vector3Value);
                }

                if (signature.ParameterType.IsSubclassOf(typeof(UnityEngine.Object)))
                {
                    DrawExposedObjectProperty(nameof(EventClip.SerializedArguments) + "." + nameof(SerializedArguments.ObjectValue));
                }
            }

            if (EditorGUI.EndChangeCheck())
            {
                MarkDirty();
            }

            return;

            void ResetCachedMethodInfo()
            {
                EventClip.MethodSignature.Clear();
                SetObject(ref EventClip.MethodSignature.Target, null);

                EventClip.SerializedArguments.Clear();
                SetObject(ref EventClip.SerializedArguments.ObjectValue, null);

                MarkDirty();
            }
        }

        private void MarkDirty()
        {
            EditorUtility.SetDirty(EventClip);
            serializedObject.ApplyModifiedProperties();
        }

        private void SetObject(ref ExposedReference<Object> reference, Object value)
        {
            Resolver?.SetReferenceValue(reference.exposedName, value);
        }

        private Object GetObject(ref ExposedReference<Object> reference)
        {
            return Resolver?.GetReferenceValue(reference.exposedName, out var isValid) ?? default;
        }

        private Object DrawExposedObjectProperty(string propertyPath)
        {
            EditorGUI.BeginChangeCheck();

            var property = serializedObject.FindProperty(propertyPath);

            if (property is null)
            {
                EditorGUILayout.LabelField($"Unable to draw property `{propertyPath}`.", EditorStyles.miniLabel);
                return default;
            }

            EditorGUILayout.PropertyField(property);

            if (EditorGUI.EndChangeCheck())
            {
                serializedObject.ApplyModifiedProperties();
                serializedObject.Update();
            }

            return property.exposedReferenceValue;
        }
    }
}