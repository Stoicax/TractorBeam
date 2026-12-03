using System;
using UnityEngine;
using Object = UnityEngine.Object;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
#endif

namespace TraversalPro
{
    [System.Serializable]
    public struct InterfaceRef<T> where T : class
    {
        [SerializeField] Object source;
        
        public T Value
        {
            get => source as T;
            set => SetValue(value, out source);
        }

        public InterfaceRef(T value)
        {
            SetValue(value, out source);
        }

        static void SetValue(T value, out Object source)
        {
            if (value is Object obj)
            {
                source = obj;
            }
            else if (value == null)
            {
                source = null;
            }
            else
            {
                source = null;
                Debug.LogError($"{value.GetType().Name} is not a UnityEngine.Object.");
            }
        }

        public static implicit operator T(InterfaceRef<T> value) => value.Value;
        public static implicit operator InterfaceRef<T>(T value) => new(value);
    }
     
#if UNITY_EDITOR
    [CustomPropertyDrawer(typeof(InterfaceRef<>))]
    public class RefEditor : PropertyDrawer  
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            Type genericType = fieldInfo.FieldType.GetGenericArguments()[0];
            ObjectField field = new()
            {
                label = property.displayName,
                tooltip = property.tooltip,
                allowSceneObjects = true,
            };
            field.AddToClassList("unity-base-field__aligned");
            field.value = property.FindPropertyRelative("source").objectReferenceValue;
            SerializedProperty sourceProp = property.FindPropertyRelative("source");
            field.RegisterValueChangedCallback(evt =>
            {
                Object value = evt.newValue;
                Component comp = value switch
                {
                    GameObject g => g.GetComponent(genericType),
                    Component c => c,
                    _ => null
                };
                sourceProp.objectReferenceValue = comp;
                property.serializedObject.ApplyModifiedProperties();
                field.SetValueWithoutNotify(comp);
            });
            field.schedule.Execute(() =>
            {
                field.SetValueWithoutNotify(sourceProp.objectReferenceValue);
            }).Every(100);
            return field;
        }
    }
#endif
}