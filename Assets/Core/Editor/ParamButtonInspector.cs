using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NaughtyAttributes;
using NaughtyAttributes.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// extends NaughtyInspector so [Button] methods with parameters show input fields in the Inspector
/// </summary>
public abstract class ParamButtonInspector : NaughtyInspector
{
    private List<SerializedProperty> _properties = new List<SerializedProperty>();
    private readonly Dictionary<MethodInfo, object?[]> _paramValues = new Dictionary<MethodInfo, object?[]>();
    private List<MethodInfo> _buttonMethods = new List<MethodInfo>();
    private GUIStyle? _buttonStyle;

    protected override void OnEnable()
    {
        base.OnEnable();
        _paramValues.Clear();

        if (target == null)
        {
            _buttonMethods = new List<MethodInfo>();
            return;
        }

        _buttonMethods = ReflectionUtility
            .GetAllMethods(target, m => m.GetCustomAttributes(typeof(ButtonAttribute), true).Length > 0)
            .ToList();
    }

    public override void OnInspectorGUI()
    {
        if (target == null)
        {
            return;
        }

        GetSerializedProperties(ref _properties);

        bool anyNaughtyAttribute = _properties.Any(p => PropertyUtility.GetAttribute<INaughtyAttribute>(p) != null);
        if (!anyNaughtyAttribute)
        {
            DrawDefaultInspector();
        }
        else
        {
            DrawSerializedProperties();
        }

        DrawNonSerializedFields();
        DrawNativeProperties();
        DrawButtonsWithParameters();
    }

    private void DrawButtonsWithParameters()
    {
        if (_buttonMethods.Count == 0)
        {
            return;
        }

        _buttonStyle ??= new GUIStyle(GUI.skin.button) { richText = true };

        foreach (MethodInfo method in _buttonMethods)
        {
            ParameterInfo[] parameters = method.GetParameters();
            if (parameters.Length == 0)
            {
                NaughtyEditorGUI.Button(serializedObject.targetObject, method);
                continue;
            }

            if (!ButtonUtility.IsVisible(serializedObject.targetObject, method))
            {
                continue;
            }

            object?[] args = GetOrCreateArgs(method, parameters);
            ButtonAttribute buttonAttribute = (ButtonAttribute)method.GetCustomAttributes(typeof(ButtonAttribute), true)[0];
            string buttonText = string.IsNullOrEmpty(buttonAttribute.Text)
                ? ObjectNames.NicifyVariableName(method.Name)
                : buttonAttribute.Text;

            bool buttonEnabled = ButtonUtility.IsEnabled(serializedObject.targetObject, method);
            EButtonEnableMode mode = buttonAttribute.SelectedEnableMode;
            buttonEnabled &=
                mode == EButtonEnableMode.Always ||
                mode == EButtonEnableMode.Editor && !Application.isPlaying ||
                mode == EButtonEnableMode.Playmode && Application.isPlaying;

            if (method.ReturnType == typeof(IEnumerator))
            {
                buttonEnabled &= Application.isPlaying;
            }

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            for (int i = 0; i < parameters.Length; i++)
            {
                args[i] = DrawParameterField(parameters[i], args[i]);
            }

            using (new EditorGUI.DisabledScope(!buttonEnabled))
            {
                if (GUILayout.Button(buttonText, _buttonStyle))
                {
                    InvokeMethod(method, args);
                }
            }

            EditorGUILayout.EndVertical();
        }
    }

    private object?[] GetOrCreateArgs(MethodInfo method, ParameterInfo[] parameters)
    {
        if (_paramValues.TryGetValue(method, out object?[]? existing) && existing.Length == parameters.Length)
        {
            return existing;
        }

        object?[] values = new object?[parameters.Length];
        for (int i = 0; i < parameters.Length; i++)
        {
            ParameterInfo parameter = parameters[i];
            Type type = parameter.ParameterType.IsByRef
                ? parameter.ParameterType.GetElementType()
                : parameter.ParameterType;

            if (parameter.HasDefaultValue && parameter.DefaultValue != DBNull.Value)
            {
                values[i] = parameter.DefaultValue;
            }
            else if (type == typeof(string))
            {
                values[i] = string.Empty;
            }
            else if (type == typeof(AnimationCurve))
            {
                values[i] = new AnimationCurve();
            }
            else if (type != null && type.IsValueType)
            {
                values[i] = Activator.CreateInstance(type);
            }
            else
            {
                values[i] = null;
            }
        }

        _paramValues[method] = values;
        return values;
    }

    private static object? DrawParameterField(ParameterInfo parameter, object? currentValue)
    {
        Type type = parameter.ParameterType.IsByRef
            ? parameter.ParameterType.GetElementType()
            : parameter.ParameterType;
        string label = ObjectNames.NicifyVariableName(parameter.Name);

        if (type == null)
        {
            return currentValue;
        }

        if (type == typeof(bool))
        {
            return EditorGUILayout.Toggle(label, currentValue is bool b && b);
        }

        if (type == typeof(int))
        {
            return EditorGUILayout.IntField(label, currentValue is int i ? i : 0);
        }

        if (type == typeof(long))
        {
            return EditorGUILayout.LongField(label, currentValue is long l ? l : 0L);
        }

        if (type == typeof(float))
        {
            return EditorGUILayout.FloatField(label, currentValue is float f ? f : 0f);
        }

        if (type == typeof(double))
        {
            return EditorGUILayout.DoubleField(label, currentValue is double d ? d : 0d);
        }

        if (type == typeof(string))
        {
            return EditorGUILayout.TextField(label, currentValue as string ?? string.Empty);
        }

        if (type == typeof(Vector2))
        {
            return EditorGUILayout.Vector2Field(label, currentValue is Vector2 v2 ? v2 : Vector2.zero);
        }

        if (type == typeof(Vector3))
        {
            return EditorGUILayout.Vector3Field(label, currentValue is Vector3 v3 ? v3 : Vector3.zero);
        }

        if (type == typeof(Vector4))
        {
            return EditorGUILayout.Vector4Field(label, currentValue is Vector4 v4 ? v4 : Vector4.zero);
        }

        if (type == typeof(Vector2Int))
        {
            return EditorGUILayout.Vector2IntField(label, currentValue is Vector2Int v2i ? v2i : Vector2Int.zero);
        }

        if (type == typeof(Vector3Int))
        {
            return EditorGUILayout.Vector3IntField(label, currentValue is Vector3Int v3i ? v3i : Vector3Int.zero);
        }

        if (type == typeof(Color))
        {
            return EditorGUILayout.ColorField(label, currentValue is Color c ? c : Color.white);
        }

        if (type == typeof(Bounds))
        {
            return EditorGUILayout.BoundsField(label, currentValue is Bounds bounds ? bounds : new Bounds());
        }

        if (type == typeof(Rect))
        {
            return EditorGUILayout.RectField(label, currentValue is Rect rect ? rect : new Rect());
        }

        if (type == typeof(RectInt))
        {
            return EditorGUILayout.RectIntField(label, currentValue is RectInt rectInt ? rectInt : new RectInt());
        }

        if (type == typeof(AnimationCurve))
        {
            return EditorGUILayout.CurveField(label, currentValue as AnimationCurve ?? new AnimationCurve());
        }

        if (type.IsEnum)
        {
            Enum enumValue = currentValue is Enum e ? e : (Enum)Activator.CreateInstance(type);
            return type.IsDefined(typeof(FlagsAttribute), false)
                ? EditorGUILayout.EnumFlagsField(label, enumValue)
                : EditorGUILayout.EnumPopup(label, enumValue);
        }

        if (typeof(UnityEngine.Object).IsAssignableFrom(type))
        {
            UnityEngine.Object? objValue = currentValue as UnityEngine.Object;
            if (objValue == null)
            {
                objValue = null;
            }

            return EditorGUILayout.ObjectField(label, objValue, type, allowSceneObjects: true);
        }

        using (new EditorGUI.DisabledScope(true))
        {
            EditorGUILayout.TextField(label, $"{type.Name} (не поддерживается)");
        }

        return currentValue;
    }

    private void InvokeMethod(MethodInfo method, object?[] args)
    {
        if (method.IsStatic)
        {
            method.Invoke(null, args);
            return;
        }

        UnityEngine.Object primaryTarget = serializedObject.targetObject;
        Type targetType = primaryTarget.GetType();
        List<UnityEngine.Object> invocationTargets = new List<UnityEngine.Object>();

        foreach (UnityEngine.Object obj in Selection.objects)
        {
            if (obj == null)
            {
                continue;
            }

            if (obj is GameObject go)
            {
                Component component = go.GetComponent(targetType);
                if (component != null)
                {
                    invocationTargets.Add(component);
                }
            }
            else if (targetType.IsInstanceOfType(obj))
            {
                invocationTargets.Add(obj);
            }
        }

        if (invocationTargets.Count == 0)
        {
            invocationTargets.Add(primaryTarget);
        }

        foreach (UnityEngine.Object invocationTarget in invocationTargets)
        {
            IEnumerator? methodResult = method.Invoke(invocationTarget, args) as IEnumerator;

            if (!Application.isPlaying)
            {
                EditorUtility.SetDirty(invocationTarget);

                PrefabStage stage = PrefabStageUtility.GetCurrentPrefabStage();
                if (stage != null)
                {
                    EditorSceneManager.MarkSceneDirty(stage.scene);
                }
                else if (invocationTarget is Component component && component.gameObject.scene.IsValid())
                {
                    EditorSceneManager.MarkSceneDirty(component.gameObject.scene);
                }
            }
            else if (methodResult != null && invocationTarget is MonoBehaviour behaviour)
            {
                behaviour.StartCoroutine(methodResult);
            }
        }
    }
}

[CanEditMultipleObjects, CustomEditor(typeof(Boss2Stages), true)]
public class Boss2StagesParamButtonInspector : ParamButtonInspector { }

[CanEditMultipleObjects, CustomEditor(typeof(Health), true)]
public class HealthParamButtonInspector : ParamButtonInspector { }

[CanEditMultipleObjects, CustomEditor(typeof(CameraShake), true)]
public class CameraShakeParamButtonInspector : ParamButtonInspector { }

[CanEditMultipleObjects, CustomEditor(typeof(Coin), true)]
public class CoinParamButtonInspector : ParamButtonInspector { }

[CanEditMultipleObjects, CustomEditor(typeof(CoinsDebug), true)]
public class CoinsDebugParamButtonInspector : ParamButtonInspector { }

[CanEditMultipleObjects, CustomEditor(typeof(MoveSystem), true)]
public class MoveSystemParamButtonInspector : ParamButtonInspector { }

[CanEditMultipleObjects, CustomEditor(typeof(PlayerFocus), true)]
public class PlayerFocusParamButtonInspector : ParamButtonInspector { }

[CanEditMultipleObjects, CustomEditor(typeof(InstantiatePoolableOnTrigger), true)]
public class InstantiatePoolableOnTriggerParamButtonInspector : ParamButtonInspector { }

[CanEditMultipleObjects, CustomEditor(typeof(ShipViewUpgrader), true)]
public class ShipViewUpgraderParamButtonInspector : ParamButtonInspector { }
